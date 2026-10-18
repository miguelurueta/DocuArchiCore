using System.Text.Json;
using MiApp.DTOs.DTOs.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class CompleteWorkflowTaskDtoContractTests
{
    [Fact]
    public void Request_DeserializesOnlyTheApprovedManualSelection()
    {
        const string json = """
            { "tokenVersion": 7, "idConector": 19 }
            """;

        var request = JsonSerializer.Deserialize<CompleteWorkflowTaskRequestDto>(json);

        Assert.NotNull(request);
        Assert.Equal(7, request!.TokenVersion);
        Assert.Equal(19, request.IdConector);
        Assert.Null(request.PolicyVersion);
        Assert.Null(request.ManagedDestinationPreviewToken);
    }

    [Theory]
    [InlineData("\"7\"")]
    [InlineData("\"0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef\"")]
    public void Request_RejectsStringOrHashTokenVersion(string tokenJson)
    {
        var json = $$"""{ "tokenVersion": {{tokenJson}}, "idConector": 19 }""";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CompleteWorkflowTaskRequestDto>(json));
    }

    [Theory]
    [InlineData("alias")]
    [InlineData("usuario")]
    [InlineData("ruta")]
    [InlineData("destino")]
    [InlineData("modoConsistencia")]
    [InlineData("idempotencyKey")]
    [InlineData("tipo")]
    [InlineData("operacion")]
    [InlineData("reapertura")]
    [InlineData("idEmpresa")]
    [InlineData("companyId")]
    public void Request_RejectsClientControlledOrHeaderOnlyFields(string disallowedProperty)
    {
        var json = $$"""{ "tokenVersion": 7, "{{disallowedProperty}}": "externo" }""";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CompleteWorkflowTaskRequestDto>(json));
    }

    [Fact]
    public void Response_UsesTheApprovedSafeJsonShape()
    {
        var response = new CompleteWorkflowTaskResponseDto(
            IdTareaCerrada: 101,
            IdTareaSucesora: 102,
            RadicacionActualizada: true,
            ModoConsistencia: WorkflowTransitionConsistencyDto.AtomicRequired,
            IdAuditoria: 103,
            IdEstadoCreado: 102);

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(response));

        Assert.Equal(8, document.RootElement.EnumerateObject().Count());
        Assert.Equal(101, document.RootElement.GetProperty("idTareaCerrada").GetInt64());
        Assert.Equal(102, document.RootElement.GetProperty("idTareaSucesora").GetInt64());
        Assert.Equal(102, document.RootElement.GetProperty("idEstadoCreado").GetInt64());
        Assert.True(document.RootElement.GetProperty("radicacionActualizada").GetBoolean());
        Assert.Equal(103, document.RootElement.GetProperty("idAuditoria").GetInt64());
        Assert.Equal("Normal", document.RootElement.GetProperty("tipo").GetString());
        Assert.Equal(JsonValueKind.Null, document.RootElement.GetProperty("notificacion").ValueKind);
        Assert.Equal("Idempotency-Key", WorkflowTerminationHeaders.IdempotencyKey);
    }

    [Fact]
    public void Response_SerializesAcceptedNotificationIdentifiers()
    {
        var response = new CompleteWorkflowTaskResponseDto(
            101, 102, true, WorkflowTransitionConsistencyDto.AtomicRequired, 103, 102, "Normal",
            new CompleteWorkflowTaskNotificationDto(
                "Aceptada", null, 81, "message-81", "correlation-81",
                "AZURE_ACS", "NORMAL", "EN_COLA", true));

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(response));
        var notification = document.RootElement.GetProperty("notificacion");

        Assert.Equal("Aceptada", notification.GetProperty("estado").GetString());
        Assert.Equal(81, notification.GetProperty("idEmailOutbox").GetInt32());
        Assert.Equal("message-81", notification.GetProperty("messageId").GetString());
        Assert.True(notification.GetProperty("fueIdempotente").GetBoolean());
        Assert.Equal(JsonValueKind.Null, notification.GetProperty("codigoAlarma").ValueKind);
    }

    [Fact]
    public void Response_SerializesSuccessfulCompletionWithNotificationWarning()
    {
        var response = new CompleteWorkflowTaskResponseDto(
            101, null, false, WorkflowTransitionConsistencyDto.AtomicRequired, 103, 205, "Final",
            new CompleteWorkflowTaskNotificationDto(
                "Alarma", "EMAIL_SENDER_NOT_FOUND", CorrelationId: "correlation-205"));

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(response));
        var notification = document.RootElement.GetProperty("notificacion");

        Assert.Equal(101, document.RootElement.GetProperty("idTareaCerrada").GetInt64());
        Assert.Equal("Alarma", notification.GetProperty("estado").GetString());
        Assert.Equal("EMAIL_SENDER_NOT_FOUND", notification.GetProperty("codigoAlarma").GetString());
    }

    [Fact]
    public void Response_RepresentsFinalWithoutSuccessorTask()
    {
        var response = new CompleteWorkflowTaskResponseDto(
            101, null, false, WorkflowTransitionConsistencyDto.AtomicRequired,
            103, 205, "Final");

        using var document = JsonDocument.Parse(JsonSerializer.Serialize(response));

        Assert.Equal(JsonValueKind.Null, document.RootElement.GetProperty("idTareaSucesora").ValueKind);
        Assert.Equal(205, document.RootElement.GetProperty("idEstadoCreado").GetInt64());
        Assert.Equal("Final", document.RootElement.GetProperty("tipo").GetString());
    }
}
