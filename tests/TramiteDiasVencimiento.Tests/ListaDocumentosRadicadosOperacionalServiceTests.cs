using System.Reflection;
using DocuArchi.Api.Controllers.GestorDocumental.Documentos;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.UI.MuiTable;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.SessionHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ListaDocumentosRadicadosOperacionalServiceTests
{
    [Theory]
    [InlineData(OperationalDocumentListErrorCatalog.InvalidRequest, 400)]
    [InlineData(OperationalDocumentListErrorCatalog.Forbidden, 403)]
    [InlineData(OperationalDocumentListErrorCatalog.ContextNotFound, 404)]
    [InlineData(OperationalDocumentListErrorCatalog.ContextConflict, 409)]
    [InlineData(OperationalDocumentListErrorCatalog.ScopeUnsupported, 422)]
    [InlineData(OperationalDocumentListErrorCatalog.Unexpected, 500)]
    public void ErrorFactory_MapeaCatalogoAHttpYContrato(string code, int status)
    {
        var result = OperationalDocumentListErrorResponseFactory.Create(code, "req-errors");

        Assert.Equal(status, result.HttpStatus);
        Assert.False(result.Response.success);
        Assert.Equal("req-errors", result.Response.meta?.RequestId);
        var error = Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(result.Response.errors![0]);
        Assert.Equal(code, error.Code);
        Assert.False(string.IsNullOrWhiteSpace(error.UserMessage));
    }

    [Fact]
    public void ControllerYDi_ExponenFronteraOperacionalAutorizada()
    {
        var type = typeof(ListaDocumentosRadicadosOperacionalController);
        Assert.NotNull(type.GetCustomAttribute<ApiControllerAttribute>());
        Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Equal("api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional",
            type.GetCustomAttribute<RouteAttribute>()?.Template);
        var query = type.GetMethod(nameof(ListaDocumentosRadicadosOperacionalController.Query));
        Assert.Equal("query", query?.GetCustomAttribute<HttpPostAttribute>()?.Template);

        var services = new ServiceCollection();
        services.AddGestorDocumental(new ConfigurationBuilder().Build());
        Assert.Contains(services, x => x.ServiceType == typeof(IListaDocumentosRadicadosOperacionalService));
        Assert.Contains(services, x => x.ServiceType == typeof(IListaDocumentosRadicadosRepository));
    }

    [Fact]
    public async Task Controller_ClaimsValidos_PropagaIdentidadYRequestId()
    {
        var claims = new Mock<IClaimValidationService>();
        Claim(claims, "defaulalias", "DA");
        Claim(claims, "defaulaliaswf", "WF");
        Claim(claims, "usuarioid", "7");
        Claim(claims, "login", "USER");
        var service = new Mock<IListaDocumentosRadicadosOperacionalService>();
        service.Setup(x => x.QueryAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), 7,
                "DA", "WF", "USER", null, "req-405", It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new OperationalDocumentListExecutionResult(200, new AppResponses<object>
            {
                success = true, message = "OK", data = new object(), errors = []
            }));
        var ip = new Mock<IIpHelper>();
        ip.Setup(x => x.ObtenerDireccionIP(It.IsAny<HttpContext>())).Returns("127.0.0.1");
        var controller = new ListaDocumentosRadicadosOperacionalController(claims.Object, service.Object, ip.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { TraceIdentifier = "req-405" }
            }
        };

        var action = await controller.Query(Request(), CancellationToken.None);

        var response = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(200, response.StatusCode);
        service.VerifyAll();
    }

    [Fact]
    public async Task Controller_ClaimFaltante_Retorna403SinInvocarServicio()
    {
        var claims = new Mock<IClaimValidationService>();
        Claim(claims, "defaulalias", "DA");
        Claim(claims, "usuarioid", "7");
        var service = new Mock<IListaDocumentosRadicadosOperacionalService>();
        var controller = new ListaDocumentosRadicadosOperacionalController(
            claims.Object, service.Object, Mock.Of<IIpHelper>())
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { TraceIdentifier = "req-403" }
            }
        };

        var action = await controller.Query(Request(), CancellationToken.None);

        var response = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(403, response.StatusCode);
        var envelope = Assert.IsType<AppResponses<object>>(response.Value);
        Assert.Equal(OperationalDocumentListErrorCatalog.Forbidden,
            Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(envelope.errors![0]).Code);
        service.VerifyNoOtherCalls();
    }
    [Fact]
    public async Task QueryAsync_ContextoCanonicoYCapabilityPermitida_ConstruyeDynamicUiOperacional()
    {
        var repository = RepositoryWithRows(new ListaDocumentosRadicadosLegacyRowDto
        {
            ID = 9906, TIPODOCUMENTO = "Oficio", ENLASE = "R-1"
        });
        var context = ReadyContext();
        var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
        pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(StorageDeleteRestrictionResult.Allow());
        var service = Service(repository.Object, context.Object, pipeline.Object);

        var result = await service.QueryAsync(Request(), 7, "DA", "WFR", "USER", null, "req-405", "127.0.0.1");

        Assert.Equal(200, result.HttpStatus);
        Assert.True(result.Response.success);
        Assert.Equal("req-405", result.Response.meta?.RequestId);
        var table = Assert.IsType<DynamicUiTableDto>(result.Response.data);
        var row = Assert.Single(table.Rows);
        Assert.True(Assert.IsType<bool>(row.Meta!["CanDelete"]));
        Assert.Equal("WORKFLOW", row.Meta["SourceModule"]);
        Assert.Contains(table.MenuActions.SelectMany(x => x.Children ?? []), x => x.ActionId == "eliminar_item");
        Assert.DoesNotContain(table.MenuActions.SelectMany(x => x.Children ?? []), x => x.ActionId == "agregar_item");
        repository.Verify(x => x.SolicitaDocumentosRelacionadosAsync(
            It.Is<ListaDocumentosRadicadosTreeQueryRequestDto>(r =>
                r.NombreGabinete == "CORRESPO" && r.CampoRadicado == "ENLASE"), "DA"), Times.Once);
    }

    [Fact]
    public async Task QueryAsync_ScopeNoSoportado_Retorna422SinConsultarDatos()
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        var service = Service(repository.Object, ReadyContext().Object, Mock.Of<IStorageDeleteRestrictionPipeline>());
        var request = Request();
        request.DocumentRelationScope = "includeResponseAttachments";

        var result = await service.QueryAsync(request, 7, "DA", "WFR", "USER", null, "req-405", "");

        Assert.Equal(422, result.HttpStatus);
        Assert.Equal(OperationalDocumentListErrorCatalog.ScopeUnsupported,
            Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(result.Response.errors![0]).Code);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task QueryAsync_GabineteManipulado_Retorna409()
    {
        var service = Service(Mock.Of<IListaDocumentosRadicadosRepository>(), ReadyContext().Object,
            Mock.Of<IStorageDeleteRestrictionPipeline>());
        var request = Request();
        request.NombreGabinete = "OTRO";

        var result = await service.QueryAsync(request, 7, "DA", "WFR", "USER", null, "req-405", "");

        Assert.Equal(409, result.HttpStatus);
        Assert.Equal(OperationalDocumentListErrorCatalog.ContextConflict,
            Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(result.Response.errors![0]).Code);
    }

    [Fact]
    public async Task QueryAsync_ContextoSinAcceso_Retorna403()
    {
        var context = new Mock<IContextoDocumentalRadicadoService>();
        context.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContextoDocumentalServiceResult(false, 403,
                ContextoDocumentalErrorCatalog.Forbidden, null));
        var service = Service(Mock.Of<IListaDocumentosRadicadosRepository>(), context.Object,
            Mock.Of<IStorageDeleteRestrictionPipeline>());

        var result = await service.QueryAsync(Request(), 7, "DA", "WFR", "USER", null, "req-405", "");

        Assert.Equal(403, result.HttpStatus);
        Assert.Equal(OperationalDocumentListErrorCatalog.Forbidden,
            Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(result.Response.errors![0]).Code);
    }

    [Theory]
    [InlineData("RADICACION")]
    [InlineData("PRODUCCION")]
    public async Task QueryAsync_Radicacion_PublicaRadicacionYEvaluaPoliticaProduccion(string inputSourceModule)
    {
        var repository = RepositoryWithRows(new ListaDocumentosRadicadosLegacyRowDto
        {
            ID = 9907, TIPODOCUMENTO = "Radicado", ENLASE = "R-1"
        });
        var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
        pipeline.Setup(x => x.EvaluateAsync(
                It.Is<StorageDeleteRestrictionContext>(context =>
                    context.SourceModule == DeleteSourceModuleCatalog.Produccion),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(StorageDeleteRestrictionResult.Allow());
        var service = Service(repository.Object, ReadyContext().Object, pipeline.Object);
        var request = Request();
        request.ResolutionSource = "RADICACION";
        request.SourceModule = inputSourceModule;
        request.Tipo = "entrante";
        request.IdRutaWorkflow = null;
        request.IdTareaWorkflow = null;
        request.WorkflowAccessMode = null;

        var result = await service.QueryAsync(
            request, 7, "DA", "WFR", "USER", 7, "req-radicacion", "127.0.0.1");

        Assert.Equal(200, result.HttpStatus);
        Assert.Equal(DeleteSourceModuleCatalog.Radicacion, request.SourceModule);
        var table = Assert.IsType<DynamicUiTableDto>(result.Response.data);
        var row = Assert.Single(table.Rows);
        Assert.Equal(DeleteSourceModuleCatalog.Radicacion, row.Meta!["SourceModule"]);
        repository.Verify(x => x.SolicitaDocumentosRelacionadosAsync(
            It.Is<ListaDocumentosRadicadosTreeQueryRequestDto>(r =>
                r.SourceModule == DeleteSourceModuleCatalog.Radicacion), "DA"), Times.Once);
        pipeline.VerifyAll();
    }

    [Fact]
    public async Task QueryAsync_WorkflowSinModo_AplicaGestionRespuesta()
    {
        var context = ReadyContext();
        var service = Service(RepositoryWithRows().Object, context.Object,
            Mock.Of<IStorageDeleteRestrictionPipeline>());
        var request = Request();

        await service.QueryAsync(request, 7, "DA", "WFR", "USER", null, "req-405", "");

        Assert.Equal(WorkflowDocumentAccessModeCatalog.GestionRespuesta, request.WorkflowAccessMode);
        context.Verify(x => x.ResolveAsync(
            It.Is<ContextoDocumentalRequest>(r =>
                r.WorkflowAccessMode == WorkflowDocumentAccessModeCatalog.GestionRespuesta),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("DESCONOCIDO", "WORKFLOW")]
    [InlineData("WORKFLOW_INBOX", "RADICACION")]
    public async Task QueryAsync_CombinacionModoInvalida_Retorna400(string mode, string source)
    {
        var context = ReadyContext();
        var service = Service(Mock.Of<IListaDocumentosRadicadosRepository>(), context.Object,
            Mock.Of<IStorageDeleteRestrictionPipeline>());
        var request = Request();
        request.WorkflowAccessMode = mode;
        request.ResolutionSource = source;
        if (source == "RADICACION")
        {
            request.SourceModule = "PRODUCCION";
            request.Tipo = "entrante";
            request.IdRutaWorkflow = null;
            request.IdTareaWorkflow = null;
        }

        var result = await service.QueryAsync(
            request, 7, "DA", "WFR", "USER", source == "RADICACION" ? 7 : null, "req-405", "");

        Assert.Equal(400, result.HttpStatus);
        Assert.Equal(OperationalDocumentListErrorCatalog.InvalidRequest,
            Assert.IsType<MiApp.DTOs.DTOs.Errors.AppError>(result.Response.errors![0]).Code);
        context.VerifyNoOtherCalls();
    }

    private static ListaDocumentosRadicadosOperacionalService Service(
        IListaDocumentosRadicadosRepository repository,
        IContextoDocumentalRadicadoService context,
        IStorageDeleteRestrictionPipeline pipeline) =>
        new(repository, context, pipeline,
            NullLogger<ListaDocumentosRadicadosOperacionalService>.Instance);

    private static Mock<IContextoDocumentalRadicadoService> ReadyContext()
    {
        var context = new Mock<IContextoDocumentalRadicadoService>();
        context.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, string.Empty,
                new ContextoDocumentalRadicadoDto
                {
                    Radicado = "R-1", NombreGabinete = "CORRESPO", CampoRadicado = "ENLASE",
                    SourceModule = "CONSULTA", DocumentRelationScope = "documentsOnly"
                }));
        return context;
    }

    private static Mock<IListaDocumentosRadicadosRepository> RepositoryWithRows(
        params ListaDocumentosRadicadosLegacyRowDto[] rows)
    {
        var repository = new Mock<IListaDocumentosRadicadosRepository>();
        repository.Setup(x => x.SolicitaDocumentosRelacionadosAsync(
                It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new AppResponses<ListaDocumentosRadicadosQueryResultDto>
            {
                success = true,
                message = "OK",
                data = new ListaDocumentosRadicadosQueryResultDto { Rows = rows, TotalRecords = rows.Length },
                errors = []
            });
        return repository;
    }

    private static ListaDocumentosRadicadosTreeQueryRequestDto Request() => new()
    {
        ViewMode = "flatDocuments",
        Page = 1,
        PageSize = 25,
        StructuredFilters = [],
        IncludeConfig = true,
        DocumentRelationScope = "documentsOnly",
        Radicado = "R-1",
        ResolutionSource = "WORKFLOW",
        SourceModule = "WORKFLOW",
        IdRutaWorkflow = 9,
        IdTareaWorkflow = 933
    };

    private static void Claim(Mock<IClaimValidationService> claims, string name, string value) =>
        claims.Setup(x => x.ValidateClaim<string>(name))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = value });
}
