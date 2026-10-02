using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTaskNotificationDispatcherTests
{
    [Fact]
    public async Task DispatchAsync_GroupDestination_SendsTheExactActiveMemberCollection()
    {
        var projection = Projection() with
        {
            DestinationType = WorkflowTaskNotificationDestinationType.Group,
            WorkflowUserId = null,
            WorkflowGroupId = 81,
            DestinationName = "Equipo de revisión"
        };
        var context = new Mock<IWorkflowTaskNotificationContextRepository>(MockBehavior.Strict);
        context.Setup(value => value.ResolveAsync(
                It.IsAny<TrustedWorkflowTaskNotificationReference>(),
                "WF",
                CancellationToken.None))
            .ReturnsAsync(new WorkflowTaskNotificationProjectionResult(
                WorkflowTaskNotificationProjectionStatus.Ready,
                projection));
        var recipients =
            new Mock<IWorkflowTaskNotificationRecipientRepository>(MockBehavior.Strict);
        recipients.Setup(value => value.ResolveGroupAsync(81, "WF", CancellationToken.None))
            .ReturnsAsync(
            [
                new WorkflowTaskNotificationRecipient(72, "member.one@example.com", "Integrante Uno"),
                new WorkflowTaskNotificationRecipient(73, "member.two@example.com", "Integrante Dos")
            ]);
        var email = new Mock<IServiceDespachoCorreo>(MockBehavior.Strict);
        email.Setup(value => value.SolicitarEnvioAsync(
                It.Is<SolicitudEnvioCorreoDto>(request =>
                    request.To.Count == 2
                    && request.To[0].Email == "member.one@example.com"
                    && request.To[0].Name == "Integrante Uno"
                    && request.To[1].Email == "member.two@example.com"
                    && request.To[1].Name == "Integrante Dos"),
                "WF",
                10,
                CancellationToken.None))
            .ReturnsAsync(Response(success: true));
        var dispatcher = new WorkflowTaskNotificationDispatcher(
            context.Object,
            recipients.Object,
            new WorkflowTaskNotificationMessageComposer(),
            new WorkflowTaskEmailDispatchRequestFactory(),
            email.Object);

        var result = await dispatcher.DispatchAsync(
            new TrustedWorkflowTaskNotificationReference(100, 205, true),
            "WF",
            10,
            CancellationToken.None);

        Assert.Equal(WorkflowTaskNotificationStatus.Accepted, result.Status);
        context.VerifyAll();
        recipients.VerifyAll();
        email.VerifyAll();
    }

    [Fact]
    public async Task DispatchAsync_Accepted_ReturnsDurableIdentifiers()
    {
        var response = Response(success: true);

        var result = await DispatchAsync(response);

        Assert.Equal(WorkflowTaskNotificationStatus.Accepted, result.Status);
        Assert.Null(result.WarningCode);
        Assert.Equal(81, result.EmailOutboxId);
        Assert.Equal("message-81", result.MessageId);
        Assert.Equal("correlation-205", result.CorrelationId);
        Assert.Equal("AZURE_ACS", result.Provider);
        Assert.Equal("NORMAL", result.DispatchType);
        Assert.Equal("EN_COLA", result.DispatchState);
        Assert.False(result.WasIdempotent);
    }

    [Fact]
    public async Task DispatchAsync_PartialSuccess_ReturnsWarningAndIdentifiers()
    {
        var response = Response(success: true);
        response.meta = new AppMeta { Status = "partial_success" };

        var result = await DispatchAsync(response);

        Assert.Equal(WorkflowTaskNotificationStatus.Warning, result.Status);
        Assert.Equal("EMAIL_PARTIAL_SUCCESS", result.WarningCode);
        Assert.Equal(81, result.EmailOutboxId);
        Assert.Equal("message-81", result.MessageId);
        Assert.False(result.WasIdempotent);
    }

    [Fact]
    public async Task DispatchAsync_RejectedBeforePersistence_ReturnsSanitizedWarning()
    {
        var response = new AppResponses<RespuestaEnvioCorreoDto>
        {
            success = false,
            errors =
            [
                new AppError { Code = "EMAIL_SENDER_NOT_FOUND", Message = "rejected" }
            ]
        };

        var result = await DispatchAsync(response);

        Assert.Equal(WorkflowTaskNotificationStatus.Warning, result.Status);
        Assert.Equal("EMAIL_SENDER_NOT_FOUND", result.WarningCode);
        Assert.Null(result.EmailOutboxId);
        Assert.Null(result.MessageId);
    }

    [Fact]
    public async Task DispatchAsync_PersistedButPublicationUnknown_PreservesRecoveryIdentity()
    {
        var response = Response(success: false);
        response.meta = new AppMeta
        {
            Status = "ERROR",
            Metadata = new() { ["persisted"] = true, ["recoveryRequired"] = true }
        };
        response.errors =
        [
            new AppError { Code = "EMAIL_QUEUE_PUBLISH_ERROR", Message = "unknown" }
        ];

        var result = await DispatchAsync(response);

        Assert.Equal(WorkflowTaskNotificationStatus.Warning, result.Status);
        Assert.Equal("EMAIL_QUEUE_PUBLISH_ERROR", result.WarningCode);
        Assert.Equal(81, result.EmailOutboxId);
        Assert.Equal("message-81", result.MessageId);
        Assert.Equal("correlation-205", result.CorrelationId);
        Assert.False(result.WasIdempotent);
    }

    private static async Task<WorkflowTaskNotificationResult> DispatchAsync(
        AppResponses<RespuestaEnvioCorreoDto> response)
    {
        var context = new Mock<IWorkflowTaskNotificationContextRepository>(MockBehavior.Strict);
        context.Setup(value => value.ResolveAsync(
                It.IsAny<TrustedWorkflowTaskNotificationReference>(),
                "WF",
                CancellationToken.None))
            .ReturnsAsync(new WorkflowTaskNotificationProjectionResult(
                WorkflowTaskNotificationProjectionStatus.Ready,
                Projection()));
        var recipients =
            new Mock<IWorkflowTaskNotificationRecipientRepository>(MockBehavior.Strict);
        recipients.Setup(value => value.ResolveIndividualAsync(
                71,
                "WF",
                CancellationToken.None))
            .ReturnsAsync([new WorkflowTaskNotificationRecipient(
                71,
                "recipient@example.com",
                "Destinatario")]);
        var email = new Mock<IServiceDespachoCorreo>(MockBehavior.Strict);
        email.Setup(value => value.SolicitarEnvioAsync(
                It.Is<SolicitudEnvioCorreoDto>(request =>
                    request.CodigoProceso == "NOTIFICACION_TAREA_WORKFLOW"
                    && request.IdEntidadNegocio == "100"
                    && request.ReferenciaFuncional == "workflow_tarea:100:estado:205"
                    && request.To.Count == 1
                    && request.To[0].Email == "recipient@example.com"
                    && request.To[0].Name == "Destinatario"),
                "WF",
                10,
                CancellationToken.None))
            .ReturnsAsync(response);
        var dispatcher = new WorkflowTaskNotificationDispatcher(
            context.Object,
            recipients.Object,
            new WorkflowTaskNotificationMessageComposer(),
            new WorkflowTaskEmailDispatchRequestFactory(),
            email.Object);

        var result = await dispatcher.DispatchAsync(
            new TrustedWorkflowTaskNotificationReference(100, 205, true),
            "WF",
            10,
            CancellationToken.None);

        context.VerifyAll();
        recipients.VerifyAll();
        email.VerifyAll();
        return result;
    }

    private static AppResponses<RespuestaEnvioCorreoDto> Response(bool success) => new()
    {
        success = success,
        data = new RespuestaEnvioCorreoDto
        {
            IdEmailOutbox = 81,
            MessageId = "message-81",
            CorrelationId = "correlation-205",
            CodigoProceso = "NOTIFICACION_TAREA_WORKFLOW",
            EntidadNegocio = "workflow_tarea",
            IdEntidadNegocio = "100",
            ProveedorEnvio = "AZURE_ACS",
            TipoEnvio = "NORMAL",
            EstadoEnvio = "EN_COLA",
            FueIdempotente = false
        }
    };

    private static WorkflowTaskNotificationProjection Projection() => new(
        TaskId: 100,
        CreatedStateId: 205,
        RouteId: 22,
        ActivityId: 44,
        Radicado: "2026-100",
        Tramite: "Solicitud",
        Beneficiary: "Ciudadano",
        DestinationType: WorkflowTaskNotificationDestinationType.Individual,
        WorkflowUserId: 71,
        WorkflowGroupId: null,
        EmailEnabled: true);
}
