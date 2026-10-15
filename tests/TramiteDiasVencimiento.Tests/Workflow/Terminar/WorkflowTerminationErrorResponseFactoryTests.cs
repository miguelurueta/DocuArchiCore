using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Services.Service.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar.Errors;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTerminationErrorResponseFactoryTests
{
    [Theory]
    [InlineData(CompleteWorkflowTaskServiceStatus.AtomicityUnavailable, "WORKFLOW_ATOMICITY_UNAVAILABLE", 503)]
    [InlineData(CompleteWorkflowTaskServiceStatus.TaskNotFoundOrInactive, "WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE", 404)]
    [InlineData(CompleteWorkflowTaskServiceStatus.AccessDenied, "WORKFLOW_TASK_ACCESS_DENIED", 403)]
    [InlineData(CompleteWorkflowTaskServiceStatus.ConnectorUnavailable, "WORKFLOW_CONNECTOR_NOT_AVAILABLE", 409)]
    [InlineData(CompleteWorkflowTaskServiceStatus.RuleValidationFailed, "WORKFLOW_RULE_VALIDATION_FAILED", 422)]
    [InlineData(CompleteWorkflowTaskServiceStatus.PreparationUnavailable, "WORKFLOW_TERMINATION_PREPARATION_UNAVAILABLE", 503)]
    [InlineData(CompleteWorkflowTaskServiceStatus.EventConfigurationInvalid, "WORKFLOW_EVENT_CONFIGURATION_INVALID", 422)]
    [InlineData(CompleteWorkflowTaskServiceStatus.FinalActivityMissing, "WORKFLOW_FINAL_ACTIVITY_MISSING", 422)]
    [InlineData(CompleteWorkflowTaskServiceStatus.FinalActivityAmbiguous, "WORKFLOW_FINAL_ACTIVITY_AMBIGUOUS", 422)]
    [InlineData(CompleteWorkflowTaskServiceStatus.PreviewTokenInvalid, "WORKFLOW_COMPLETION_PREVIEW_TOKEN_INVALID", 409)]
    [InlineData(CompleteWorkflowTaskServiceStatus.ResponseRequired, "WORKFLOW_RESPONSE_REQUIRED", 409)]
    [InlineData(CompleteWorkflowTaskServiceStatus.ResponseIncomplete, "WORKFLOW_RESPONSE_INCOMPLETE", 409)]
    [InlineData(CompleteWorkflowTaskServiceStatus.ResponseApprovalPending, "WORKFLOW_RESPONSE_APPROVAL_PENDING", 409)]
    [InlineData(CompleteWorkflowTaskServiceStatus.UnexpectedFailure, "WORKFLOW_TRANSACTION_UNEXPECTED_ERROR", 500)]
    public void Create_UsesStableSanitizedDescriptors(
        CompleteWorkflowTaskServiceStatus status,
        string expectedCode,
        int expectedHttpStatus)
    {
        var response = WorkflowTerminationErrorResponseFactory.Create<object>(
            CompleteWorkflowTaskServiceResult.Failure(status),
            "request_12345678");

        var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
        Assert.Equal(expectedCode, error.Code);
        Assert.Equal(expectedHttpStatus, WorkflowTerminationErrorCatalog.Get(status).HttpStatus);
        Assert.DoesNotContain("exception", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("select", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("request_12345678", response.meta!.RequestId);
    }

    [Fact]
    public void Create_ReplacesUnsafeRequestIdWithoutLeakingIt()
    {
        const string unsafeRequestId = "password=secret;Server=private";
        var response = WorkflowTerminationErrorResponseFactory.Create<object>(
            CompleteWorkflowTaskServiceResult.Failure(CompleteWorkflowTaskServiceStatus.UnexpectedFailure),
            unsafeRequestId);

        var error = Assert.IsType<AppError>(Assert.Single(response.errors!));
        Assert.Matches("^[a-f0-9]{32}$", response.meta!.RequestId!);
        Assert.DoesNotContain("password", response.message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("server", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("secret", response.meta.RequestId!, StringComparison.OrdinalIgnoreCase);
    }
}
