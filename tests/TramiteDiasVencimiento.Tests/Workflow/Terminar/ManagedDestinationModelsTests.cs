using MiApp.Models.Models.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class ManagedDestinationModelsTests
{
    [Fact]
    public void SuccessorPlan_RequiresServerDestinationWithoutConnectorIdentity()
    {
        var plan = new ManagedDestinationSuccessorPlan(
            routeId: 7,
            activityId: 11,
            workflowUserId: 13,
            workflowGroupId: 17);

        Assert.Equal(13, plan.WorkflowUserId);
        Assert.DoesNotContain(
            "Connector",
            typeof(ManagedDestinationSuccessorPlan).GetProperties()
                .Select(property => property.Name));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ManagedDestinationSuccessorPlan(7, 11, 0, 17));
    }

    [Fact]
    public void Resolution_IsReadyOnlyWhenSuccessorPlanMatchesTrustedDestination()
    {
        var resolution = ReadyResolution() with
        {
            SuccessorPlan = new ManagedDestinationSuccessorPlan(7, 11, 13, 17)
        };

        Assert.True(resolution.IsReady);
        Assert.False((resolution with { SuccessorPlan = null }).IsReady);
        Assert.False((resolution with
        {
            SuccessorPlan = new ManagedDestinationSuccessorPlan(7, 19, 13, 17)
        }).IsReady);
    }

    private static WorkflowManagedDestinationResolution ReadyResolution() => new()
    {
        Status = WorkflowManagedDestinationStatus.Ready,
        RadicacionStateId = 3,
        TaskId = 5,
        TokenVersion = 6,
        ManagementActorId = 8,
        WorkflowActorId = 9,
        RouteId = 7,
        SourceActivityId = 10,
        ResponseId = 12,
        TemplateId = 14,
        InternalResponsibleId = 15,
        DestinationWorkflowUserId = 13,
        DestinationWorkflowGroupId = 17,
        DestinationActivityId = 11,
        DestinationLabel = "Área de gestión",
        PolicyVersion = "managed-v1",
        Fingerprint = new string('A', 64)
    };
}
