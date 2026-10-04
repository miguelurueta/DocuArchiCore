using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTaskEmailDispatchRequestFactoryTests
{
    [Fact]
    public void Create_MapsTraceabilityRecipientsAndMessageWithoutSelectingSenderOrProvider()
    {
        var projection = Projection();
        WorkflowTaskNotificationRecipient[] recipients =
        [
            new(71, "first@example.com", "Primera"),
            new(72, "second@example.com", null)
        ];
        var message = new WorkflowTaskNotificationMessage(
            "Asignación de tarea",
            "<p>Contenido seguro</p>",
            "Contenido plano");
        var factory = new WorkflowTaskEmailDispatchRequestFactory();

        var request = factory.Create(projection, recipients, message);

        Assert.Equal("NOTIFICACION_TAREA_WORKFLOW", request.CodigoProceso);
        Assert.Equal("workflow_tarea", request.EntidadNegocio);
        Assert.Equal("9223372036854775807", request.IdEntidadNegocio);
        Assert.Equal("RAD-2026-100", request.NumeroRadicado);
        Assert.Equal(
            "workflow_tarea:9223372036854775807:estado:9223372036854775806",
            request.ReferenciaFuncional);
        Assert.Equal(
            "workflow-task:9223372036854775807:state:9223372036854775806",
            request.CorrelationId);
        Assert.Equal(
            "workflow-task-email:v1:9223372036854775807:state:9223372036854775806",
            request.IdempotencyKey);
        Assert.True(request.CorrelationId.Length <= 120);
        Assert.True(request.IdempotencyKey.Length <= 180);
        Assert.Collection(
            request.To,
            value =>
            {
                Assert.Equal("first@example.com", value.Email);
                Assert.Equal("Primera", value.Name);
            },
            value =>
            {
                Assert.Equal("second@example.com", value.Email);
                Assert.Null(value.Name);
            });
        Assert.Empty(request.Cc);
        Assert.Empty(request.Bcc);
        Assert.Equal(message.Subject, request.Subject);
        Assert.Equal(message.HtmlBody, request.HtmlBody);
        Assert.Equal(message.TextBody, request.TextBody);
        Assert.Null(request.FromEmail);
        Assert.Null(request.FromName);
        Assert.Null(request.ProveedorEnvio);
        Assert.Null(request.TipoEnvio);
        Assert.False(request.RequiereCertificado);
    }

    [Fact]
    public void Create_SameTaskAndState_ProducesTheSameLogicalIdentity()
    {
        var factory = new WorkflowTaskEmailDispatchRequestFactory();
        WorkflowTaskNotificationRecipient[] recipients =
            [new(71, "first@example.com", "Primera")];
        var message = new WorkflowTaskNotificationMessage("Asunto", "<p>Cuerpo</p>", "Cuerpo");

        var first = factory.Create(Projection(), recipients, message);
        var replay = factory.Create(Projection(), recipients, message);

        Assert.Equal(first.CorrelationId, replay.CorrelationId);
        Assert.Equal(first.IdempotencyKey, replay.IdempotencyKey);
    }

    [Fact]
    public void Create_NoRecipient_FailsBeforeCallingTheEmailService()
    {
        var factory = new WorkflowTaskEmailDispatchRequestFactory();
        var message = new WorkflowTaskNotificationMessage("Asunto", "<p>Cuerpo</p>", "Cuerpo");

        Assert.Throws<ArgumentException>(() =>
            factory.Create(Projection(), [], message));
    }

    private static WorkflowTaskNotificationProjection Projection() => new(
        TaskId: long.MaxValue,
        CreatedStateId: long.MaxValue - 1,
        RouteId: 22,
        ActivityId: 44,
        Radicado: "RAD-2026-100",
        Tramite: "Solicitud",
        Beneficiary: "Ciudadano",
        DestinationType: WorkflowTaskNotificationDestinationType.Individual,
        WorkflowUserId: 71,
        WorkflowGroupId: null,
        EmailEnabled: true);
}
