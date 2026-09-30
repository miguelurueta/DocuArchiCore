using System.Data;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminationAuditRepositoryTests
{
    [Fact]
    public async Task CreateAsync_PersistsTheAuditBeforeTheSharedTransactionCommits()
    {
        var auditWritten = false;
        var store = new Mock<IWorkflowTerminationAuditStore>(MockBehavior.Strict);
        store.Setup(value => value.InsertAsync(
                It.Is<TrustedWorkflowTerminationAudit>(audit =>
                    audit.WorkflowUserId == 71
                    && audit.WorkflowTaskId == 501
                    && audit.ClosedStateId == 901
                    && audit.SuccessorTaskId == 777
                    && audit.EffectiveCreatedStateId == 777
                    && audit.RadicacionUpdated),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .Callback(() => auditWritten = true)
            .ReturnsAsync(111L);
        var repository = new WorkflowTerminationAuditRepository(store.Object);
        var session = CreateSession();
        session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Callback(() => Assert.True(auditWritten))
            .Returns(Task.CompletedTask);
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);

        var auditLogId = await new MySqlWorkflowTransitionUnitOfWork(factory.Object).ExecuteAsync(
            CreateTopology(),
            (scope, cancellationToken) => repository.CreateAsync(CreateAudit(), scope, cancellationToken),
            CancellationToken.None);

        Assert.Equal(111L, auditLogId);
        session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        session.Verify(value => value.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_RollsBackTheSharedTransactionWhenAuditPersistenceFails()
    {
        var store = new Mock<IWorkflowTerminationAuditStore>(MockBehavior.Strict);
        store.Setup(value => value.InsertAsync(
                It.IsAny<TrustedWorkflowTerminationAudit>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("induced audit persistence failure"));
        var repository = new WorkflowTerminationAuditRepository(store.Object);
        var session = CreateSession();
        session.Setup(value => value.RollbackAsync(CancellationToken.None)).Returns(Task.CompletedTask);
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new MySqlWorkflowTransitionUnitOfWork(factory.Object).ExecuteAsync(
                CreateTopology(),
                (scope, cancellationToken) => repository.CreateAsync(CreateAudit(), scope, cancellationToken),
                CancellationToken.None));

        session.Verify(value => value.RollbackAsync(CancellationToken.None), Times.Once);
        session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_RejectsAnAuditStoreThatDoesNotReturnAPersistentRecord()
    {
        var store = new Mock<IWorkflowTerminationAuditStore>(MockBehavior.Strict);
        store.Setup(value => value.InsertAsync(
                It.IsAny<TrustedWorkflowTerminationAudit>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0L);
        var repository = new WorkflowTerminationAuditRepository(store.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            repository.CreateAsync(CreateAudit(), CreateCommittedScope(), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_AcceptsFinalStateWithoutSuccessorTask()
    {
        var store = new Mock<IWorkflowTerminationAuditStore>(MockBehavior.Strict);
        store.Setup(value => value.InsertAsync(
                It.Is<TrustedWorkflowTerminationAudit>(audit =>
                    audit.Operation == WorkflowTransitionOperation.Final
                    && audit.SuccessorTaskId == null
                    && audit.EffectiveCreatedStateId == 779),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(112L);
        var repository = new WorkflowTerminationAuditRepository(store.Object);

        var auditLogId = await repository.CreateAsync(
            new TrustedWorkflowTerminationAudit(
                WorkflowUserId: 71,
                WorkflowTaskId: 501,
                ClosedStateId: 901,
                SuccessorTaskId: null,
                RadicacionUpdated: true,
                CreatedStateId: 779,
                Operation: WorkflowTransitionOperation.Final),
            CreateCommittedScope(),
            CancellationToken.None);

        Assert.Equal(112, auditLogId);
    }

    private static TrustedWorkflowTerminationAudit CreateAudit() => new(
        WorkflowUserId: 71,
        WorkflowTaskId: 501,
        ClosedStateId: 901,
        SuccessorTaskId: 777,
        RadicacionUpdated: true);

    private static WorkflowAtomicTopology CreateTopology() => new(
        WorkflowAlias: "WF",
        WorkflowSchema: "trusted_workflow_schema",
        WorkflowEndpoint: new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        RadicacionAlias: null,
        RadicacionSchema: null,
        RadicacionEndpoint: null,
        RequiresRadicacionUpdate: false,
        WorkflowTableIsInnoDb: true,
        RadicacionTableIsInnoDb: false,
        HasCrossSchemaWritePrivilege: false,
        IdempotencySchemaContractSatisfied: true);

    private static WorkflowTransitionScope CreateCommittedScope()
    {
        var session = CreateSession();
        session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);
        WorkflowTransitionScope? capturedScope = null;

        new MySqlWorkflowTransitionUnitOfWork(factory.Object).ExecuteAsync(
                CreateTopology(),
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
