using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TomarRadicadoPendienteRepositoryTests
{
    [Fact]
    public async Task SolicitaRegistro_ConfiguraConsultaParametrizadaPorId()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapperMock
            .Setup(d => d.GetAllAsync<TomarRadicadoPendienteRegistroRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => captured = q)
            .ReturnsAsync(new QueryResult<TomarRadicadoPendienteRegistroRow>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new TomarRadicadoPendienteRegistroRow
                    {
                        IdEstadoRadicado = 99,
                        ConsecutivoRadicado = "RAD-99",
                        Estado = 1,
                        IdUsuarioRadicador = 55,
                        IdPlantilla = 100
                    }
                ]
            });

        var repository = new TomarRadicadoPendienteRepository(dapperMock.Object);

        var result = await repository.SolicitaRegistro(99, "DA");

        Assert.True(result.success);
        Assert.Equal(1, result.data.Estado);
        Assert.NotNull(captured);
        Assert.Equal("ra_rad_estados_modulo_radicacion", captured!.TableName);
        Assert.Equal(99L, captured.Filters["id_estado_radicado"]);
        Assert.Equal("DA", captured.DefaultAlias);
        Assert.Contains("COALESCE(tde.util_tipo_modulo_envio, 0) AS UtilTipoModuloEnvio", captured.RawSelect);
    }

    [Fact]
    public async Task TomaPendiente_ConfiguraUpdateEstrictoEstadoUno()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapperMock
            .Setup(d => d.UpdateDynamicWithValidationAsync(It.IsAny<QueryOptions>(), nameof(TomarRadicadoPendienteRepository.TomaPendiente)))
            .Callback<QueryOptions, string>((q, _) => captured = q)
            .ReturnsAsync(new QueryResult<bool>
            {
                Success = true,
                Message = "YES",
                TotalRecords = 1,
                Data = [true]
            });

        var repository = new TomarRadicadoPendienteRepository(dapperMock.Object);

        var result = await repository.TomaPendiente(99, 100, 55, 123, "DA");

        Assert.True(result.success);
        Assert.Equal(1, result.data);
        Assert.NotNull(captured);
        Assert.Equal(0, captured!.UpdateValues["estado"]);
        Assert.Equal(123L, captured.UpdateValues["id_tarea_workflow"]);
        Assert.Equal(0, captured.ReglasValidacionCampo["estado"]);
        Assert.Equal(123L, captured.ReglasValidacionCampo["id_tarea_workflow"]);
        Assert.Equal(1, captured.Filters["estado"]);
        Assert.Equal(99L, captured.Filters["id_estado_radicado"]);
        Assert.Equal(55, captured.Filters["id_usuario_radicado"]);
        Assert.Equal(100, captured.Filters["system_plantilla_radicado_id_Plantilla"]);
    }

    [Fact]
    public async Task SolicitaActivoExistente_ExcluyeRegistroObjetivo()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapperMock
            .Setup(d => d.GetAllAsync<TomarRadicadoPendienteActivoRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => captured = q)
            .ReturnsAsync(new QueryResult<TomarRadicadoPendienteActivoRow>
            {
                Success = true,
                Message = "YES",
                Data = []
            });

        var repository = new TomarRadicadoPendienteRepository(dapperMock.Object);

        var result = await repository.SolicitaActivoExistente(100, 55, 99, "DA");

        Assert.True(result.success);
        Assert.Null(result.data);
        Assert.NotNull(captured);
        Assert.Contains(captured!.RawConditions, c => c.Contains("id_estado_radicado <> @idEstadoRadicado", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, captured.RawParameters["estado"]);
        Assert.Equal(55, captured.RawParameters["idUsuarioRadicador"]);
        Assert.Equal(100, captured.RawParameters["idPlantilla"]);
        Assert.Equal(99L, captured.RawParameters["idEstadoRadicado"]);
    }
}
