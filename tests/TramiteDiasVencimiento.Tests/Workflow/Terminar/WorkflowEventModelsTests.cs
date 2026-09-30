using System.Text.Json;
using MiApp.Models.Models.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowEventModelsTests
{
    [Fact]
    public void CatalogEntry_AllowsOnlyApprovedNonPluginEnabledCapabilities()
    {
        var entry = new WorkflowEventCatalogEntry(
            EventName: "TransitionCompleted",
            Version: 1,
            Phase: WorkflowEventPhase.AfterTransition,
            ApprovalState: WorkflowEventApprovalState.Approved,
            HandlerKey: "transition-completed-handler",
            Owner: "workflow",
            Capabilities: new HashSet<WorkflowEventCapability>
            {
                WorkflowEventCapability.Integration,
                WorkflowEventCapability.Notification
            },
            FeatureFlagEnabled: true,
            IsPlugin: false,
            PluginSignatureHash: null);

        Assert.True(entry.IsApprovedExecutable);
        Assert.True(entry.Allows(WorkflowEventCapability.Integration));
        Assert.False(entry.Allows(WorkflowEventCapability.Validation));
    }

    [Theory]
    [InlineData(WorkflowEventApprovalState.Draft, true, false, WorkflowEventPhase.AfterTransition)]
    [InlineData(WorkflowEventApprovalState.Disabled, true, false, WorkflowEventPhase.AfterTransition)]
    [InlineData(WorkflowEventApprovalState.Approved, false, false, WorkflowEventPhase.AfterTransition)]
    [InlineData(WorkflowEventApprovalState.Approved, true, true, WorkflowEventPhase.AfterTransition)]
    public void CatalogEntry_BlocksUnsafeOrNotApprovedEntries(
        WorkflowEventApprovalState approvalState,
        bool featureFlagEnabled,
        bool isPlugin,
        WorkflowEventPhase phase)
    {
        var entry = new WorkflowEventCatalogEntry(
            EventName: "Unsafe",
            Version: 1,
            Phase: phase,
            ApprovalState: approvalState,
            HandlerKey: "unsafe-handler",
            Owner: "workflow",
            Capabilities: new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Integration },
            FeatureFlagEnabled: featureFlagEnabled,
            IsPlugin: isPlugin,
            PluginSignatureHash: isPlugin ? "hash" : null);

        Assert.False(entry.IsApprovedExecutable);
        Assert.False(entry.Allows(WorkflowEventCapability.Integration));
    }

    [Fact]
    public void BeforeTransitionResult_VetoCarriesStructuredSafeViolation()
    {
        var result = BeforeTransitionResult.Veto(new WorkflowEventViolation(
            Code: "WORKFLOW_BEFORE_EVENT_VETOED",
            UserMessage: "La transición no cumple una validación configurada.",
            Rule: "configured-before-rule"));

        Assert.False(result.Allowed);
        Assert.Single(result.Violations);
        Assert.True(result.Violations[0].IsSafeForClient);
        Assert.Equal("WORKFLOW_BEFORE_EVENT_VETOED", result.Violations[0].Code);
    }

    [Fact]
    public void OutboxIntent_UsesMinimalCorrelationAndIdempotencyData()
    {
        var key = new WorkflowIdempotencyKey(101, 27, WorkflowTransitionOperation.Normal, "req-123");
        var context = new WorkflowEventContext(
            TransitionId: 9001,
            TaskId: 101,
            SuccessorTaskId: 102,
            ConnectorId: 19,
            WorkflowUserId: 27,
            WorkflowAlias: "WF",
            RadicacionAlias: "DA",
            IdempotencyKey: key,
            RequestId: "req-123",
            ContractVersion: 1);
        var intent = new WorkflowOutboxIntent(
            OutboxId: Guid.NewGuid(),
            EventName: "TransitionCompleted",
            Version: 1,
            Phase: WorkflowEventPhase.AfterTransition,
            Context: context,
            HandlerKey: "transition-completed-handler",
            PayloadJson: """{"taskId":101,"requestId":"req-123"}""",
            IdempotencyKey: "TransitionCompleted:1:101:req-123",
            CorrelationId: "req-123",
            OccurredAtUtc: DateTimeOffset.UtcNow);

        Assert.Equal(WorkflowEventPhase.AfterTransition, intent.Phase);
        Assert.Equal("req-123", intent.CorrelationId);
        Assert.Contains("101", intent.IdempotencyKey, StringComparison.Ordinal);
        Assert.DoesNotContain("password", intent.PayloadJson, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("connection", intent.PayloadJson, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CatalogEntry_AllowsApprovedFinalizationPhase()
    {
        var entry = new WorkflowEventCatalogEntry(
            "BeforeFinalization", 1, WorkflowEventPhase.BeforeFinalization,
            WorkflowEventApprovalState.Approved, "handler", "workflow",
            new HashSet<WorkflowEventCapability> { WorkflowEventCapability.Validation },
            true, false, null);

        Assert.True(entry.IsApprovedExecutable);
        Assert.True(entry.Allows(WorkflowEventCapability.Validation));
    }

    [Fact]
    public void EventContext_SerializesCreatedStateAdditivelyForNormalAndFinal()
    {
        var normal = CreateContext(
            WorkflowTransitionOperation.Normal,
            successorTaskId: 102,
            createdStateId: 102);
        var final = CreateContext(
            WorkflowTransitionOperation.Final,
            successorTaskId: null,
            createdStateId: 205);
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        using var normalJson = JsonDocument.Parse(JsonSerializer.Serialize(normal, options));
        using var finalJson = JsonDocument.Parse(JsonSerializer.Serialize(final, options));

        Assert.Equal(102, normalJson.RootElement.GetProperty("successorTaskId").GetInt64());
        Assert.Equal(102, normalJson.RootElement.GetProperty("createdStateId").GetInt64());
        Assert.Equal(JsonValueKind.Null, finalJson.RootElement.GetProperty("successorTaskId").ValueKind);
        Assert.Equal(205, finalJson.RootElement.GetProperty("createdStateId").GetInt64());
    }

    private static WorkflowEventContext CreateContext(
        WorkflowTransitionOperation operation,
        long? successorTaskId,
        long createdStateId) =>
        new(
            TransitionId: 9001,
            TaskId: 101,
            SuccessorTaskId: successorTaskId,
            ConnectorId: 19,
            WorkflowUserId: 27,
            WorkflowAlias: "WF",
            RadicacionAlias: "DA",
            IdempotencyKey: new WorkflowIdempotencyKey(101, 27, operation, "req-123"),
            RequestId: "req-123",
            ContractVersion: 1)
        {
            CreatedStateId = createdStateId
        };
}
