using AutoMapper;
using DocuArchi.Api.Controllers.Radicacion.Terminar;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using DocuArchi.Api.Infrastructure.Features;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Terminar;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Usuario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RadicationCompletionPolicyTests
{
    [Fact]
    public void ContratoPublico_NoExponeContextoInternoDelGateway()
    {
        var propertyNames = typeof(RadicationCompletionPolicyDto)
            .GetProperties()
            .Select(property => property.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(
            ["Action", "Mode", "NextAction", "PolicyVersion", "Workflow"],
            propertyNames);
        Assert.DoesNotContain("DefaultRadicacionAlias", propertyNames);
        Assert.DoesNotContain("IdPlantilla", propertyNames);
        Assert.DoesNotContain("IdTipoDocEntrante", propertyNames);
        Assert.DoesNotContain("IdUsuarioGestion", propertyNames);
    }

    [Fact]
    public void AddRadicacionTerminar_RegistraGatewayYResolvedorGestionadoReales()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddRadicacionTerminar(configuration);

        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IWorkflowTerminationPolicyGateway)
            && descriptor.ImplementationType == typeof(WorkflowTerminationPolicyGateway)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IWorkflowManagedDestinationPolicyResolver)
            && descriptor.ImplementationType == typeof(WorkflowManagedDestinationPolicyResolver)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.DoesNotContain(services, descriptor =>
            descriptor.ServiceType == typeof(IWorkflowTerminationPolicyGateway)
            && descriptor.ImplementationType == typeof(UnavailableWorkflowTerminationPolicyGateway));
    }

    [Theory]
    [InlineData("mysql")]
    [InlineData("sqlserver")]
    public void AddRadicacionTerminar_ResuelveGrafoCompletoConMotoresSoportados(string engine)
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DbEngine"] = engine,
                ["EmailDispatch:EnableDispatchService"] = "false",
                ["WorkflowTermination:ManagedDestinationPreviewToken:TimeToLive"] = "00:05:00",
                ["WorkflowTermination:ManagedDestinationPreviewToken:SharedKeyRingConfirmed"] = "true"
            })
            .Build();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddScoped<IMapper>(_ => new Mock<IMapper>().Object);
        services.AddScoped<IDbConnectionFactory>(_ => new Mock<IDbConnectionFactory>().Object);
        services.AddScoped<IDapperCrudEngine>(_ => new Mock<IDapperCrudEngine>().Object);
        services.AddScoped<IDapperCrudTransactionalEngine>(_ => new Mock<IDapperCrudTransactionalEngine>().Object);
        services.AddScoped<ICurrentUserService>(_ => new Mock<ICurrentUserService>().Object);
        services.AddScoped<IRemitDestInternoR>(_ => new Mock<IRemitDestInternoR>().Object);
        services.AddWorkflowTerminar(configuration);
        services.AddRadicacionTerminar(configuration);

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var scope = provider.CreateScope();

        Assert.IsType<WorkflowTerminationPolicyGateway>(
            scope.ServiceProvider.GetRequiredService<IWorkflowTerminationPolicyGateway>());
        Assert.IsType<RadicationCompletionPolicyService>(
            scope.ServiceProvider.GetRequiredService<IRadicationCompletionPolicyService>());
        Assert.IsType<CloseRadicationService>(
            scope.ServiceProvider.GetRequiredService<ICloseRadicationService>());
    }

    [Fact]
    public async Task GetPolicy_CuandoLaBanderaEstaDeshabilitada_Retorna503YSinConsultarServicios()
    {
        var feature = new Mock<IFeatureToggleService>();
        feature.Setup(f => f.IsEnabledAsync("RADICACION_TERMINATION_POLICY")).ReturnsAsync(false);
        var claims = new Mock<IClaimValidationService>(MockBehavior.Strict);
        var policy = new Mock<IRadicationCompletionPolicyService>(MockBehavior.Strict);
        var controller = CreateController(feature.Object, claims.Object, policy.Object);

        var result = await controller.GetPolicy(99, CancellationToken.None);

        var response = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, response.StatusCode);
        var payload = Assert.IsType<AppResponses<RadicationCompletionPolicyDto>>(response.Value);
        Assert.False(payload.success);
        Assert.Contains(RadicationCompletionPolicyErrorCatalog.Disabled, payload.message);
        claims.VerifyNoOtherCalls();
        policy.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetPolicy_ConsultaCorrecta_RetornaPoliticaDeclarativa()
    {
        var feature = new Mock<IFeatureToggleService>();
        feature.Setup(f => f.IsEnabledAsync("RADICACION_TERMINATION_POLICY")).ReturnsAsync(true);
        var claims = BuildClaims("DA", "10", "WF");
        var policy = new Mock<IRadicationCompletionPolicyService>();
        policy
            .Setup(p => p.GetAsync(99, 10, "DA", "WF", It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RadicationCompletionPolicyDto>
            {
                success = true,
                message = "OK",
                data = new RadicationCompletionPolicyDto
                {
                    Mode = "CloseRadication",
                    Action = new RadicationCompletionActionDto { Key = "close-radication", Label = "Terminar radicado" }
                },
                errors = []
            });
        var controller = CreateController(feature.Object, claims.Object, policy.Object);

        var result = await controller.GetPolicy(99, CancellationToken.None);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<RadicationCompletionPolicyDto>>(response.Value);
        Assert.True(payload.success);
        Assert.Equal("close-radication", payload.data.Action.Key);
        policy.VerifyAll();
    }

    [Fact]
    public async Task GetAsync_CierreDirecto_DevuelvePoliticaSinInvocarWorkflow()
    {
        var service = BuildService(
            new RadicationCompletionPolicyRecord
            {
                IdEstadoRadicado = 99,
                IdUsuarioRadicador = 55,
                IdPlantilla = 100,
                IdTipoDocEntrante = 9,
                IdPlantillaTipoDocEntrante = 100,
                Estado = 0,
                UtilTipoModuloEnvio = 3
            },
            out _,
            out var workflow);

        var result = await service.GetAsync(99, 10, "DA", "WF", "req-close", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("CloseRadication", result.data.Mode);
        Assert.Equal("close-radication", result.data.Action.Key);
        Assert.Equal("/api/radicacion/estados/99/cierre", result.data.NextAction!.CommandUri);
        Assert.Equal("req-close", result.meta?.RequestId);
        workflow.Verify(
            g => g.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAsync_ConfiguracionEnConflicto_FallaCerradoYSinInvocarWorkflow()
    {
        var service = BuildService(
            new RadicationCompletionPolicyRecord
            {
                IdEstadoRadicado = 99,
                IdUsuarioRadicador = 55,
                IdPlantilla = 100,
                IdTipoDocEntrante = 9,
                IdPlantillaTipoDocEntrante = 200,
                Estado = 0,
                IdTareaWorkflow = 123,
                UtilTipoModuloEnvio = 2,
                RequiereRespuesta = 1
            },
            out _,
            out var workflow);

        var result = await service.GetAsync(99, 10, "DA", "WF", "req-conflict", CancellationToken.None);

        Assert.False(result.success);
        Assert.Contains(RadicationCompletionPolicyErrorCatalog.Conflict, result.message);
        workflow.Verify(
            g => g.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAsync_SeleccionDeConector_EntregaSoloPreviewWorkflow()
    {
        var service = BuildService(
            new RadicationCompletionPolicyRecord
            {
                IdEstadoRadicado = 99,
                IdUsuarioRadicador = 55,
                IdPlantilla = 100,
                IdTipoDocEntrante = 9,
                IdPlantillaTipoDocEntrante = 100,
                Estado = 0,
                IdTareaWorkflow = 123,
                UtilTipoModuloEnvio = 2,
                RequiereRespuesta = 0
            },
            out _,
            out var workflow);
        WorkflowTerminationPolicyRequest? trustedRequest = null;
        workflow
            .Setup(g => g.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()))
            .Callback<WorkflowTerminationPolicyRequest, CancellationToken>((request, _) => trustedRequest = request)
            .ReturnsAsync(new WorkflowTerminationPolicyResolution
            {
                Success = true,
                TaskId = "123",
                TokenVersion = 900,
                TransitionsPreviewUri = "/api/workflow/tareas/123/transiciones"
            });

        var result = await service.GetAsync(99, 10, "DA", "WF", "req-connector", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("WorkflowConnectorSelection", result.data.Mode);
        Assert.Equal(900, result.data.Workflow?.TokenVersion);
        Assert.Equal("/api/workflow/tareas/123/transiciones", result.data.Workflow?.TransitionsPreviewUri);
        Assert.Null(result.data.NextAction);
        Assert.NotNull(trustedRequest);
        Assert.Equal(99, trustedRequest.IdEstadoRadicado);
        Assert.Equal(0, trustedRequest.EstadoRadicacion);
        Assert.Equal(100, trustedRequest.IdPlantilla);
        Assert.Equal(9, trustedRequest.IdTipoDocEntrante);
        Assert.Equal(10, trustedRequest.IdUsuarioGestion);
        Assert.Equal("DA", trustedRequest.DefaultRadicacionAlias);
        Assert.Equal("WF", trustedRequest.DefaultWorkflowAlias);
        Assert.Equal("req-connector", trustedRequest.RequestId);
    }

    [Fact]
    public async Task GetAsync_DestinoGestionadoNoDisponible_FallaSinComando()
    {
        var service = BuildService(
            new RadicationCompletionPolicyRecord
            {
                IdEstadoRadicado = 99,
                IdUsuarioRadicador = 55,
                IdPlantilla = 100,
                IdTipoDocEntrante = 9,
                IdPlantillaTipoDocEntrante = 100,
                Estado = 0,
                IdTareaWorkflow = 123,
                UtilTipoModuloEnvio = 2,
                RequiereRespuesta = 1
            },
            out _,
            out var workflow);
        workflow
            .Setup(g => g.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTerminationPolicyResolution
            {
                Success = false,
                ErrorCode = RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable
            });

        var result = await service.GetAsync(99, 10, "DA", "WF", "req-managed", CancellationToken.None);

        Assert.False(result.success);
        Assert.Contains(RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, result.message);
        Assert.Null(result.data);
    }

    [Fact]
    public async Task GetAsync_DestinoGestionado_PropagaContratoEjecutableCompleto()
    {
        var service = BuildService(
            new RadicationCompletionPolicyRecord
            {
                IdEstadoRadicado = 99,
                IdUsuarioRadicador = 55,
                IdPlantilla = 100,
                IdTipoDocEntrante = 9,
                IdPlantillaTipoDocEntrante = 100,
                Estado = 0,
                IdTareaWorkflow = 123,
                UtilTipoModuloEnvio = 2,
                RequiereRespuesta = 1
            },
            out _,
            out var workflow);
        workflow
            .Setup(g => g.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTerminationPolicyResolution
            {
                Success = true,
                TaskId = "123",
                TokenVersion = 900,
                PolicyVersion = "managed-v7",
                DestinationLabel = "Gestión documental",
                PreviewToken = "opaque-preview",
                CommandUri = "/api/workflow/tareas/123/terminar"
            });

        var result = await service.GetAsync(
            99, 10, "DA", "WF", "req-managed-ok", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("managed-v7", result.data.PolicyVersion);
        Assert.Equal(900, result.data.Workflow!.TokenVersion);
        Assert.Equal("opaque-preview", result.data.Workflow.ManagedDestinationPreview!.PreviewToken);
        Assert.Equal("/api/workflow/tareas/123/terminar", result.data.NextAction!.CommandUri);
    }

    [Fact]
    public async Task GetAsync_PreviewTokenInvalid_SanitizesRequestIdAndPreservesTypedError()
    {
        var service = BuildService(
            new RadicationCompletionPolicyRecord
            {
                IdEstadoRadicado = 99,
                IdUsuarioRadicador = 55,
                IdPlantilla = 100,
                IdTipoDocEntrante = 9,
                IdPlantillaTipoDocEntrante = 100,
                Estado = 0,
                IdTareaWorkflow = 123,
                UtilTipoModuloEnvio = 2,
                RequiereRespuesta = 1
            },
            out _,
            out var workflow);
        workflow
            .Setup(g => g.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTerminationPolicyResolution
            {
                Success = false,
                ErrorCode = RadicationCompletionPolicyErrorCatalog.PreviewTokenInvalid
            });

        var result = await service.GetAsync(
            99, 10, "DA", "WF", "password=secret;Server=private", CancellationToken.None);

        Assert.False(result.success);
        var error = Assert.IsType<AppError>(Assert.Single(result.errors!));
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.PreviewTokenInvalid, error.Code);
        Assert.Matches("^[a-f0-9]{32}$", result.meta!.RequestId!);
        Assert.DoesNotContain("secret", result.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("server", result.message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetAsync_UsuarioSinPertenencia_FallaCerradoYSinWorkflow()
    {
        var service = BuildService(
            new RadicationCompletionPolicyRecord
            {
                IdEstadoRadicado = 99,
                IdUsuarioRadicador = 56,
                IdPlantilla = 100,
                IdTipoDocEntrante = 9,
                IdPlantillaTipoDocEntrante = 100,
                Estado = 0,
                UtilTipoModuloEnvio = 3
            },
            out _,
            out var workflow);

        var result = await service.GetAsync(99, 10, "DA", "WF", "req-access", CancellationToken.None);

        Assert.False(result.success);
        Assert.Contains(RadicationCompletionPolicyErrorCatalog.AccessDenied, result.message);
        workflow.Verify(
            g => g.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static RadicationCompletionPolicyService BuildService(
        RadicationCompletionPolicyRecord record,
        out Mock<IRadicationCompletionPolicyRepository> repository,
        out Mock<IWorkflowTerminationPolicyGateway> workflow)
    {
        var remit = new Mock<IRemitDestInternoR>();
        remit
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<RemitDestInterno>
            {
                success = true,
                message = "OK",
                data = new RemitDestInterno
                {
                    Relacion_Id_Usuario_Radicacion = 55,
                    Nombre_Remitente = string.Empty,
                    Cargo_Remite = string.Empty,
                    Login_Usuario = string.Empty,
                    Pasw_Usuario = string.Empty,
                    Correo_Electronico = string.Empty,
                    Telefono_Usuario = string.Empty,
                    Firma_Usuario = [],
                    Pasw_Encript = string.Empty,
                    Relacion_Workflow_Login = string.Empty,
                    Relacion_Da_Login = string.Empty,
                    Relacion_Login_Radicacion = string.Empty,
                    Identificacion = string.Empty,
                    Direccion = string.Empty,
                    Relacion_Workflow_Login_Extend = string.Empty
                },
                errors = []
            });
        repository = new Mock<IRadicationCompletionPolicyRepository>();
        repository
            .Setup(r => r.ConsultarPoliticaTerminacionRadicacionAsync(99, "DA", It.IsAny<DatabaseOperationDiagnostics>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<RadicationCompletionPolicyRecord>
            {
                success = true,
                message = "OK",
                data = record,
                errors = []
            });
        workflow = new Mock<IWorkflowTerminationPolicyGateway>();

        return new RadicationCompletionPolicyService(remit.Object, repository.Object, workflow.Object);
    }

    private static RadicationCompletionPolicyController CreateController(
        IFeatureToggleService feature,
        IClaimValidationService claims,
        IRadicationCompletionPolicyService policy)
    {
        return new RadicationCompletionPolicyController(feature, claims, policy)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    private static Mock<IClaimValidationService> BuildClaims(string alias, string usuarioId, string? workflowAlias)
    {
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(c => c.ValidateClaim<string>("defaulalias"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = alias });
        claims.Setup(c => c.ValidateClaim<string>("usuarioid"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = usuarioId });
        claims.Setup(c => c.ValidateClaim<string>("defaulaliaswf"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = workflowAlias });
        return claims;
    }
}
