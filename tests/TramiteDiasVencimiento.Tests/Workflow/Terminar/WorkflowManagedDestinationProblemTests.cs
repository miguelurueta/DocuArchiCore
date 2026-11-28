using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed partial class WorkflowManagedDestinationResolverTests
{
    [Theory]
    [InlineData(WorkflowManagedRepositoryStatus.Missing, WorkflowManagedDestinationProblem.RadicationMissing)]
    [InlineData(WorkflowManagedRepositoryStatus.Ambiguous, WorkflowManagedDestinationProblem.RadicationAmbiguous)]
    [InlineData(WorkflowManagedRepositoryStatus.InvalidConfiguration, WorkflowManagedDestinationProblem.RadicationInvalidConfiguration)]
    public async Task Scrum488_ResolvedorCompartido_ConservaDistincionDeVinculo(WorkflowManagedRepositoryStatus status, WorkflowManagedDestinationProblem expected)
    {
        var repository = ReadyRepository();
        repository.Setup(x => x.ResolveRadicacionAsync(17, 19, 29, "RAD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedRadicacionRow>(status, null));
        var result = await Create(repository.Object).ResolveAsync(Request(), CancellationToken.None);
        Assert.Equal(expected, result.Problem); Assert.False(result.IsReady);
        Assert.Equal(status == WorkflowManagedRepositoryStatus.InvalidConfiguration ? WorkflowManagedDestinationStatus.InvalidConfiguration : WorkflowManagedDestinationStatus.RadicacionUnavailable, result.Status);
    }

    [Theory]
    [InlineData(WorkflowManagedRepositoryStatus.Missing, WorkflowManagedDestinationProblem.DestinationMissing)]
    [InlineData(WorkflowManagedRepositoryStatus.Ambiguous, WorkflowManagedDestinationProblem.DestinationAmbiguous)]
    [InlineData(WorkflowManagedRepositoryStatus.InvalidConfiguration, WorkflowManagedDestinationProblem.DestinationInvalidConfiguration)]
    public async Task Scrum488_ResolvedorCompartido_ConservaDistincionDeDestino(WorkflowManagedRepositoryStatus status, WorkflowManagedDestinationProblem expected)
    {
        var repository = ReadyRepository();
        repository.Setup(x => x.ResolveDestinationAsync(30, 5, "RAD", "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedDestinationRow>(status, null));
        var result = await Create(repository.Object).ResolveAsync(Request(), CancellationToken.None);
        Assert.Equal(expected, result.Problem); Assert.False(result.IsReady);
        Assert.Equal(status == WorkflowManagedRepositoryStatus.InvalidConfiguration ? WorkflowManagedDestinationStatus.InvalidConfiguration : WorkflowManagedDestinationStatus.DestinationUnavailable, result.Status);
    }
}
