using System.Text.Json;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.UI.MuiTable;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class Scrum503MenuDocumentalTests
{
    [Theory]
    [InlineData("flatDocuments")]
    [InlineData("hierarchical")]
    public async Task VersionDos_PublicaCincoOpcionesSinPermisosAdicionalesAunqueNoPuedaEliminar(string modo)
    {
        var (servicio, _, _) = CrearServicio();
        var solicitud = CrearSolicitud();
        solicitud.ViewMode = modo;

        var resultado = await Consultar(servicio, solicitud);

        Assert.Equal(200, resultado.HttpStatus);
        var tabla = Assert.IsType<DynamicUiTableDto>(resultado.Response.data);
        string[] ids = ["eliminar_item", "cambiar_tipologia", "firmar_documento", "ver_versiones", "reemplazar_documento"];
        Assert.Equal(ids, tabla.MenuActions.Select(accion => accion.ActionId));
        Assert.Equal(new[] { "Eliminar documento", "Cambiar tipología", "Firma digital", "Versiones del documento", "Reemplazar documento" },
            tabla.MenuActions.Select(accion => accion.Label));
        Assert.All(tabla.MenuActions, accion =>
        {
            Assert.Equal("client_event", accion.Behavior);
            Assert.Null(accion.Children);
            Assert.Empty(accion.RequiredClaimsAny ?? []);
            Assert.Empty(accion.RequiredClaimsAll ?? []);
        });
        Assert.Empty(tabla.RowActions);
        Assert.Equal(ids, Assert.IsType<string[]>(Assert.Single(tabla.CellActions).Action.BehaviorConfig!["menuItems"]));
        Assert.Equal("ID_ALMACEN", tabla.MenuActions[0].Request!.RowIdField);
        Assert.Equal("SOURCE_MODULE", tabla.MenuActions[0].Request!.PayloadFields!["SourceModule"]);
        var fila = Assert.Single(tabla.Rows);
        Assert.False(Assert.IsType<bool>(fila.Meta!["CanDelete"]));
        Assert.Equal("WORKFLOW", fila.Values["SOURCE_MODULE"]);
        Assert.Equal("WORKFLOW", fila.Meta["SourceModule"]);
        var contexto = Assert.IsType<Dictionary<string, object?>>(fila.Meta["DocumentContext"]);
        Assert.Equal(933, contexto["IdTareaWorkflow"]);
        Assert.Equal("WORKFLOW_INBOX", contexto["WorkflowAccessMode"]);
        Assert.False(fila.Meta.ContainsKey("DocumentActions"));
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(resultado.Response));
        Assert.Equal("2.0", json.RootElement.GetProperty("meta").GetProperty("ResponseVersion").GetString());
        Assert.False(json.RootElement.GetProperty("data").GetProperty("Rows")[0].GetProperty("Meta").TryGetProperty("DocumentActions", out _));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    public async Task VersionAnterior_NoPublicaAccionesQueSuConsumidorNoSabeDespachar(int? version)
    {
        var (servicio, _, _) = CrearServicio();
        var solicitud = CrearSolicitud();
        solicitud.DocumentActionsVersion = version;

        var resultado = await Consultar(servicio, solicitud);

        var tabla = Assert.IsType<DynamicUiTableDto>(resultado.Response.data);
        Assert.Equal("ver_documento", Assert.Single(tabla.MenuActions).ActionId);
        Assert.Equal("1.0", resultado.Response.meta!.ResponseVersion);
        Assert.Equal("WORKFLOW", Assert.Single(tabla.Rows).Meta!["SourceModule"]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SoloFilas_ConservaVersionYContextoInclusoEnVacio(bool vacio)
    {
        var (servicio, _, _) = CrearServicio(vacio);
        var solicitud = CrearSolicitud();
        solicitud.IncludeConfig = false;

        var resultado = await Consultar(servicio, solicitud);

        var datos = Assert.IsType<DynamicUiRowsOnlyDto>(resultado.Response.data);
        Assert.Equal(vacio ? 0 : 1, datos.Rows.Count);
        Assert.Equal("2.0", resultado.Response.meta!.ResponseVersion);
        Assert.Equal(2, resultado.Response.meta.Metadata!["DocumentActionsVersion"]);
        if (!vacio) Assert.True(Assert.Single(datos.Rows).Meta!.ContainsKey("DocumentContext"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public async Task VersionNoSoportada_RechazaAntesDeResolverContextoOConsultar(int version)
    {
        var (servicio, repositorio, contexto) = CrearServicio();
        var solicitud = CrearSolicitud();
        solicitud.DocumentActionsVersion = version;

        var resultado = await Consultar(servicio, solicitud);

        Assert.Equal(400, resultado.HttpStatus);
        var error = Assert.IsType<AppError>(Assert.Single(resultado.Response.errors!));
        Assert.Equal(OperationalDocumentListErrorCatalog.InvalidRequest, error.Code);
        Assert.Equal("DocumentActionsVersion", error.Field);
        contexto.VerifyNoOtherCalls();
        repositorio.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("ENLASE")]
    [InlineData("enlase")]
    [InlineData("EnLaSe")]
    [InlineData("RADICADO")]
    public async Task FiltroDeCliente_NoSustituyeRelacionConfiableEnFilasNiTotal(string campo)
    {
        var consultas = new List<QueryOptions>();
        var motor = new Mock<IDapperCrudEngine>();
        motor.Setup(x => x.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(consultas.Add)
            .ReturnsAsync(new QueryResult<ListaDocumentosRadicadosLegacyRowDto> { Success = true, Data = [] });
        var repositorio = new ListaDocumentosRadicadosRepository(motor.Object);
        var solicitud = CrearSolicitud();
        solicitud.NombreGabinete = "CORRESPO";
        solicitud.CampoRadicado = "ENLASE";
        solicitud.StructuredFilters = [new WorkflowStructuredFilterDto { Field = campo, Operator = "eq", Value = "OTRO-RADICADO" }];

        var resultado = await repositorio.SolicitaDocumentosRelacionadosAsync(solicitud, "DA");

        Assert.True(resultado.success);
        Assert.Equal(2, consultas.Count);
        Assert.All(consultas, consulta =>
        {
            Assert.Equal("R-1", consulta.Filters["ENLASE"]);
            Assert.DoesNotContain(consulta.Filters.Values, valor => Equals(valor, "OTRO-RADICADO"));
        });
    }

    private static Task<OperationalDocumentListExecutionResult> Consultar(
        ListaDocumentosRadicadosOperacionalService servicio, ListaDocumentosRadicadosTreeQueryRequestDto solicitud) =>
        servicio.QueryAsync(solicitud, 7, "DA", "WF", "USER", null, "scrum503-menu", "127.0.0.1");

    private static ListaDocumentosRadicadosTreeQueryRequestDto CrearSolicitud() => new()
    {
        DocumentActionsVersion = 2, ViewMode = "flatDocuments", IncludeConfig = true,
        Radicado = "R-1", ResolutionSource = "WORKFLOW", SourceModule = "WORKFLOW",
        WorkflowAccessMode = "WORKFLOW_INBOX", IdRutaWorkflow = 9, IdTareaWorkflow = 933
    };

    private static (ListaDocumentosRadicadosOperacionalService Servicio,
        Mock<IListaDocumentosRadicadosRepository> Repositorio, Mock<IContextoDocumentalRadicadoService> Contexto)
        CrearServicio(bool vacio = false)
    {
        var repositorio = new Mock<IListaDocumentosRadicadosRepository>();
        repositorio.Setup(x => x.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                data = new ListaDocumentosRadicadosQueryResultDto
                {
                    Rows = vacio ? [] : [new ListaDocumentosRadicadosLegacyRowDto { ID = 100, TIPODOCUMENTO = "Factura", ENLASE = "R-1" }],
                    TotalRecords = vacio ? 0 : 1
                }
            });
        var contexto = new Mock<IContextoDocumentalRadicadoService>();
        contexto.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, string.Empty,
                new ContextoDocumentalRadicadoDto { Radicado = "R-1", NombreGabinete = "CORRESPO", CampoRadicado = "ENLASE" }));
        var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
        pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(StorageDeleteRestrictionResult.Block([]));
        return (new ListaDocumentosRadicadosOperacionalService(repositorio.Object, contexto.Object, pipeline.Object,
            NullLogger<ListaDocumentosRadicadosOperacionalService>.Instance), repositorio, contexto);
    }
}
