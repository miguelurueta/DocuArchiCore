using MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.UI.MuiTable;
using MiApp.Models.Models.GestorDocumental.ContextoDocumental;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ListaDocumentosRadicadoServiceTests
{
    [Fact]
    public async Task Query_IncludeConfigTrue_FlatDocuments_ConfiguraColumnaUnicaYMenuDeAcciones()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        repository
            .Setup(r => r.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                message = "OK",
                data = new ListaDocumentosRadicadosQueryResultDto
                {
                    TotalRecords = 43,
                    Rows =
                    [
                        new ListaDocumentosRadicadosLegacyRowDto
                        {
                            ID = 9921,
                            DBT = -2,
                            PAG = 1,
                            TIPODOCUMENTO = "",
                            ESTADO_FIRMA_DIGITAL = "0",
                            ENLASE = "2500466700035"
                        }
                    ]
                },
                errors = []
            });

        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                IncludeConfig = true,
                EnablePagination = true,
                ViewMode = "flatDocuments",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035",
                SourceModule = "CONSULTA"
            },
            141,
            "DA");

        Assert.True(result.success);
        Assert.Equal(43, result.meta?.Total);
        var payload = Assert.IsType<DynamicUiTableDto>(result.data);
        Assert.NotNull(payload.Pagination);
        Assert.Equal(43, payload.Pagination!.Total);
        Assert.Single(payload.Rows);
        Assert.False(Assert.IsType<bool>(payload.Rows[0].Meta!["CanDelete"]));
        Assert.Null(payload.Rows[0].Meta["SourceModule"]);

        var menuActions = payload.MenuActions.ToDictionary(action => action.ActionId, StringComparer.OrdinalIgnoreCase);
        var accionesAvanzadas = menuActions["acciones_avanzadas"];
        Assert.DoesNotContain(accionesAvanzadas.Children!, action => action.ActionId == "eliminar_item");
    }

    [Fact]
    public async Task Query_DocumentRelationScopeAusente_NormalizaDocumentsOnlyAntesDeConsultarRepository()
    {
        ListaDocumentosRadicadosTreeQueryRequestDto? captured = null;
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        repository
            .Setup(r => r.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .Callback<ListaDocumentosRadicadosTreeQueryRequestDto, string>((req, _) => captured = req)
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                message = "OK",
                data = new ListaDocumentosRadicadosQueryResultDto(),
                errors = []
            });

        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                DocumentRelationScope = "",
                ViewMode = "flatDocuments",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035"
            },
            141,
            "DA");

        Assert.True(result.success);
        Assert.NotNull(captured);
        Assert.Equal("documentsOnly", captured!.DocumentRelationScope);
    }

    [Fact]
    public async Task Query_DocumentRelationScopeManipulado_ImponeDocumentsOnlyAntesDelRepository()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        ListaDocumentosRadicadosTreeQueryRequestDto? captured = null;
        repository.Setup(repo => repo.SolicitaDocumentosRelacionadosAsync(
                It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .Callback<ListaDocumentosRadicadosTreeQueryRequestDto, string>((request, _) => captured = request)
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                message = "OK",
                data = new ListaDocumentosRadicadosQueryResultDto { Rows = [], TotalRecords = 0 },
                errors = []
            });
        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                DocumentRelationScope = "todos",
                ViewMode = "flatDocuments",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035"
            },
            141,
            "DA");

        Assert.True(result.success);
        Assert.Equal(ContextoDocumentalPolicyCatalog.DocumentsOnlyScope, captured?.DocumentRelationScope);
        Assert.Equal(ContextoDocumentalPolicyCatalog.ConsultaSourceModule, captured?.SourceModule);
    }

    [Fact]
    public async Task Query_IncludeConfigTrue_PropagaTotalRecordsRealAPaginacionYMeta()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        repository
            .Setup(r => r.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                message = "OK",
                data = new ListaDocumentosRadicadosQueryResultDto
                {
                    TotalRecords = 1,
                    Rows =
                    [
                        new ListaDocumentosRadicadosLegacyRowDto
                    {
                        ID = 9921,
                        DBT = -2,
                        PAG = 1,
                        TIPODOCUMENTO = "",
                        ESTADO_FIRMA_DIGITAL = "0",
                        ENLASE = "2500466700035"
                    }
                    ]
                },
                errors = []
            });

        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                IncludeConfig = true,
                ViewMode = "flatDocuments",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035",
                SourceModule = "CONSULTA"
            },
            141,
            "DA");

        Assert.True(result.success);
        var payload = Assert.IsType<DynamicUiTableDto>(result.data);
        Assert.Equal("InboxListaDocumentosRadicado", payload.TableId);
        Assert.Single(payload.Rows);
        Assert.Equal("doc-9921", payload.Rows[0].RowId);
        Assert.Equal("DOC 9921", payload.Rows[0].Values["TIPODOCUMENTO"]);
        Assert.Equal("CORRESPO", payload.Rows[0].Values["NOMBRE_GABINETE"]);
        Assert.Equal(9921L, payload.Rows[0].Values["ID_ALMACEN"]);
        Assert.Null(payload.Rows[0].Values["SOURCE_MODULE"]);
        Assert.Equal("DOC 9921", payload.Rows[0].Cells["TIPODOCUMENTO"]);
        Assert.Equal("CORRESPO", payload.Rows[0].Cells["NOMBRE_GABINETE"]);
        Assert.Equal(9921L, payload.Rows[0].Meta!["DocumentId"]);
        Assert.Equal(9921L, payload.Rows[0].Meta["IdAlmacen"]);
        Assert.Equal("CORRESPO", payload.Rows[0].Meta["NombreGabinete"]);
        Assert.Null(payload.Rows[0].Meta["SourceModule"]);
        Assert.False(Assert.IsType<bool>(payload.Rows[0].Meta["CanDelete"]));

        Assert.Equal(2, payload.Columns.Count);
        Assert.Equal("TIPODOCUMENTO", payload.Columns[0].Key);
        Assert.Equal("acciones", payload.Columns[1].Key);

        Assert.Empty(payload.RowActions);

        var cellAction = Assert.Single(payload.CellActions);
        Assert.Equal("acciones", cellAction.ColumnKey);
        Assert.Equal("documento_menu", cellAction.Action.ActionId);
        Assert.Equal("client_event", cellAction.Action.Behavior);
        Assert.NotNull(cellAction.Action.BehaviorConfig);
        Assert.NotNull(cellAction.Action.BehaviorConfig!["menuItems"]);

        var menuActions = payload.MenuActions.ToDictionary(action => action.ActionId, StringComparer.OrdinalIgnoreCase);
        Assert.Contains("ver_documento", menuActions.Keys);
        Assert.Contains("acciones_avanzadas", menuActions.Keys);

        var verDocumento = menuActions["ver_documento"];
        Assert.Equal("client_event", verDocumento.Behavior);
        Assert.NotNull(verDocumento.Request);
        Assert.Equal("ID", verDocumento.Request!.RowIdField);
        Assert.Equal("ID", verDocumento.Request.PayloadFields!["IdDocumento"]);
        Assert.Equal("NOMBRE_GABINETE", verDocumento.Request.PayloadFields["NombreGabinete"]);
        Assert.Equal("/api/gestor-documental/documentos/visualizacion/resolve", verDocumento.BehaviorConfig!["endpoint"]);

        var accionesAvanzadas = menuActions["acciones_avanzadas"];
        Assert.Equal("menu_group", accionesAvanzadas.Behavior);
        Assert.NotNull(accionesAvanzadas.Children);
        Assert.Contains(accionesAvanzadas.Children!, action => action.ActionId == "agregar_item");
        Assert.DoesNotContain(accionesAvanzadas.Children!, action => action.ActionId == "eliminar_item");
    }

    [Fact]
    public async Task Query_IncludeConfigFalse_YPaginacionDeshabilitada_RetornaRowsOnlySinPaginacion()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        repository
            .Setup(r => r.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                message = "OK",
                data = new ListaDocumentosRadicadosQueryResultDto
                {
                    TotalRecords = 1,
                    Rows = [new ListaDocumentosRadicadosLegacyRowDto { ID = 1, TIPODOCUMENTO = "Radicado" }]
                },
                errors = []
            });

        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                IncludeConfig = false,
                EnablePagination = false,
                ViewMode = "flatDocuments",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035"
            },
            141,
            "DA");

        Assert.True(result.success);
        var payload = Assert.IsType<DynamicUiRowsOnlyDto>(result.data);
        Assert.Null(payload.Pagination);
        Assert.Single(payload.Rows);
        Assert.Equal("doc-1", payload.Rows[0].RowId);
        Assert.Equal("Radicado", payload.Rows[0].Values["TIPODOCUMENTO"]);
        Assert.Equal("Radicado", payload.Rows[0].Cells["TIPODOCUMENTO"]);
        Assert.False(Assert.IsType<bool>(payload.Rows[0].Meta!["CanDelete"]));
        Assert.Null(payload.Rows[0].Meta["SourceModule"]);
    }

    [Fact]
    public async Task Action_VerDocumento_AceptaDocumentIdLegacyYRetornaResolveRequest()
    {
        var service = new ListaDocumentosRadicadoService(
            Mock.Of<IListaDocumentosRadicadosRepository>(),
            Mock.Of<ILogger<ListaDocumentosRadicadoService>>(),
            Mock.Of<IContextoDocumentalRadicadoService>());

        var result = await service.EjecutaAccionListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeActionRequestDto
            {
                ActionId = "ver_documento",
                RowId = "doc-9921",
                Payload = new Dictionary<string, object?>
                {
                    ["DocumentId"] = 9921,
                    ["NombreGabinete"] = "CORRESPO"
                }
            },
            141,
            "DA");

        Assert.True(result.success);
        Assert.NotNull(result.data);
        Assert.Equal("view", result.data!.Operation);
        Assert.Equal(9921, result.data.DocumentResolveRequest!.IdDocumento);
        Assert.Equal("CORRESPO", result.data.DocumentResolveRequest.NombreGabinete);
    }

    [Fact]
    public async Task Action_EliminarItem_NoDevuelveDeletedFicticio()
    {
        var service = new ListaDocumentosRadicadoService(
            Mock.Of<IListaDocumentosRadicadosRepository>(),
            Mock.Of<ILogger<ListaDocumentosRadicadoService>>(),
            Mock.Of<IContextoDocumentalRadicadoService>());

        var result = await service.EjecutaAccionListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeActionRequestDto
            {
                ActionId = "eliminar_item",
                RowId = "doc-9921"
            },
            141,
            "DA");

        Assert.False(result.success);
        Assert.Equal("validation", result.meta?.Status);
        Assert.Null(result.data);
    }

    [Fact]
    public async Task Query_CuandoRepositoryFalla_SanitizaElErrorYGeneraRequestId()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        repository
            .Setup(r => r.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ThrowsAsync(new InvalidOperationException("SELECT password FROM secreto"));

        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                ViewMode = "flatDocuments",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035"
            },
            141,
            "DA");

        Assert.False(result.success);
        Assert.Equal("error", result.meta?.Status);
        Assert.False(string.IsNullOrWhiteSpace(result.meta?.RequestId));
        var error = Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(result.errors![0]);
        Assert.Equal("GD_LISTA_DOCUMENTOS_QUERY_ERROR", error.Code);
        Assert.Equal("No fue posible consultar la lista de documentos", error.UserMessage);
        Assert.False(error.Message.Contains("password", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Action_CuandoActionIdNoSoportado_RetornaErrorValidacion()
    {
        var service = new ListaDocumentosRadicadoService(
            Mock.Of<IListaDocumentosRadicadosRepository>(),
            Mock.Of<ILogger<ListaDocumentosRadicadoService>>(),
            Mock.Of<IContextoDocumentalRadicadoService>());

        var result = await service.EjecutaAccionListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeActionRequestDto { ActionId = "no_soportada" },
            141,
            "DA");

        Assert.False(result.success);
        Assert.Equal("validation", result.meta?.Status);
    }

    [Fact]
    public async Task Query_IncludeConfigTrue_Hierarchical_MantieneContratoConRowActions()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        repository
            .Setup(r => r.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                message = "OK",
                data = new ListaDocumentosRadicadosQueryResultDto
                {
                    TotalRecords = 1,
                    Rows =
                    [
                        new ListaDocumentosRadicadosLegacyRowDto
                        {
                            ID = 100,
                            PAG = 3,
                            TIPODOCUMENTO = "Contrato",
                            ESTADO_FIRMA_DIGITAL = "FIRMADO",
                            ENLASE = "2500"
                        }
                    ]
                },
                errors = []
            });

        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                IncludeConfig = true,
                ViewMode = "hierarchical",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "2500466700035",
                SourceModule = "CONSULTA"
            },
            141,
            "DA");

        Assert.True(result.success);
        var payload = Assert.IsType<DynamicUiTableDto>(result.data);
        Assert.Contains(payload.Columns, column => column.Key == "ESTADO_FIRMA_DIGITAL");
        Assert.Contains(payload.Columns, column => column.Key == "PAG");
        Assert.Contains(payload.RowActions, action => action.ActionId == "ver_documento");
        Assert.Contains(payload.RowActions, action => action.ActionId == "agregar_item");
        Assert.DoesNotContain(payload.RowActions, action => action.ActionId == "eliminar_item");
    }

    [Fact]
    public async Task Query_CuandoRadicadoEsVacio_RetornaValidationYSinConsultarRepository()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                ViewMode = "flatDocuments",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "ENLASE",
                Radicado = "   "
            },
            141,
            "DA");

        Assert.False(result.success);
        Assert.Equal("validation", result.meta?.Status);
        Assert.Equal("Radicado requerido", result.message);
        repository.Verify(
            repo => repo.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Query_CuandoClienteEnviaCampoLegacy_LoIgnoraYAplicaEnlaseInternamente()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        ListaDocumentosRadicadosTreeQueryRequestDto? captured = null;
        repository.Setup(repo => repo.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .Callback<ListaDocumentosRadicadosTreeQueryRequestDto, string>((request, _) => captured = request)
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true, message = "OK", data = new ListaDocumentosRadicadosQueryResultDto(), errors = []
            });
        var service = new ListaDocumentosRadicadoService(repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), CreateContextRepository().Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                ViewMode = "flatDocuments",
                NombreGabinete = "CORRESPO",
                CampoRadicado = "TIPODOCUMENTO",
                Radicado = "2500466700035"
            },
            141,
            "DA");

        Assert.True(result.success);
        Assert.NotNull(captured);
        Assert.Equal("ENLASE", captured!.CampoRadicado);
        Assert.Equal("CORRESPO", captured.NombreGabinete);
    }

    [Fact]
    public async Task Query_SinGabineteNiCampo_LosResuelveInternamenteAntesDelListado()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        ListaDocumentosRadicadosTreeQueryRequestDto? captured = null;
        repository.Setup(x => x.SolicitaDocumentosRelacionadosAsync(
                It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .Callback<ListaDocumentosRadicadosTreeQueryRequestDto, string>((request, _) => captured = request)
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                message = "OK",
                data = new ListaDocumentosRadicadosQueryResultDto(),
                errors = []
            });
        var contextRepository = CreateContextRepository("CONTABIL");
        var service = new ListaDocumentosRadicadoService(
            repository.Object,
            Mock.Of<ILogger<ListaDocumentosRadicadoService>>(),
            contextRepository.Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                ViewMode = "flatDocuments",
                Radicado = "2500496700021",
                SourceModule = "CONSULTA"
            }, 141, "DA");

        Assert.True(result.success);
        Assert.NotNull(captured);
        Assert.Equal("CONTABIL", captured!.NombreGabinete);
        Assert.Equal("ENLASE", captured.CampoRadicado);
    }

    [Fact]
    public async Task Query_Workflow_SeleccionaResolverExplicitoYPropagaContextoConfiable()
    {
        ContextoDocumentalRequest? capturedContext = null;
        ListaDocumentosRadicadosTreeQueryRequestDto? capturedList = null;
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        repository.Setup(x => x.SolicitaDocumentosRelacionadosAsync(
                It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .Callback<ListaDocumentosRadicadosTreeQueryRequestDto, string>((request, _) => capturedList = request)
            .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true, message = "OK", data = new ListaDocumentosRadicadosQueryResultDto(), errors = []
            });
        var contextService = new Mock<IContextoDocumentalRadicadoService>();
        contextService.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .Callback<ContextoDocumentalRequest, CancellationToken>((request, _) => capturedContext = request)
            .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, string.Empty,
                new ContextoDocumentalRadicadoDto
                {
                    Radicado = "WF-001", NombreGabinete = "WORKDOC", CampoRadicado = "ENLASE"
                }));
        var service = new ListaDocumentosRadicadoService(
            repository.Object, Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), contextService.Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                ViewMode = "flatDocuments", Radicado = "WF-001", ResolutionSource = "WORKFLOW",
                IdRutaWorkflow = 12, IdTareaWorkflow = 34, SourceModule = "CONSULTA"
            }, 141, "DA", "WF", "request-404", CancellationToken.None);

        Assert.True(result.success);
        Assert.NotNull(capturedContext);
        Assert.Equal("WORKFLOW", capturedContext!.ResolutionSource);
        Assert.Equal(12, capturedContext.IdRutaWorkflow);
        Assert.Equal(34, capturedContext.IdTareaWorkflow);
        Assert.Equal("WF", capturedContext.DefaultWorkflowAlias);
        Assert.NotNull(capturedList);
        Assert.Equal("WORKDOC", capturedList!.NombreGabinete);
        Assert.Equal("ENLASE", capturedList.CampoRadicado);
    }

    [Fact]
    public async Task Query_ContratoPublicoSinResolutionSource_FallaSinInvocarResolver()
    {
        var contextService = new Mock<IContextoDocumentalRadicadoService>();
        var service = new ListaDocumentosRadicadoService(
            Mock.Of<IListaDocumentosRadicadosRepository>(),
            Mock.Of<ILogger<ListaDocumentosRadicadoService>>(), contextService.Object);

        var result = await service.SolicitaListaDocumentosRadicadosTreeAsync(
            new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                ViewMode = "flatDocuments", Radicado = "2500496700021", SourceModule = "CONSULTA"
            }, 141, "DA", null, "request-404", CancellationToken.None);

        Assert.False(result.success);
        Assert.Equal("ResolutionSource",
            Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(result.errors![0]).Field);
        contextService.Verify(x => x.ResolveAsync(
            It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Mock<IContextoDocumentalRadicadoService> CreateContextRepository(string gabinete = "CORRESPO")
    {
        var contextRepository = new Mock<IContextoDocumentalRadicadoService>();
        contextRepository.Setup(x => x.ResolveAsync(
                It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ContextoDocumentalRequest request, CancellationToken _) =>
                new ContextoDocumentalServiceResult(true, 200, string.Empty,
                    new ContextoDocumentalRadicadoDto
                    {
                        Radicado = request.Radicado,
                        Tipo = request.Tipo,
                        NombreGabinete = gabinete,
                        CampoRadicado = ContextoDocumentalPolicyCatalog.DocumentRelationField
                    }));
        return contextRepository;
    }
}
