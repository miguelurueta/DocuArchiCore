using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed partial class WorkflowManagedDestinationResolverTests
{
    [Fact]
    public async Task ResolveAsync_Ready_BuildsTrustedPlanAndSafeLabel()
    {
        var repository = ReadyRepository();
        var resolver = Create(repository.Object);

        var result = await resolver.ResolveAsync(Request(), CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.Equal(41, result.TokenVersion);
        Assert.Equal("Ana alert - Gestión", result.DestinationLabel);
        Assert.NotNull(result.SuccessorPlan);
        Assert.Equal(31, result.SuccessorPlan!.WorkflowUserId);
        Assert.Equal(0, result.SuccessorPlan.FlowId);
        Assert.Equal(0, result.SuccessorPlan.FlowActivityId);
        Assert.Equal(0, result.SuccessorPlan.FlowWorkflowUserId);
        Assert.Equal(64, result.Fingerprint.Length);
        repository.Verify(value => value.HasPendingApprovalAsync(23, "RAD", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResolveAsync_UnownedInitialResponse_IsReadyWithoutManufacturingAResponse()
    {
        var repository = ReadyRepository();
        repository.Setup(value => value.ResolveResponseAsync(
                19, "RAD-001", "RAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedResponseRow>(
                WorkflowManagedRepositoryStatus.Ready,
                Response() with
                {
                    ResponseDate = null,
                    ResponseRadicado = null,
                    ResponseDocumentId = null,
                    ResponseCabinet = null,
                    DeliveryMethod = null,
                    ResponseState = 0,
                    ApprovalDate = null,
                    ApprovalRequestId = null
                }));

        var result = await Create(repository.Object).ResolveAsync(
            Request() with { ManagementUserId = 7 }, CancellationToken.None);

        Assert.True(result.IsReady);
        repository.Verify(value => value.HasPendingApprovalAsync(
            It.IsAny<long>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ResolveAsync_PendingApproval_FailsBeforeDestinationLookup()
    {
        var repository = ReadyRepository();
        repository
            .Setup(value => value.HasPendingApprovalAsync(23, "RAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var resolver = Create(repository.Object);

        var result = await resolver.ResolveAsync(Request(), CancellationToken.None);

        Assert.Equal(WorkflowManagedDestinationStatus.ApprovalPending, result.Status);
        repository.Verify(value => value.ResolveDestinationAsync(
            It.IsAny<int>(), It.IsAny<int>(),
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(FailureCase.RadicacionMissing, WorkflowManagedDestinationStatus.RadicacionUnavailable)]
    [InlineData(FailureCase.ResponseMissing, WorkflowManagedDestinationStatus.ResponseRequired)]
    [InlineData(FailureCase.ResponseAmbiguous, WorkflowManagedDestinationStatus.ResponseAmbiguous)]
    [InlineData(FailureCase.ResponseOwnershipMismatch, WorkflowManagedDestinationStatus.ResponseOwnershipMismatch)]
    [InlineData(FailureCase.ResponseIncomplete, WorkflowManagedDestinationStatus.ResponseIncomplete)]
    [InlineData(FailureCase.DestinationInvalid, WorkflowManagedDestinationStatus.InvalidConfiguration)]
    [InlineData(FailureCase.DestinationMissing, WorkflowManagedDestinationStatus.DestinationUnavailable)]
    public async Task ResolveAsync_MapsEveryAuthoritativeFailure(
        FailureCase failure,
        WorkflowManagedDestinationStatus expected)
    {
        var repository = ReadyRepository();
        switch (failure)
        {
            case FailureCase.RadicacionMissing:
                repository.Setup(value => value.ResolveRadicacionAsync(
                        17, 19, 29, "RAD", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedRadicacionRow>(
                        WorkflowManagedRepositoryStatus.Missing, null));
                break;
            case FailureCase.ResponseMissing:
            case FailureCase.ResponseAmbiguous:
                repository.Setup(value => value.ResolveResponseAsync(
                        19, "RAD-001", "RAD", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedResponseRow>(
                        failure == FailureCase.ResponseMissing
                            ? WorkflowManagedRepositoryStatus.Missing
                            : WorkflowManagedRepositoryStatus.Ambiguous,
                        null));
                break;
            case FailureCase.ResponseOwnershipMismatch:
                repository.Setup(value => value.ResolveResponseAsync(
                        19, "RAD-001", "RAD", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedResponseRow>(
                        WorkflowManagedRepositoryStatus.Ready,
                        Response(workflowTaskId: 20)));
                break;
            case FailureCase.ResponseIncomplete:
                repository.Setup(value => value.ResolveResponseAsync(
                        19, "RAD-001", "RAD", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedResponseRow>(
                        WorkflowManagedRepositoryStatus.Ready,
                        Response() with { ResponseDate = null }));
                break;
            case FailureCase.DestinationInvalid:
            case FailureCase.DestinationMissing:
                repository.Setup(value => value.ResolveDestinationAsync(
                        30, 5, "RAD", "WF", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedDestinationRow>(
                        failure == FailureCase.DestinationInvalid
                            ? WorkflowManagedRepositoryStatus.InvalidConfiguration
                            : WorkflowManagedRepositoryStatus.Missing,
                        null));
                break;
        }

        var result = await Create(repository.Object).ResolveAsync(Request(), CancellationToken.None);

        Assert.Equal(expected, result.Status);
        Assert.False(result.IsReady);
    }

    [Fact]
    public void Fingerprint_IsStableAndChangesWithDestinationOrApproval()
    {
        var service = new WorkflowManagedDestinationFingerprint();
        var resolution = Resolution();
        var input = new WorkflowManagedDestinationFingerprintInput(
            resolution, new DateTime(2026, 10, 13, 12, 0, 0, DateTimeKind.Utc),
            2, 1, DateTime.UnixEpoch, false);

        var first = service.Compute(input);

        Assert.Equal(first, service.Compute(input));
        Assert.NotEqual(first, service.Compute(input with
        {
            Resolution = resolution with { DestinationWorkflowUserId = 99 }
        }));
        Assert.NotEqual(first, service.Compute(input with { HasPendingApproval = true }));
    }

    [Fact]
    public async Task ResolveAsync_UnboundLegacyResponse_IsReadyAndRequestsAtomicBinding()
    {
        var repository = ReadyRepository();
        repository.Setup(value => value.ResolveResponseAsync(
                19, "RAD-001", "RAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedResponseRow>(
                WorkflowManagedRepositoryStatus.Ready,
                Response(workflowTaskId: 0)));

        var result = await Create(repository.Object).ResolveAsync(Request(), CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.True(result.ResponseRequiresBinding);
    }

    private static WorkflowManagedDestinationResolver Create(
        IWorkflowManagedDestinationRepository repository) => new(
        repository,
        new WorkflowManagedResponseEvaluator(),
        new WorkflowManagedDestinationFingerprint());

    private static Mock<IWorkflowManagedDestinationRepository> ReadyRepository()
    {
        var repository = new Mock<IWorkflowManagedDestinationRepository>(MockBehavior.Strict);
        repository.Setup(value => value.ResolveRadicacionAsync(
                17, 19, 29, "RAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedRadicacionRow>(
                WorkflowManagedRepositoryStatus.Ready,
                new(17, 19, 0, 29, "plantilla_radicado", "RAD-001")));
        repository.Setup(value => value.ResolveResponseAsync(
                19, "RAD-001", "RAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedResponseRow>(
                WorkflowManagedRepositoryStatus.Ready,
                Response()));
        repository.Setup(value => value.HasPendingApprovalAsync(
                23, "RAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        repository.Setup(value => value.ResolveDestinationAsync(
                30, 5, "RAD", "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedDestinationRow>(
                WorkflowManagedRepositoryStatus.Ready,
                new(30, 31, 32, 33, "Ana <alert>", "Gestión")));
        return repository;
    }

    private static WorkflowManagedDestinationRequest Request() => new(
        17, 19, 41, 30, 11, 5, 13, null, null, 29, "RAD", "WF", "managed-v1");

    private static WorkflowManagedDestinationResolution Resolution() => new()
    {
        Status = WorkflowManagedDestinationStatus.Ready,
        RadicacionStateId = 17,
        TaskId = 19,
        TokenVersion = 41,
        ManagementActorId = 7,
        WorkflowActorId = 11,
        RouteId = 5,
        SourceActivityId = 13,
        ResponseId = 23,
        TemplateId = 29,
        InternalResponsibleId = 30,
        DestinationWorkflowUserId = 31,
        DestinationWorkflowGroupId = 32,
        DestinationActivityId = 33,
        DestinationLabel = "Ana - Gestión",
        PolicyVersion = "managed-v1",
        SuccessorPlan = new ManagedDestinationSuccessorPlan(5, 33, 31, 32)
    };

    private static WorkflowManagedResponseRow Response(long workflowTaskId = 19) => new(
        23, "RAD-001", workflowTaskId, 30,
        DateTime.UtcNow,
        "SAL-001", 101, "RESPUESTAS", "ELECTRONICO",
        null, null, null, 2, null, null, null, 5);

    public enum FailureCase
    {
        RadicacionMissing,
        ResponseMissing,
        ResponseAmbiguous,
        ResponseOwnershipMismatch,
        ResponseIncomplete,
        DestinationInvalid,
        DestinationMissing
    }
}
