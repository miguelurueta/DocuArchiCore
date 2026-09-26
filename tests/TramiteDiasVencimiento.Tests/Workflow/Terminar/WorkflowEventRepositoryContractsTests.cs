using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using System.Reflection;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowEventRepositoryContractsTests
{
    [Fact]
    public async Task DisabledCatalog_ReturnsNoExecutableEvents()
    {
        var repository = new DisabledWorkflowEventCatalogRepository();
        var context = CreateContext();

        var events = await repository.GetConfiguredEventsAsync(
            context,
            WorkflowEventPhase.AfterTransition,
            CancellationToken.None);

        Assert.Empty(events);
    }

    [Fact]
    public async Task DisabledOutbox_AllowsEmptyIntentPersistenceOnly()
    {
        var repository = new DisabledWorkflowOutboxRepository();
        var scope = CreateScope();

        await repository.PersistAsync([], scope, CancellationToken.None);
    }

    [Fact]
    public async Task DisabledOutbox_RejectsUnexpectedApprovedPosteriorIntents()
    {
        var repository = new DisabledWorkflowOutboxRepository();
        var scope = CreateScope();
        var intent = new WorkflowOutboxIntent(
            Guid.NewGuid(),
            "TransitionCompleted",
            1,
            WorkflowEventPhase.AfterTransition,
            CreateContext(),
            "handler",
            """{"taskId":101}""",
            "TransitionCompleted:1:101:req-1",
            "req-1",
            DateTimeOffset.UtcNow);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            repository.PersistAsync([intent], scope, CancellationToken.None));
    }

    private static WorkflowEventContext CreateContext() =>
        new(
            TransitionId: 9001,
            TaskId: 101,
            SuccessorTaskId: 102,
            ConnectorId: 19,
            WorkflowUserId: 27,
            WorkflowAlias: "WF",
            RadicacionAlias: "DA",
            IdempotencyKey: new WorkflowIdempotencyKey(101, 27, WorkflowTransitionOperation.Normal, "req-1"),
            RequestId: "req-1",
            ContractVersion: 1);

    private static WorkflowTransitionScope CreateScope() =>
        (WorkflowTransitionScope)Activator.CreateInstance(
            typeof(WorkflowTransitionScope),
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            args: [new FakeWorkflowConnection(), new FakeWorkflowTransaction()],
            culture: null)!;

    private sealed class FakeWorkflowConnection : System.Data.IDbConnection
    {
        public string ConnectionString { get; set; } = string.Empty;
        public int ConnectionTimeout => 0;
        public string Database => "fake";
        public System.Data.ConnectionState State => System.Data.ConnectionState.Open;
        public System.Data.IDbTransaction BeginTransaction() => new FakeWorkflowTransaction();
        public System.Data.IDbTransaction BeginTransaction(System.Data.IsolationLevel il) => new FakeWorkflowTransaction();
        public void ChangeDatabase(string databaseName) { }
        public void Close() { }
        public System.Data.IDbCommand CreateCommand() => throw new NotSupportedException();
        public void Open() { }
        public void Dispose() { }
    }

    private sealed class FakeWorkflowTransaction : System.Data.IDbTransaction
    {
        public System.Data.IDbConnection? Connection => null;
        public System.Data.IsolationLevel IsolationLevel => System.Data.IsolationLevel.ReadCommitted;
        public void Commit() { }
        public void Rollback() { }
        public void Dispose() { }
    }
}
