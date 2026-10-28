using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Email;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

public sealed class RemitentesRepositoryTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("sender@example.com")]
    public async Task FiltersCompanyActiveStateAndOptionalAddress(string? sender)
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(e => e.CreateQuery()).Returns(new QueryOptions());
        engine.Setup(e => e.GetAllAsync<RaEmailConfiguracionEmpresa>(It.Is<QueryOptions>(q =>
            q.TableName == "ra_email_configuracion_empresa" && q.DefaultAlias == "tenant-db" && q.MapColumnAttributes &&
            (int)q.Filters["id_empresa"] == 2 && (int)q.Filters["estado"] == 1 && q.Limit == 2 &&
            (sender == null ? !q.Filters.ContainsKey("from_email") : (string)q.Filters["from_email"] == sender))))
            .ReturnsAsync(new QueryResult<RaEmailConfiguracionEmpresa> { Success = true, Data = [] });
        var repo = new RepositorioCorreo(engine.Object, NullLogger<RepositorioCorreo>.Instance);
        Assert.True((await repo.ObtenerRemitentesEmpresaAsync(2, sender, "tenant-db")).success);
        engine.VerifyAll();
    }

    [Fact]
    public async Task CancelledLookupDoesNotReachDatabase()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var repo = new RepositorioCorreo(engine.Object, NullLogger<RepositorioCorreo>.Instance);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.ObtenerRemitentesEmpresaAsync(2, null, "db", new CancellationToken(true)));
        engine.VerifyNoOtherCalls();
    }
}
