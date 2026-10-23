using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowDocumentRequirementEvaluatorTests
{

    [Fact]
    public async Task Scrum428_DuplicateReadersAreConfigurationFailureWithoutInvokingEither()
    {
        var reader = new Mock<IWorkflowDocumentRequirementReader>(MockBehavior.Strict);
        reader.SetupGet(x => x.RequirementCode).Returns(WorkflowDocumentRequirementCodes.Authorization);
        var actual = await new WorkflowDocumentRequirementEvaluator([reader.Object, reader.Object])
            .EvaluateAsync(CreateConnector(true), CreateContext(), CancellationToken.None);
        Assert.False(actual.Allowed);
        Assert.Equal(WorkflowFailureCause.ReaderAmbiguous, actual.FailureCauses[WorkflowDocumentRequirementCodes.Authorization]);
        reader.Verify(x => x.ReadAsync(It.IsAny<WorkflowDocumentRequirementContext>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Scrum428_MissingReaderRetainsTypedReason()
    {
        var actual = await new WorkflowDocumentRequirementEvaluator([])
            .EvaluateAsync(CreateConnector(true), CreateContext(), CancellationToken.None);
        Assert.Equal(WorkflowFailureCause.ReaderMissing, actual.FailureCauses[WorkflowDocumentRequirementCodes.Authorization]);
    }

    [Fact]
    public async Task EvaluateAsync_DisabledRulesDoNotRequireReaders()
    {
        var evaluator = new WorkflowDocumentRequirementEvaluator([]);

        var result = await evaluator.EvaluateAsync(CreateConnector(), CreateContext(), CancellationToken.None);

        Assert.True(result.Allowed);
        Assert.Empty(result.Violations);
    }

    [Fact]
    public async Task EvaluateAsync_EnabledRuleWithoutReaderFailsClosed()
    {
        var evaluator = new WorkflowDocumentRequirementEvaluator([]);

        var result = await evaluator.EvaluateAsync(
            CreateConnector(requiresAuthorization: true), CreateContext(), CancellationToken.None);

        Assert.False(result.Allowed);
        var violation = Assert.Single(result.Violations);
        Assert.Equal("WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE", violation.Code);
        Assert.Equal(WorkflowDocumentRequirementCodes.Authorization, violation.Rule);
    }

    [Fact]
    public async Task EvaluateAsync_EnabledRuleContinuesOnlyWhenReaderConfirmsSatisfied()
    {
        var reader = new Mock<IWorkflowDocumentRequirementReader>(MockBehavior.Strict);
        reader.SetupGet(value => value.RequirementCode).Returns(WorkflowDocumentRequirementCodes.Authorization);
        reader.Setup(value => value.ReadAsync(CreateContext(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowRequirementReadResult(WorkflowRequirementReadStatus.Satisfied));
        var evaluator = new WorkflowDocumentRequirementEvaluator([reader.Object]);

        var result = await evaluator.EvaluateAsync(
            CreateConnector(requiresAuthorization: true), CreateContext(), CancellationToken.None);

        Assert.True(result.Allowed);
        Assert.Contains(WorkflowDocumentRequirementCodes.Authorization, result.SatisfiedRequirements);
    }

    [Theory]
    [InlineData(WorkflowRequirementReadStatus.Unsatisfied, "WORKFLOW_RULE_VALIDATION_FAILED")]
    [InlineData(WorkflowRequirementReadStatus.Indeterminate, "WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE")]
    public async Task EvaluateAsync_NonSatisfiedReaderResultRejects(
        WorkflowRequirementReadStatus status,
        string expectedCode)
    {
        var reader = new Mock<IWorkflowDocumentRequirementReader>(MockBehavior.Strict);
        reader.SetupGet(value => value.RequirementCode).Returns(WorkflowDocumentRequirementCodes.Authorization);
        reader.Setup(value => value.ReadAsync(It.IsAny<WorkflowDocumentRequirementContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowRequirementReadResult(status));
        var evaluator = new WorkflowDocumentRequirementEvaluator([reader.Object]);

        var result = await evaluator.EvaluateAsync(
            CreateConnector(requiresAuthorization: true), CreateContext(), CancellationToken.None);

        Assert.False(result.Allowed);
        Assert.Equal(expectedCode, Assert.Single(result.Violations).Code);
    }

    private static WorkflowDocumentRequirementContext CreateContext() =>
        new(100, 99, 5, 11, ConnectorSource.Ruta);

    private static ResolvedTransitionConnector CreateConnector(bool requiresAuthorization = false) => new(
        5, 10, 11, null, null, null, null, 0, ConnectorSource.Ruta, true,
        new ConnectorRuleSet(false, requiresAuthorization, false, false, false, false, false, false,
            new HashSet<string>(), new Dictionary<string, string>()));
}
