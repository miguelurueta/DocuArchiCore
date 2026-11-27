using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Radicacion.Terminar;

public sealed partial class WorkflowManagedDestinationPolicyResolverTests
{
    [Fact]
    public async Task ResolveAsync_Ready_EmitsCanonicalPolicyContext()
    {
        var functional = new Mock<IWorkflowManagedDestinationResolver>(MockBehavior.Strict);
        var tokens = new Mock<IManagedDestinationPreviewTokenService>(MockBehavior.Strict);
        WorkflowManagedDestinationRequest? captured = null;
        var ready = ReadyResolution();
        functional.Setup(value => value.ResolveAsync(
                It.IsAny<WorkflowManagedDestinationRequest>(), It.IsAny<CancellationToken>()))
            .Callback<WorkflowManagedDestinationRequest, CancellationToken>((value, _) => captured = value)
            .ReturnsAsync(ready);
        tokens.Setup(value => value.Issue(ready)).Returns("protected-preview");
        var resolver = new WorkflowManagedDestinationPolicyResolver(functional.Object, tokens.Object);

        var result = await resolver.ResolveAsync(
            new WorkflowTerminationPolicyRequest
            {
                IdEstadoRadicado = 801,
                IdTareaWorkflow = 501,
                IdPlantilla = 41,
                IdUsuarioGestion = 71,
                DefaultRadicacionAlias = "RAD",
                DefaultWorkflowAlias = "WF",
                Mode = RadicationCompletionMode.WorkflowManagedDestination
            },
            new WorkflowPreviewIdentity(71, 91, 12, 22, "WF"),
            new WorkflowPreviewTaskRow
            {
                StateId = 17,
                TaskId = 501,
                RouteId = 22,
                ActivityId = 33,
                WorkflowUserId = 91
            },
            CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal("501", result.TaskId);
        Assert.Equal(17, result.TokenVersion);
        Assert.Equal("1.0", result.PolicyVersion);
        Assert.Equal("Destino - Gestión", result.DestinationLabel);
        Assert.Equal("protected-preview", result.PreviewToken);
        Assert.Equal("/api/workflow/tareas/501/terminaciones", result.CommandUri);
        Assert.Equal(41, captured!.TemplateId);
        Assert.Equal("RAD", captured.RadicacionAlias);
        Assert.Equal("WF", captured.WorkflowAlias);
    }

    private static WorkflowManagedDestinationResolution ReadyResolution() => new()
    {
        Status = WorkflowManagedDestinationStatus.Ready,
        RadicacionStateId = 801,
        TaskId = 501,
        TokenVersion = 17,
        ManagementActorId = 71,
        WorkflowActorId = 91,
        RouteId = 22,
        SourceActivityId = 33,
        ResponseId = 601,
        TemplateId = 41,
        InternalResponsibleId = 81,
        DestinationWorkflowUserId = 92,
        DestinationWorkflowGroupId = 12,
        DestinationActivityId = 44,
        DestinationLabel = "Destino - Gestión",
        PolicyVersion = "1.0",
        Fingerprint = new string('A', 64),
        SuccessorPlan = new ManagedDestinationSuccessorPlan(22, 44, 92, 12)
    };
}
