using System.Data;
using System.Text.Json;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowIdempotencyRepositoryTests
{
    [Fact]
    public async Task ReserveAsync_UsesTheUniqueIntentionToProceedWithANewRecord()
    {
        var store = CreateStore();
        store.Setup(value => value.TryReserveAsync(
                It.Is<WorkflowIdempotencyKey>(key => key.TaskId == 501 && key.WorkflowUserId == 71),
                It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(91L);
        var repository = new WorkflowIdempotencyRepository(store.Object);

        var reservation = await repository.ReserveAsync(
            CreateKey(),
            CreateHash('A'),
            CreateScope(),
            CancellationToken.None);

        Assert.Equal(WorkflowIdempotencyResolution.Proceed, reservation.Resolution);
        Assert.Equal(91L, reservation.RecordId);
        Assert.Null(reservation.CanonicalResult);
        store.Verify(value => value.ReadForUpdateAsync(
            It.IsAny<WorkflowIdempotencyKey>(),
            It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReserveAsync_ReplaysTheCanonicalResultWithoutASecondTransitionWrite()
    {
        var store = CreateStore();
        var canonicalResult = CreateResult();
        store.Setup(value => value.TryReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(),
                It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((long?)null);
        store.Setup(value => value.ReadForUpdateAsync(
                It.IsAny<WorkflowIdempotencyKey>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyStoredRecord(
                91L,
                CreateHash('A'),
                WorkflowIdempotencyState.Completed,
                canonicalResult));
        var repository = new WorkflowIdempotencyRepository(store.Object);

        var reservation = await repository.ReserveAsync(
            CreateKey(),
            CreateHash('A'),
            CreateScope(),
            CancellationToken.None);

        Assert.Equal(WorkflowIdempotencyResolution.Replay, reservation.Resolution);
        Assert.Equal(canonicalResult, reservation.CanonicalResult);
        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.CompleteAsync(
            reservation,
            CreateHash('A'),
            1001L,
            canonicalResult,
            CreateScope(),
            CancellationToken.None));
        store.Verify(value => value.CompleteAsync(
            It.IsAny<long>(),
            It.IsAny<WorkflowPayloadHash>(),
            It.IsAny<long>(),
            It.IsAny<CompleteWorkflowTaskResult>(),
            It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReserveAsync_ReturnsConflictWhenTheUniqueIntentionHasADifferentPayloadHash()
    {
        var store = CreateStore();
        store.Setup(value => value.TryReserveAsync(
                It.IsAny<WorkflowIdempotencyKey>(),
                It.IsAny<WorkflowPayloadHash>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((long?)null);
        store.Setup(value => value.ReadForUpdateAsync(
                It.IsAny<WorkflowIdempotencyKey>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowIdempotencyStoredRecord(
                91L,
                CreateHash('B'),
                WorkflowIdempotencyState.Completed,
                CreateResult()));
        var repository = new WorkflowIdempotencyRepository(store.Object);

        var reservation = await repository.ReserveAsync(
            CreateKey(),
            CreateHash('A'),
            CreateScope(),
            CancellationToken.None);

        Assert.Equal(WorkflowIdempotencyResolution.Conflict, reservation.Resolution);
        Assert.Null(reservation.CanonicalResult);
        store.Verify(value => value.CompleteAsync(
            It.IsAny<long>(),
            It.IsAny<WorkflowPayloadHash>(),
            It.IsAny<long>(),
            It.IsAny<CompleteWorkflowTaskResult>(),
            It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CompleteAsync_PersistsTheCanonicalResultForAReservedRecord()
    {
        var store = CreateStore();
        store.Setup(value => value.CompleteAsync(
                91L,
                It.IsAny<WorkflowPayloadHash>(),
                1001L,
                It.IsAny<CompleteWorkflowTaskResult>(),
                It.IsAny<WorkflowTransitionScope>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var repository = new WorkflowIdempotencyRepository(store.Object);
        var result = CreateResult();

        await repository.CompleteAsync(
            new WorkflowIdempotencyReservation(WorkflowIdempotencyResolution.Proceed, 91L, null),
            CreateHash('A'),
            1001L,
            result,
            CreateScope(),
            CancellationToken.None);

        store.Verify(value => value.CompleteAsync(
            91L,
            It.Is<WorkflowPayloadHash>(hash => hash.Value == CreateHash('A').Value),
            1001L,
            result,
            It.IsAny<WorkflowTransitionScope>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void CanonicalResult_DeserializesLegacyNormalAndNewFinalRecords()
    {
        const string legacyNormalJson = """
            {"ClosedTaskId":501,"SuccessorTaskId":777,"RadicacionUpdated":true,"ConsistencyMode":1,"AuditLogId":888}
            """;
        var legacyNormal = JsonSerializer.Deserialize<CompleteWorkflowTaskResult>(legacyNormalJson);
        var final = CompleteWorkflowTaskResult.Final(
            closedTaskId: 501,
            finalStateId: 779,
            radicacionUpdated: true,
            consistencyMode: WorkflowTransitionConsistencyMode.AtomicRequired,
            auditLogId: 889);
        var replayedFinal = JsonSerializer.Deserialize<CompleteWorkflowTaskResult>(
            JsonSerializer.Serialize(final));

        Assert.NotNull(legacyNormal);
        Assert.Equal(777, legacyNormal!.SuccessorTaskId);
        Assert.Equal(777, legacyNormal.CreatedStateId);
        Assert.Equal(WorkflowTransitionOperation.Normal, legacyNormal.Operation);
        Assert.Equal(final, replayedFinal);
        Assert.Equal(779, replayedFinal!.CreatedStateId);
        Assert.Null(replayedFinal.SuccessorTaskId);
        Assert.Equal(WorkflowTransitionOperation.Final, replayedFinal.Operation);
    }

    private static Mock<IWorkflowIdempotencyStore> CreateStore() =>
        new(MockBehavior.Strict);

    private static WorkflowIdempotencyKey CreateKey() => new(
        taskId: 501,
        workflowUserId: 71,
        operation: WorkflowTransitionOperation.Normal,
        clientRequestId: "idempotency-key-501");

    private static WorkflowPayloadHash CreateHash(char character) =>
        new(new string(character, 64));

    private static CompleteWorkflowTaskResult CreateResult() => new(
        ClosedTaskId: 501,
        SuccessorTaskId: 777,
        RadicacionUpdated: true,
        ConsistencyMode: WorkflowTransitionConsistencyMode.AtomicRequired,
        AuditLogId: 888);

    private static WorkflowTransitionScope CreateScope()
    {
        var connection = new Mock<IDbConnection>().Object;
        var transaction = new Mock<IDbTransaction>().Object;
        var session = new Mock<IWorkflowMySqlTransactionSession>(MockBehavior.Strict);
        session.SetupGet(value => value.Connection).Returns(connection);
        session.SetupGet(value => value.Transaction).Returns(transaction);
        session.Setup(value => value.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        session.Setup(value => value.DisposeAsync()).Returns(ValueTask.CompletedTask);

        var sessionFactory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        sessionFactory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(session.Object);

        WorkflowTransitionScope? capturedScope = null;
        var unitOfWork = new MySqlWorkflowTransitionUnitOfWork(sessionFactory.Object);
        unitOfWork.ExecuteAsync(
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
