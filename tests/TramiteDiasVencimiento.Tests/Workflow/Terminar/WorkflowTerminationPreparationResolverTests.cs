using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminationPreparationResolverTests
{
    [Fact]
    public async Task ResolveAsync_PreparesOrdinaryManualNormalFromServerFacts()
    {
        var harness = CreateHarness(CreateTask());

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.Equal("WF", result.WorkflowAlias);
        Assert.False(result.RequiresRadicacionUpdate);
        Assert.Equal(44, result.Successor!.ActivityId);
        Assert.Equal(18, result.Successor.WorkflowGroupId);
        Assert.Null(result.Successor.WorkflowUserId);
    }

    [Fact]
    public async Task ResolveAsync_RejectsDifferentPersistentOwnerBeforeConnectorRead()
    {
        var harness = CreateHarness(CreateTask() with { WorkflowUserId = 72 }, setupDownstream: false);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.AccessDenied, result.Status);
        harness.Connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_RemainsFailClosedWhenDaPolicyIsPresentWithoutStatePlan()
    {
        var harness = CreateHarness(CreateTask() with { RadicacionActivityState = 1 });

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.PreparationUnavailable, result.Status);
    }

    [Theory]
    [InlineData(WorkflowNormalDestinationPolicy.ResponsibleUser, WorkflowVirtualDestinationKind.ResponsibleUser)]
    [InlineData(WorkflowNormalDestinationPolicy.FilingResponsibleUser, WorkflowVirtualDestinationKind.FilingResponsibleUser)]
    public async Task ResolveAsync_UsesTrustedVirtualDestinationAcrossWfAndDa(
        WorkflowNormalDestinationPolicy policy,
        WorkflowVirtualDestinationKind kind)
    {
        var harness = CreateHarness(CreateTask(), virtualPolicy: policy);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.True(result.UsesVirtualDestinationPolicy);
        Assert.Equal(91, result.Successor!.WorkflowUserId);
        Assert.Null(result.Successor.WorkflowGroupId);
        Assert.Equal(55, result.Successor.ActivityId);
        harness.VirtualDestination.Verify(value => value.ResolveAsync(
            kind, 100, 22, "WF", "DA", It.IsAny<CancellationToken>()), Times.Once);
        harness.Destination.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_RejectsVirtualDestinationWhenAnyPersistedRelationIsMissing()
    {
        var harness = CreateHarness(
            CreateTask(),
            virtualPolicy: WorkflowNormalDestinationPolicy.ResponsibleUser,
            virtualResult: new(WorkflowVirtualDestinationStatus.Missing, 0, 0, 0));

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.ManagedDestinationUnavailable, result.Status);
        harness.Requirements.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ResolveAsync_FlowVirtualDestinationCreatesSuccessorWithResponsibleFlowContext()
    {
        var connector = CreateFlowConnector();
        var harness = CreateHarness(
            CreateTask() with { FlowId = 20, FlowActivityId = 39, FlowWorkflowUserId = 71 },
            virtualPolicy: WorkflowNormalDestinationPolicy.FilingResponsibleUser,
            connector: connector);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.Ready, result.Status);
        Assert.True(result.UsesVirtualDestinationPolicy);
        Assert.Equal(130, result.Successor!.ActivityId);
        Assert.Equal(20, result.Successor.FlowId);
        Assert.Equal(177, result.Successor.FlowActivityId);
        Assert.Equal(91, result.Successor.FlowWorkflowUserId);
        Assert.Equal(91, result.Successor.WorkflowUserId);
        Assert.Null(result.Successor.WorkflowGroupId);
        harness.VirtualDestination.Verify(value => value.ResolveAsync(
            WorkflowVirtualDestinationKind.FilingResponsibleUser,
            100, 22, "WF", "DA", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResolveAsync_RejectsFlowWhenPersistedUsersContradict()
    {
        var harness = CreateHarness(
            CreateTask() with { WorkflowUserId = 72, FlowId = 20, FlowActivityId = 39, FlowWorkflowUserId = 71 },
            setupDownstream: false);

        var result = await harness.Resolver.ResolveAsync(CreateCommand(), CancellationToken.None);

        Assert.Equal(WorkflowTerminationPreparationStatus.AccessDenied, result.Status);
        harness.Connectors.VerifyNoOtherCalls();
    }

    private static Harness CreateHarness(
        WorkflowTerminationPreparationTask task,
        bool setupDownstream = true,
        WorkflowNormalDestinationPolicy virtualPolicy = WorkflowNormalDestinationPolicy.Ordinary,
        WorkflowVirtualDestinationResult? virtualResult = null,
        ResolvedTransitionConnector? connector = null)
    {
        connector ??= CreateConnector();
        var currentUser = new Mock<ICurrentUserService>(MockBehavior.Strict);
        currentUser.Setup(value => value.GetClaimValue("defaulaliaswf")).Returns("WF");
        if (virtualPolicy != WorkflowNormalDestinationPolicy.Ordinary)
            currentUser.Setup(value => value.GetClaimValue("defaulalias")).Returns("DA");
        var tasks = new Mock<IWorkflowTerminationPreparationTaskRepository>(MockBehavior.Strict);
        tasks.Setup(value => value.FindSelectedActiveAsync(100, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([task]);
        var connectors = new Mock<ITransitionConnectorResolver>(MockBehavior.Strict);
        var activityPolicy = new Mock<IWorkflowActivityDestinationPolicyResolver>(MockBehavior.Strict);
        var destination = new Mock<IWorkflowSuccessorDestinationResolver>(MockBehavior.Strict);
        var virtualDestination = new Mock<IWorkflowVirtualDestinationRepository>(MockBehavior.Strict);
        var requirements = new Mock<IWorkflowDocumentRequirementEvaluator>(MockBehavior.Strict);
        if (setupDownstream)
        {
            connectors.Setup(value => value.ResolveAsync(It.IsAny<TransitionResolutionContext>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([connector]);
            activityPolicy.Setup(value => value.ResolveAsync(connector.DestinationActivityId, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ResolvedWorkflowActivityPolicy(
                    new WorkflowActivityMetadata(connector.DestinationActivityId, 2, "NORMAL", virtualPolicy.ToString(), 0, false),
                    virtualPolicy));
            if (virtualPolicy == WorkflowNormalDestinationPolicy.Ordinary)
            {
                destination.Setup(value => value.ResolveOrdinaryAsync(
                        It.IsAny<ResolvedTransitionConnector>(), 22, "WF", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowSuccessorDestinationResult(
                        WorkflowSuccessorDestinationStatus.Ready, null, 18));
            }
            else
            {
                virtualDestination.Setup(value => value.ResolveAsync(
                        It.IsAny<WorkflowVirtualDestinationKind>(), 100, 22, "WF", "DA", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(virtualResult ?? new(
                        WorkflowVirtualDestinationStatus.Ready, 91, 19, 55));
            }
            if (virtualPolicy == WorkflowNormalDestinationPolicy.Ordinary
                || (virtualResult?.IsReady ?? true))
            {
                requirements.Setup(value => value.EvaluateAsync(
                        It.IsAny<ResolvedTransitionConnector>(),
                        It.IsAny<WorkflowDocumentRequirementContext>(),
                        It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new WorkflowDocumentRequirementEvaluationResult(
                        true, new HashSet<string>(), []));
            }
        }

        return new Harness(
            new WorkflowTerminationPreparationResolver(
                currentUser.Object, tasks.Object, connectors.Object, activityPolicy.Object,
                destination.Object, virtualDestination.Object, requirements.Object),
            connectors,
            virtualDestination,
            destination,
            requirements);
    }

    private static WorkflowTerminationPreparationTask CreateTask() => new(
        9, 100, 22, 33, 71, 0, 0, 0, 0, 0, 0, 5);

    private static CompleteWorkflowTaskCommand CreateCommand() => new(
        100, 71, 9, 7, null, null,
        new WorkflowIdempotencyKey(100, 71, WorkflowTransitionOperation.Normal, "key"),
        new WorkflowPayloadHash(new string('A', 64)));

    private static ResolvedTransitionConnector CreateConnector() => new(
        7, 33, 44, null, null, null, null, 0, ConnectorSource.Ruta, true,
        new ConnectorRuleSet(false, false, false, false, false, false, false, false,
            new HashSet<string>(), new Dictionary<string, string>()));

    private static ResolvedTransitionConnector CreateFlowConnector() => new(
        7, 92, 130, 39, 177, null, null, 0, ConnectorSource.Flujo, true,
        new ConnectorRuleSet(false, false, false, false, false, false, false, false,
            new HashSet<string>(), new Dictionary<string, string>()));

    private sealed record Harness(
        WorkflowTerminationPreparationResolver Resolver,
        Mock<ITransitionConnectorResolver> Connectors,
        Mock<IWorkflowVirtualDestinationRepository> VirtualDestination,
        Mock<IWorkflowSuccessorDestinationResolver> Destination,
        Mock<IWorkflowDocumentRequirementEvaluator> Requirements);
}
