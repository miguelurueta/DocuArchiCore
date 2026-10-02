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

        Assert.Equal(7, document.RootElement.EnumerateObject().Count());
        Assert.Equal(101, document.RootElement.GetProperty("idTareaCerrada").GetInt64());
        Assert.Equal(102, document.RootElement.GetProperty("idTareaSucesora").GetInt64());
        Assert.Equal(102, document.RootElement.GetProperty("idEstadoCreado").GetInt64());
        Assert.True(document.RootElement.GetProperty("radicacionActualizada").GetBoolean());
        Assert.Equal(103, document.RootElement.GetProperty("idAuditoria").GetInt64());
        Assert.Equal("Normal", document.RootElement.GetProperty("tipo").GetString());
        Assert.Equal("Idempotency-Key", WorkflowTerminationHeaders.IdempotencyKey);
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
