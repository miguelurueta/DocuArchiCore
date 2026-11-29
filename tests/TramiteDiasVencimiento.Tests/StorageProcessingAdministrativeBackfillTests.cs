using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;
using DispatchDb = TramiteDiasVencimiento.Tests.StorageProcessingDispatchRepositoryTests.DispatchDb;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingAdministrativeBackfillTests
{
    [StorageProcessingMySqlFact]
    public async Task Alta_administrativa_y_backfill_tienen_un_solo_commit_y_replay()
    {
        await using var db = await PrepararBaseAsync();
        var identity = new StorageProcessingIdentity(db.Scope, "G", 1);
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var first = await repository.RegistrarBackfillAsync(identity, "backfill-key", 1, true, 1, "first");
        var replay = await repository.RegistrarBackfillAsync(identity, "backfill-key", 1, true, 2, "replay");
        Assert.Equal(first.Id, replay.Id);
        Assert.Equal(first.BackfillId, replay.BackfillId);
        Assert.Equal(1, replay.ActorId);
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_backfill"));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
        await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarBackfillAsync(identity, "backfill-key", 2, true, 1, "different"));
    }

    [StorageProcessingMySqlFact]
    public async Task Fallo_del_registro_administrativo_revierte_tambien_el_alta_backfill()
    {
        await using var db = await PrepararBaseAsync();
        await db.Execute("CREATE TRIGGER fail_admin_command BEFORE INSERT ON ra_docproc_storage_admin_operation FOR EACH ROW SET NEW.operation_id=NULL");
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarBackfillAsync(new(db.Scope, "G", 1), "rollback", 1, true, 1, "rollback"));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_backfill"));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    [StorageProcessingMySqlFact]
    public async Task Reanudacion_conserva_checkpoint_y_replay_aunque_la_revision_haya_avanzado()
    {
        await using var db = await PrepararBaseAsync();
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var original = await repository.RegistrarBackfillAsync(new(db.Scope, "G", 1), "original", 1, true, 1, "original");
        await db.Execute("UPDATE ra_docproc_storage_backfill SET status='paused',revision=2,last_document_id=1,processed_count=1 WHERE id=@id", new { id = original.BackfillId });
        var resumed = await repository.RegistrarReanudacionAsync(db.Scope, original, 2, "resume-key", null, true, 2, "resume");
        var replay = await repository.RegistrarReanudacionAsync(db.Scope, original, 2, "resume-key", null, true, 3, "replay");
        Assert.Equal(resumed.OperationId, replay.OperationId);
        Assert.Equal(original.Id, resumed.TargetId);
        Assert.Equal(original.BackfillId, resumed.BackfillId);
        Assert.Equal(1, await db.Scalar("SELECT last_document_id FROM ra_docproc_storage_backfill"));
        Assert.Equal(1, await db.Scalar("SELECT processed_count FROM ra_docproc_storage_backfill"));
        Assert.Equal(3, await db.Scalar("SELECT upper_document_id FROM ra_docproc_storage_backfill"));
        Assert.Equal(3, await db.Scalar("SELECT revision FROM ra_docproc_storage_backfill"));
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_backfill"));
        await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarReanudacionAsync(db.Scope, original, 2, "new-key", null, true, 1, "stale"));
        Assert.Equal(2, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    [StorageProcessingMySqlFact]
    public async Task Gate_deshabilitado_conserva_operacion_pausada_y_no_recorre_documentos()
    {
        await using var db = await PrepararBaseAsync();
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var original = await repository.RegistrarBackfillAsync(new(db.Scope, "G", 1), "paused", 1, false, 1, "paused");
        Assert.Equal("paused", original.Status);
        var paused = await repository.RegistrarReanudacionAsync(db.Scope, original, 1, "still-paused", null, false, 1, "still-paused");
        Assert.Equal("paused", paused.Status);
        Assert.Equal(0, await db.Scalar("SELECT last_document_id FROM ra_docproc_storage_backfill"));
        var enabled = await repository.RegistrarReanudacionAsync(db.Scope, original, 2, "enabled", null, true, 1, "enabled");
        Assert.Equal("accepted", enabled.Status);
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
    }

    [StorageProcessingMySqlFact]
    public async Task Reanudacion_de_retry_pausado_conserva_operacion_original_y_no_crea_jobs()
    {
        await using var db = await PrepararBaseAsync();
        var item = await db.Admit(1);
        await db.Execute("UPDATE ra_docproc_storage_intent SET status='failed',last_error_code='STORAGE_PROCESSING_DISPATCH_FAILED' WHERE id=@id", new { id = item.Row.Id });
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var original = await repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, item.Row.Revision, "retry-paused", item.Row.ContentVersion!, false, 1, "retry-paused");
        var row = (await db.Intents.GetAsync(item.Identity, item.Row.Id))!;
        Assert.Equal("paused", row.Status);
        var resumed = await repository.RegistrarReanudacionAsync(db.Scope, original, row.Revision, "resume-retry", row.ContentVersion, true, 1, "resume-retry");
        Assert.Equal(original.Id, resumed.TargetId);
        Assert.Equal("ready", (await db.Intents.GetAsync(item.Identity, item.Row.Id))!.Status);
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
    }

    private static async Task<DispatchDb> PrepararBaseAsync()
    {
        var db = await DispatchDb.Create();
        try
        {
            await db.Execute("CREATE TABLE G(ID BIGINT UNSIGNED NOT NULL PRIMARY KEY) ENGINE=InnoDB");
            await db.Execute("INSERT INTO G(ID) VALUES(1),(2),(3)");
            var path = Path.Combine(AppContext.BaseDirectory, "Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Sql/01-up-mysql51.sql");
            var sql = string.Join("\n", (await File.ReadAllLinesAsync(path)).Where(line => !line.TrimStart().StartsWith("--")));
            foreach (var statement in sql.Split(';').Where(value => !string.IsNullOrWhiteSpace(value))) await db.Execute(statement);
            return db;
        }
        catch { await db.DisposeAsync(); throw; }
    }
}
