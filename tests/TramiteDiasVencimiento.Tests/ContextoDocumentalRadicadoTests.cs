using System.Reflection;
using System.Text.Json;
using DocuArchi.Api.Controllers.GestorDocumental.ContextoDocumental;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia;
using MiApp.Models.Models.GestorDocumental.ContextoDocumental;
using MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.BandejaCorrespondencia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ContextoDocumentalRadicadoTests
{
    [Theory]
    [InlineData("ENLASE")]
    [InlineData("enlase")]
    [InlineData(" ENLASE ")]
    public void CatalogoCampoRelacion_AceptaUnicamenteEnlase(string field)
    {
        Assert.True(ContextoDocumentalPolicyCatalog.IsDocumentRelationField(field));
    }

    [Theory]
    [InlineData("RADICADO")]
    [InlineData("NUMERORADICA")]
    [InlineData("RECIBOCAJA")]
    [InlineData("OTRO_CAMPO")]
    public void CatalogoCampoRelacion_RechazaIndicesFuncionales(string field)
    {
        Assert.False(ContextoDocumentalPolicyCatalog.IsDocumentRelationField(field));
    }

    [Fact]
    public async Task Service_InvocaUnicamenteResolverSeleccionado()
    {
        var radicacion = Resolver(ContextoDocumentalResolutionSource.Radicacion,
            new ContextoDocumentalQueryResult(ContextoDocumentalQueryStatus.Ready,
            [Candidate()]));
        var workflow = Resolver(ContextoDocumentalResolutionSource.Workflow,
            new ContextoDocumentalQueryResult(ContextoDocumentalQueryStatus.NotFound, []));
        var service = Service(radicacion.Object, workflow.Object);

        var result = await service.ResolveAsync(Request("RADICACION"), CancellationToken.None);

        Assert.True(result.Success);
        radicacion.Verify(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()), Times.Once);
        workflow.Verify(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(ContextoDocumentalQueryStatus.NotFound, 404, ContextoDocumentalErrorCatalog.NotFound)]
    [InlineData(ContextoDocumentalQueryStatus.Forbidden, 403, ContextoDocumentalErrorCatalog.Forbidden)]
    [InlineData(ContextoDocumentalQueryStatus.Ambiguous, 409, ContextoDocumentalErrorCatalog.Ambiguous)]
    [InlineData(ContextoDocumentalQueryStatus.WorkflowMismatch, 409, ContextoDocumentalErrorCatalog.WorkflowMismatch)]
    [InlineData(ContextoDocumentalQueryStatus.InvalidConfiguration, 500, ContextoDocumentalErrorCatalog.ConfigurationInvalid)]
    public async Task Service_MapeaEstadoRepositorio(ContextoDocumentalQueryStatus status, int http, string code)
    {
        var selected = Resolver(ContextoDocumentalResolutionSource.Radicacion,
            new ContextoDocumentalQueryResult(status, []));
        var result = await Service(selected.Object).ResolveAsync(Request("RADICACION"), CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(http, result.HttpStatus);
        Assert.Equal(code, result.Code);
    }

    [Fact]
    public async Task RadicacionResolver_UsaEnlaseAunqueElIndiceFuncionalSeaOtro()
    {
        var repository = new Mock<IContextoDocumentalRepository>();
        repository.Setup(x => x.ResolveRadicacionAsync("R-1", "entrante", "DA", It.IsAny<CancellationToken>(), 7))
            .ReturnsAsync(new ContextoDocumentalQueryResult(ContextoDocumentalQueryStatus.Ready,
            [new ContextoDocumentalCandidate
            {
                Radicado = "R-1", Tipo = "entrante", NombreGabinete = "CONTABIL", BusinessKey = "R-1"
            }]));
        repository.Setup(x => x.HasDocumentRelationFieldAsync("CONTABIL", "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await new RadicacionContextResolver(repository.Object).ResolveAsync(
            Request("RADICACION") with { Tipo = "entrante" }, CancellationToken.None);

        Assert.Equal(ContextoDocumentalQueryStatus.Ready, result.Status);
        Assert.Equal(ContextoDocumentalPolicyCatalog.DocumentRelationField, Assert.Single(result.Candidates).CampoRadicado);
    }

    [Fact]
    public async Task RadicacionResolver_SinEnlase_FallaConfiguracionYCandidatosDuplicadosSeValidanUnaVez()
    {
        var duplicate = new ContextoDocumentalCandidate
        {
            Radicado = "R-1", Tipo = "entrante", NombreGabinete = "CONTABIL", BusinessKey = "R-1"
        };
        var repository = new Mock<IContextoDocumentalRepository>();
        repository.Setup(x => x.ResolveRadicacionAsync("R-1", "entrante", "DA", It.IsAny<CancellationToken>(), 7))
            .ReturnsAsync(new ContextoDocumentalQueryResult(ContextoDocumentalQueryStatus.Ready, [duplicate, duplicate]));
        repository.Setup(x => x.HasDocumentRelationFieldAsync("CONTABIL", "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await new RadicacionContextResolver(repository.Object).ResolveAsync(
            Request("RADICACION") with { Tipo = "entrante" }, CancellationToken.None);

        Assert.Equal(ContextoDocumentalQueryStatus.InvalidConfiguration, result.Status);
        repository.Verify(x => x.HasDocumentRelationFieldAsync("CONTABIL", "DA", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(WorkflowDocumentAccessModeCatalog.GestionRespuesta, 41, 1, "NORMAL", true)]
    [InlineData(WorkflowDocumentAccessModeCatalog.GestionRespuesta, null, 1, "NORMAL", false)]
    [InlineData(WorkflowDocumentAccessModeCatalog.GestionRespuesta, 99, 1, "NORMAL", false)]
    [InlineData(WorkflowDocumentAccessModeCatalog.WorkflowInbox, 41, 0, "NORMAL", true)]
    [InlineData(WorkflowDocumentAccessModeCatalog.WorkflowInbox, null, 0, "NORMAL", false)]
    [InlineData(WorkflowDocumentAccessModeCatalog.WorkflowInbox, 99, 0, "NORMAL", false)]
    [InlineData(WorkflowDocumentAccessModeCatalog.WorkflowInbox, 41, 1, "NORMAL", false)]
    [InlineData(WorkflowDocumentAccessModeCatalog.WorkflowInbox, 41, 1, "ENLASE", true)]
    public async Task WorkflowResolver_AplicaPoliticaPorModo(
        string mode, int? assignedUser, int moduleState, string activityType, bool expectedAllowed)
    {
        var repository = new Mock<IContextoDocumentalRepository>();
        var task = new WorkflowTaskContext(933, "R-1", 8, 17, assignedUser,
            null, null, 0, moduleState, 0, activityType);
        repository.Setup(x => x.ResolveWorkflowTaskAsync(
                "R-1", 9, 933, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskContextQueryResult(
                ContextoDocumentalQueryStatus.Ready, "CORRESP", [task]));
        repository.Setup(x => x.ResolveWorkflowCabinetAsync(
                task, "WF", "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContextoDocumentalQueryResult(
                ContextoDocumentalQueryStatus.Ready, [Candidate()]));
        var identity = WorkflowIdentity();
        var resolver = new WorkflowContextResolver(repository.Object, identity.Object,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<WorkflowContextResolver>.Instance);

        var result = await resolver.ResolveAsync(Request("WORKFLOW") with
        {
            IdRutaWorkflow = 9,
            IdTareaWorkflow = 933,
            DefaultWorkflowAlias = "WF",
            WorkflowAccessMode = mode
        }, CancellationToken.None);

        Assert.Equal(expectedAllowed ? ContextoDocumentalQueryStatus.Ready : ContextoDocumentalQueryStatus.Forbidden,
            result.Status);
        repository.Verify(x => x.ResolveWorkflowCabinetAsync(
            It.IsAny<WorkflowTaskContext>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<CancellationToken>()), expectedAllowed ? Times.Once : Times.Never);
    }

    [Theory]
    [InlineData(1, 0, 1, 0)]
    [InlineData(0, 1, 1, 0)]
    [InlineData(0, 0, 2, 0)]
    [InlineData(0, 0, 1, 1)]
    public async Task WorkflowResolver_DeniegaTareaNoOperativa(
        int selected, int finished, int moduleState, int activityModuleState)
    {
        var repository = new Mock<IContextoDocumentalRepository>();
        var task = new WorkflowTaskContext(933, "R-1", 8, 17, 41,
            selected == 1 ? DateTime.UtcNow : null,
            finished == 1 ? DateTime.UtcNow : null,
            0, moduleState, activityModuleState, "NORMAL");
        repository.Setup(x => x.ResolveWorkflowTaskAsync(
                It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskContextQueryResult(
                ContextoDocumentalQueryStatus.Ready, "CORRESP", [task]));
        var resolver = new WorkflowContextResolver(repository.Object, WorkflowIdentity().Object,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<WorkflowContextResolver>.Instance);

        var result = await resolver.ResolveAsync(Request("WORKFLOW") with
        {
            IdRutaWorkflow = 9, IdTareaWorkflow = 933, DefaultWorkflowAlias = "WF",
            WorkflowAccessMode = WorkflowDocumentAccessModeCatalog.WorkflowInbox
        }, CancellationToken.None);

        Assert.Equal(ContextoDocumentalQueryStatus.Forbidden, result.Status);
    }

    [Fact]
    public async Task WorkflowResolver_DenialLog_RegistraReglaDecisionYRazon_SinDatosSensibles()
    {
        var repository = new Mock<IContextoDocumentalRepository>();
        var task = new WorkflowTaskContext(933, "RADICADO-SECRETO", 8, 17, 99,
            null, null, 0, 1, 0, "NORMAL");
        repository.Setup(x => x.ResolveWorkflowTaskAsync(
                "RADICADO-SECRETO", 9, 933, "ALIAS-WF-SECRETO", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskContextQueryResult(
                ContextoDocumentalQueryStatus.Ready, "CORRESP", [task]));
        var logger = new Mock<ILogger<WorkflowContextResolver>>();
        var resolver = new WorkflowContextResolver(repository.Object, WorkflowIdentity().Object, logger.Object);

        var result = await resolver.ResolveAsync(Request("WORKFLOW") with
        {
            Radicado = "RADICADO-SECRETO",
            DefaultAlias = "ALIAS-DOCUMENTAL-SECRETO",
            DefaultWorkflowAlias = "ALIAS-WF-SECRETO",
            IdRutaWorkflow = 9,
            IdTareaWorkflow = 933,
            WorkflowAccessMode = WorkflowDocumentAccessModeCatalog.GestionRespuesta
        }, CancellationToken.None);

        Assert.Equal(ContextoDocumentalQueryStatus.Forbidden, result.Status);
        logger.Verify(x => x.Log(
            LogLevel.Warning,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((state, _) =>
                state.ToString()!.Contains("denied", StringComparison.OrdinalIgnoreCase) &&
                state.ToString()!.Contains("denialReason=task_assigned_to_another_user", StringComparison.Ordinal) &&
                state.ToString()!.Contains("accessMode=GESTION_RESPUESTA", StringComparison.Ordinal) &&
                !state.ToString()!.Contains("RADICADO-SECRETO", StringComparison.Ordinal) &&
                !state.ToString()!.Contains("ALIAS-WF-SECRETO", StringComparison.Ordinal) &&
                !state.ToString()!.Contains("ALIAS-DOCUMENTAL-SECRETO", StringComparison.Ordinal) &&
                !state.ToString()!.Contains("SELECT ", StringComparison.OrdinalIgnoreCase) &&
                !state.ToString()!.Contains("Bearer ", StringComparison.OrdinalIgnoreCase)),
            It.IsAny<Exception?>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public void ContratoDto_SerializaCamelCaseExplicito()
    {
        var json = JsonSerializer.Serialize(new ContextoDocumentalRadicadoDto
        {
            Radicado = "R-1", NombreGabinete = "GAB", SourceModule = "CONSULTA", CodigoImpl = "consulta"
        }, new JsonSerializerOptions { PropertyNamingPolicy = null });

        Assert.Contains("\"radicado\"", json);
        Assert.Contains("\"nombreGabinete\"", json);
        Assert.Contains("\"sourceModule\"", json);
        Assert.DoesNotContain("\"Radicado\"", json);
    }

    [Fact]
    public async Task Controller_Exito_RetornaEnvelopeCanonicoYPropagaRequestId()
    {
        var claims = ValidClaims();
        var service = new Mock<IContextoDocumentalRadicadoService>();
        service.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, string.Empty,
                new ContextoDocumentalRadicadoDto { Radicado = "R-1", NombreGabinete = "GAB", SourceModule = "CONSULTA", CodigoImpl = "consulta" }));
        var controller = new ContextoDocumentalRadicadoController(claims.Object, service.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { TraceIdentifier = "req-392" } }
        };

        var action = await controller.Get("R-1", new ContextoDocumentalRadicadoQueryDto
        {
            ResolutionSource = "RADICACION"
        }, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var response = Assert.IsType<MiApp.DTOs.DTOs.Utilidades.AppResponses<ContextoDocumentalRadicadoDto?>>(ok.Value);
        Assert.True(response.success);
        Assert.Equal("OK", response.message);
        Assert.Equal("ok", response.meta?.Status);
        Assert.Equal("req-392", response.meta?.RequestId);
        Assert.Equal("1.0", response.meta?.ResponseVersion);
        Assert.Empty(response.errors!);
    }

    [Fact]
    public void ControllerYDi_CumplenFronteraArquitectonica()
    {
        var type = typeof(ContextoDocumentalRadicadoController);
        Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
        Assert.NotNull(type.GetCustomAttribute<ApiControllerAttribute>());
        Assert.Equal("api/gestor-documental/radicados/{radicado}/contexto-documental",
            type.GetCustomAttribute<RouteAttribute>()?.Template);

        var services = new ServiceCollection();
        services.AddGestorDocumental(new ConfigurationBuilder().Build());
        Assert.Contains(services, x => x.ServiceType == typeof(IContextoDocumentalRadicadoService));
        Assert.Equal(2, services.Count(x => x.ServiceType == typeof(IContextoDocumentalResolver)));
        Assert.Contains(services, x => x.ServiceType == typeof(IContextoDocumentalRepository));
    }

    private static ContextoDocumentalRadicadoService Service(params IContextoDocumentalResolver[] resolvers) =>
        new(resolvers, NullLogger<ContextoDocumentalRadicadoService>.Instance);

    private static Mock<IContextoDocumentalResolver> Resolver(
        ContextoDocumentalResolutionSource source, ContextoDocumentalQueryResult result)
    {
        var resolver = new Mock<IContextoDocumentalResolver>();
        resolver.SetupGet(x => x.Source).Returns(source);
        resolver.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);
        return resolver;
    }

    private static ContextoDocumentalRequest Request(string source) =>
        new("R-1", "CONSULTA", source, null, null, null, 7, "DA", null, "req-392", "USER", 7);

    private static ContextoDocumentalCandidate Candidate() => new()
    {
        Radicado = "R-1", Tipo = "entrante", NombreGabinete = "GAB", CampoRadicado = "ENLASE", BusinessKey = "R-1"
    };

    private static Mock<IClaimValidationService> ValidClaims()
    {
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(x => x.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });
        claims.Setup(x => x.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "7" });
        claims.Setup(x => x.ValidateClaim<string>("IdUsuarioRadicador"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "7" });
        return claims;
    }

    private static Mock<IWorkflowInboxContextResolverService> WorkflowIdentity()
    {
        var identity = new Mock<IWorkflowInboxContextResolverService>();
        identity.Setup(x => x.ResolveAsync(7)).ReturnsAsync(
            new AppResponses<WorkflowInboxResolvedContextDto>
            {
                success = true,
                message = "OK",
                data = new WorkflowInboxResolvedContextDto
                {
                    IdUsuarioWorkflow = 41,
                    IdGrupoWorkflow = 5,
                    IdRutaWorkflow = 9,
                    NombreRuta = "CORRESP",
                    IdActividad = 17
                },
                errors = []
            });
        return identity;
    }
}
