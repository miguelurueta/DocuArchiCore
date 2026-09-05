using System.Data;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowSuccessorTaskRepositoryTests
{
    [Fact]
    public async Task CreateAsync_CreatesOneServerResolvedSuccessorWithoutOwningACommit()
    {
        var store = new Mock<IWorkflowSuccessorTaskStore>(MockBehavior.Strict);
        store.Setup(value => value.InsertStartAsync(
                It.Is<TrustedWorkflowSuccessorInstruction>(value => value.RouteId == 22 && value.ActivityId == 33),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(777L);
        store.Setup(value => value.InsertActiveStateAsync(
                777L,
                It.IsAny<TrustedWorkflowSuccessorInstruction>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var repository = new WorkflowSuccessorTaskRepository(store.Object);

        var successorTaskId = await repository.CreateAsync(CreateInstruction(), CreateScope(), CancellationToken.None);

        Assert.Equal(777L, successorTaskId);
        store.Verify(value => value.InsertActiveStateAsync(
            777L,
            It.IsAny<TrustedWorkflowSuccessorInstruction>(),
            It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_RejectsAStateInsertThatDoesNotAffectExactlyOneRow()
    {
        var store = new Mock<IWorkflowSuccessorTaskStore>(MockBehavior.Strict);
        store.Setup(value => value.InsertStartAsync(
                It.IsAny<TrustedWorkflowSuccessorInstruction>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(777L);
        store.Setup(value => value.InsertActiveStateAsync(
                It.IsAny<long>(),
                It.IsAny<TrustedWorkflowSuccessorInstruction>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        var repository = new WorkflowSuccessorTaskRepository(store.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            repository.CreateAsync(CreateInstruction(), CreateScope(), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_AllowsOneGroupDestinationAndPersistsNullUser()
    {
        var instruction = CreateInstruction() with { WorkflowUserId = null, WorkflowGroupId = 18 };
        var store = new Mock<IWorkflowSuccessorTaskStore>(MockBehavior.Strict);
        store.Setup(value => value.InsertStartAsync(
                instruction,
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(778L);
        store.Setup(value => value.InsertActiveStateAsync(
                778L,
                It.Is<TrustedWorkflowSuccessorInstruction>(value =>
                    value.WorkflowUserId == null && value.WorkflowGroupId == 18),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var repository = new WorkflowSuccessorTaskRepository(store.Object);

        var successorTaskId = await repository.CreateAsync(instruction, CreateScope(), CancellationToken.None);

        Assert.Equal(778L, successorTaskId);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(71, 18)]
    public async Task CreateAsync_RejectsMissingOrAmbiguousDestination(int? workflowUserId, int? workflowGroupId)
    {
        var repository = new WorkflowSuccessorTaskRepository(
            new Mock<IWorkflowSuccessorTaskStore>(MockBehavior.Strict).Object);
        var instruction = CreateInstruction() with
        {
            WorkflowUserId = workflowUserId,
            WorkflowGroupId = workflowGroupId
        };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            repository.CreateAsync(instruction, CreateScope(), CancellationToken.None));
    }

    private static TrustedWorkflowSuccessorInstruction CreateInstruction() => new(
        RouteId: 22,
        ActivityId: 33,
        WorkflowUserId: 71,
        FlowId: 0,
        FlowActivityId: 0,
        FlowWorkflowUserId: 0,
        RecoveryState: 0,
        RadicacionActivityState: 0,
        DataExtensionId: 0);

    private static WorkflowTransitionScope CreateScope()
    {
        var session = new Mock<IWorkflowMySqlTransactionSession>(MockBehavior.Strict);
        session.SetupGet(value => value.Connection).Returns(new Mock<IDbConnection>().Object);
        session.SetupGet(value => value.Transaction).Returns(new Mock<IDbTransaction>().Object);
        session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        session.Setup(value => value.DisposeAsync()).Returns(ValueTask.CompletedTask);
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);

        WorkflowTransitionScope? result = null;
        new MySqlWorkflowTransitionUnitOfWork(factory.Object).ExecuteAsync(
                CreateTopology(),
                (scope, _) =>
                {
                    result = scope;
                    return Task.FromResult(0);
                },
                CancellationToken.None)
            .GetAwaiter().GetResult();
        return result!;
    }

    private static WorkflowAtomicTopology CreateTopology() => new(
        "WF", "trusted_wf_schema", new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        null, null, null, false, true, false, false, true);
}
