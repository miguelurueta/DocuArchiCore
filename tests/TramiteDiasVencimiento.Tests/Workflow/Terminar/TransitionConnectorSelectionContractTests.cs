using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class TransitionConnectorSelectionContractTests
{
    private static TransitionResolutionContext Context => new(12, 7, 3, 9, null, null, 4, "WF")
        { StateId = 31, RouteName = "_CONTABILIDAD" };

    [Fact]
    public async Task ValidSourceWithoutConnectorsIsSuccessRatherThanConfigurationFailure()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        repository.Setup(x => x.GetRouteConnectorsAsync(3, 9, 4, "WF", CancellationToken.None))
            .ReturnsAsync(Array.Empty<RouteTransitionConnectorRecord>());
        ITransitionConnectorResolver resolver = TransitionConnectorIdentityTests.Create(repository.Object, Context);

        var result = await resolver.ResolveSelectionAsync(Context, CancellationToken.None);

        Assert.Equal(TransitionConnectorSelectionStatus.Success, result.Status);
        Assert.Equal(ConnectorSource.Ruta, result.Source);
        Assert.Empty(result.Connectors);
        Assert.Empty(await resolver.ResolveAsync(Context, CancellationToken.None));
    }

    [Fact]
    public async Task IncompleteFlowRejectsWithoutRouteFallback()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        var context = Context with { WorkflowId = 5, SourceFlowActivityId = null };
        var resolver = TransitionConnectorIdentityTests.Create(repository.Object, context);

        var result = await resolver.ResolveSelectionAsync(context, CancellationToken.None);

        Assert.Equal(TransitionConnectorSelectionStatus.ConfigurationIncomplete, result.Status);
        Assert.Null(result.Source);
        Assert.Empty(result.Connectors);
        Assert.Empty(await resolver.ResolveAsync(context, CancellationToken.None));
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RepositoryFailureReturnsTypedFailureAndAdapterPreservesTechnicalFailure()
    {
        var repository = new Mock<ITransitionConnectorRepository>();
        repository.Setup(x => x.GetRouteConnectorsAsync(3, 9, 4, "WF", CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("private persistence detail"));
        var resolver = TransitionConnectorIdentityTests.Create(repository.Object, Context);

        var result = await resolver.ResolveSelectionAsync(Context, CancellationToken.None);

        Assert.Equal(TransitionConnectorSelectionStatus.UnexpectedFailure, result.Status);
        Assert.Null(result.Source);
        Assert.Empty(result.Connectors);
        Assert.NotNull(result.Diagnostic);
        await Assert.ThrowsAsync<WorkflowPersistenceFailureException>(() => resolver.ResolveAsync(Context, CancellationToken.None));
    }

    [Fact]
    public async Task CancellationIsNotConvertedToFunctionalFailure()
    {
        var repository = new Mock<ITransitionConnectorRepository>(MockBehavior.Strict);
        var resolver = TransitionConnectorIdentityTests.Create(repository.Object, Context);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            resolver.ResolveSelectionAsync(Context, cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            resolver.ResolveAsync(Context, cancellation.Token));
        repository.VerifyNoOtherCalls();
    }
}
