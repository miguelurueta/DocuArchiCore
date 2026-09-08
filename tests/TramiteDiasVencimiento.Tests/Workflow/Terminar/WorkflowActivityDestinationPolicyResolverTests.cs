using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowActivityDestinationPolicyResolverTests
{
    [Theory]
    [InlineData("NORMAL", WorkflowNormalDestinationPolicy.Ordinary)]
    [InlineData("AUTOMATICA", WorkflowNormalDestinationPolicy.Ordinary)]
    [InlineData("FINAL", WorkflowNormalDestinationPolicy.Ordinary)]
    [InlineData("REASIGNACION", WorkflowNormalDestinationPolicy.Ordinary)]
    [InlineData("OTRA", WorkflowNormalDestinationPolicy.Ordinary)]
    [InlineData("USUARIORESPONSABLE", WorkflowNormalDestinationPolicy.ResponsibleUser)]
    [InlineData("usuarioresponsableradicador", WorkflowNormalDestinationPolicy.FilingResponsibleUser)]
    public async Task ResolveAsync_UsesNormalByDefaultAndOnlySelectsVirtualDestinationPolicy(
        string activityTypeName,
        WorkflowNormalDestinationPolicy expected)
    {
        var repository = new Mock<IWorkflowActivityMetadataRepository>(MockBehavior.Strict);
        repository.Setup(value => value.FindAsync(31, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new WorkflowActivityMetadata(31, 7, "TYPE", activityTypeName, 2, true)]);
        var resolver = new WorkflowActivityDestinationPolicyResolver(repository.Object);

        var result = await resolver.ResolveAsync(31, "WF", CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(expected, result.DestinationPolicy);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task ResolveAsync_RequiresExactlyOnePhysicalActivityRelation(int count)
    {
        var rows = Enumerable.Range(1, count)
            .Select(index => new WorkflowActivityMetadata(31, index, "TYPE", "NORMAL", 2, false))
            .ToArray();
        var repository = new Mock<IWorkflowActivityMetadataRepository>(MockBehavior.Strict);
        repository.Setup(value => value.FindAsync(31, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(rows);
        var resolver = new WorkflowActivityDestinationPolicyResolver(repository.Object);

        var result = await resolver.ResolveAsync(31, "WF", CancellationToken.None);

        Assert.Null(result);
    }
}
