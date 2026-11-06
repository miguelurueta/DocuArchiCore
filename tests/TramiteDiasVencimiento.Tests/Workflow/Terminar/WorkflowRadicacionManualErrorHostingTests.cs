using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowRadicacionManualErrorHostingTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ProductionPost_ConflictoDAConservaCausaPrincipalYSecundaria(bool falloRollback)
    {
        var (service, assertNoCommit, logs) = CompleteWorkflowTaskServiceTests.CrearServicioConConflictoRadicacion(falloRollback);
        await using var factory = new Scrum428HttpFactory(service, assertNoCommit, logs);
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        const string requestId = "scrum487.context-changed";
        client.DefaultRequestHeaders.Add("X-Correlation-ID", requestId);
        client.DefaultRequestHeaders.Add("Idempotency-Key", "private-idempotency-key");
        using var response = await client.PostAsJsonAsync("/api/workflow/tareas/501/terminaciones", new { tokenVersion = 901, idConector = 44 });
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(409, (int)response.StatusCode);
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;
        Assert.Equal("WORKFLOW_TASK_CONCURRENCY_CONFLICT", root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(requestId, root.GetProperty("meta").GetProperty("RequestId").GetString());
        var metadata = root.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("WORKFLOW_RADICACION_CONTEXT_CHANGED", metadata.GetProperty("TechnicalCode").GetString());
        Assert.Equal("transaction", metadata.GetProperty("Stage").GetString());
        Assert.Equal("update-radicacion", metadata.GetProperty("Operation").GetString());
        if (falloRollback)
        {
            Assert.True(metadata.GetProperty("RollbackFailed").GetBoolean());
            Assert.Equal("WORKFLOW_ROLLBACK_FAILED", metadata.GetProperty("SecondaryTechnicalCode").GetString());
        }
        Assert.DoesNotContain("private-sentinel", body + logs());
        Assert.DoesNotContain(new string('x', 64), body + logs());
        Assert.DoesNotContain("private-idempotency-key", body + logs());
        Assert.Contains(requestId, logs());
        Assert.Contains("WORKFLOW_RADICACION_CONTEXT_CHANGED", logs());
        factory.AssertNoWrites();
    }

    [Theory]
    [InlineData(WorkflowFailureCause.RadicacionLinkMissing, 409, "WORKFLOW_RADICACION_LINK_MISSING", "WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE")]
    [InlineData(WorkflowFailureCause.RadicacionPending, 409, "WORKFLOW_RADICACION_PENDING", "WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE")]
    [InlineData(WorkflowFailureCause.RadicacionOwnerMismatch, 403, "WORKFLOW_RADICACION_OWNER_MISMATCH", "WORKFLOW_TASK_ACCESS_DENIED")]
    public async Task ProductionPost_ContextoInicialPublicaMotivoSeguroYCorrelacion(WorkflowFailureCause causa,
        int estado, string codigoTecnico, string codigoFuncional)
    {
        var (service, noWrites, logs) = CompleteWorkflowTaskServiceTests.CrearServicioConFalloRadicacion(causa);
        await using var factory = new Scrum428HttpFactory(service, noWrites, logs);
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        var requestId = "scrum487." + causa;
        client.DefaultRequestHeaders.Add("X-Correlation-ID", requestId);
        client.DefaultRequestHeaders.Add("Idempotency-Key", "private-idempotency-key");
        using var response = await client.PostAsJsonAsync("/api/workflow/tareas/100/terminaciones", new { tokenVersion = 9, idConector = 7 });
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(estado, (int)response.StatusCode);
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(codigoFuncional, root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("message").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
        var meta = root.GetProperty("meta");
        Assert.Equal(requestId, meta.GetProperty("RequestId").GetString());
        Assert.Equal(requestId, response.Headers.GetValues("X-Correlation-ID").Single());
        Assert.Equal(codigoTecnico, meta.GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.Equal("preparation", meta.GetProperty("Metadata").GetProperty("Stage").GetString());
        Assert.Equal("read-radicacion-state", meta.GetProperty("Metadata").GetProperty("Operation").GetString());
        Assert.False(string.IsNullOrWhiteSpace(meta.GetProperty("Metadata").GetProperty("TechnicalDetail").GetString()));
        Assert.DoesNotContain("private-idempotency-key", body + logs());
        Assert.DoesNotContain("private-sentinel", body + logs());
        Assert.Contains(requestId, logs());
        Assert.Contains(codigoTecnico, logs());
        factory.AssertNoWrites();
    }
}

public sealed partial class CompleteWorkflowTaskServiceTests
{
    internal static (ICompleteWorkflowTaskService Service, Action NoCommit, Func<string> Logs)
        CrearServicioConConflictoRadicacion(bool falloRollback)
    {
        var harness = CreateReadyHarness(preparationOverride: CreateFinalPreparation());
        ConfigureSuccessfulFinalTransaction(harness);
        harness.Radicacion.Setup(x => x.UpdateIfRequiredAsync(It.IsAny<WorkflowAtomicTopology>(),
            It.IsAny<TrustedRadicacionStateTransition>(), It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new WorkflowTransitionConcurrencyException(new WorkflowPersistenceFailureException(
                WorkflowFailureOperation.UpdateRadicacion, new InvalidOperationException(new string('x', 400) + " private-sentinel password=test-secret SELECT secret"), WorkflowFailureCause.RadicacionContextChanged)));
        if (falloRollback) harness.Session.Setup(x => x.RollbackAsync(CancellationToken.None)).ThrowsAsync(new InvalidOperationException("private-sentinel-rollback"));
        else harness.Session.Setup(x => x.RollbackAsync(CancellationToken.None)).Returns(Task.CompletedTask);
        return (harness.Service, () =>
        {
            harness.Session.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
            harness.Session.Verify(x => x.RollbackAsync(CancellationToken.None), Times.Once);
            harness.Audit.VerifyNoOtherCalls();
            harness.Outbox.VerifyNoOtherCalls();
            harness.Idempotency.Verify(x => x.CompleteAsync(It.IsAny<WorkflowIdempotencyReservation>(),
                It.IsAny<WorkflowPayloadHash>(), It.IsAny<long>(), It.IsAny<CompleteWorkflowTaskResult>(),
                It.IsAny<WorkflowTransitionScope>(), It.IsAny<CancellationToken>()), Times.Never);
        }, () => string.Join(Environment.NewLine, harness.Logger.Invocations
            .Where(x => x.Method.Name == nameof(ILogger.Log)).Select(x => x.Arguments[2]?.ToString())));
    }

    internal static (ICompleteWorkflowTaskService Service, Action NoWrites, Func<string> Logs)
        CrearServicioConFalloRadicacion(WorkflowFailureCause causa)
    {
        var harness = CreateReadyHarness(preparationResolverOverride:
            WorkflowTerminationPreparationResolverTests.CrearPreparacionConFalloRadicacion(causa));
        return (harness.Service, () =>
        {
            harness.Tasks.VerifyNoOtherCalls();
            harness.Successor.VerifyNoOtherCalls();
            harness.Radicacion.VerifyNoOtherCalls();
            harness.Audit.VerifyNoOtherCalls();
            harness.Outbox.VerifyNoOtherCalls();
            harness.Idempotency.VerifyNoOtherCalls();
            harness.Session.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }, () => string.Join(Environment.NewLine, harness.Logger.Invocations
            .Where(x => x.Method.Name == nameof(ILogger.Log)).Select(x => x.Arguments[2]?.ToString())));
    }
}
