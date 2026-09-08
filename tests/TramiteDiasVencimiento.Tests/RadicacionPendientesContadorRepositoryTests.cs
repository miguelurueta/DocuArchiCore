using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionPendientesContadorRepositoryTests
{
    [Fact]
    public async Task SolicitaTotalPendientes_ConfiguraConteoDirectoParametrizado()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? capturedOptions = null;
        dapperMock
            .Setup(d => d.GetAllAsync<RadicacionPendientesContadorDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => capturedOptions = q)
            .ReturnsAsync(new QueryResult<RadicacionPendientesContadorDto>
            {
                Success = true,
                Message = "OK",
                Data =
                [
                    new RadicacionPendientesContadorDto
                    {
                        TotalPendientes = 7
                    }
                ]
            });

        var repository = new RadicacionPendientesContadorRepository(dapperMock.Object);

        var result = await repository.SolicitaTotalPendientes(100, 55, "DA");

        Assert.True(result.success);
        Assert.Equal(7, result.data);
        Assert.NotNull(capturedOptions);
        Assert.Equal("DA", capturedOptions!.DefaultAlias);
        Assert.Empty(capturedOptions.Filters);
        Assert.Equal("COUNT(*) AS TotalPendientes", capturedOptions.RawSelect);
        Assert.Equal(1, capturedOptions.RawParameters["estado"]);
        Assert.Equal(55, capturedOptions.RawParameters["idUsuarioRadicacion"]);
        Assert.Equal(100, capturedOptions.RawParameters["idPlantilla"]);
        Assert.Contains(capturedOptions.RawConditions, c => c.Contains("estado = @estado"));
    }

    [Fact]
    public async Task SolicitaTotalPendientes_CuandoCero_RetornaSuccessSinPendientes()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        dapperMock
            .Setup(d => d.GetAllAsync<RadicacionPendientesContadorDto>(It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<RadicacionPendientesContadorDto>
            {
                Success = true,
                Message = "OK",
                Data =
                [
                    new RadicacionPendientesContadorDto()
                ]
            });

        var repository = new RadicacionPendientesContadorRepository(dapperMock.Object);

        var result = await repository.SolicitaTotalPendientes(100, 55, "DA");

        Assert.True(result.success);
        Assert.Equal("Sin pendientes", result.message);
        Assert.Equal(0, result.data);
    }

    [Fact]
    public async Task SolicitaTotalPendientes_CuandoDefaultAliasFalta_NoConsultaDapper()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        var repository = new RadicacionPendientesContadorRepository(dapperMock.Object);

        var result = await repository.SolicitaTotalPendientes(100, 55, "");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Code == "RADICACION_CONTADOR_VALIDATION");
        dapperMock.Verify(
            d => d.GetAllAsync<RadicacionPendientesContadorDto>(It.IsAny<QueryOptions>()),
            Times.Never);
    }
}
