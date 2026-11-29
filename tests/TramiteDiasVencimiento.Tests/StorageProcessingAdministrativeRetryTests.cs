using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Microsoft.Extensions.Configuration;
using Xunit;
using DispatchDb = TramiteDiasVencimiento.Tests.StorageProcessingDispatchRepositoryTests.DispatchDb;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingAdministrativeRetryTests
{
    [StorageProcessingMySqlFact]
    public async Task Estado_completado_distingue_no_recuperable_de_revision_vencida()
    {
        await using var db = await PrepararBaseAsync();
        var item = await db.Admit(1);
        await db.Execute("UPDATE ra_docproc_storage_intent SET status='completed' WHERE id=@id", new { id = item.Row.Id });
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var error = await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarReintentoAsync(item.Identity, item.Row.Id,
            item.Row.Revision, "completed-key", item.Row.ContentVersion!, true, 1, "completed-request"));
        var causes = new List<Exception>();
        for (Exception? current = error; current is not null; current = current.InnerException) causes.Add(current);
        Assert.Contains(causes, cause => cause is StorageProcessingException { Code: "STORAGE_PROCESSING_RETRY_NOT_RECOVERABLE" });
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    [StorageProcessingMySqlFact]
    public async Task Comando_y_transicion_se_confirman_juntos_y_replay_no_repite_transicion()
    {
        await using var db = await PrepararBaseAsync();
        var item = await db.Admit(1);
        await MarcarFalloAsync(db, item.Row.Id);
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var command = await repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, item.Row.Revision, "retry-key", item.Row.ContentVersion!, true, 1, "request-first");
        var updated = await db.Intents.GetAsync(item.Identity, item.Row.Id);
        Assert.Equal("ready", updated!.Status);
        Assert.Equal(item.Row.Revision + 1, updated.Revision);
        Assert.Equal(item.Row.Attempts, updated.Attempts);
        var replay = await repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, item.Row.Revision, "retry-key", item.Row.ContentVersion!, true, 2, "request-replay");
        Assert.Equal(command.OperationId, replay.OperationId);
        Assert.Equal(1, replay.ActorId);
        Assert.Equal("request-first", replay.RequestId);
        Assert.Equal(updated.Revision, (await db.Intents.GetAsync(item.Identity, item.Row.Id))!.Revision);
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    [StorageProcessingMySqlFact]
    public async Task Fallo_al_insertar_comando_revierte_transicion_de_intencion()
    {
        await using var db = await PrepararBaseAsync();
        var item = await db.Admit(1);
        await MarcarFalloAsync(db, item.Row.Id);
        await db.Execute("CREATE TRIGGER fail_admin_command BEFORE INSERT ON ra_docproc_storage_admin_operation FOR EACH ROW SET NEW.operation_id=NULL");
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, item.Row.Revision,
            "rollback-key", item.Row.ContentVersion!, true, 1, "rollback-request"));
        var row = await db.Intents.GetAsync(item.Identity, item.Row.Id);
        Assert.Equal("failed", row!.Status);
        Assert.Equal(item.Row.Revision, row.Revision);
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    [StorageProcessingMySqlFact]
    public async Task Lease_activo_version_distinta_y_revision_vencida_no_crean_comando()
    {
        await using var db = await PrepararBaseAsync();
        var item = await db.Admit(1);
        await MarcarFalloAsync(db, item.Row.Id);
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, item.Row.Revision + 1,
            "revision-key", item.Row.ContentVersion!, true, 1, "revision-request"));
        await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, item.Row.Revision,
            "version-key", new string('0', 64), true, 1, "version-request"));
        await db.Execute("UPDATE ra_docproc_storage_intent SET lease_until=DATE_ADD(UTC_TIMESTAMP(),INTERVAL 60 SECOND) WHERE id=@id", new { id = item.Row.Id });
        await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, item.Row.Revision,
            "lease-key", item.Row.ContentVersion!, true, 1, "lease-request"));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
        Assert.Equal("failed", (await db.Intents.GetAsync(item.Identity, item.Row.Id))!.Status);
    }

    [StorageProcessingMySqlFact]
    public async Task Politica_pausada_acepta_operacion_pausada_sin_despachar()
    {
        await using var db = await PrepararBaseAsync();
        var item = await db.Admit(1);
        await MarcarFalloAsync(db, item.Row.Id);
        await db.Execute("UPDATE ra_docproc_storage_policy SET paused=1 WHERE scope_key=@scope", new { scope = db.Scope.ScopeKey });
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var command = await repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, item.Row.Revision,
            "paused-key", item.Row.ContentVersion!, true, 1, "paused-request");
        Assert.Equal("paused", command.Status);
        Assert.Equal("paused", (await db.Intents.GetAsync(item.Identity, item.Row.Id))!.Status);
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
    }

    [StorageProcessingMySqlFact]
    public async Task Reintento_manual_conserva_jobs_y_permite_un_intento_adicional_del_worker()
    {
        await using var db = await PrepararBaseAsync();
        var item = await db.Admit(1);
        var claim = (await db.Repository.ClaimAsync(item.Identity, item.Row.Id, item.Row.Revision, db.Policy, "first-owner", 60, 1))!;
        var file = (await db.Repository.FilePageAsync(item.Identity, item.Row.Id, 0, 10))[0];
        var dispatch = await db.Repository.CreateAsync(claim, file, db.Parent(item, file), db.Child(file), null);
        await db.Execute("UPDATE ra_ocr_job SET status='failed',error_code='OCR_TIMEOUT',attempt_count=5 WHERE id=@id", new { id = dispatch.OcrJobId });
        Assert.True(await db.Repository.ReleaseAsync(claim, "failed", "STORAGE_PROCESSING_EXTRACTION_FAILED"));
        var failed = (await db.Intents.GetAsync(item.Identity, item.Row.Id))!;
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        await repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, failed.Revision, "manual-key", failed.ContentVersion!, true, 1, "manual-request");
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job WHERE status='failed' AND attempt_count=5"));
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_dispatch WHERE status='retry_requested'"));
        var ready = (await db.Intents.GetAsync(item.Identity, item.Row.Id))!;
        var manual = (await db.Repository.ClaimAsync(item.Identity, item.Row.Id, ready.Revision, db.Policy, "manual-owner", 60, 1))!;
        Assert.Equal("dispatched", manual.Intent.Status);
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            { ["DocumentProcessing:StorageIntegration:BaseScopes:da"] = db.Scope.ScopeKey }).Build();
        var link = await new StorageProcessingExtractionLinkRepository(db.Store, configuration)
            .LinkClaimAsync(manual, file.Id, dispatch.DocprocJobId!.Value, null);
        Assert.Equal(dispatch.DocprocJobId, link.DocprocJobId);
        var accepted = await db.Repository.RetryFailedChildAsync(manual, file.Id, 5, 30);
        Assert.Equal("retry_pending", accepted.State);
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_ocr_job WHERE status='retry_pending' AND attempt_count=5"));
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_job"));
    }

    [StorageProcessingMySqlFact]
    public async Task Hijo_no_recuperable_no_cambia_intencion_dispatch_ni_comando()
    {
        await using var db = await PrepararBaseAsync();
        var item = await db.Admit(1);
        var claim = (await db.Repository.ClaimAsync(item.Identity, item.Row.Id, item.Row.Revision, db.Policy, "first-owner", 60, 1))!;
        var file = (await db.Repository.FilePageAsync(item.Identity, item.Row.Id, 0, 10))[0];
        var dispatch = await db.Repository.CreateAsync(claim, file, db.Parent(item, file), db.Child(file), null);
        await db.Execute("UPDATE ra_ocr_job SET status='failed',error_code='UNSUPPORTED_FORMAT' WHERE id=@id", new { id = dispatch.OcrJobId });
        Assert.True(await db.Repository.ReleaseAsync(claim, "failed", "STORAGE_PROCESSING_EXTRACTION_FAILED"));
        var failed = (await db.Intents.GetAsync(item.Identity, item.Row.Id))!;
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarReintentoAsync(item.Identity, item.Row.Id, failed.Revision,
            "not-recoverable", failed.ContentVersion!, true, 1, "invalid-retry"));
        Assert.Equal("failed", (await db.Intents.GetAsync(item.Identity, item.Row.Id))!.Status);
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_dispatch WHERE status='retry_requested'"));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    private static async Task<DispatchDb> PrepararBaseAsync()
    {
        var db = await DispatchDb.Create();
        try
        {
            await db.Execute("CREATE TABLE G(ID BIGINT UNSIGNED NOT NULL PRIMARY KEY) ENGINE=InnoDB");
            await db.Execute("INSERT INTO G(ID) VALUES(1)");
            var script = Path.Combine(AppContext.BaseDirectory, "Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Sql/01-up-mysql51.sql");
            var sql = string.Join("\n", (await File.ReadAllLinesAsync(script)).Where(line => !line.TrimStart().StartsWith("--")));
            foreach (var statement in sql.Split(';').Where(value => !string.IsNullOrWhiteSpace(value))) await db.Execute(statement);
            return db;
        }
        catch { await db.DisposeAsync(); throw; }
    }

    private static Task MarcarFalloAsync(DispatchDb db, long intentId) => db.Execute(
        "UPDATE ra_docproc_storage_intent SET status='failed',last_error_code='STORAGE_PROCESSING_DISPATCH_FAILED' WHERE id=@id", new { id = intentId });
}
