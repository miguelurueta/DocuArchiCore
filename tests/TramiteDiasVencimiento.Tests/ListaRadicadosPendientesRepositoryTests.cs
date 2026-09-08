using MiApp.DTOs.DTOs.Errors;
using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public class ListaRadicadosPendientesRepositoryTests
{
    [Fact]
    public async Task SolicitaListaRadicadosPendientes_CuandoDefaultDbAliasEsNulo_RetornaErrorControlado()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        var repository = new ListaRadicadosPendientesRepository(dapperMock.Object);

        var result = await repository.SolicitaListaRadicadosPendientes(100, 10, null!);

        Assert.False(result.success);
        Assert.Equal("DefaultDbAlias requerido", result.message);
        Assert.NotNull(result.errors);
        Assert.Contains(
            result.errors!.Cast<AppError>(),
            e => e.Field == "defaultDbAlias" && e.Message == "DefaultDbAlias requerido");

        dapperMock.Verify(
            d => d.GetAllAsync<ListaRadicadosPendientesRow>(It.IsAny<QueryOptions>()),
            Times.Never);
    }

    [Fact]
    public async Task SolicitaListaRadicadosPendientes_CuandoNoHayRegistros_RetornaSinResultados()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? capturedOptions = null;

        dapperMock
            .Setup(d => d.GetAllAsync<ListaRadicadosPendientesRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => capturedOptions = q)
            .ReturnsAsync(new QueryResult<ListaRadicadosPendientesRow>
            {
                Success = true,
                Message = "OK",
                Data = []
            });

        var repository = new ListaRadicadosPendientesRepository(dapperMock.Object);

        var result = await repository.SolicitaListaRadicadosPendientes(100, 55, "DA");

        Assert.True(result.success);
        Assert.Equal("Sin resultados", result.message);
        Assert.Null(result.data);
        Assert.NotNull(capturedOptions);
        Assert.Equal("DA", capturedOptions!.DefaultAlias);
        Assert.Empty(capturedOptions.Filters);
        Assert.Equal(100, capturedOptions.RawParameters["idPlantilla"]);
        Assert.Equal(55, capturedOptions.RawParameters["idUsuarioRadicacion"]);
        Assert.Equal(1, capturedOptions.RawParameters["estado"]);
        Assert.Contains(
            capturedOptions.RawConditions,
            c => c.Contains("ra_rad_estados_modulo_radicacion.system_plantilla_radicado_id_Plantilla", StringComparison.Ordinal));
        Assert.Contains("tipo_doc_entrante", capturedOptions.Joins[0]);
        Assert.Contains("id_tarea_workflow", capturedOptions.RawSelect);
        Assert.Contains("Descripcion_Doc", capturedOptions.RawSelect);
    }

    [Fact]
    public async Task SolicitaListaRadicadosPendientes_CuandoPostServerSide_ConfiguraPaginacionBusquedaYOrdenamientoSeguro()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? capturedOptions = null;

        dapperMock
            .Setup(d => d.GetAllAsync<ListaRadicadosPendientesRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => capturedOptions = q)
            .ReturnsAsync(new QueryResult<ListaRadicadosPendientesRow>
            {
                Success = true,
                Message = "OK",
                Data =
                [
                    new ListaRadicadosPendientesRow
                    {
                        id_estado_radicado = 9,
                        consecutivo_radicado = "RAD-9",
                        remitente = "Ana",
                        tramite = "Peticion",
                        fecha_registro = new DateTime(2026, 7, 6),
                        id_tarea_workflow = 44
                    }
                ]
            });

        var repository = new ListaRadicadosPendientesRepository(dapperMock.Object);

        var result = await repository.SolicitaListaRadicadosPendientes(
            100,
            55,
            "DA",
            limit: 10,
            offset: 20,
            search: "RAD",
            sortField: "tramite",
            sortDir: "ASC");

        Assert.True(result.success);
        Assert.NotNull(capturedOptions);
        Assert.Equal(10, capturedOptions!.Limit);
        Assert.Equal(20, capturedOptions.Offset);
        Assert.Equal(4, capturedOptions.RawConditions.Count);
        Assert.Equal("%RAD%", capturedOptions.RawParameters["search"]);
        Assert.Equal("tramite", capturedOptions.OrderByFields[0].Column);
        Assert.Equal("ASC", capturedOptions.OrderByFields[0].Direction);
    }

    [Fact]
    public async Task CuentaListaRadicadosPendientes_UsaCountConFiltrosEfectivos()
    {
        var dapperMock = new Mock<IDapperCrudEngine>();
        QueryOptions? capturedOptions = null;

        dapperMock
            .Setup(d => d.GetAllAsync<ListaRadicadosPendientesTotalRow>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(q => capturedOptions = q)
            .ReturnsAsync(new QueryResult<ListaRadicadosPendientesTotalRow>
            {
                Success = true,
                Message = "OK",
                Data = [new ListaRadicadosPendientesTotalRow { Total = 7 }]
            });

        var repository = new ListaRadicadosPendientesRepository(dapperMock.Object);

        var result = await repository.CuentaListaRadicadosPendientes(100, 55, "DA", "RAD");

        Assert.True(result.success);
        Assert.Equal(7, result.data);
        Assert.NotNull(capturedOptions);
        Assert.Equal("COUNT(*) AS Total", capturedOptions!.RawSelect);
        Assert.Empty(capturedOptions.OrderByFields);
        Assert.Equal("%RAD%", capturedOptions.RawParameters["search"]);
    }
}
