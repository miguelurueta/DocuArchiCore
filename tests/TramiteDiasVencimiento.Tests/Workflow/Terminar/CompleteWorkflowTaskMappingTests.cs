using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.DTOs.DTOs.Workflow.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Mapping;
using MiApp.Services.Service.Mapping.Workflow.Terminar;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class CompleteWorkflowTaskMappingTests
{
    [Fact]
    public void Profile_MapsApprovedRequestAndResponseWithoutClientControlledServerFields()
    {
        var configuration = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance);
        var mapper = configuration.CreateMapper();
        var key = new WorkflowIdempotencyKey(501, 71, WorkflowTransitionOperation.Normal, "mapping-key");
        var hash = new WorkflowPayloadHash(new string('b', 64));

        var command = mapper.Map<CompleteWorkflowTaskCommand>(
            new CompleteWorkflowTaskRequestDto(901, 44),
            options =>
            {
                options.Items[WorkflowTerminationMappingContextKeys.TaskId] = 501L;
                options.Items[WorkflowTerminationMappingContextKeys.WorkflowUserId] = 71;
                options.Items[WorkflowTerminationMappingContextKeys.CompanyId] = 7;
                options.Items[WorkflowTerminationMappingContextKeys.IdempotencyKey] = key;
                options.Items[WorkflowTerminationMappingContextKeys.PayloadHash] = hash;
            });
        var response = mapper.Map<CompleteWorkflowTaskResponseDto>(
            new CompleteWorkflowTaskResult(501, 777, true, WorkflowTransitionConsistencyMode.AtomicRequired, 111));

        Assert.Equal(501, command.TaskId);
        Assert.Equal(71, command.WorkflowUserId);
        Assert.Equal(7, command.CompanyId);
        Assert.Equal(44, command.ConnectorId);
        Assert.Equal(key, command.IdempotencyKey);
        Assert.Equal(hash, command.PayloadHash);
        Assert.Equal(501, response.IdTareaCerrada);
        Assert.Equal(777, response.IdTareaSucesora);
        Assert.Equal(777, response.IdEstadoCreado);
        Assert.True(response.RadicacionActualizada);
        Assert.Equal(WorkflowTransitionConsistencyDto.AtomicRequired, response.ModoConsistencia);
        Assert.Equal(111, response.IdAuditoria);
        Assert.Equal("Normal", response.Tipo);
        Assert.Null(response.Notificacion);
    }

    [Fact]
    public void Profile_MapsAcceptedNotificationTraceability()
    {
        var mapper = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        var result = new CompleteWorkflowTaskResult(
            501, 777, true, WorkflowTransitionConsistencyMode.AtomicRequired, 111)
        {
            Notification = new WorkflowTaskNotificationResult(
                WorkflowTaskNotificationStatus.Accepted,
                EmailOutboxId: 81,
                MessageId: "message-81",
                CorrelationId: "correlation-81",
                Provider: "AZURE_ACS",
                DispatchType: "NORMAL",
                DispatchState: "EN_COLA",
                WasIdempotent: true)
        };

        var response = mapper.Map<CompleteWorkflowTaskResponseDto>(result);

        Assert.Equal("Aceptada", response.Notificacion?.Estado);
        Assert.Equal(81, response.Notificacion?.IdEmailOutbox);
        Assert.Equal("message-81", response.Notificacion?.MessageId);
        Assert.True(response.Notificacion?.FueIdempotente);
        Assert.Null(response.Notificacion?.CodigoAlarma);
    }

    [Theory]
    [InlineData(" email_sender_not_found ", "EMAIL_SENDER_NOT_FOUND")]
    [InlineData("EMAIL_SENDER_NOT_FOUND\r\nsecret", "EMAIL_NOTIFICATION_WARNING")]
    [InlineData(null, "EMAIL_NOTIFICATION_WARNING")]
    public void Profile_MapsOnlySanitizedNotificationWarningCodes(
        string? warningCode,
        string expectedCode)
    {
        var mapper = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        var result = new CompleteWorkflowTaskResult(
            501, null, false, WorkflowTransitionConsistencyMode.AtomicRequired, 111)
        {
            Notification = new WorkflowTaskNotificationResult(
                WorkflowTaskNotificationStatus.Warning,
                WarningCode: warningCode,
                CorrelationId: "correlation-81")
        };

        var response = mapper.Map<CompleteWorkflowTaskResponseDto>(result);

        Assert.Equal("Alarma", response.Notificacion?.Estado);
        Assert.Equal(expectedCode, response.Notificacion?.CodigoAlarma);
    }

    [Fact]
    public void Profile_MapsFinalStateWithoutSuccessorTaskAlias()
    {
        var mapper = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        var result = CompleteWorkflowTaskResult.Final(
            closedTaskId: 501,
            finalStateId: 778,
            radicacionUpdated: true,
            consistencyMode: WorkflowTransitionConsistencyMode.AtomicRequired,
            auditLogId: 112);

        var response = mapper.Map<CompleteWorkflowTaskResponseDto>(result);

        Assert.Equal(501, response.IdTareaCerrada);
        Assert.Equal(778, response.IdEstadoCreado);
        Assert.Null(response.IdTareaSucesora);
        Assert.Equal(112, response.IdAuditoria);
        Assert.Equal("Final", response.Tipo);
    }

    [Fact]
    public void Profile_RejectsMissingServerBoundMappingItems()
    {
        var mapper = new MapperConfiguration(
            options => options.AddProfile<AutoMapperProfile>(),
            NullLoggerFactory.Instance).CreateMapper();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            mapper.Map<CompleteWorkflowTaskCommand>(new CompleteWorkflowTaskRequestDto(901, 44)));

        Assert.Contains("workflowTermination.taskId", exception.Message, StringComparison.Ordinal);
    }
}
