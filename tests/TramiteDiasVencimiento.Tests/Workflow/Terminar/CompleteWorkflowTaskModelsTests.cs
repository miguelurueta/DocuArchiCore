using MiApp.Models.Models.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class CompleteWorkflowTaskModelsTests
{
    [Fact]
    public void Command_PreservesIdempotencyTokenAndCanonicalReplayResult()
    {
        var key = new WorkflowIdempotencyKey(101, 27, WorkflowTransitionOperation.Normal, "idem-101");
        var hash = new WorkflowPayloadHash(new string('a', 64));
        var command = new CompleteWorkflowTaskCommand(
            TaskId: 101,
            WorkflowUserId: 27,
            TokenVersion: 44,
            ConnectorId: 19,
            PolicyVersion: null,
            ManagedDestinationPreviewToken: null,
            IdempotencyKey: key,
            PayloadHash: hash);
        var result = new CompleteWorkflowTaskResult(
            ClosedTaskId: 101,
            SuccessorTaskId: 102,
            RadicacionUpdated: true,
            ConsistencyMode: WorkflowTransitionConsistencyMode.AtomicRequired,
            AuditLogId: 103);
        var record = new WorkflowIdempotencyRecord(
            key,
            hash,
            WorkflowIdempotencyState.Completed,
            result);

        Assert.True(command.HasManualSelection);
        Assert.True(command.HasExactlyOneSelection);
        Assert.Equal(44, command.TokenVersion);
        Assert.Equal("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", hash.Value);
        Assert.Equal(WorkflowIdempotencyResolution.Replay, record.Resolve(hash));
        Assert.Equal(result, record.CanonicalResult);
        Assert.Equal(102, record.CanonicalResult!.SuccessorTaskId);
        Assert.Equal(102, record.CanonicalResult.CreatedStateId);
        Assert.Equal(WorkflowTransitionOperation.Normal, record.CanonicalResult.Operation);
    }

    [Fact]
    public void FinalResult_PreservesTaskIdentityAndIdentifiesCreatedState()
    {
        var result = CompleteWorkflowTaskResult.Final(
            closedTaskId: 101,
            finalStateId: 205,
            radicacionUpdated: true,
            consistencyMode: WorkflowTransitionConsistencyMode.AtomicRequired,
            auditLogId: 103);

        Assert.Equal(101, result.ClosedTaskId);
        Assert.Equal(205, result.CreatedStateId);
        Assert.Null(result.SuccessorTaskId);
        Assert.Equal(WorkflowTransitionOperation.Final, result.Operation);
    }

    [Fact]
    public void FinalResult_RejectsInvalidCreatedStateIdentifier()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CompleteWorkflowTaskResult.Final(
                closedTaskId: 101,
                finalStateId: 0,
                radicacionUpdated: false,
                consistencyMode: WorkflowTransitionConsistencyMode.AtomicRequired,
                auditLogId: null));
    }

    [Fact]
    public void Result_PreservesAcceptedNotificationTraceability()
    {
        var result = new CompleteWorkflowTaskResult(
            101, 102, true, WorkflowTransitionConsistencyMode.AtomicRequired, 103)
        {
            Notification = new WorkflowTaskNotificationResult(
                WorkflowTaskNotificationStatus.Accepted,
                EmailOutboxId: 81,
                MessageId: "message-81",
                CorrelationId: "workflow-task-101-state-102",
                Provider: "AZURE_ACS",
                DispatchType: "NORMAL",
                DispatchState: "EN_COLA",
                WasIdempotent: true)
        };

        Assert.Equal(WorkflowTaskNotificationStatus.Accepted, result.Notification.Status);
        Assert.Null(result.Notification.WarningCode);
        Assert.Equal(81, result.Notification.EmailOutboxId);
        Assert.Equal("message-81", result.Notification.MessageId);
        Assert.True(result.Notification.WasIdempotent);
    }

    [Fact]
    public void Result_DefaultsToNotificationNotRequested()
    {
        var result = new CompleteWorkflowTaskResult(
            101, 102, false, WorkflowTransitionConsistencyMode.AtomicRequired, null);

        Assert.Equal(WorkflowTaskNotificationStatus.NotRequested, result.Notification.Status);
        Assert.Null(result.Notification.WarningCode);
    }

    [Fact]
    public void IdempotencyRecord_RejectsPayloadHashReuseWithDifferentPayload()
    {
        var record = new WorkflowIdempotencyRecord(
            new WorkflowIdempotencyKey(101, 27, WorkflowTransitionOperation.Normal, "idem-101"),
            new WorkflowPayloadHash(new string('a', 64)),
            WorkflowIdempotencyState.Reserved,
            CanonicalResult: null);

        Assert.Equal(
            WorkflowIdempotencyResolution.Conflict,
            record.Resolve(new WorkflowPayloadHash(new string('b', 64))));
    }

    [Fact]
    public void AtomicTopology_RequiresTrustedSameInstanceTransactionalPrerequisites()
    {
        var workflowEndpoint = new MySqlEndpointIdentity("trusted-wf", 3306, "MySQL");
        var eligible = new WorkflowAtomicTopology(
            WorkflowAlias: "WF",
            WorkflowSchema: "trusted_wf_schema",
            WorkflowEndpoint: workflowEndpoint,
            RadicacionAlias: "DA",
            RadicacionSchema: "trusted_da_schema",
            RadicacionEndpoint: new MySqlEndpointIdentity("trusted-wf", 3306, "MySQL"),
            RequiresRadicacionUpdate: true,
            WorkflowTableIsInnoDb: true,
            RadicacionTableIsInnoDb: true,
            HasCrossSchemaWritePrivilege: true,
            IdempotencySchemaContractSatisfied: true);
        var differentEndpoint = eligible with
        {
            RadicacionEndpoint = new MySqlEndpointIdentity("other-server", 3306, "MySQL")
        };

        Assert.True(eligible.IsSingleConnectionEligible);
        Assert.False(differentEndpoint.IsSingleConnectionEligible);
    }

    [Theory]
    [InlineData(0, 27, "idem-101")]
    [InlineData(101, 0, "idem-101")]
    [InlineData(101, 27, " ")]
    public void IdempotencyKey_RejectsInvalidIntention(long taskId, int userId, string requestId)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new WorkflowIdempotencyKey(taskId, userId, WorkflowTransitionOperation.Normal, requestId));
    }
}
