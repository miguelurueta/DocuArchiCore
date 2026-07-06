using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class EnviarRadicadoPendienteRepositoryTests
{
    [Fact]
    public async Task SolicitaRegistro_ConfiguraConsultaParametrizadaPorId()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapperMock
            .Setup(d => d.GetAllAsync<EnviarRadicadoPendienteRegistroRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => captured = q)
            .ReturnsAsync(new QueryResult<EnviarRadicadoPendienteRegistroRow>
            {
                Success = true,
                Message = "YES",
                Data =
                [
                    new EnviarRadicadoPendienteRegistroRow
                    {
                        IdEstadoRadicado = 99,
                        ConsecutivoRadicado = "RAD-99",
                        Estado = 0,
                        IdUsuarioRadicador = 55,
                        IdPlantilla = 100
                    }
                ]
            });

        var repository = new EnviarRadicadoPendienteRepository(dapperMock.Object);

        var result = await repository.SolicitaRegistro(99, "DA");

        Assert.True(result.success);
        Assert.Equal(0, result.data.Estado);
        Assert.NotNull(captured);
        Assert.Equal("ra_rad_estados_modulo_radicacion", captured!.TableName);
        Assert.Equal(99L, captured.Filters["id_estado_radicado"]);
        Assert.Equal("DA", captured.DefaultAlias);
        Assert.DoesNotContain("@", captured.Filters.Keys.Single());
    }

    [Fact]
    public async Task EnviaPendiente_ConfiguraUpdateEstrictoEstadoCero()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? captured = null;
        dapperMock
            .Setup(d => d.UpdateDynamicWithValidationAsync(It.IsAny<QueryOptions>(), nameof(EnviarRadicadoPendienteRepository.EnviaPendiente)))
            .Callback<QueryOptions, string>((q, _) => captured = q)
            .ReturnsAsync(new QueryResult<bool>
            {
                Success = true,
                Message = "YES",
                TotalRecords = 1,
                Data = [true]
            });

        var repository = new EnviarRadicadoPendienteRepository(dapperMock.Object);

        var result = await repository.EnviaPendiente(99, 100, 55, "DA");

        Assert.True(result.success);
        Assert.Equal(1, result.data);
        Assert.NotNull(captured);
        Assert.Equal(1, captured!.UpdateValues["estado"]);
        Assert.Equal(1, captured.ReglasValidacionCampo["estado"]);
        Assert.Contains(captured.CampoParameterRegla, c => c.Nombre == "estado" && c.CampoTipo.Tipo == "int");
        Assert.Equal(99L, captured.Filters["id_estado_radicado"]);
        Assert.Equal(0, captured.Filters["estado"]);
        Assert.Equal(55, captured.Filters["id_usuario_radicado"]);
        Assert.Equal(100, captured.Filters["system_plantilla_radicado_id_Plantilla"]);
    }

    [Fact]
    public async Task EnviaPendiente_CuandoNoActualizaFilas_RetornaSuccessConCeroParaConcurrencia()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        dapperMock
            .Setup(d => d.UpdateDynamicWithValidationAsync(It.IsAny<QueryOptions>(), It.IsAny<string>()))
            .ReturnsAsync(new QueryResult<bool>
            {
                Success = true,
                Message = "YES",
                TotalRecords = 0,
                Data = [false]
            });

        var repository = new EnviarRadicadoPendienteRepository(dapperMock.Object);

        var result = await repository.EnviaPendiente(99, 100, 55, "DA");

        Assert.True(result.success);
        Assert.Equal(0, result.data);
        Assert.Equal("Sin filas actualizadas", result.message);
    }
}
