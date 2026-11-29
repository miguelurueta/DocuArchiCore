using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;
using DispatchDb = TramiteDiasVencimiento.Tests.StorageProcessingDispatchRepositoryTests.DispatchDb;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingAdministrativeOperationRepositoryTests
{
    [StorageProcessingMySqlFact]
    public async Task Replay_equivalente_conserva_operacion_actor_y_correlacion_originales()
    {
        await using var db = await PrepararBaseAsync();
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var first = await repository.RegistrarComandoAsync(db.Scope, "G", "backfill", null, 0, "same-key", "batch=25", 1, "first-request");
        var repeated = await repository.RegistrarComandoAsync(db.Scope, "G", "backfill", null, 0, "same-key", "batch=25", 2, "second-request");
        Assert.Equal(first.Id, repeated.Id);
        Assert.Equal(first.OperationId, repeated.OperationId);
        Assert.Equal(1, repeated.ActorId);
        Assert.Equal("first-request", repeated.RequestId);
        Assert.Matches("^[a-f0-9]{32}$", repeated.OperationId);
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
        var read = await repository.ConsultarComandoAsync(db.Scope, first.OperationId);
        Assert.Equal(first.CanonicalRequest, read!.CanonicalRequest);
    }

    [StorageProcessingMySqlFact]
    public async Task Consulta_de_replay_verifica_payload_y_ambito_sin_mutar_registro()
    {
        await using var db = await PrepararBaseAsync();
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var first = await repository.RegistrarComandoAsync(db.Scope, "G", "retry", 7, 2, "same-key", "retry", 1, "original");
        var repeated = await repository.ConsultarComandoEquivalenteAsync(db.Scope, "G", "retry", 7, 2, "same-key", "retry");
        Assert.Equal(first.OperationId, repeated!.OperationId);
        Assert.Null(await repository.ConsultarComandoEquivalenteAsync(new(db.Scope.Alias, "other"), "G", "retry", 7, 2, "same-key", "retry"));
        Assert.Null(await repository.ConsultarComandoEquivalenteAsync(db.Scope, "G", "retry", 7, 2, "different-key", "retry"));
        var error = await Assert.ThrowsAnyAsync<Exception>(() => repository.ConsultarComandoEquivalenteAsync(db.Scope, "G", "retry", 7, 3, "same-key", "retry"));
        Assert.Contains(Causas(error), cause => cause is StorageProcessingException { Code: "STORAGE_PROCESSING_OPERATION_CONFLICT" });
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
        Assert.Equal("original", (await repository.ConsultarComandoAsync(db.Scope, first.OperationId))!.RequestId);
    }

    [StorageProcessingMySqlFact]
    public async Task Payload_o_revision_distintos_con_misma_clave_producen_conflicto_sin_escritura()
    {
        await using var db = await PrepararBaseAsync();
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var first = await repository.RegistrarComandoAsync(db.Scope, "G", "retry", 7, 2, "same-key", "retry", 1, "original");
        foreach (var attempt in new[] { (Revision: 3L, Payload: "retry"), (Revision: 2L, Payload: "different") })
        {
            var error = await Assert.ThrowsAnyAsync<Exception>(() => repository.RegistrarComandoAsync(db.Scope, "G", "retry", 7,
                attempt.Revision, "same-key", attempt.Payload, 1, "conflict"));
            Assert.Contains(Causas(error), cause => cause is StorageProcessingException { Code: "STORAGE_PROCESSING_OPERATION_CONFLICT" });
        }
        var read = await repository.ConsultarComandoAsync(db.Scope, first.OperationId);
        Assert.Equal(2, read!.ExpectedRevision);
        Assert.Equal(first.CanonicalRequest, read.CanonicalRequest);
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    [StorageProcessingMySqlFact]
    public async Task Conexiones_independientes_compiten_y_obtienen_una_operacion_durable()
    {
        await using var db = await PrepararBaseAsync();
        var results = await Task.WhenAll(Enumerable.Range(1, 8).Select(actor =>
            new StorageProcessingAdministrativeOperationRepository(StorageProcessingMySqlFixture.Store(db.Connection))
                .RegistrarComandoAsync(db.Scope, "G", "backfill", null, 0, "parallel-key", "batch=25", actor, "parallel-" + actor)));
        Assert.Single(results.Select(row => row.Id).Distinct());
        Assert.Single(results.Select(row => row.OperationId).Distinct());
        Assert.Single(results.Select(row => row.ActorId).Distinct());
        Assert.Single(results.Select(row => row.RequestId).Distinct());
        Assert.Equal(1, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    [StorageProcessingMySqlFact]
    public async Task Ambito_gabinete_tipo_y_objetivo_separan_claves_y_lectura_no_cruza_base_logica()
    {
        await using var db = await PrepararBaseAsync();
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        var first = await repository.RegistrarComandoAsync(db.Scope, "G", "retry", 7, 1, "key", "payload", 1, "first");
        var cabinet = await repository.RegistrarComandoAsync(db.Scope, "H", "retry", 7, 1, "key", "payload", 1, "cabinet");
        var kind = await repository.RegistrarComandoAsync(db.Scope, "G", "resume", 7, 1, "key", "payload", 1, "kind");
        var target = await repository.RegistrarComandoAsync(db.Scope, "G", "retry", 8, 1, "key", "payload", 1, "target");
        var other = new StorageProcessingScope(db.Scope.Alias, "different-scope");
        var scope = await repository.RegistrarComandoAsync(other, "G", "retry", 7, 1, "key", "payload", 1, "scope");
        Assert.Equal(5, new[] { first.OperationKey, cabinet.OperationKey, kind.OperationKey, target.OperationKey, scope.OperationKey }.Distinct().Count());
        Assert.Null(await repository.ConsultarComandoAsync(other, first.OperationId));
        Assert.Null(await repository.ConsultarComandoAsync(db.Scope, scope.OperationId));
    }

    [StorageProcessingMySqlFact]
    public async Task Datos_invalidos_no_registran_comandos_ni_interpretan_identificador_como_sql()
    {
        await using var db = await PrepararBaseAsync();
        var repository = new StorageProcessingAdministrativeOperationRepository(db.Store);
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.RegistrarComandoAsync(db.Scope, "G;DROP", "backfill", null, 0, "key", "batch=25", 1, "request"));
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.RegistrarComandoAsync(db.Scope, "G", "unknown", null, 0, "key", "batch=25", 1, "request"));
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.RegistrarComandoAsync(db.Scope, "G", "retry", null, 1, "key", "retry", 1, "request"));
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.RegistrarComandoAsync(db.Scope, "G", "backfill", null, 0, "key", "batch=25", 0, "request"));
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.ConsultarComandoAsync(db.Scope, "' OR 1=1"));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_admin_operation"));
    }

    private static async Task<DispatchDb> PrepararBaseAsync()
    {
        var db = await DispatchDb.Create();
        try
        {
            var script = Path.Combine(AppContext.BaseDirectory, "Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Sql/01-up-mysql51.sql");
            var sql = string.Join("\n", (await File.ReadAllLinesAsync(script)).Where(line => !line.TrimStart().StartsWith("--")));
            foreach (var statement in sql.Split(';').Where(value => !string.IsNullOrWhiteSpace(value))) await db.Execute(statement);
            return db;
        }
        catch { await db.DisposeAsync(); throw; }
    }

    private static IEnumerable<Exception> Causas(Exception error)
    {
        for (Exception? current = error; current is not null; current = current.InnerException) yield return current;
    }
}
