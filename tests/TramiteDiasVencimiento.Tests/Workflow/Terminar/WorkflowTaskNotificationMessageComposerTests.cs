using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTaskNotificationMessageComposerTests
{
    [Fact]
    public void Compose_Individual_BuildsSubjectSafeHtmlAndRealText()
    {
        var projection = Projection(
            WorkflowTaskNotificationDestinationType.Individual,
            workflowUserId: 71,
            workflowGroupId: null,
            beneficiary: "Ciudadano <script>alert('x')</script>");
        var composer = new WorkflowTaskNotificationMessageComposer();

        var message = composer.Compose(projection);

        Assert.Equal(
            "Asignación de tarea: 2026-100 | Trámite: Solicitud | Remitente: Ciudadano <script>alert('x')</script>",
            message.Subject);
        Assert.Contains("Nueva tarea de usuario", message.TextBody, StringComparison.Ordinal);
        Assert.Contains("2026-100", message.TextBody, StringComparison.Ordinal);
        Assert.Contains("Solicitud", message.TextBody, StringComparison.Ordinal);
        Assert.Contains("Ciudadano <script>alert('x')</script>", message.TextBody, StringComparison.Ordinal);
        Assert.Contains("módulo Flujo de trabajo", message.TextBody, StringComparison.Ordinal);
        Assert.Contains("&lt;script&gt;alert(&#39;x&#39;)&lt;/script&gt;", message.HtmlBody, StringComparison.Ordinal);
        Assert.DoesNotContain("<script>", message.HtmlBody, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Compose_Group_IdentifiesGroupAndIncludesLegacyAssignmentNote()
    {
        var projection = Projection(
            WorkflowTaskNotificationDestinationType.Group,
            workflowUserId: null,
            workflowGroupId: 81,
            beneficiary: "Ciudadano") with
        {
            DestinationName = "Equipo <Norte>"
        };
        var composer = new WorkflowTaskNotificationMessageComposer();

        var message = composer.Compose(projection);

        Assert.Contains("Nueva tarea de tipo grupal", message.TextBody, StringComparison.Ordinal);
        Assert.Contains("grupo (Equipo <Norte>)", message.TextBody, StringComparison.Ordinal);
        Assert.Contains(
            "si esta tarea no aparece en su registro de tareas por trabajar",
            message.TextBody,
            StringComparison.Ordinal);
        Assert.Contains("grupo (Equipo &lt;Norte&gt;)", message.HtmlBody, StringComparison.Ordinal);
        Assert.DoesNotContain("<Norte>", message.HtmlBody, StringComparison.Ordinal);
    }

    [Fact]
    public void Compose_GroupWithoutTrustedName_FailsClosed()
    {
        var projection = Projection(
            WorkflowTaskNotificationDestinationType.Group,
            workflowUserId: null,
            workflowGroupId: 81,
            beneficiary: null);
        var composer = new WorkflowTaskNotificationMessageComposer();

        Assert.Throws<ArgumentException>(() => composer.Compose(projection));
    }

    private static WorkflowTaskNotificationProjection Projection(
        WorkflowTaskNotificationDestinationType destinationType,
        int? workflowUserId,
        int? workflowGroupId,
        string? beneficiary) => new(
            TaskId: 100,
            CreatedStateId: 205,
            RouteId: 22,
            ActivityId: 44,
            Radicado: "2026-100",
            Tramite: "Solicitud",
            Beneficiary: beneficiary,
            DestinationType: destinationType,
            WorkflowUserId: workflowUserId,
            WorkflowGroupId: workflowGroupId,
            EmailEnabled: true);
}
