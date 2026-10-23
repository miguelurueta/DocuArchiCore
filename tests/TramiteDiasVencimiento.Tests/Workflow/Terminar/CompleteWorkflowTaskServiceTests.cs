using System.Data;
using AutoMapper;
using DocuArchi.Api.Controllers.Workflow.Terminar;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Mapping;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Terminar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed partial class CompleteWorkflowTaskServiceTests
{
    [Theory]
    [InlineData(WorkflowTerminationPreparationStatus.ConcurrencyConflict, CompleteWorkflowTaskServiceStatus.ConcurrencyConflict)]
    [InlineData(WorkflowTerminationPreparationStatus.ConfigurationIncomplete, CompleteWorkflowTaskServiceStatus.ConfigurationIncomplete)]
    [InlineData(WorkflowTerminationPreparationStatus.ConnectorUnavailable, CompleteWorkflowTaskServiceStatus.ConnectorUnavailable)]
    [InlineData(WorkflowTerminationPreparationStatus.AccessDenied, CompleteWorkflowTaskServiceStatus.AccessDenied)]
    [InlineData(WorkflowTerminationPreparationStatus.UnexpectedFailure, CompleteWorkflowTaskServiceStatus.UnexpectedFailure)]
    public async Task CanonicalPreparationFailurePropagatesWithoutTransitionWrites(
        WorkflowTerminationPreparationStatus preparationStatus, CompleteWorkflowTaskServiceStatus expected)
    {
        var harness = CreateReadyHarness(status: preparationStatus);
        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);
        Assert.Equal(expected, result.Status);
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
        harness.Radicacion.VerifyNoOtherCalls();
        harness.Audit.VerifyNoOtherCalls();
        harness.Outbox.VerifyNoOtherCalls();
        harness.Connectors.VerifyNoOtherCalls();
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CompleteAsync_DryRunFromControllerToEmailBoundary_BuildsRequestAfterCommitWithoutSending()
    {
        var committed = false;
        SolicitudEnvioCorreoDto? capturedRequest = null;
        var context = new Mock<IWorkflowTaskNotificationContextRepository>(MockBehavior.Strict);
        context.Setup(value => value.ResolveAsync(
                It.Is<TrustedWorkflowTaskNotificationReference>(reference =>
                    reference.TaskId == 501
                    && reference.CreatedStateId == 779
                    && reference.EmailEnabled),
                "WF",
                CancellationToken.None))
            .ReturnsAsync(new WorkflowTaskNotificationProjectionResult(
                WorkflowTaskNotificationProjectionStatus.Ready,
                new WorkflowTaskNotificationProjection(
                    501,
                    779,
                    22,
                    44,
                    "2026-000501",
                    "Revisión documental",
                    "Ciudadano de prueba",
                    WorkflowTaskNotificationDestinationType.Individual,
                    72,
                    null,
                    true)));
        var recipients = new Mock<IWorkflowTaskNotificationRecipientRepository>(MockBehavior.Strict);
        recipients.Setup(value => value.ResolveIndividualAsync(72, "WF", CancellationToken.None))
            .ReturnsAsync([
                new WorkflowTaskNotificationRecipient(
                    72,
                    "destinatario.controlado@example.test",
                    "Destinatario controlado")
            ]);
        var email = new Mock<IServiceDespachoCorreo>(MockBehavior.Strict);
        email.Setup(value => value.SolicitarEnvioAsync(
                It.IsAny<SolicitudEnvioCorreoDto>(),
                "WF",
                10,
                CancellationToken.None))
            .Callback<SolicitudEnvioCorreoDto, string, int, CancellationToken>(
                (request, _, _, _) =>
                {
                    Assert.True(committed, "La solicitud debe construirse después del commit Workflow.");
                    capturedRequest = request;
                })
            .ReturnsAsync(new AppResponses<RespuestaEnvioCorreoDto>
            {
                success = true,
                data = new RespuestaEnvioCorreoDto
                {
                    IdEmailOutbox = 0,
                    MessageId = "dry-run-message-779",
                    CorrelationId = "workflow-task:501:state:779",
                    CodigoProceso = "NOTIFICACION_TAREA_WORKFLOW",
                    EntidadNegocio = "workflow_tarea",
                    IdEntidadNegocio = "501",
                    NumeroRadicado = "2026-000501",
                    ReferenciaFuncional = "workflow_tarea:501:estado:779",
                    ProveedorEnvio = "DRY_RUN",
                    TipoEnvio = "NORMAL",
                    EstadoEnvio = "CAPTURED",
                    FueIdempotente = false
                }
            });
        var dispatcher = new WorkflowTaskNotificationDispatcher(
            context.Object,
            recipients.Object,
            new WorkflowTaskNotificationMessageComposer(),
            new WorkflowTaskEmailDispatchRequestFactory(),
            email.Object);
        var harness = CreateReadyHarness(
            preparationOverride: CreateFinalPreparation(emailNotificationEnabled: true),
            notificationDispatcherOverride: dispatcher);
        ConfigureSuccessfulFinalTransaction(harness);
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Callback(() => committed = true)
            .Returns(Task.CompletedTask);

        var claims = new Mock<IClaimValidationService>(MockBehavior.Strict);
        claims.Setup(value => value.ValidateClaim<string>("IdUsuarioWorkflow"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "71" });
        claims.Setup(value => value.ValidateClaim<string>("emp"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "10" });
        var mapper = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        var controller = new WorkflowTaskTerminationsController(
            claims.Object,
            mapper,
            harness.Service,
            NullLogger<WorkflowTaskTerminationsController>.Instance)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        var action = await controller.CompleteAsync(
            501,
            new CompleteWorkflowTaskRequestDto(901, 44),
            "scrum-380-dry-run",
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var response = Assert.IsType<AppResponses<CompleteWorkflowTaskResponseDto>>(ok.Value);
        Assert.True(response.success);
        Assert.Equal("completed", response.meta?.Status);
        Assert.Equal(501, response.data.IdTareaCerrada);
        Assert.Null(response.data.IdTareaSucesora);
        Assert.Equal(779, response.data.IdEstadoCreado);
        Assert.Equal("Final", response.data.Tipo);
        Assert.Equal("Aceptada", response.data.Notificacion?.Estado);
        Assert.Equal("dry-run-message-779", response.data.Notificacion?.MessageId);

        var request = Assert.IsType<SolicitudEnvioCorreoDto>(capturedRequest);
        Assert.Equal("NOTIFICACION_TAREA_WORKFLOW", request.CodigoProceso);
        Assert.Equal("workflow_tarea", request.EntidadNegocio);
        Assert.Equal("501", request.IdEntidadNegocio);
        Assert.Equal("2026-000501", request.NumeroRadicado);
        Assert.Equal("workflow_tarea:501:estado:779", request.ReferenciaFuncional);
        Assert.Equal("workflow-task:501:state:779", request.CorrelationId);
        Assert.Equal("workflow-task-email:v1:501:state:779", request.IdempotencyKey);
        Assert.Null(request.FromEmail);
        Assert.Null(request.FromName);
        Assert.Null(request.ProveedorEnvio);
        Assert.Null(request.TipoEnvio);
        Assert.False(request.RequiereCertificado);
        var recipient = Assert.Single(request.To);
        Assert.Equal("destinatario.controlado@example.test", recipient.Email);
        Assert.Equal("Destinatario controlado", recipient.Name);
        Assert.Contains("2026-000501", request.Subject, StringComparison.Ordinal);
        Assert.Contains(
            "Revisión documental",
            System.Net.WebUtility.HtmlDecode(request.HtmlBody),
            StringComparison.Ordinal);
        Assert.DoesNotContain("<script", request.HtmlBody, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Ciudadano de prueba", request.TextBody, StringComparison.Ordinal);

        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        context.VerifyAll();
        recipients.VerifyAll();
        email.VerifyAll();
        claims.VerifyAll();
    }

    [Fact]
    public async Task CompleteAsync_CommitsOneValidatedNormalTransition()
    {
        var harness = CreateReadyHarness();
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 41, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, CreateActiveTask()));
        harness.Tasks.Setup(value => value.CloseAsync(It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowTaskCloseResolution.Closed);
        harness.Successor.Setup(value => value.CreateAsync(It.IsAny<long>(), It.IsAny<TrustedWorkflowSuccessorInstruction>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(777);
        harness.Radicacion.Setup(value => value.UpdateIfRequiredAsync(It.IsAny<WorkflowAtomicTopology>(), It.IsAny<TrustedRadicacionStateTransition>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowRadicacionUpdateResolution.NotRequired);
        harness.Audit.Setup(value => value.CreateAsync(It.IsAny<TrustedWorkflowTerminationAudit>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(111);
        harness.Idempotency.Setup(value => value.CompleteAsync(
                It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(), 901,
                It.Is<CompleteWorkflowTaskResult>(result => result.SuccessorTaskId == 777 && result.AuditLogId == 111),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Completed, result.Status);
        Assert.Equal(777, result.Result!.SuccessorTaskId);
        harness.Outbox.Verify(value => value.PersistAsync(
            It.Is<IReadOnlyList<WorkflowOutboxIntent>>(intents => intents.Count == 0),
            It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Once);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CompleteAsync_CommitsFinalStateOnTheSameTaskWithoutSuccessorTask()
    {
        var harness = CreateReadyHarness(
            preparationOverride: CreateFinalPreparation(emailNotificationEnabled: true));
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.Is<WorkflowIdempotencyKey>(key => key.Operation == WorkflowTransitionOperation.Final),
                It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 42, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, CreateActiveTask()));
        harness.Tasks.Setup(value => value.CloseAsync(It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowTaskCloseResolution.Closed);
        harness.Successor.Setup(value => value.CreateStateAsync(
                501,
                It.Is<TrustedWorkflowStateInstruction>(instruction =>
                    instruction.Operation == WorkflowTransitionOperation.Final
                    && instruction.RouteId == 22
                    && instruction.ActivityId == 44),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(779);
        harness.Radicacion.Setup(value => value.UpdateIfRequiredAsync(It.IsAny<WorkflowAtomicTopology>(), It.IsAny<TrustedRadicacionStateTransition>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowRadicacionUpdateResolution.NotRequired);
        harness.Audit.Setup(value => value.CreateAsync(
                It.Is<TrustedWorkflowTerminationAudit>(audit =>
                    audit.Operation == WorkflowTransitionOperation.Final
                    && audit.WorkflowTaskId == 501
                    && audit.SuccessorTaskId == null
                    && audit.CreatedStateId == 779),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(113);
        harness.Idempotency.Setup(value => value.CompleteAsync(
                It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(), 901,
                It.Is<CompleteWorkflowTaskResult>(result =>
                    result.Operation == WorkflowTransitionOperation.Final
                    && result.ClosedTaskId == 501
                    && result.SuccessorTaskId == null
                    && result.CreatedStateId == 779
                    && result.AuditLogId == 113),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        harness.NotificationDispatcher.Setup(value => value.DispatchAsync(
                It.Is<TrustedWorkflowTaskNotificationReference>(reference =>
                    reference.TaskId == 501
                    && reference.CreatedStateId == 779
                    && reference.EmailEnabled),
                "WF",
                10,
                CancellationToken.None))
            .ReturnsAsync(new WorkflowTaskNotificationResult(
                WorkflowTaskNotificationStatus.Accepted,
                EmailOutboxId: 81,
                MessageId: "message-81"));

        var result = await harness.Service.CompleteAsync(
            CreateCommand() with { CompanyId = 10, RequestId = "http.428.notification" },
            CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Completed, result.Status);
        Assert.Equal(WorkflowTransitionOperation.Final, result.Result!.Operation);
        Assert.Equal(501, result.Result.ClosedTaskId);
        Assert.Null(result.Result.SuccessorTaskId);
        Assert.Equal(779, result.Result.CreatedStateId);
        Assert.Equal(
            WorkflowTaskNotificationStatus.Accepted,
            result.Result.Notification.Status);
        Assert.Equal(81, result.Result.Notification.EmailOutboxId);
        harness.Successor.Verify(value => value.CreateAsync(
            It.IsAny<long>(), It.IsAny<TrustedWorkflowSuccessorInstruction>(),
            It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()), Times.Never);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        harness.NotificationDispatcher.VerifyAll();
    }

    [Fact]
    public async Task CompleteAsync_ReplaysCommittedFinalWhenTaskIsNoLongerActive()
    {
        var canonical = CompleteWorkflowTaskResult.Final(
            501, 779, false, WorkflowTransitionConsistencyMode.AtomicRequired, 113);
        var harness = CreateReadyHarness(status: WorkflowTerminationPreparationStatus.TaskNotFoundOrInactive);
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReplayAsync(
                It.Is<WorkflowIdempotencyKey>(key => key.Operation == WorkflowTransitionOperation.Normal),
                It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, null, null));
        harness.Idempotency.Setup(value => value.ReplayAsync(
                It.Is<WorkflowIdempotencyKey>(key => key.Operation == WorkflowTransitionOperation.Final),
                It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Replay, 42, canonical));

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Replayed, result.Status);
        Assert.Equal(WorkflowTransitionOperation.Final, result.Result!.Operation);
        Assert.Null(result.Result.SuccessorTaskId);
        Assert.Equal(779, result.Result.CreatedStateId);
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
        harness.Audit.VerifyNoOtherCalls();
        harness.Outbox.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_ReplaysManagedResultBeforeExpiredPreviewIsValidated()
    {
        var canonical = new CompleteWorkflowTaskResult(
            501, 779, true, WorkflowTransitionConsistencyMode.AtomicRequired, 113);
        var harness = CreateReadyHarness(
            status: WorkflowTerminationPreparationStatus.PreviewTokenInvalid,
            replayWorkflowAlias: "WF");
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReplayAsync(
                It.Is<WorkflowIdempotencyKey>(key =>
                    key.Operation == WorkflowTransitionOperation.Normal),
                It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(
                WorkflowIdempotencyResolution.Replay, 42, canonical));

        var result = await harness.Service.CompleteAsync(
            CreateManagedCommand() with { ManagedDestinationPreviewToken = "expired-preview" },
            CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Replayed, result.Status);
        Assert.Equal(779, result.Result!.SuccessorTaskId);
        Assert.True(result.Result.RadicacionUpdated);
        harness.Preparation.VerifyNoOtherCalls();
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_CommittedReplayWithDifferentPayloadConflictsBeforePreviewValidation()
    {
        var harness = CreateReadyHarness(
            status: WorkflowTerminationPreparationStatus.PreviewTokenInvalid,
            replayWorkflowAlias: "WF");
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReplayAsync(
                It.Is<WorkflowIdempotencyKey>(key =>
                    key.Operation == WorkflowTransitionOperation.Normal),
                It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(
                WorkflowIdempotencyResolution.Conflict, 42, null));

        var result = await harness.Service.CompleteAsync(
            CreateManagedCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.IdempotencyConflict, result.Status);
        harness.Preparation.VerifyNoOtherCalls();
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_ReplayWithPendingEmail_UsesCommittedTaskAndStateIdentity()
    {
        var canonical = CompleteWorkflowTaskResult.Final(
            501, 779, false, WorkflowTransitionConsistencyMode.AtomicRequired, 113) with
        {
            Notification = new WorkflowTaskNotificationResult(
                WorkflowTaskNotificationStatus.Warning,
                "EMAIL_NOTIFICATION_PENDING")
        };
        var harness = CreateReadyHarness(
            status: WorkflowTerminationPreparationStatus.TaskNotFoundOrInactive);
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReplayAsync(
                It.Is<WorkflowIdempotencyKey>(key =>
                    key.Operation == WorkflowTransitionOperation.Normal),
                It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(
                WorkflowIdempotencyResolution.Proceed, null, null));
        harness.Idempotency.Setup(value => value.ReplayAsync(
                It.Is<WorkflowIdempotencyKey>(key =>
                    key.Operation == WorkflowTransitionOperation.Final),
                It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(
                WorkflowIdempotencyResolution.Replay, 42, canonical));
        harness.NotificationDispatcher.Setup(value => value.DispatchAsync(
                It.Is<TrustedWorkflowTaskNotificationReference>(reference =>
                    reference.TaskId == 501
                    && reference.CreatedStateId == 779
                    && reference.EmailEnabled),
                "WF",
                10,
                CancellationToken.None))
            .ReturnsAsync(new WorkflowTaskNotificationResult(
                WorkflowTaskNotificationStatus.Accepted,
                EmailOutboxId: 81,
                MessageId: "message-81",
                CorrelationId: "workflow-task:501:state:779",
                WasIdempotent: true));

        var result = await harness.Service.CompleteAsync(
            CreateCommand() with { CompanyId = 10 },
            CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Replayed, result.Status);
        Assert.Equal(WorkflowTaskNotificationStatus.Accepted, result.Result!.Notification.Status);
        Assert.Equal(81, result.Result.Notification.EmailOutboxId);
        Assert.Equal("message-81", result.Result.Notification.MessageId);
        Assert.Equal("workflow-task:501:state:779", result.Result.Notification.CorrelationId);
        Assert.True(result.Result.Notification.WasIdempotent);
        harness.NotificationDispatcher.VerifyAll();
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_FinalIdempotencyConflict_DoesNotTouchTaskOrCreateState()
    {
        var harness = CreateReadyHarness(preparationOverride: CreateFinalPreparation());
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.Is<WorkflowIdempotencyKey>(key => key.Operation == WorkflowTransitionOperation.Final),
                It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Conflict, 42, null));

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.IdempotencyConflict, result.Status);
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
        harness.Radicacion.VerifyNoOtherCalls();
        harness.Audit.VerifyNoOtherCalls();
        harness.Outbox.VerifyNoOtherCalls();
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CompleteAsync_RollsBackFinalWhenAuditFailsAfterStateCreation()
    {
        var harness = CreateReadyHarness(
            preparationOverride: CreateFinalPreparation(emailNotificationEnabled: true));
        harness.Session.Setup(value => value.RollbackAsync(CancellationToken.None)).Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 42, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, CreateActiveTask()));
        harness.Tasks.Setup(value => value.CloseAsync(It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowTaskCloseResolution.Closed);
        harness.Successor.Setup(value => value.CreateStateAsync(
                501, It.IsAny<TrustedWorkflowStateInstruction>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(779);
        harness.Radicacion.Setup(value => value.UpdateIfRequiredAsync(
                It.IsAny<WorkflowAtomicTopology>(), It.IsAny<TrustedRadicacionStateTransition>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowRadicacionUpdateResolution.NotRequired);
        harness.Audit.Setup(value => value.CreateAsync(
                It.IsAny<TrustedWorkflowTerminationAudit>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("induced audit failure"));

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.UnexpectedFailure, result.Status);
        harness.Session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        harness.Outbox.VerifyNoOtherCalls();
        harness.Idempotency.Verify(value => value.CompleteAsync(
            It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(), It.IsAny<long>(),
            It.IsAny<CompleteWorkflowTaskResult>(), It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Never);
        harness.NotificationDispatcher.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_EmailEnabled_DispatchesOnlyAfterCommit()
    {
        var committed = false;
        var harness = CreateReadyHarness(
            preparationOverride: CreateFinalPreparation(emailNotificationEnabled: true));
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Callback(() => committed = true)
            .Returns(Task.CompletedTask);
        ConfigureSuccessfulFinalTransaction(harness);
        harness.NotificationDispatcher.Setup(value => value.DispatchAsync(
                It.Is<TrustedWorkflowTaskNotificationReference>(reference =>
                    reference.TaskId == 501
                    && reference.CreatedStateId == 779
                    && reference.EmailEnabled),
                "WF",
                10,
                CancellationToken.None))
            .Callback(() => Assert.True(committed))
            .ReturnsAsync(new WorkflowTaskNotificationResult(
                WorkflowTaskNotificationStatus.Accepted,
                EmailOutboxId: 81,
                MessageId: "message-81"));

        var result = await harness.Service.CompleteAsync(
            CreateCommand() with { CompanyId = 10 },
            CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Completed, result.Status);
        Assert.Equal(779, result.Result!.CreatedStateId);
        Assert.Equal(WorkflowTaskNotificationStatus.Accepted, result.Result.Notification.Status);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        harness.NotificationDispatcher.VerifyAll();
    }

    [Fact]
    public async Task CompleteAsync_NotificationException_LogsOnlySanitizedOperationalFields()
    {
        var harness = CreateReadyHarness(
            preparationOverride: CreateFinalPreparation(emailNotificationEnabled: true));
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        ConfigureSuccessfulFinalTransaction(harness);
        harness.NotificationDispatcher.Setup(value => value.DispatchAsync(
                It.IsAny<TrustedWorkflowTaskNotificationReference>(),
                "WF",
                10,
                CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException(
                "recipient@example.com <html>secret-body</html>"));

        var result = await harness.Service.CompleteAsync(
            CreateCommand() with { CompanyId = 10 },
            CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Completed, result.Status);
        Assert.Equal(
            "EMAIL_NOTIFICATION_ERROR",
            result.Result!.Notification.WarningCode);
        var logs = string.Join(
            Environment.NewLine,
            harness.Logger.Invocations
                .Where(invocation => invocation.Method.Name == nameof(ILogger.Log))
                .Select(invocation => invocation.Arguments[2]?.ToString()));
        Assert.DoesNotContain("requestId=test-key", logs, StringComparison.Ordinal);
        Assert.Contains("requestId=", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("test-key", logs, StringComparison.Ordinal);
        Assert.Contains("taskId=501", logs, StringComparison.Ordinal);
        Assert.Contains("createdStateId=779", logs, StringComparison.Ordinal);
        Assert.Contains("code=EMAIL_NOTIFICATION_ERROR", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("recipient@example.com", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("secret-body", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("<html>", logs, StringComparison.Ordinal);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        harness.Session.Verify(value => value.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CompleteAsync_NotificationRejected_PreservesCommittedTransitionAndWarning()
    {
        var harness = CreateReadyHarness(
            preparationOverride: CreateFinalPreparation(emailNotificationEnabled: true));
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        ConfigureSuccessfulFinalTransaction(harness);
        harness.NotificationDispatcher.Setup(value => value.DispatchAsync(
                It.Is<TrustedWorkflowTaskNotificationReference>(reference =>
                    reference.TaskId == 501
                    && reference.CreatedStateId == 779
                    && reference.EmailEnabled),
                "WF",
                10,
                CancellationToken.None))
            .ReturnsAsync(new WorkflowTaskNotificationResult(
                WorkflowTaskNotificationStatus.Warning,
                WarningCode: "EMAIL_SENDER_NOT_FOUND"));

        var result = await harness.Service.CompleteAsync(
            CreateCommand() with { CompanyId = 10 },
            CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Completed, result.Status);
        Assert.Equal(779, result.Result!.CreatedStateId);
        Assert.Equal(WorkflowTaskNotificationStatus.Warning, result.Result.Notification.Status);
        Assert.Equal("EMAIL_SENDER_NOT_FOUND", result.Result.Notification.WarningCode);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        harness.Session.Verify(value => value.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
        harness.NotificationDispatcher.VerifyAll();
    }

    [Fact]
    public async Task CompleteAsync_ProviderConcurrencyFailure_ReturnsControlledConflictAndRollsBack()
    {
        var harness = CreateReadyHarness(preparationOverride: CreateFinalPreparation());
        harness.Session.Setup(value => value.RollbackAsync(CancellationToken.None)).Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 42, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(
                501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new WorkflowTransitionConcurrencyException(
                new InvalidOperationException("provider detail")));

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.ConcurrencyConflict, result.Status);
        harness.Session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        harness.Successor.VerifyNoOtherCalls();
        harness.Audit.VerifyNoOtherCalls();
        harness.Outbox.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(FinalFailureStage.IdempotencyReserve)]
    [InlineData(FinalFailureStage.TaskLock)]
    [InlineData(FinalFailureStage.TaskClose)]
    [InlineData(FinalFailureStage.StateCreate)]
    [InlineData(FinalFailureStage.Radicacion)]
    [InlineData(FinalFailureStage.Audit)]
    [InlineData(FinalFailureStage.Outbox)]
    [InlineData(FinalFailureStage.IdempotencyComplete)]
    public async Task CompleteAsync_FinalFailureAtEachAtomicStage_RollsBackWithoutCommit(
        FinalFailureStage failureStage)
    {
        var harness = CreateReadyHarness(preparationOverride: CreateFinalPreparation());
        harness.Session.Setup(value => value.RollbackAsync(CancellationToken.None)).Returns(Task.CompletedTask);
        ConfigureSuccessfulFinalTransaction(harness);

        switch (failureStage)
        {
            case FinalFailureStage.IdempotencyReserve:
                harness.Idempotency.Setup(value => value.ReserveAsync(
                        It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(),
                        It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new InvalidOperationException("induced reserve failure"));
                break;
            case FinalFailureStage.TaskLock:
                harness.Tasks.Setup(value => value.LockActiveAsync(
                        501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.TokenConflict, null));
                break;
            case FinalFailureStage.TaskClose:
                harness.Tasks.Setup(value => value.CloseAsync(
                        It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(WorkflowTaskCloseResolution.ConcurrencyConflict);
                break;
            case FinalFailureStage.StateCreate:
                harness.Successor.Setup(value => value.CreateStateAsync(
                        501, It.IsAny<TrustedWorkflowStateInstruction>(),
                        It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new InvalidOperationException("induced state failure"));
                break;
            case FinalFailureStage.Radicacion:
                harness.Radicacion.Setup(value => value.UpdateIfRequiredAsync(
                        It.IsAny<WorkflowAtomicTopology>(), It.IsAny<TrustedRadicacionStateTransition>(),
                        It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new InvalidOperationException("induced DA failure"));
                break;
            case FinalFailureStage.Audit:
                harness.Audit.Setup(value => value.CreateAsync(
                        It.IsAny<TrustedWorkflowTerminationAudit>(),
                        It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new InvalidOperationException("induced audit failure"));
                break;
            case FinalFailureStage.Outbox:
                harness.Outbox.Setup(value => value.PersistAsync(
                        It.IsAny<IReadOnlyList<WorkflowOutboxIntent>>(),
                        It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new InvalidOperationException("induced outbox failure"));
                break;
            case FinalFailureStage.IdempotencyComplete:
                harness.Idempotency.Setup(value => value.CompleteAsync(
                        It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(),
                        It.IsAny<long>(), It.IsAny<CompleteWorkflowTaskResult>(),
                        It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new InvalidOperationException("induced completion failure"));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(failureStage));
        }

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Contains(result.Status,
            new[] { CompleteWorkflowTaskServiceStatus.UnexpectedFailure, CompleteWorkflowTaskServiceStatus.ConcurrencyConflict });
        harness.Session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CompleteAsync_FinalVetoOccursBeforeOpeningTransaction()
    {
        var harness = CreateReadyHarness(
            preparationOverride: CreateFinalPreparation(),
            beforeResult: BeforeTransitionResult.Veto(new WorkflowEventViolation(
                "WORKFLOW_BEFORE_FINALIZATION_VETOED",
                "La finalización fue rechazada por una regla configurada.")));

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.RuleValidationFailed, result.Status);
        Assert.Contains(result.RuleViolations,
            violation => violation.Code == "WORKFLOW_BEFORE_FINALIZATION_VETOED");
        harness.SessionFactory.Verify(value => value.OpenAsync(
            It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        harness.Idempotency.VerifyNoOtherCalls();
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
        harness.Audit.VerifyNoOtherCalls();
        harness.Outbox.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_UsesFlowWorkflowUserAsEffectiveLockedOwner()
    {
        var harness = CreateReadyHarness(
            connectors: [CreateFlowConnector()],
            preparationOverride: CreateFlowPreparation());
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 41, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(
                WorkflowTaskLockResolution.Acquired,
                CreateActiveTask() with { ActivityId = 92, WorkflowUserId = 0, FlowId = 20, FlowActivityId = 39, FlowWorkflowUserId = 71 }));
        harness.Tasks.Setup(value => value.CloseAsync(It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowTaskCloseResolution.Closed);
        harness.Successor.Setup(value => value.CreateAsync(It.IsAny<long>(), It.IsAny<TrustedWorkflowSuccessorInstruction>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(778);
        harness.Radicacion.Setup(value => value.UpdateIfRequiredAsync(It.IsAny<WorkflowAtomicTopology>(), It.IsAny<TrustedRadicacionStateTransition>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowRadicacionUpdateResolution.NotRequired);
        harness.Audit.Setup(value => value.CreateAsync(It.IsAny<TrustedWorkflowTerminationAudit>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(112);
        harness.Idempotency.Setup(value => value.CompleteAsync(
                It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(), 901,
                It.Is<CompleteWorkflowTaskResult>(result => result.SuccessorTaskId == 778),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Completed, result.Status);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CompleteAsync_RejectsLockedFlowWhenPersistedUsersContradict()
    {
        var harness = CreateReadyHarness(
            connectors: [CreateFlowConnector()],
            preparationOverride: CreateFlowPreparation());
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 41, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(
                WorkflowTaskLockResolution.Acquired,
                CreateActiveTask() with { ActivityId = 92, WorkflowUserId = 72, FlowId = 20, FlowActivityId = 39, FlowWorkflowUserId = 71 }));
        harness.Session.Setup(value => value.RollbackAsync(CancellationToken.None)).Returns(Task.CompletedTask);

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.AccessDenied, result.Status);
        harness.Successor.VerifyNoOtherCalls();
        harness.Session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task CompleteAsync_RollsBackWhenTheTaskIsNoLongerActive()
    {
        var harness = CreateReadyHarness();
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 41, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.NotFoundOrInactive, null));
        harness.Session.Setup(value => value.RollbackAsync(CancellationToken.None)).Returns(Task.CompletedTask);

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.TaskNotFoundOrInactive, result.Status);
        harness.Successor.VerifyNoOtherCalls();
        harness.Session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task CompleteAsync_RejectsAnUnavailableConnectorBeforeOpeningTheTransaction()
    {
        var harness = CreateReadyHarness(connectors: []);

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.ConnectorUnavailable, result.Status);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        harness.Session.Verify(value => value.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CompleteAsync_RejectsFailedRulesBeforeOpeningTheTransaction()
    {
        var harness = CreateReadyHarness();
        harness.Rules.Setup(value => value.ValidateAsync(
                It.IsAny<ResolvedTransitionConnector>(), It.IsAny<IReadOnlySet<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConnectorRuleValidationResult(
                CreateConnector(), false,
                [new ConnectorRuleViolation("WORKFLOW_RULE_VALIDATION_FAILED", "Regla pendiente.", "response", "Error")],
                [], ["response"]));

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.RuleValidationFailed, result.Status);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CompleteAsync_RejectsBeforeTransitionVetoBeforeOpeningTheTransaction()
    {
        var harness = CreateReadyHarness(
            beforeResult: BeforeTransitionResult.Veto(new WorkflowEventViolation(
                "WORKFLOW_BEFORE_EVENT_VETOED",
                "Validación previa rechazada.")));

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.RuleValidationFailed, result.Status);
        Assert.Contains(result.RuleViolations, violation => violation.Code == "WORKFLOW_BEFORE_EVENT_VETOED");
        harness.SessionFactory.Verify(value => value.OpenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        harness.Idempotency.VerifyNoOtherCalls();
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
        harness.Radicacion.VerifyNoOtherCalls();
        harness.Audit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_PersistsPosteriorOutboxIntentInsideTheOpenTransaction()
    {
        var afterEvent = CatalogEntry();
        var intent = new WorkflowOutboxIntent(
            Guid.Parse("9f590ff0-40c5-4c11-a932-08f328c86998"),
            afterEvent.EventName,
            afterEvent.Version,
            afterEvent.Phase,
            CreateEventContext(),
            afterEvent.HandlerKey,
            """{"transitionId":111}""",
            "TransitionCompleted:1:111:test-key",
            "test-key",
            DateTimeOffset.UtcNow);
        var sequence = new MockSequence();
        var harness = CreateReadyHarness(afterEvents: [afterEvent], posteriorIntents: [intent]);

        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 41, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, CreateActiveTask()));
        harness.Tasks.Setup(value => value.CloseAsync(It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowTaskCloseResolution.Closed);
        harness.Successor.Setup(value => value.CreateAsync(It.IsAny<long>(), It.IsAny<TrustedWorkflowSuccessorInstruction>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(777);
        harness.Radicacion.Setup(value => value.UpdateIfRequiredAsync(It.IsAny<WorkflowAtomicTopology>(), It.IsAny<TrustedRadicacionStateTransition>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowRadicacionUpdateResolution.NotRequired);
        harness.Audit.Setup(value => value.CreateAsync(It.IsAny<TrustedWorkflowTerminationAudit>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(111);
        harness.Outbox.InSequence(sequence)
            .Setup(value => value.PersistAsync(
                It.Is<IReadOnlyList<WorkflowOutboxIntent>>(intents => intents.Count == 1 && intents[0].IdempotencyKey == intent.IdempotencyKey),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        harness.Idempotency.InSequence(sequence)
            .Setup(value => value.CompleteAsync(
                It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(), 901,
                It.Is<CompleteWorkflowTaskResult>(result => result.SuccessorTaskId == 777 && result.AuditLogId == 111),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Completed, result.Status);
        harness.Outbox.Verify(value => value.PersistAsync(
            It.Is<IReadOnlyList<WorkflowOutboxIntent>>(intents => intents.Count == 1),
            It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Once);
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(WorkflowTopologyFailure.UnsupportedEngine)]
    [InlineData(WorkflowTopologyFailure.SchemaContractUnavailable)]
    [InlineData(WorkflowTopologyFailure.DifferentMySqlInstance)]
    public async Task CompleteAsync_RejectsIneligibleTopologyBeforeOpeningTheTransaction(
        WorkflowTopologyFailure failure)
    {
        var harness = CreateReadyHarness(
            topologyResult: new WorkflowTopologyGateResult(false, failure, null));

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.AtomicityUnavailable, result.Status);
        harness.SessionFactory.Verify(value => value.OpenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        harness.Idempotency.VerifyNoOtherCalls();
        harness.Tasks.VerifyNoOtherCalls();
        harness.Successor.VerifyNoOtherCalls();
        harness.Radicacion.VerifyNoOtherCalls();
        harness.Audit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_RejectsDeferredOperationsWithoutResolvingConnectorsOrWriting()
    {
        var harness = CreateReadyHarness(status: WorkflowTerminationPreparationStatus.DeferredOperation);

        var result = await harness.Service.CompleteAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.DeferredOperation, result.Status);
        harness.Connectors.VerifyNoOtherCalls();
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CompleteAsync_ManagedDestination_CommitsWithoutConnectorRulesEventsOrNotification()
    {
        var harness = CreateReadyHarness(
            preparationOverride: CreateManagedPreparation(),
            topologyResult: new WorkflowTopologyGateResult(
                true, WorkflowTopologyFailure.None, CreateManagedTopology()));
        harness.Session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 41, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(
                501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, CreateActiveTask()));
        harness.Tasks.Setup(value => value.CloseAsync(
                It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowTaskCloseResolution.Closed);
        harness.Successor.Setup(value => value.CreateAsync(
                501,
                It.Is<TrustedWorkflowSuccessorInstruction>(value =>
                    value.WorkflowUserId == 81 && value.WorkflowGroupId == null && value.ActivityId == 44),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(777);
        harness.Radicacion.Setup(value => value.UpdateIfRequiredAsync(
                It.IsAny<WorkflowAtomicTopology>(),
                It.Is<TrustedRadicacionStateTransition>(value => value.ExpectedState == 0 && value.TargetState == 2),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowRadicacionUpdateResolution.Updated);
        harness.Audit.Setup(value => value.CreateAsync(
                It.Is<TrustedWorkflowTerminationAudit>(audit =>
                    audit.Source == WorkflowTerminationSource.ManagedDestination
                    && audit.ConnectorId == null),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(111);
        harness.Idempotency.Setup(value => value.CompleteAsync(
                It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(), 901,
                It.IsAny<CompleteWorkflowTaskResult>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await harness.Service.CompleteAsync(CreateManagedCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.Completed, result.Status);
        Assert.Equal(WorkflowTaskNotificationStatus.NotRequested, result.Result!.Notification.Status);
        var logs = string.Join(
            Environment.NewLine,
            harness.Logger.Invocations
                .Where(invocation => invocation.Method.Name == nameof(ILogger.Log))
                .Select(invocation => invocation.Arguments[2]?.ToString()));
        Assert.Contains("stage=ValidateFinal", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("opaque-preview", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("managed-v1", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("SELECT ", logs, StringComparison.OrdinalIgnoreCase);
        harness.Connectors.VerifyNoOtherCalls();
        harness.Rules.VerifyNoOtherCalls();
        harness.EventCatalog.VerifyNoOtherCalls();
        harness.BeforePipeline.VerifyNoOtherCalls();
        harness.OutboxFactory.VerifyNoOtherCalls();
        harness.Outbox.VerifyNoOtherCalls();
        harness.NotificationDispatcher.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("token")]
    [InlineData("owner")]
    [InlineData("route")]
    [InlineData("activity")]
    public async Task CompleteAsync_ManagedDestination_RejectsLockedTaskChangesBeforeSuccessor(
        string changedField)
    {
        var harness = CreateReadyHarness(preparationOverride: CreateManagedPreparation());
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(
                WorkflowIdempotencyResolution.Proceed, 42, null));
        var lockResult = changedField == "token"
            ? new WorkflowTaskLockResult(WorkflowTaskLockResolution.TokenConflict, null)
            : new WorkflowTaskLockResult(
                WorkflowTaskLockResolution.Acquired,
                changedField switch
                {
                    "owner" => CreateActiveTask() with { WorkflowUserId = 72 },
                    "route" => CreateActiveTask() with { RouteId = 23 },
                    "activity" => CreateActiveTask() with { ActivityId = 34 },
                    _ => throw new ArgumentOutOfRangeException(nameof(changedField))
                });
        harness.Tasks.Setup(value => value.LockActiveAsync(
                501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(lockResult);
        harness.Session.Setup(value => value.RollbackAsync(CancellationToken.None))
            .Returns(Task.CompletedTask);

        var result = await harness.Service.CompleteAsync(
            CreateManagedCommand(), CancellationToken.None);

        Assert.Equal(
            changedField == "owner"
                ? CompleteWorkflowTaskServiceStatus.AccessDenied
                : CompleteWorkflowTaskServiceStatus.ConcurrencyConflict,
            result.Status);
        harness.Successor.VerifyNoOtherCalls();
        harness.Radicacion.VerifyNoOtherCalls();
        harness.Audit.VerifyNoOtherCalls();
        harness.Session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task CompleteAsync_InvalidManagedPreview_LogsTypedStageWithoutProtectedContent()
    {
        var harness = CreateReadyHarness(
            status: WorkflowTerminationPreparationStatus.PreviewTokenInvalid);

        var result = await harness.Service.CompleteAsync(
            CreateManagedCommand(), CancellationToken.None);

        Assert.Equal(CompleteWorkflowTaskServiceStatus.PreviewTokenInvalid, result.Status);
        var logs = string.Join(
            Environment.NewLine,
            harness.Logger.Invocations
                .Where(invocation => invocation.Method.Name == nameof(ILogger.Log))
                .Select(invocation => invocation.Arguments[2]?.ToString()));
        Assert.Contains("stage=ValidateFinal", logs, StringComparison.Ordinal);
        Assert.Contains("errorCode=PreviewTokenInvalid", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("opaque-preview", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("managed-v1", logs, StringComparison.Ordinal);
        Assert.DoesNotContain("SELECT ", logs, StringComparison.OrdinalIgnoreCase);
    }

    private static Harness CreateReadyHarness(
        WorkflowTerminationPreparationStatus status = WorkflowTerminationPreparationStatus.Ready,
        IReadOnlyList<ResolvedTransitionConnector>? connectors = null,
        WorkflowTopologyGateResult? topologyResult = null,
        BeforeTransitionResult? beforeResult = null,
        IReadOnlyList<WorkflowEventCatalogEntry>? afterEvents = null,
        IReadOnlyList<WorkflowEventCatalogEntry>? compensableEvents = null,
        IReadOnlyList<WorkflowOutboxIntent>? posteriorIntents = null,
        TrustedWorkflowTerminationPreparation? preparationOverride = null,
        IWorkflowTaskNotificationDispatcher? notificationDispatcherOverride = null,
        string? replayWorkflowAlias = null,
        IWorkflowTerminationPreparationResolver? preparationResolverOverride = null)
    {
        var effectivePreparation = preparationOverride ?? CreatePreparation(status);
        var preparation = new Mock<IWorkflowTerminationPreparationResolver>(MockBehavior.Strict);
        preparation.Setup(value => value.ResolveAsync(It.IsAny<CompleteWorkflowTaskCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(effectivePreparation);
        var connectorResolver = new Mock<ITransitionConnectorResolver>(MockBehavior.Strict);
        if (status == WorkflowTerminationPreparationStatus.Ready)
        {
            connectorResolver.Setup(value => value.ResolveAsync(It.IsAny<TransitionResolutionContext>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(connectors ?? [CreateConnector()]);
        }
        var rules = new Mock<ITransitionRuleValidator>(MockBehavior.Strict);
        if (status == WorkflowTerminationPreparationStatus.Ready
            && (connectors ?? [CreateConnector()]).Count > 0)
        {
            rules.Setup(value => value.ValidateAsync(
                    It.IsAny<ResolvedTransitionConnector>(), It.IsAny<IReadOnlySet<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ConnectorRuleValidationResult(CreateConnector(), true, [], [], []));
        }
        var topology = new Mock<IWorkflowAtomicTopologyGate>(MockBehavior.Strict);
        if (((status == WorkflowTerminationPreparationStatus.Ready
                    || status == WorkflowTerminationPreparationStatus.TaskNotFoundOrInactive)
                && (connectors ?? [CreateConnector()]).Count > 0)
            || !string.IsNullOrWhiteSpace(replayWorkflowAlias))
        {
            topology.Setup(value => value.ResolveAsync(It.IsAny<TrustedWorkflowTopologyRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(topologyResult ?? new WorkflowTopologyGateResult(true, WorkflowTopologyFailure.None, CreateTopology()));
        }
        var idempotency = new Mock<IWorkflowIdempotencyRepository>(MockBehavior.Strict);
        var tasks = new Mock<IWorkflowTaskTransitionRepository>(MockBehavior.Strict);
        var successor = new Mock<IWorkflowSuccessorTaskRepository>(MockBehavior.Strict);
        var radicacion = new Mock<IWorkflowRadicacionTransitionRepository>(MockBehavior.Strict);
        var audit = new Mock<IWorkflowTerminationAuditRepository>(MockBehavior.Strict);
        var eventCatalog = new Mock<IWorkflowEventCatalog>(MockBehavior.Strict);
        var beforePipeline = new Mock<IWorkflowBeforeTransitionPipeline>(MockBehavior.Strict);
        var outboxFactory = new Mock<IWorkflowOutboxIntentFactory>(MockBehavior.Strict);
        var outbox = new Mock<IWorkflowOutboxRepository>(MockBehavior.Strict);
        var notificationDispatcher =
            new Mock<IWorkflowTaskNotificationDispatcher>(MockBehavior.Strict);
        var logger = new Mock<ILogger<CompleteWorkflowTaskService>>();
        var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
        if (!string.IsNullOrWhiteSpace(replayWorkflowAlias))
        {
            currentUser.Setup(value => value.GetClaimValue("defaulaliaswf"))
                .Returns(replayWorkflowAlias);
        }
        var effectiveConnectors = connectors ?? [CreateConnector()];
        var effectiveTopology = topologyResult ?? new WorkflowTopologyGateResult(true, WorkflowTopologyFailure.None, CreateTopology());
        if (status == WorkflowTerminationPreparationStatus.Ready
            && effectiveConnectors.Count > 0
            && effectiveTopology.IsEligible)
        {
            var beforePhase = effectivePreparation.Operation == WorkflowTransitionOperation.Final
                ? WorkflowEventPhase.BeforeFinalization
                : WorkflowEventPhase.BeforeTransition;
            var afterPhase = effectivePreparation.Operation == WorkflowTransitionOperation.Final
                ? WorkflowEventPhase.AfterFinalization
                : WorkflowEventPhase.AfterTransition;
            eventCatalog.Setup(value => value.ResolveAsync(
                    It.IsAny<WorkflowEventContext>(),
                    beforePhase,
                    WorkflowEventCapability.Validation,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(WorkflowEventCatalogResolution.Success([]));
            beforePipeline.Setup(value => value.ValidateAsync(
                    It.IsAny<WorkflowEventContext>(),
                    It.IsAny<IReadOnlyList<WorkflowEventCatalogEntry>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(beforeResult ?? BeforeTransitionResult.Allow());
            eventCatalog.Setup(value => value.ResolveAsync(
                    It.IsAny<WorkflowEventContext>(),
                    afterPhase,
                    WorkflowEventCapability.Integration,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(WorkflowEventCatalogResolution.Success(afterEvents ?? []));
            eventCatalog.Setup(value => value.ResolveAsync(
                    It.IsAny<WorkflowEventContext>(),
                    WorkflowEventPhase.CompensableIntegration,
                    WorkflowEventCapability.Compensation,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(WorkflowEventCatalogResolution.Success(compensableEvents ?? []));
            outboxFactory.Setup(value => value.CreatePosteriorIntents(
                    It.IsAny<WorkflowEventContext>(),
                    It.IsAny<IReadOnlyList<WorkflowEventCatalogEntry>>(),
                    It.IsAny<DateTimeOffset>()))
                .Returns(posteriorIntents ?? []);
            if (posteriorIntents is null || posteriorIntents.Count == 0)
            {
                outbox.Setup(value => value.PersistAsync(
                        It.Is<IReadOnlyList<WorkflowOutboxIntent>>(intents => intents.Count == 0),
                        It.IsAny<WorkflowTransitionScope>(),
                        It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);
            }
        }
        var session = new Mock<IWorkflowMySqlTransactionSession>(MockBehavior.Strict);
        session.SetupGet(value => value.Connection).Returns(new Mock<IDbConnection>().Object);
        session.SetupGet(value => value.Transaction).Returns(new Mock<IDbTransaction>().Object);
        session.Setup(value => value.DisposeAsync()).Returns(ValueTask.CompletedTask);
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);

        var service = new CompleteWorkflowTaskService(
            preparationResolverOverride ?? preparation.Object,
            connectorResolver.Object,
            rules.Object,
            topology.Object,
            new MySqlWorkflowTransitionUnitOfWork(factory.Object),
            idempotency.Object,
            tasks.Object,
            successor.Object,
            radicacion.Object,
            audit.Object,
            eventCatalog.Object,
            beforePipeline.Object,
            outboxFactory.Object,
            outbox.Object,
            logger.Object,
            notificationDispatcher: notificationDispatcherOverride ?? notificationDispatcher.Object,
            currentUser: string.IsNullOrWhiteSpace(replayWorkflowAlias) ? null : currentUser.Object);

        return new Harness(
            service, preparation, connectorResolver, rules, idempotency, tasks, successor,
            radicacion, audit, outbox, session, factory, notificationDispatcher,
            logger, eventCatalog, beforePipeline, outboxFactory);
    }

    private static CompleteWorkflowTaskCommand CreateCommand()
    {
        var key = new WorkflowIdempotencyKey(501, 71, WorkflowTransitionOperation.Normal, "test-key");
        return new CompleteWorkflowTaskCommand(
            501, 71, 901, 44, null, null, key,
            new WorkflowPayloadHash(new string('a', 64)));
    }

    private static CompleteWorkflowTaskCommand CreateManagedCommand()
    {
        var key = new WorkflowIdempotencyKey(501, 71, WorkflowTransitionOperation.Normal, "managed-key");
        return new CompleteWorkflowTaskCommand(
            501, 71, 901, null, "managed-v1", "opaque-preview", key,
            new WorkflowPayloadHash(new string('b', 64)));
    }

    private static void ConfigureSuccessfulFinalTransaction(Harness harness)
    {
        harness.Idempotency.Setup(value => value.ReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 42, null));
        harness.Tasks.Setup(value => value.LockActiveAsync(
                501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, CreateActiveTask()));
        harness.Tasks.Setup(value => value.CloseAsync(
                It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowTaskCloseResolution.Closed);
        harness.Successor.Setup(value => value.CreateStateAsync(
                501, It.IsAny<TrustedWorkflowStateInstruction>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(779);
        harness.Radicacion.Setup(value => value.UpdateIfRequiredAsync(
                It.IsAny<WorkflowAtomicTopology>(), It.IsAny<TrustedRadicacionStateTransition>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowRadicacionUpdateResolution.NotRequired);
        harness.Audit.Setup(value => value.CreateAsync(
                It.IsAny<TrustedWorkflowTerminationAudit>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(113);
        harness.Idempotency.Setup(value => value.CompleteAsync(
                It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(),
                901, It.IsAny<CompleteWorkflowTaskResult>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    public enum FinalFailureStage
    {
        IdempotencyReserve,
        TaskLock,
        TaskClose,
        StateCreate,
        Radicacion,
        Audit,
        Outbox,
        IdempotencyComplete
    }

    private static TrustedWorkflowTerminationPreparation CreatePreparation(WorkflowTerminationPreparationStatus status) => new(
        status,
        "WF",
        null,
        false,
        new TransitionResolutionContext(501, 71, 22, 33, 0, 0, null, "WF"),
        false,
        new TrustedWorkflowSuccessorInstruction(22, 44, 71, 0, 0, 0, 0, 0, 0, 0),
        null,
        new HashSet<string>(StringComparer.Ordinal));

    private static TrustedWorkflowTerminationPreparation CreateFlowPreparation() => new(
        WorkflowTerminationPreparationStatus.Ready,
        "WF",
        null,
        false,
        new TransitionResolutionContext(501, 71, 22, 92, 39, 20, null, "WF"),
        false,
        new TrustedWorkflowSuccessorInstruction(22, 130, 91, 20, 177, 91, 0, 0, 0, 0),
        null,
        new HashSet<string>(StringComparer.Ordinal));

    private static TrustedWorkflowTerminationPreparation CreateFinalPreparation(
        bool emailNotificationEnabled = false) => new(
        WorkflowTerminationPreparationStatus.Ready,
        "WF",
        null,
        false,
        new TransitionResolutionContext(501, 71, 22, 33, 0, 0, null, "WF"),
        false,
        null,
        null,
        new HashSet<string>(StringComparer.Ordinal))
    {
        EmailNotificationEnabled = emailNotificationEnabled,
        Operation = WorkflowTransitionOperation.Final,
        StateInstruction = new TrustedWorkflowStateInstruction(
            22, 44, null, 0, 0, 0, 0, 0, 0, 0)
        {
            Operation = WorkflowTransitionOperation.Final
        }
    };

    private static TrustedWorkflowTerminationPreparation CreateManagedPreparation()
    {
        var successor = new TrustedWorkflowSuccessorInstruction(
            22, 44, 81, 0, 0, 81, 0, 0, 0, 0);
        return new TrustedWorkflowTerminationPreparation(
            WorkflowTerminationPreparationStatus.Ready,
            "WF",
            "RAD",
            true,
            new TransitionResolutionContext(501, 71, 22, 33, 0, 0, null, "WF"),
            true,
            successor,
            new TrustedRadicacionStateTransition(17, 501, 0, 2),
            new HashSet<string>(StringComparer.Ordinal))
        {
            Kind = WorkflowTerminationPreparationKind.ManagedDestination,
            ManagedDestinationPlan = new ManagedDestinationSuccessorPlan(22, 44, 81, 82)
        };
    }

    private static ResolvedTransitionConnector CreateConnector() => new(
        44, 33, 44, 0, 0, null, null, 1, ConnectorSource.Ruta, true,
        new ConnectorRuleSet(false, false, false, false, false, false, false, false,
            new HashSet<string>(StringComparer.Ordinal), new Dictionary<string, string>()));

    private static ResolvedTransitionConnector CreateFlowConnector() => new(
        44, 92, 130, 39, 177, null, null, 1, ConnectorSource.Flujo, true,
        new ConnectorRuleSet(false, false, false, false, false, false, false, false,
            new HashSet<string>(StringComparer.Ordinal), new Dictionary<string, string>()));

    private static WorkflowLockedActiveTask CreateActiveTask() => new(901, 501, 22, 33, 71, 0, 0, 0, DateTime.UtcNow.AddMinutes(-10), DateTime.UtcNow.AddMinutes(-5), 0);

    private static WorkflowAtomicTopology CreateTopology() => new(
        "WF", "trusted_workflow_schema", new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        null, null, null, false, true, false, false, true);

    private static WorkflowAtomicTopology CreateManagedTopology() => new(
        "WF", "trusted_workflow_schema", new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        "RAD", "trusted_radicacion_schema", new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        true, true, true, true, true);

    private static WorkflowEventContext CreateEventContext() =>
        new(
            TransitionId: 111,
            TaskId: 501,
            SuccessorTaskId: 777,
            ConnectorId: 44,
            WorkflowUserId: 71,
            WorkflowAlias: "WF",
            RadicacionAlias: null,
            IdempotencyKey: new WorkflowIdempotencyKey(501, 71, WorkflowTransitionOperation.Normal, "test-key"),
            RequestId: "test-key",
            ContractVersion: 1);

    private static WorkflowEventCatalogEntry CatalogEntry() =>
        new(
            "TransitionCompleted",
            1,
            WorkflowEventPhase.AfterTransition,
            WorkflowEventApprovalState.Approved,
            "handler",
            "workflow",
            new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Integration },
            true,
            false,
            null);

    private sealed record Harness(
        CompleteWorkflowTaskService Service,
        Mock<IWorkflowTerminationPreparationResolver> Preparation,
        Mock<ITransitionConnectorResolver> Connectors,
        Mock<ITransitionRuleValidator> Rules,
        Mock<IWorkflowIdempotencyRepository> Idempotency,
        Mock<IWorkflowTaskTransitionRepository> Tasks,
        Mock<IWorkflowSuccessorTaskRepository> Successor,
        Mock<IWorkflowRadicacionTransitionRepository> Radicacion,
        Mock<IWorkflowTerminationAuditRepository> Audit,
        Mock<IWorkflowOutboxRepository> Outbox,
        Mock<IWorkflowMySqlTransactionSession> Session,
        Mock<IWorkflowMySqlTransactionSessionFactory> SessionFactory,
        Mock<IWorkflowTaskNotificationDispatcher> NotificationDispatcher,
        Mock<ILogger<CompleteWorkflowTaskService>> Logger,
        Mock<IWorkflowEventCatalog> EventCatalog,
        Mock<IWorkflowBeforeTransitionPipeline> BeforePipeline,
        Mock<IWorkflowOutboxIntentFactory> OutboxFactory);
}
