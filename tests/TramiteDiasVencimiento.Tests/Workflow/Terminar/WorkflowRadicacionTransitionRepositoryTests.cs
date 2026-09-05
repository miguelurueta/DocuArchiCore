using System.Data;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowRadicacionTransitionRepositoryTests
{
    [Fact]
    public async Task UpdateIfRequiredAsync_DoesNotTouchRadicacionWhenTheTrustedTopologyDoesNotRequireIt()
    {
        var store = new Mock<IWorkflowRadicacionTransitionStore>(MockBehavior.Strict);
        var repository = new WorkflowRadicacionTransitionRepository(store.Object);

        var result = await repository.UpdateIfRequiredAsync(
            CreateTopology(requiresRadicacionUpdate: false),
            CreateTransition(),
            CreateCommittedScope(),
            CancellationToken.None);

        Assert.Equal(WorkflowRadicacionUpdateResolution.NotRequired, result);
        store.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateIfRequiredAsync_UpdatesExactlyOneExpectedRadicacionState()
    {
        var store = new Mock<IWorkflowRadicacionTransitionStore>(MockBehavior.Strict);
        store.Setup(value => value.UpdateAsync(
                It.Is<WorkflowAtomicTopology>(topology => topology.RadicacionSchema == "trusted_radicacion_schema"),
                It.Is<TrustedRadicacionStateTransition>(transition =>
                    transition.RadicacionStateId == 991
                    && transition.WorkflowTaskId == 501
                    && transition.ExpectedState == 0
                    && transition.TargetState == 2),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var repository = new WorkflowRadicacionTransitionRepository(store.Object);

        var result = await repository.UpdateIfRequiredAsync(
            CreateTopology(requiresRadicacionUpdate: true),
            CreateTransition(),
            CreateCommittedScope(),
            CancellationToken.None);

        Assert.Equal(WorkflowRadicacionUpdateResolution.Updated, result);
    }

    [Fact]
    public async Task UpdateIfRequiredAsync_RollsBackWhenTheConditionalUpdateDoesNotAffectExactlyOneRow()
    {
        var store = new Mock<IWorkflowRadicacionTransitionStore>(MockBehavior.Strict);
        store.Setup(value => value.UpdateAsync(
                It.IsAny<WorkflowAtomicTopology>(),
                It.IsAny<TrustedRadicacionStateTransition>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        var repository = new WorkflowRadicacionTransitionRepository(store.Object);
        var session = CreateSession();
        session.Setup(value => value.RollbackAsync(CancellationToken.None)).Returns(Task.CompletedTask);
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);
        var unitOfWork = new MySqlWorkflowTransitionUnitOfWork(factory.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() => unitOfWork.ExecuteAsync(
            CreateTopology(requiresRadicacionUpdate: true),
            (scope, cancellationToken) => repository.UpdateIfRequiredAsync(
                CreateTopology(requiresRadicacionUpdate: true),
                CreateTransition(),
                scope,
                cancellationToken),
            CancellationToken.None));

        session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
        session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static TrustedRadicacionStateTransition CreateTransition() => new(
        RadicacionStateId: 991,
        WorkflowTaskId: 501,
        ExpectedState: 0,
        TargetState: 2);

    private static WorkflowAtomicTopology CreateTopology(bool requiresRadicacionUpdate) => new(
        WorkflowAlias: "WF",
        WorkflowSchema: "trusted_workflow_schema",
        WorkflowEndpoint: new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        RadicacionAlias: requiresRadicacionUpdate ? "RA" : null,
        RadicacionSchema: requiresRadicacionUpdate ? "trusted_radicacion_schema" : null,
        RadicacionEndpoint: requiresRadicacionUpdate
            ? new MySqlEndpointIdentity("trusted-server", 3306, "mysql")
            : null,
        RequiresRadicacionUpdate: requiresRadicacionUpdate,
        WorkflowTableIsInnoDb: true,
        RadicacionTableIsInnoDb: requiresRadicacionUpdate,
        HasCrossSchemaWritePrivilege: requiresRadicacionUpdate,
        IdempotencySchemaContractSatisfied: true);

    private static WorkflowTransitionScope CreateCommittedScope()
    {
        var session = CreateSession();
        session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);

        WorkflowTransitionScope? capturedScope = null;
        new MySqlWorkflowTransitionUnitOfWork(factory.Object).ExecuteAsync(
                CreateTopology(requiresRadicacionUpdate: false),
                (scope, _) =>
                {
                    capturedScope = scope;
                    return Task.FromResult(0);
                },
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        return capturedScope!;
    }

    private static Mock<IWorkflowMySqlTransactionSession> CreateSession()
    {
        var session = new Mock<IWorkflowMySqlTransactionSession>(MockBehavior.Strict);
        session.SetupGet(value => value.Connection).Returns(new Mock<IDbConnection>().Object);
        session.SetupGet(value => value.Transaction).Returns(new Mock<IDbTransaction>().Object);
        session.Setup(value => value.DisposeAsync()).Returns(ValueTask.CompletedTask);
        return session;
    }
}
