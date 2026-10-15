using System.Data;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTaskTransitionRepositoryTests
{
    [Fact]
    public async Task CloseStoreAsync_NormalizesTheLegacyRadicacionActivityMarker()
    {
        QueryOptions? captured = null;
        var crud = new Mock<IDapperCrudTransactionalEngine>(MockBehavior.Strict);
        crud.Setup(value => value.UpdateExactBeginTransV2Async(
                It.IsAny<QueryOptions>(),
                It.IsAny<IDbConnection>(),
                It.IsAny<IDbTransaction>(),
                It.IsAny<CancellationToken>()))
            .Callback<QueryOptions, IDbConnection, IDbTransaction, CancellationToken>(
                (options, _, _, _) => captured = options)
            .ReturnsAsync(new QueryResult<bool> { Success = true, TotalRecords = 1, Data = [true] });
        var store = new DapperCrudWorkflowTaskTransitionStore(
            crud.Object,
            new MySqlWorkflowDatabaseDialect(),
            Mock.Of<IWorkflowTaskLockReader>());

        var affected = await store.CloseAsync(CreateActiveTask(), CreateScope(), CancellationToken.None);

        Assert.Equal(1, affected);
        Assert.NotNull(captured);
        Assert.Equal(0, captured.UpdateValues["ESTADO_ACTIVIDA_MODULO_RAD"]);
        var closedAt = Assert.IsType<DateTime>(captured.UpdateValues["FECHA_FIN"]);
        Assert.Equal(DateTimeKind.Local, closedAt.Kind);
    }

    [Fact]
    public async Task CloseStoreAsync_UnselectedLegacyTask_HealsSelectionFromStart()
    {
        QueryOptions? captured = null;
        var crud = new Mock<IDapperCrudTransactionalEngine>(MockBehavior.Strict);
        crud.Setup(value => value.UpdateExactBeginTransV2Async(
                It.IsAny<QueryOptions>(), It.IsAny<IDbConnection>(), It.IsAny<IDbTransaction>(),
                It.IsAny<CancellationToken>()))
            .Callback<QueryOptions, IDbConnection, IDbTransaction, CancellationToken>(
                (options, _, _, _) => captured = options)
            .ReturnsAsync(new QueryResult<bool> { Success = true, TotalRecords = 1, Data = [true] });
        var startedAt = DateTime.Now.AddMinutes(-10);
        var task = CreateActiveTask() with { StartedAt = startedAt, SelectedAt = null };
        var store = new DapperCrudWorkflowTaskTransitionStore(
            crud.Object, new MySqlWorkflowDatabaseDialect(), Mock.Of<IWorkflowTaskLockReader>());

        var affected = await store.CloseAsync(task, CreateScope(), CancellationToken.None);

        Assert.Equal(1, affected);
        Assert.Equal(startedAt, captured!.UpdateValues["FECHA_SELECCION"]);
        Assert.Equal(0, captured.UpdateValues["Duracion_Inicio_Seleccion"]);
        Assert.True(Convert.ToInt64(captured.UpdateValues["Duracion_Seleccion_Fin"]) >= 9);
    }

    [Fact]
    public async Task LockActiveAsync_AcquiresExactlyOneActiveStateWithTheExpectedToken()
    {
        var store = CreateStore();
        store.Setup(value => value.LockActiveAsync(
                501L,
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([CreateActiveTask()]);
        var repository = new WorkflowTaskTransitionRepository(store.Object);

        var result = await repository.LockActiveAsync(501L, 901L, CreateScope(), CancellationToken.None);

        Assert.Equal(WorkflowTaskLockResolution.Acquired, result.Resolution);
        Assert.Equal(901L, result.Task!.StateId);
    }

    [Fact]
    public async Task LockActiveAsync_RejectsAnObsoleteTokenBeforeClosingTheTask()
    {
        var store = CreateStore();
        store.Setup(value => value.LockActiveAsync(
                It.IsAny<long>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([CreateActiveTask()]);
        var repository = new WorkflowTaskTransitionRepository(store.Object);

        var result = await repository.LockActiveAsync(501L, 900L, CreateScope(), CancellationToken.None);

        Assert.Equal(WorkflowTaskLockResolution.TokenConflict, result.Resolution);
        Assert.Null(result.Task);
        store.Verify(value => value.CloseAsync(
            It.IsAny<WorkflowLockedActiveTask>(),
            It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LockActiveAsync_RejectsAnInactiveTask()
    {
        var store = CreateStore();
        store.Setup(value => value.LockActiveAsync(
                It.IsAny<long>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var repository = new WorkflowTaskTransitionRepository(store.Object);

        var result = await repository.LockActiveAsync(501L, 901L, CreateScope(), CancellationToken.None);

        Assert.Equal(WorkflowTaskLockResolution.NotFoundOrInactive, result.Resolution);
        Assert.Null(result.Task);
    }

    [Fact]
    public async Task CloseAsync_RequiresExactlyOneConditionalRow()
    {
        var store = CreateStore();
        var activeTask = CreateActiveTask();
        store.Setup(value => value.CloseAsync(
                activeTask,
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var repository = new WorkflowTaskTransitionRepository(store.Object);
        var locked = new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, activeTask);

        var result = await repository.CloseAsync(locked, CreateScope(), CancellationToken.None);

        Assert.Equal(WorkflowTaskCloseResolution.Closed, result);
    }

    [Fact]
    public async Task CloseAsync_ReturnsConcurrencyConflictWhenThePersistentStateChanged()
    {
        var store = CreateStore();
        var activeTask = CreateActiveTask();
        store.Setup(value => value.CloseAsync(
                activeTask,
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        var repository = new WorkflowTaskTransitionRepository(store.Object);
        var locked = new WorkflowTaskLockResult(WorkflowTaskLockResolution.Acquired, activeTask);

        var result = await repository.CloseAsync(locked, CreateScope(), CancellationToken.None);

        Assert.Equal(WorkflowTaskCloseResolution.ConcurrencyConflict, result);
    }

    private static Mock<IWorkflowTaskTransitionStore> CreateStore() =>
        new(MockBehavior.Strict);

    private static WorkflowLockedActiveTask CreateActiveTask() => new(
        StateId: 901,
        TaskId: 501,
        RouteId: 22,
        ActivityId: 33,
        WorkflowUserId: 71,
        FlowId: 0,
        FlowActivityId: 0,
        FlowWorkflowUserId: 0,
        StartedAt: DateTime.UtcNow.AddMinutes(-10),
        SelectedAt: DateTime.UtcNow.AddMinutes(-5),
        Priority: 0);

    private static WorkflowTransitionScope CreateScope()
    {
        var session = new Mock<IWorkflowMySqlTransactionSession>(MockBehavior.Strict);
        session.SetupGet(value => value.Connection).Returns(new Mock<IDbConnection>().Object);
        session.SetupGet(value => value.Transaction).Returns(new Mock<IDbTransaction>().Object);
        session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        session.Setup(value => value.DisposeAsync()).Returns(ValueTask.CompletedTask);

        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(session.Object);

        WorkflowTransitionScope? capturedScope = null;
        new MySqlWorkflowTransitionUnitOfWork(factory.Object).ExecuteAsync(
                CreateEligibleTopology(),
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

    private static WorkflowAtomicTopology CreateEligibleTopology() => new(
        WorkflowAlias: "WF",
        WorkflowSchema: "trusted_wf_schema",
        WorkflowEndpoint: new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        RadicacionAlias: null,
        RadicacionSchema: null,
        RadicacionEndpoint: null,
        RequiresRadicacionUpdate: false,
        WorkflowTableIsInnoDb: true,
        RadicacionTableIsInnoDb: false,
        HasCrossSchemaWritePrivilege: false,
        IdempotencySchemaContractSatisfied: true);
}
