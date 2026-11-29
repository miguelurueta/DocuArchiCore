using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Xunit;
using DispatchDb = TramiteDiasVencimiento.Tests.StorageProcessingDispatchRepositoryTests.DispatchDb;

namespace TramiteDiasVencimiento.Tests;

public sealed class StorageProcessingAdministrativeReadTests
{
    [StorageProcessingMySqlFact]
    public async Task Pagina_total_y_detalle_usan_ambito_gabinete_y_filtros_parametrizados()
    {
        await using var db = await DispatchDb.Create();
        var first = await db.Admit(1);
        var second = await db.Admit(2);
        await db.Execute("UPDATE ra_docproc_storage_intent SET status='failed' WHERE id=@id", new { id = second.Row.Id });
        var otherIdentity = new StorageProcessingIdentity(new(db.Scope.Alias, "other-scope"), "G", 1);
        var other = await db.Intents.RegisterAsync(otherIdentity, "other-operation", "extract", "p", db.Policy.ProfileVersion!, "v1", "{}", "other-request");
        var anotherCabinet = await db.Intents.RegisterAsync(new(db.Scope, "H", 1), "cabinet-operation", "extract", "p", db.Policy.ProfileVersion!, "v1", "{}", "cabinet-request");
        var repository = new StorageProcessingAdministrativeReadRepository(db.Store);
        var page = await repository.ConsultarIntencionesAsync(db.Scope, "G", null, null, 1, 1);
        Assert.Equal(2, page.Total);
        Assert.Equal(second.Row.Id, Assert.Single(page.Items).Id);
        var next = await repository.ConsultarIntencionesAsync(db.Scope, "G", null, null, 2, 1);
        Assert.Equal(2, next.Total);
        Assert.Equal(first.Row.Id, Assert.Single(next.Items).Id);
        var filtered = await repository.ConsultarIntencionesAsync(db.Scope, "G", 1, "ready", 1, 25);
        Assert.Equal(1, filtered.Total);
        Assert.Equal(first.Row.Id, Assert.Single(filtered.Items).Id);
        Assert.Null(await repository.ConsultarIntencionAsync(db.Scope, other.Id));
        Assert.NotNull(await repository.ConsultarIntencionAsync(db.Scope, anotherCabinet.Id));
        var empty = await repository.ConsultarIntencionesAsync(db.Scope, "G", 999, null, 1, 25);
        Assert.Equal(0, empty.Total);
        Assert.Empty(empty.Items);
    }

    [StorageProcessingMySqlFact]
    public async Task Lectura_rechaza_offset_desbordado_estado_desconocido_y_gabinete_sql()
    {
        await using var db = await DispatchDb.Create();
        var repository = new StorageProcessingAdministrativeReadRepository(db.Store);
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.ConsultarIntencionesAsync(db.Scope, "G", null, null, int.MaxValue, 100));
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.ConsultarIntencionesAsync(db.Scope, "G", null, "ready' OR 1=1", 1, 25));
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.ConsultarIntencionesAsync(db.Scope, "G;DROP", null, null, 1, 25));
        await Assert.ThrowsAsync<StorageProcessingException>(() => repository.ConsultarIntencionAsync(db.Scope, 0));
        Assert.Equal(0, await db.Scalar("SELECT COUNT(*) FROM ra_docproc_storage_intent"));
    }
}
