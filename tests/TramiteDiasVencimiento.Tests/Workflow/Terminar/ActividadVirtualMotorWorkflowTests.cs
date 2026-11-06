using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed partial class CompleteWorkflowTaskServiceTests
{
    [Theory]
    [InlineData(true, CompleteWorkflowTaskServiceStatus.Completed)]
    [InlineData(false, CompleteWorkflowTaskServiceStatus.InvalidRequest)]
    public async Task MotorSoloAdmiteActividadEfectivaDistintaConPlanVirtualConfiable(
        bool virtualAcreditado, CompleteWorkflowTaskServiceStatus esperado)
    {
        var plan = CreatePreparation(WorkflowTerminationPreparationStatus.Ready);
        var sucesor = plan.Successor! with { ActivityId = 55 };
        plan = plan with { Successor = sucesor, StateInstruction = sucesor.ToStateInstruction(),
            UsesVirtualDestinationPolicy = virtualAcreditado };
        var h = CreateReadyHarness(preparationOverride: plan);
        h.Session.Setup(x => x.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        h.Idempotency.Setup(x => x.ReserveAsync(It.IsAny<WorkflowIdempotencyKey>(), It.IsAny<WorkflowPayloadHash>(),
            It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 41, null));
        h.Tasks.Setup(x => x.LockActiveAsync(501, 901, It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, CreateActiveTask()));
        h.Tasks.Setup(x => x.CloseAsync(It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(WorkflowTaskCloseResolution.Closed);
        h.Successor.Setup(x => x.CreateAsync(It.IsAny<long>(), It.Is<TrustedWorkflowSuccessorInstruction>(s => s.ActivityId == 55),
            It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>())).ReturnsAsync(777);
        h.Radicacion.Setup(x => x.UpdateIfRequiredAsync(It.IsAny<WorkflowAtomicTopology>(), It.IsAny<TrustedRadicacionStateTransition>(),
            It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>())).ReturnsAsync(WorkflowRadicacionUpdateResolution.NotRequired);
        h.Audit.Setup(x => x.CreateAsync(It.IsAny<TrustedWorkflowTerminationAudit>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>())).ReturnsAsync(111);
        h.Idempotency.Setup(x => x.CompleteAsync(It.IsAny<WorkflowIdempotencyReservation>(), It.IsAny<WorkflowPayloadHash>(), 901,
            It.IsAny<CompleteWorkflowTaskResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await h.Service.CompleteAsync(CreateCommand(), CancellationToken.None);
        Assert.Equal(esperado, result.Status);
        h.Tasks.Verify(x => x.CloseAsync(It.IsAny<WorkflowTaskLockResult>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()),
            virtualAcreditado ? Times.Once() : Times.Never());
        h.Session.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), virtualAcreditado ? Times.Once() : Times.Never());
    }
}
