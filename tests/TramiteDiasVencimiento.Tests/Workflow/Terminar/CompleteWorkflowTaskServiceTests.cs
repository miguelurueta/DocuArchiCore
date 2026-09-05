using System.Data;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class CompleteWorkflowTaskServiceTests
{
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
        harness.Successor.Setup(value => value.CreateAsync(It.IsAny<TrustedWorkflowSuccessorInstruction>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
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
        harness.Session.Verify(value => value.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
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

    private static Harness CreateReadyHarness(
        WorkflowTerminationPreparationStatus status = WorkflowTerminationPreparationStatus.Ready,
        IReadOnlyList<ResolvedTransitionConnector>? connectors = null,
        WorkflowTopologyGateResult? topologyResult = null)
    {
        var preparation = new Mock<IWorkflowTerminationPreparationResolver>(MockBehavior.Strict);
        preparation.Setup(value => value.ResolveAsync(It.IsAny<CompleteWorkflowTaskCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreatePreparation(status));
        var connectorResolver = new Mock<ITransitionConnectorResolver>(MockBehavior.Strict);
        if (status == WorkflowTerminationPreparationStatus.Ready)
        {
            connectorResolver.Setup(value => value.ResolveAsync(It.IsAny<TransitionResolutionContext>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(connectors ?? [CreateConnector()]);
        }
        var rules = new Mock<ITransitionRuleValidator>(MockBehavior.Strict);
        if (status == WorkflowTerminationPreparationStatus.Ready && (connectors ?? [CreateConnector()]).Count > 0)
        {
            rules.Setup(value => value.ValidateAsync(
                    It.IsAny<ResolvedTransitionConnector>(), It.IsAny<IReadOnlySet<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ConnectorRuleValidationResult(CreateConnector(), true, [], [], []));
        }
        var topology = new Mock<IWorkflowAtomicTopologyGate>(MockBehavior.Strict);
        if (status == WorkflowTerminationPreparationStatus.Ready && (connectors ?? [CreateConnector()]).Count > 0)
        {
            topology.Setup(value => value.ResolveAsync(It.IsAny<TrustedWorkflowTopologyRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(topologyResult ?? new WorkflowTopologyGateResult(true, WorkflowTopologyFailure.None, CreateTopology()));
        }
        var idempotency = new Mock<IWorkflowIdempotencyRepository>(MockBehavior.Strict);
        var tasks = new Mock<IWorkflowTaskTransitionRepository>(MockBehavior.Strict);
        var successor = new Mock<IWorkflowSuccessorTaskRepository>(MockBehavior.Strict);
        var radicacion = new Mock<IWorkflowRadicacionTransitionRepository>(MockBehavior.Strict);
        var audit = new Mock<IWorkflowTerminationAuditRepository>(MockBehavior.Strict);
        var session = new Mock<IWorkflowMySqlTransactionSession>(MockBehavior.Strict);
        session.SetupGet(value => value.Connection).Returns(new Mock<IDbConnection>().Object);
        session.SetupGet(value => value.Transaction).Returns(new Mock<IDbTransaction>().Object);
        session.Setup(value => value.DisposeAsync()).Returns(ValueTask.CompletedTask);
        var factory = new Mock<IWorkflowMySqlTransactionSessionFactory>(MockBehavior.Strict);
        factory.Setup(value => value.OpenAsync("WF", It.IsAny<CancellationToken>())).ReturnsAsync(session.Object);

        var service = new CompleteWorkflowTaskService(
            preparation.Object,
            connectorResolver.Object,
            rules.Object,
            topology.Object,
            new MySqlWorkflowTransitionUnitOfWork(factory.Object),
            idempotency.Object,
            tasks.Object,
            successor.Object,
            radicacion.Object,
            audit.Object);

        return new Harness(service, connectorResolver, rules, idempotency, tasks, successor, radicacion, audit, session, factory);
    }

    private static CompleteWorkflowTaskCommand CreateCommand()
    {
        var key = new WorkflowIdempotencyKey(501, 71, WorkflowTransitionOperation.Normal, "test-key");
        return new CompleteWorkflowTaskCommand(
            501, 71, 901, 44, null, null, key,
            new WorkflowPayloadHash(new string('a', 64)));
    }

    private static TrustedWorkflowTerminationPreparation CreatePreparation(WorkflowTerminationPreparationStatus status) => new(
        status,
        "WF",
        null,
        false,
        new TransitionResolutionContext(501, 71, 22, 33, 0, 0, null, "WF"),
        0,
        false,
        new TrustedWorkflowSuccessorInstruction(22, 44, 71, 0, 0, 0, 0, 0, 0),
        null,
        new HashSet<string>(StringComparer.Ordinal));

    private static ResolvedTransitionConnector CreateConnector() => new(
        44, 33, 44, 0, 0, null, null, 1, ConnectorSource.Ruta, true,
        new ConnectorRuleSet(false, false, false, false, false, false, false, false,
            new HashSet<string>(StringComparer.Ordinal), new Dictionary<string, string>()));

    private static WorkflowLockedActiveTask CreateActiveTask() => new(901, 501, 22, 33, 71, 0, 0, 0);

    private static WorkflowAtomicTopology CreateTopology() => new(
        "WF", "trusted_workflow_schema", new MySqlEndpointIdentity("trusted-server", 3306, "mysql"),
        null, null, null, false, true, false, false, true);

    private sealed record Harness(
        CompleteWorkflowTaskService Service,
        Mock<ITransitionConnectorResolver> Connectors,
        Mock<ITransitionRuleValidator> Rules,
        Mock<IWorkflowIdempotencyRepository> Idempotency,
        Mock<IWorkflowTaskTransitionRepository> Tasks,
        Mock<IWorkflowSuccessorTaskRepository> Successor,
        Mock<IWorkflowRadicacionTransitionRepository> Radicacion,
        Mock<IWorkflowTerminationAuditRepository> Audit,
        Mock<IWorkflowMySqlTransactionSession> Session,
        Mock<IWorkflowMySqlTransactionSessionFactory> SessionFactory);
}
