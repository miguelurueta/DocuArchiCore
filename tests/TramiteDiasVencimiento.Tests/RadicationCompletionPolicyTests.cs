using DocuArchi.Api.Controllers.Radicacion.Terminar;
using DocuArchi.Api.Infrastructure.Features;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.Terminar;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Usuario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class RadicationCompletionPolicyTests
{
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
        workflow
            .Setup(g => g.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTerminationPolicyResolution
            {
                Success = true,
                TaskId = "123",
                TransitionsPreviewUri = "/api/workflow/tareas/123/transiciones"
            });

        var result = await service.GetAsync(99, 10, "DA", "WF", "req-connector", CancellationToken.None);

        Assert.True(result.success);
        Assert.Equal("WorkflowConnectorSelection", result.data.Mode);
        Assert.Equal("/api/workflow/tareas/123/transiciones", result.data.Workflow?.TransitionsPreviewUri);
        Assert.Null(result.data.NextAction);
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
            .Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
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
            .Setup(r => r.GetAsync(99, "DA", It.IsAny<CancellationToken>()))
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
