using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicacionPendienteEstadoActivoRepositoryTests
{
    [Fact]
    public async Task SolicitaEstadoActivo_ConfiguraQueryOptionsParametrizado()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? capturedOptions = null;
        dapperMock
            .Setup(d => d.GetAllAsync<RadicacionPendienteEstadoActivoRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => capturedOptions = q)
            .ReturnsAsync(new QueryResult<RadicacionPendienteEstadoActivoRow>
            {
                Success = true,
                Message = "OK",
                Data =
                [
                    new RadicacionPendienteEstadoActivoRow
                    {
                        id_estado_radicado = 9,
                        estado = 0,
                        consecutivo_radicado = "RAD-9",
                        system_plantilla_radicado_id_Plantilla = 100,
                        total_activos = 1
                    }
                ]
            });

        var repository = new RadicacionPendienteEstadoActivoRepository(dapperMock.Object);

        var result = await repository.SolicitaEstadoActivo(100, 55, "DA");

        Assert.True(result.success);
        Assert.NotNull(capturedOptions);
        Assert.Equal("DA", capturedOptions!.DefaultAlias);
        Assert.Empty(capturedOptions.Filters);
        Assert.Equal(0, capturedOptions.RawParameters["estado"]);
        Assert.Equal(55, capturedOptions.RawParameters["idUsuarioRadicacion"]);
        Assert.Equal(100, capturedOptions.RawParameters["idPlantilla"]);
        Assert.Contains("0 AS total_activos", capturedOptions.RawSelect);
        Assert.Contains("ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado AS tipo_plantilla_radicado", capturedOptions.RawSelect);
        Assert.Contains("ra_rad_estados_modulo_radicacion.tipo_doc_entrante_id_Tipo_Doc_Entrante AS id_tipo_tramite", capturedOptions.RawSelect);
        Assert.DoesNotContain("tde.tipo_tramite AS id_tipo_tramite", capturedOptions.RawSelect);
        Assert.Contains("tipo_doc_entrante", capturedOptions.Joins[0]);
        Assert.Equal(2, capturedOptions.Limit);
    }

    [Fact]
    public async Task SolicitaEstadoActivo_CuandoDefaultAliasFalta_NoConsultaDapper()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        var repository = new RadicacionPendienteEstadoActivoRepository(dapperMock.Object);

        var result = await repository.SolicitaEstadoActivo(100, 55, "");

        Assert.False(result.success);
        Assert.Contains(result.errors!.OfType<AppError>(), e => e.Code == "RADICACION_ACTIVO_VALIDATION");
        dapperMock.Verify(
            d => d.GetAllAsync<RadicacionPendienteEstadoActivoRow>(It.IsAny<QueryOptions>()),
            Times.Never);
    }
}
