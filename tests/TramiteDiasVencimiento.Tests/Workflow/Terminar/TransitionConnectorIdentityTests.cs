using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class TransitionConnectorIdentityTests
{
    private static readonly TransitionResolutionContext Context = new(100, 99, 7, 10, null, null, 999, "WF");

    [Theory]
    [InlineData(WorkflowPreviewAuthorizationStatus.Denied, TransitionConnectorSelectionStatus.AccessDenied)]
    [InlineData(WorkflowPreviewAuthorizationStatus.ConfigurationIncomplete, TransitionConnectorSelectionStatus.ConfigurationIncomplete)]
    [InlineData(WorkflowPreviewAuthorizationStatus.UnexpectedFailure, TransitionConnectorSelectionStatus.UnexpectedFailure)]
    public async Task IdentityRejectionDoesNotReadTasksOrConnectors(
        WorkflowPreviewAuthorizationStatus authorizationStatus, TransitionConnectorSelectionStatus expected)
    {
        var authorization = new Mock<IWorkflowPreviewAuthorizationService>();
        authorization.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(authorizationStatus));
        var tasks = new Mock<IWorkflowTaskPreviewRepository>(MockBehavior.Strict);
        var connectors = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        var resolver = new TransitionConnectorResolver(connectors.Object, authorization.Object, tasks.Object);

        var result = await resolver.ResolveSelectionAsync(Context, CancellationToken.None);

        Assert.Equal(expected, result.Status);
        Assert.Null(result.Source);
        Assert.Empty(result.Connectors);
        tasks.VerifyNoOtherCalls();
        connectors.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(98, 0)]
    [InlineData(99, 98)]
    [InlineData(0, 98)]
    [InlineData(0, 0)]
    public async Task ForeignMissingOrContradictoryOwnerDoesNotReadConnectors(int user, int flowUser)
    {
        var tasks = Tasks(new WorkflowPreviewTaskRow
            { TaskId = 100, WorkflowUserId = user, FlowWorkflowUserId = flowUser });
        var connectors = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        var resolver = new TransitionConnectorResolver(connectors.Object, Authorization().Object, tasks.Object);

        var result = await resolver.ResolveSelectionAsync(Context, CancellationToken.None);

        Assert.Equal(TransitionConnectorSelectionStatus.AccessDenied, result.Status);
        Assert.Null(result.Source);
        Assert.Empty(result.Connectors);
        connectors.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(98, "WF")]
    [InlineData(99, "OTHER")]
    public async Task SuppliedUserAndAliasCannotOverrideAuthenticatedIdentity(int user, string alias)
    {
        var tasks = new Mock<IWorkflowTaskPreviewRepository>(MockBehavior.Strict);
        var connectors = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        var resolver = new TransitionConnectorResolver(connectors.Object, Authorization().Object, tasks.Object);

        var result = await resolver.ResolveSelectionAsync(Context with { UserId = user, WorkflowAlias = alias }, CancellationToken.None);

        Assert.Equal(TransitionConnectorSelectionStatus.AccessDenied, result.Status);
        tasks.VerifyNoOtherCalls();
        connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task InvalidEffectiveGroupCannotBeReplacedByCallerGroup()
    {
        var tasks = new Mock<IWorkflowTaskPreviewRepository>(MockBehavior.Strict);
        var connectors = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        var resolver = new TransitionConnectorResolver(connectors.Object, Authorization(group: 0).Object, tasks.Object);

        var result = await resolver.ResolveSelectionAsync(Context, CancellationToken.None);

        Assert.Equal(TransitionConnectorSelectionStatus.ConfigurationIncomplete, result.Status);
        tasks.VerifyNoOtherCalls();
        connectors.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task IdentityIsReevaluatedOnEachCallIncludingCompatibilityAdapter()
    {
        var authorization = Authorization();
        authorization.SetupSequence(x => x.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Authorized,
                new WorkflowPreviewIdentity(1, 99, 4, 7, "WF")))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Denied));
        var connectors = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        connectors.Setup(x => x.GetRouteConnectorsAsync(7, 10, 4, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new RouteTransitionConnectorRecord { id_actividades_disponibles_envio = 1, id_Ruta = 7, DestinationActivityName = "Destino",
                Listado_Actividades_Workflow_Id_Actividad = 10, Id_Actividad_Siguiente = 11 } });
        var tasks = Tasks(new WorkflowPreviewTaskRow { TaskId = 100, WorkflowUserId = 99, StateId = 1, RouteId = 7, ActivityId = 10, FlowId = 0, RouteName = "_TEST" });
        tasks.Setup(x => x.ResolveConnectorSourceAsync(100, "_TEST", "WF", It.IsAny<CancellationToken>())).ReturnsAsync(new[] { new WorkflowPreviewSourceRow { FlowId = 0 } });
        var resolver = new TransitionConnectorResolver(connectors.Object, authorization.Object, tasks.Object);

        Assert.Single((await resolver.ResolveSelectionAsync(Context, CancellationToken.None)).Connectors);
        Assert.Empty(await resolver.ResolveAsync(Context, CancellationToken.None));
        connectors.Verify(x => x.GetRouteConnectorsAsync(7, 10, 4, "WF", It.IsAny<CancellationToken>()), Times.Once);
    }

    internal static TransitionConnectorResolver Create(ITransitionConnectorRepository repository,
        TransitionResolutionContext? context = null)
    {
        context ??= Context;
        var identity = new Mock<IWorkflowPreviewAuthorizationService>();
        identity.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Authorized,
                new WorkflowPreviewIdentity(1, context.UserId, 4, context.RouteId, context.WorkflowAlias!)));
        var tasks = new Mock<IWorkflowTaskPreviewRepository>();
        tasks.Setup(x => x.FindSelectedActiveAsync(context.TaskId, context.WorkflowAlias!, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowPreviewTaskRow { TaskId = context.TaskId, WorkflowUserId = context.UserId,
                StateId = context.StateId > 0 ? context.StateId : 1, RouteId = context.RouteId,
                RouteName = "_TEST", ActivityId = context.SourceActivityId,
                FlowId = context.WorkflowId.GetValueOrDefault(), FlowActivityId = context.SourceFlowActivityId.GetValueOrDefault() } });
        tasks.Setup(x => x.ResolveConnectorSourceAsync(context.TaskId, "_TEST", context.WorkflowAlias!, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowPreviewSourceRow { FlowId = context.WorkflowId.GetValueOrDefault() } });
        tasks.Setup(x => x.FindFlowActivityAsync(It.IsAny<int>(), context.WorkflowAlias!, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new WorkflowFlowActivityRow { FlowActivityId = context.SourceFlowActivityId,
                FlowId = context.WorkflowId, ActivityId = context.SourceActivityId } });
        return new(repository, identity.Object, tasks.Object);
    }

    private static Mock<IWorkflowPreviewAuthorizationService> Authorization(int group = 4)
    {
        var mock = new Mock<IWorkflowPreviewAuthorizationService>();
        mock.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Authorized,
                new WorkflowPreviewIdentity(1, 99, group, 7, "WF")));
        return mock;
    }

    private static Mock<IWorkflowTaskPreviewRepository> Tasks(params WorkflowPreviewTaskRow[] rows)
    {
        var mock = new Mock<IWorkflowTaskPreviewRepository>(MockBehavior.Strict);
        mock.Setup(x => x.FindSelectedActiveAsync(100, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(rows);
        return mock;
    }
}
