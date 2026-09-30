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

    [Fact]
    public void OutboxInsertParameters_PreserveNormalCompatibilityAndFinalStateIdentity()
    {
        var normal = CreateIntent(
            WorkflowEventPhase.AfterTransition,
            CreateContext());
        var final = CreateIntent(
            WorkflowEventPhase.AfterFinalization,
            CreateContext(
                WorkflowTransitionOperation.Final,
                successorTaskId: null,
                createdStateId: 205));

        var normalParameters = CreateInsertParameters(normal);
        var finalParameters = CreateInsertParameters(final);

        Assert.Equal(102L, Read<long?>(normalParameters, "SuccessorTaskId"));
        Assert.Equal(205L, Read<long?>(finalParameters, "SuccessorTaskId"));
        Assert.Equal((int)WorkflowEventPhase.AfterFinalization, Read<int>(finalParameters, "Phase"));
        Assert.Null(final.Context.SuccessorTaskId);
        Assert.Equal(205, final.Context.CreatedStateId);
    }

    private static WorkflowOutboxIntent CreateIntent(
        WorkflowEventPhase phase,
        WorkflowEventContext context) =>
        new(
            Guid.NewGuid(),
            phase == WorkflowEventPhase.AfterFinalization ? "FinalizationCompleted" : "TransitionCompleted",
            1,
            phase,
            context,
            "handler",
            """{"taskId":101,"successorTaskId":null,"createdStateId":205}""",
            $"{phase}:1:101:req-1",
            "req-1",
            DateTimeOffset.UtcNow);

    private static WorkflowEventContext CreateContext(
        WorkflowTransitionOperation operation = WorkflowTransitionOperation.Normal,
        long? successorTaskId = 102,
        long? createdStateId = null) =>
        new WorkflowEventContext(
            TransitionId: 9001,
            TaskId: 101,
            SuccessorTaskId: successorTaskId,
            ConnectorId: 19,
            WorkflowUserId: 27,
            WorkflowAlias: "WF",
            RadicacionAlias: "DA",
            IdempotencyKey: new WorkflowIdempotencyKey(101, 27, operation, "req-1"),
            RequestId: "req-1",
            ContractVersion: 1)
        {
            CreatedStateId = createdStateId ?? successorTaskId
        };

    private static T Read<T>(object instance, string propertyName) =>
        (T)(instance.GetType().GetProperty(propertyName)!.GetValue(instance))!;

    private static object CreateInsertParameters(WorkflowOutboxIntent intent) =>
        typeof(DapperWorkflowOutboxRepository)
            .GetMethod("CreateInsertParameters", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, [intent])!;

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
