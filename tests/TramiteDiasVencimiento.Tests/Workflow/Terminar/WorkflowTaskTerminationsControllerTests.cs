using AutoMapper;
using DocuArchi.Api.Controllers.Workflow.Terminar;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Mapping;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Terminar;
using MiApp.Services.Service.Workflow.Terminar.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTaskTerminationsControllerTests
{
    [Fact]
    public async Task CompleteAsync_ValidRequest_ComposesServerFactsAndReturnsMappedSuccess()
    {
        var claims = BuildWorkflowUserClaim(71);
        var service = new Mock<ICompleteWorkflowTaskService>(MockBehavior.Strict);
        service.Setup(candidate => candidate.CompleteAsync(
                It.Is<CompleteWorkflowTaskCommand>(command =>
                    command.TaskId == 501
                    && command.WorkflowUserId == 71
                    && command.CompanyId == 7
                    && command.ConnectorId == 44
                    && command.IdempotencyKey.ClientRequestId == "retry-key"
                    && command.PayloadHash.Value.Length == 64),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CompleteWorkflowTaskServiceResult(
                CompleteWorkflowTaskServiceStatus.Completed,
                new CompleteWorkflowTaskResult(501, 777, true, WorkflowTransitionConsistencyMode.AtomicRequired, 111),
                []));
        var controller = CreateController(claims.Object, service.Object);

        var result = await controller.CompleteAsync(
            501,
            new CompleteWorkflowTaskRequestDto(901, 44),
            " retry-key ",
            CancellationToken.None);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<CompleteWorkflowTaskResponseDto>>(response.Value);
        Assert.True(payload.success);
        Assert.Equal(501, payload.data.IdTareaCerrada);
        Assert.Equal(777, payload.data.IdTareaSucesora);
        Assert.Equal(WorkflowTransitionConsistencyDto.AtomicRequired, payload.data.ModoConsistencia);
        Assert.Equal("completed", payload.meta?.Status);
        Assert.Matches("^[A-Za-z0-9_-]{8,96}$", payload.meta?.RequestId ?? string.Empty);
        service.VerifyAll();
    }

    [Fact]
    public async Task CompleteAsync_CompletedTaskWithEmailFailure_ReturnsSuccessfulAlarm()
    {
        var claims = BuildWorkflowUserClaim(71);
        var service = new Mock<ICompleteWorkflowTaskService>(MockBehavior.Strict);
        service.Setup(candidate => candidate.CompleteAsync(
                It.IsAny<CompleteWorkflowTaskCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CompleteWorkflowTaskServiceResult(
                CompleteWorkflowTaskServiceStatus.Completed,
                new CompleteWorkflowTaskResult(
                    501, null, false, WorkflowTransitionConsistencyMode.AtomicRequired, 111)
                {
                    Notification = new WorkflowTaskNotificationResult(
                        WorkflowTaskNotificationStatus.Warning,
                        WarningCode: "EMAIL_SENDER_NOT_FOUND\r\ninternal-detail",
                        CorrelationId: "workflow-task-501-state-778")
                },
                []));
        var controller = CreateController(claims.Object, service.Object);

        var result = await controller.CompleteAsync(
            501,
            new CompleteWorkflowTaskRequestDto(901, 44),
            "retry-key",
            CancellationToken.None);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<AppResponses<CompleteWorkflowTaskResponseDto>>(response.Value);
        Assert.Equal(StatusCodes.Status200OK, response.StatusCode);
        Assert.True(payload.success);
        Assert.Empty(payload.errors!);
        Assert.Equal("completed_with_notification_warning", payload.meta?.Status);
        Assert.Equal("Alarma", payload.data.Notificacion?.Estado);
        Assert.Equal("EMAIL_NOTIFICATION_WARNING", payload.data.Notificacion?.CodigoAlarma);
        Assert.DoesNotContain("internal-detail", payload.message, StringComparison.Ordinal);
        service.VerifyAll();
    }

    [Fact]
    public async Task CompleteAsync_MissingIdempotencyHeader_Returns400WithoutInvokingService()
    {
        var claims = new Mock<IClaimValidationService>(MockBehavior.Strict);
        var service = new Mock<ICompleteWorkflowTaskService>(MockBehavior.Strict);
        var controller = CreateController(claims.Object, service.Object);

        var result = await controller.CompleteAsync(
            501,
            new CompleteWorkflowTaskRequestDto(901, 44),
            null,
            CancellationToken.None);

        AssertFailure(result, StatusCodes.Status400BadRequest, WorkflowTerminationErrorCatalog.RequestInvalid);
        claims.VerifyNoOtherCalls();
        service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CompleteAsync_MissingWorkflowUserClaim_Returns403WithoutInvokingService()
    {
        var claims = new Mock<IClaimValidationService>(MockBehavior.Strict);
        claims.Setup(candidate => candidate.ValidateClaim<string>("IdUsuarioWorkflow"))
            .Returns(new ClaimValidationResult<string> { Success = false });
        var service = new Mock<ICompleteWorkflowTaskService>(MockBehavior.Strict);
        var controller = CreateController(claims.Object, service.Object);

        var result = await controller.CompleteAsync(
            501,
            new CompleteWorkflowTaskRequestDto(901, 44),
            "retry-key",
            CancellationToken.None);

        AssertFailure(result, StatusCodes.Status403Forbidden, WorkflowTerminationErrorCatalog.AccessDenied);
        claims.VerifyAll();
        service.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("invalid")]
    [InlineData("0")]
    public async Task CompleteAsync_MissingOrInvalidCompanyClaim_Returns403WithoutInvokingService(string? companyClaim)
    {
        var claims = new Mock<IClaimValidationService>(MockBehavior.Strict);
        claims.Setup(candidate => candidate.ValidateClaim<string>("IdUsuarioWorkflow"))
            .Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "71" });
        claims.Setup(candidate => candidate.ValidateClaim<string>("emp"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = !string.IsNullOrWhiteSpace(companyClaim),
                ClaimValue = companyClaim
            });
        var service = new Mock<ICompleteWorkflowTaskService>(MockBehavior.Strict);
        var controller = CreateController(claims.Object, service.Object);

        var result = await controller.CompleteAsync(
            501,
            new CompleteWorkflowTaskRequestDto(901, 44),
            "retry-key",
            CancellationToken.None);

        AssertFailure(result, StatusCodes.Status403Forbidden, WorkflowTerminationErrorCatalog.AccessDenied);
        claims.VerifyAll();
        service.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(CompleteWorkflowTaskServiceStatus.TaskNotFoundOrInactive, StatusCodes.Status404NotFound, WorkflowTerminationErrorCatalog.TaskNotFoundOrInactive)]
    [InlineData(CompleteWorkflowTaskServiceStatus.ConnectorUnavailable, StatusCodes.Status409Conflict, WorkflowTerminationErrorCatalog.ConnectorUnavailable)]
    [InlineData(CompleteWorkflowTaskServiceStatus.ConcurrencyConflict, StatusCodes.Status409Conflict, WorkflowTerminationErrorCatalog.ConcurrencyConflict)]
    [InlineData(CompleteWorkflowTaskServiceStatus.ConfigurationIncomplete, StatusCodes.Status409Conflict, WorkflowTerminationErrorCatalog.ConfigurationIncomplete)]
    [InlineData(CompleteWorkflowTaskServiceStatus.AccessDenied, StatusCodes.Status403Forbidden, WorkflowTerminationErrorCatalog.AccessDenied)]
    [InlineData(CompleteWorkflowTaskServiceStatus.RuleValidationFailed, StatusCodes.Status422UnprocessableEntity, WorkflowTerminationErrorCatalog.RuleValidationFailed)]
    [InlineData(CompleteWorkflowTaskServiceStatus.UnexpectedFailure, StatusCodes.Status500InternalServerError, WorkflowTerminationErrorCatalog.Unexpected)]
    [InlineData(CompleteWorkflowTaskServiceStatus.AtomicityUnavailable, StatusCodes.Status503ServiceUnavailable, WorkflowTerminationErrorCatalog.AtomicityUnavailable)]
    [InlineData(CompleteWorkflowTaskServiceStatus.PreparationUnavailable, StatusCodes.Status503ServiceUnavailable, WorkflowTerminationErrorCatalog.PreparationUnavailable)]
    [InlineData(CompleteWorkflowTaskServiceStatus.FinalActivityMissing, StatusCodes.Status422UnprocessableEntity, WorkflowTerminationErrorCatalog.FinalActivityMissing)]
    [InlineData(CompleteWorkflowTaskServiceStatus.FinalActivityAmbiguous, StatusCodes.Status422UnprocessableEntity, WorkflowTerminationErrorCatalog.FinalActivityAmbiguous)]
    public async Task CompleteAsync_ServiceFailure_ReturnsSanitizedContract(
        CompleteWorkflowTaskServiceStatus status,
        int expectedHttpStatus,
        string expectedCode)
    {
        var claims = BuildWorkflowUserClaim(71);
        var service = new Mock<ICompleteWorkflowTaskService>();
        service.Setup(candidate => candidate.CompleteAsync(
                It.IsAny<CompleteWorkflowTaskCommand>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(CompleteWorkflowTaskServiceResult.Failure(status));
        var controller = CreateController(claims.Object, service.Object);

        var result = await controller.CompleteAsync(
            501,
            new CompleteWorkflowTaskRequestDto(901, 44),
            "retry-key",
            CancellationToken.None);

        AssertFailure(result, expectedHttpStatus, expectedCode);
        service.VerifyAll();
    }

    [Fact]
    public void CompleteAsync_DeclaresAuthenticatedOpenApiContract()
    {
        var controllerType = typeof(WorkflowTaskTerminationsController);
        var endpoint = controllerType.GetMethod(nameof(WorkflowTaskTerminationsController.CompleteAsync))!;
        var declaredStatuses = endpoint
            .GetCustomAttributes(typeof(ProducesResponseTypeAttribute), inherit: true)
            .Cast<ProducesResponseTypeAttribute>()
            .Select(attribute => attribute.StatusCode)
            .ToHashSet();

        Assert.NotNull(controllerType.GetCustomAttributes(typeof(ApiControllerAttribute), inherit: true).SingleOrDefault());
        Assert.NotNull(controllerType.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true).SingleOrDefault());
        Assert.Equal("{idTarea:long}/terminaciones", endpoint.GetCustomAttributes(typeof(HttpPostAttribute), inherit: true).Cast<HttpPostAttribute>().Single().Template);
        Assert.Subset(
            new HashSet<int>
            {
                StatusCodes.Status200OK,
                StatusCodes.Status400BadRequest,
                StatusCodes.Status401Unauthorized,
                StatusCodes.Status403Forbidden,
                StatusCodes.Status404NotFound,
                StatusCodes.Status409Conflict,
                StatusCodes.Status422UnprocessableEntity,
                StatusCodes.Status500InternalServerError,
                StatusCodes.Status503ServiceUnavailable
            },
            declaredStatuses);
    }

    private static void AssertFailure(
        ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>> result,
        int expectedHttpStatus,
        string expectedCode)
    {
        var response = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(expectedHttpStatus, response.StatusCode);
        var payload = Assert.IsType<AppResponses<CompleteWorkflowTaskResponseDto>>(response.Value);
        var error = Assert.IsType<AppError>(Assert.Single(payload.errors!));
        Assert.False(payload.success);
        Assert.Equal(expectedCode, error.Code);
        Assert.DoesNotContain("Exception", payload.message, StringComparison.OrdinalIgnoreCase);
    }

    private static WorkflowTaskTerminationsController CreateController(
        IClaimValidationService claims,
        ICompleteWorkflowTaskService service)
    {
        var mapper = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        return new WorkflowTaskTerminationsController(
            claims,
            mapper,
            service,
            NullLogger<WorkflowTaskTerminationsController>.Instance)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    private static Mock<IClaimValidationService> BuildWorkflowUserClaim(int workflowUserId, int companyId = 7)
    {
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(candidate => candidate.ValidateClaim<string>("IdUsuarioWorkflow"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = workflowUserId.ToString()
            });
        claims.Setup(candidate => candidate.ValidateClaim<string>("emp"))
            .Returns(new ClaimValidationResult<string>
            {
                Success = true,
                ClaimValue = companyId.ToString()
            });
        return claims;
    }
}
