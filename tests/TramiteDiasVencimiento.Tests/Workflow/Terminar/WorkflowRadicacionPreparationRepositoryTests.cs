using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowRadicacionPreparationRepositoryTests
{
    [Fact]
    public async Task ResolveAsync_NotRequiredDoesNotReadDa()
    {
        var store = new Mock<IWorkflowRadicacionPreparationStore>(MockBehavior.Strict);
        var repository = new WorkflowRadicacionPreparationRepository(store.Object);

        var result = await repository.ResolveAsync(false, 501, 0, 2, null, CancellationToken.None);

        Assert.Equal(WorkflowRadicacionPreparationStatus.NotRequired, result.Status);
        Assert.Null(result.Transition);
        store.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, WorkflowRadicacionPreparationStatus.Missing)]
    [InlineData(2, WorkflowRadicacionPreparationStatus.Ambiguous)]
    public async Task ResolveAsync_RejectsCardinalityDifferentFromOne(
        int rowCount,
        WorkflowRadicacionPreparationStatus expectedStatus)
    {
        var rows = Enumerable.Range(1, rowCount)
            .Select(index => new WorkflowRadicacionPreparationRow(index, 501, 0))
            .ToArray();
        var store = new Mock<IWorkflowRadicacionPreparationStore>(MockBehavior.Strict);
        store.Setup(value => value.FindAsync(501, 0, "RA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(rows);
        var repository = new WorkflowRadicacionPreparationRepository(store.Object);

        var result = await repository.ResolveAsync(true, 501, 0, 2, "RA", CancellationToken.None);

        Assert.Equal(expectedStatus, result.Status);
        Assert.Null(result.Transition);
    }

    [Fact]
    public async Task ResolveAsync_ExactlyOneBuildsTrustedConditionalTransition()
    {
        var store = new Mock<IWorkflowRadicacionPreparationStore>(MockBehavior.Strict);
        store.Setup(value => value.FindAsync(501, 0, "RA", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new WorkflowRadicacionPreparationRow(991, 501, 0)]);
        var repository = new WorkflowRadicacionPreparationRepository(store.Object);

        var result = await repository.ResolveAsync(true, 501, 0, 2, "RA", CancellationToken.None);

        Assert.Equal(WorkflowRadicacionPreparationStatus.Ready, result.Status);
        Assert.Equal(new TrustedRadicacionStateTransition(991, 501, 0, 2), result.Transition);
    }
}
