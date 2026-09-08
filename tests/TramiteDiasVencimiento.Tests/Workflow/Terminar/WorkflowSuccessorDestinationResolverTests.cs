using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowSuccessorDestinationResolverTests
{
    [Fact]
    public async Task ResolveOrdinaryAsync_UsesPersistedActiveFlowUser()
    {
        var repository = new Mock<IWorkflowSuccessorDestinationRepository>(MockBehavior.Strict);
        repository.Setup(value => value.IsActiveUserAsync(71, 22, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var connector = CreateConnector() with { DestinationWorkflowUserId = 71 };

        var result = await new WorkflowSuccessorDestinationResolver(repository.Object)
            .ResolveOrdinaryAsync(connector, 22, "WF", CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.Equal(71, result.WorkflowUserId);
        Assert.Null(result.WorkflowGroupId);
        repository.Verify(value => value.FindActiveGroupsAsync(
            It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ResolveOrdinaryAsync_UsesExactlyOnePersistedActiveGroup()
    {
        var repository = new Mock<IWorkflowSuccessorDestinationRepository>(MockBehavior.Strict);
        repository.Setup(value => value.FindActiveGroupsAsync(22, 44, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new WorkflowSuccessorGroupRow(18, 22, 44)]);

        var result = await new WorkflowSuccessorDestinationResolver(repository.Object)
            .ResolveOrdinaryAsync(CreateConnector(), 22, "WF", CancellationToken.None);

        Assert.True(result.IsReady);
        Assert.Null(result.WorkflowUserId);
        Assert.Equal(18, result.WorkflowGroupId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task ResolveOrdinaryAsync_RejectsMissingOrAmbiguousGroup(int count)
    {
        var repository = new Mock<IWorkflowSuccessorDestinationRepository>(MockBehavior.Strict);
        var groups = Enumerable.Range(1, count).Select(id => new WorkflowSuccessorGroupRow(id, 22, 44)).ToArray();
        repository.Setup(value => value.FindActiveGroupsAsync(22, 44, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(groups);

        var result = await new WorkflowSuccessorDestinationResolver(repository.Object)
            .ResolveOrdinaryAsync(CreateConnector(), 22, "WF", CancellationToken.None);

        Assert.False(result.IsReady);
        Assert.Equal(count == 0 ? WorkflowSuccessorDestinationStatus.Missing : WorkflowSuccessorDestinationStatus.Ambiguous, result.Status);
    }

    [Fact]
    public async Task ResolveOrdinaryAsync_RejectsBalancingBeforeGroupLookup()
    {
        var repository = new Mock<IWorkflowSuccessorDestinationRepository>(MockBehavior.Strict);
        var connector = CreateConnector() with { Rules = CreateRules() with { ValidatesBalancing = true } };

        var result = await new WorkflowSuccessorDestinationResolver(repository.Object)
            .ResolveOrdinaryAsync(connector, 22, "WF", CancellationToken.None);

        Assert.Equal(WorkflowSuccessorDestinationStatus.BalancingDeferred, result.Status);
        repository.VerifyNoOtherCalls();
    }

    private static ResolvedTransitionConnector CreateConnector() => new(
        7, 33, 44, null, null, null, null, 0, ConnectorSource.Ruta, true, CreateRules());

    private static ConnectorRuleSet CreateRules() => new(
        false, false, false, false, false, false, false, false,
        new HashSet<string>(), new Dictionary<string, string>());
}
