using System.Text.Json;
using Microsoft.Extensions.Logging;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using MiApp.Services.Service.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Radicacion.Terminar;

public sealed partial class WorkflowTerminationPolicyGatewayTests
{
    [Theory]
    [InlineData(WorkflowPreviewAuthorizationStatus.Denied, RadicationCompletionPolicyFailure.IdentityUnavailable)]
    [InlineData(WorkflowPreviewAuthorizationStatus.ConfigurationIncomplete, RadicationCompletionPolicyFailure.IdentityConfigurationInvalid)]
    [InlineData(WorkflowPreviewAuthorizationStatus.UnexpectedFailure, RadicationCompletionPolicyFailure.IdentityReadFailed)]
    public async Task Scrum488_Autorizacion_NoPierdeEstadoNiCausa(WorkflowPreviewAuthorizationStatus status, RadicationCompletionPolicyFailure expected)
    {
        var fixture = new Fixture();
        var cause = new WorkflowTerminationDiagnostic(WorkflowFailureOperation.ReadIdentity, WorkflowFailureCause.Timeout);
        fixture.Authorization.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowPreviewAuthorizationResult(status) { Diagnostic = cause });
        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);
        Assert.Equal(expected, result.Diagnostic!.Reason); Assert.Same(cause, result.Diagnostic.Dependency);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.AccessDenied, result.ErrorCode);
        fixture.Tasks.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0, RadicationCompletionPolicyFailure.TaskLookupEmpty)]
    [InlineData(2, RadicationCompletionPolicyFailure.TaskLookupAmbiguous)]
    public async Task Scrum488_LookupVacioYAmbiguo_SonMotivosDiferentes(int count, RadicationCompletionPolicyFailure expected)
    {
        var fixture = new Fixture(); fixture.SetupAuthorized();
        fixture.Tasks.Setup(x => x.FindSelectedActiveAsync(501, "WF", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Range(0, count).Select(_ => fixture.ValidTask()).ToArray());
        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);
        Assert.Equal(expected, result.Diagnostic!.Reason);
        fixture.Tasks.Verify(x => x.FindActiveAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        fixture.Radicacion.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(false, RadicationCompletionPolicyFailure.TaskOwnerDenied)]
    [InlineData(true, RadicationCompletionPolicyFailure.TaskOwnerInconsistent)]
    public async Task Scrum488_PropiedadAjenaEInconsistente_ConservaDistincion(bool inconsistent, RadicationCompletionPolicyFailure expected)
    {
        var fixture = new Fixture(); fixture.SetupAuthorized();
        var task = fixture.ValidTask(); task.FlowWorkflowUserId = 99; task.WorkflowUserId = inconsistent ? 11 : 99;
        fixture.SetupTasks(task);
        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);
        Assert.Equal(expected, result.Diagnostic!.Reason);
        var metadata = RadicationCompletionPolicyErrorResponseFactory.ProyectarDiagnostico(result.Diagnostic);
        Assert.DoesNotContain("99", JsonSerializer.Serialize(metadata));
        fixture.Radicacion.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(WorkflowRadicacionPreparationStatus.Missing, WorkflowFailureCause.RadicacionLinkMissing)]
    [InlineData(WorkflowRadicacionPreparationStatus.Ambiguous, WorkflowFailureCause.RadicacionLinkAmbiguous)]
    public async Task Scrum488_VinculoCompartido_ConservaCondicionObservada(WorkflowRadicacionPreparationStatus status, WorkflowFailureCause cause)
    {
        var fixture = new Fixture(); fixture.SetupAuthorized(); fixture.SetupTasks(fixture.ValidTask());
        fixture.Radicacion.Setup(x => x.ResolveAsync(true, 501, 0, 0, "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowRadicacionPreparationResult(status, null));
        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(), CancellationToken.None);
        Assert.Equal(RadicationCompletionPolicyFailure.RadicationWorkflowLinkInvalid, result.Diagnostic!.Reason);
        Assert.Equal(cause, result.Diagnostic.Dependency!.Cause);
    }

    [Fact]
    public async Task Scrum488_ResultadoGestionadoRechazado_TransportaMismoDiagnostico()
    {
        var fixture = new Fixture(); fixture.SetupReady();
        var diagnostic = new RadicationCompletionPolicyDiagnostic(RadicationCompletionPolicyFailure.ManagedApprovalPending);
        fixture.Managed.Setup(x => x.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<WorkflowPreviewIdentity>(), It.IsAny<WorkflowPreviewTaskRow>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowTerminationPolicyResolution { Success = false, ErrorCode = RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, Diagnostic = diagnostic });
        var result = await fixture.Gateway.ResolveAsync(fixture.ValidRequest(RadicationCompletionMode.WorkflowManagedDestination), CancellationToken.None);
        Assert.Same(diagnostic, result.Diagnostic);
        fixture.Tasks.Verify(x => x.FindSelectedActiveAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("response", "managed_response", "read-managed-response")]
    [InlineData("approval", "managed_approval", "read-managed-approval")]
    [InlineData("workflow-user", "managed_destination", "resolve-managed-destination")]
    public async Task Scrum488_ExcepcionAnidada_NoPierdeCausaOperacionNiFiltraLogs(string stage, string expectedStage, string expectedOperation)
    {
        var fixture = new Fixture(); fixture.SetupReady();
        var poison = new string('x', 1500) + "private-sentinel Password=secret SELECT * FROM documents C:\\private\\path";
        fixture.Managed.Setup(x => x.ResolveAsync(It.IsAny<WorkflowTerminationPolicyRequest>(), It.IsAny<WorkflowPreviewIdentity>(), It.IsAny<WorkflowPreviewTaskRow>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new WorkflowManagedDestinationRepositoryException(stage,
                new WorkflowPersistenceFailureException(WorkflowFailureOperation.ReadDestination, new TimeoutException(poison))));
        var logger = new Mock<ILogger<WorkflowTerminationPolicyGateway>>();
        var gateway = new WorkflowTerminationPolicyGateway(fixture.Authorization.Object, fixture.Tasks.Object, fixture.Radicacion.Object, fixture.Managed.Object, logger.Object);
        var result = await gateway.ResolveAsync(fixture.ValidRequest(RadicationCompletionMode.WorkflowManagedDestination), CancellationToken.None);
        var metadata = RadicationCompletionPolicyErrorResponseFactory.ProyectarDiagnostico(result.Diagnostic!);
        Assert.Equal(WorkflowFailureCause.Timeout, result.Diagnostic!.Dependency!.Cause);
        Assert.Equal(expectedStage, metadata["Stage"]); Assert.Equal(expectedOperation, metadata["Operation"]);
        Assert.Equal("WORKFLOW_DEPENDENCY_TIMEOUT", metadata["TechnicalCode"]);
        var logs = string.Join('\n', logger.Invocations.Where(x => x.Method.Name == "Log").Select(x => x.Arguments[2]?.ToString()));
        Assert.Contains("request-417", logs); Assert.Contains(expectedOperation, logs);
        Assert.DoesNotContain("private-sentinel", JsonSerializer.Serialize(metadata) + logs);
        Assert.DoesNotContain("Password=", logs); Assert.DoesNotContain("SELECT", logs);
    }
}

public sealed partial class WorkflowManagedDestinationPolicyResolverTests
{
    [Theory]
    [InlineData(WorkflowManagedDestinationStatus.ResponseRequired, RadicationCompletionPolicyFailure.ManagedResponseRequired)]
    [InlineData(WorkflowManagedDestinationStatus.ResponseAmbiguous, RadicationCompletionPolicyFailure.ManagedResponseAmbiguous)]
    [InlineData(WorkflowManagedDestinationStatus.ResponseOwnershipMismatch, RadicationCompletionPolicyFailure.ManagedResponseMismatch)]
    [InlineData(WorkflowManagedDestinationStatus.ResponseIncomplete, RadicationCompletionPolicyFailure.ManagedResponseIncomplete)]
    [InlineData(WorkflowManagedDestinationStatus.ApprovalPending, RadicationCompletionPolicyFailure.ManagedApprovalPending)]
    [InlineData(WorkflowManagedDestinationStatus.DestinationUnavailable, RadicationCompletionPolicyFailure.ManagedDestinationInvalid)]
    [InlineData(WorkflowManagedDestinationStatus.Ready, RadicationCompletionPolicyFailure.PolicyResultIncomplete)]
    public async Task Scrum488_AdaptadorGestionado_PreservaEstadoNoPreparado(WorkflowManagedDestinationStatus status, RadicationCompletionPolicyFailure expected)
    {
        var functional = new Mock<IWorkflowManagedDestinationResolver>();
        functional.Setup(x => x.ResolveAsync(It.IsAny<WorkflowManagedDestinationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new WorkflowManagedDestinationResolution { Status = status });
        var tokens = new Mock<IManagedDestinationPreviewTokenService>(MockBehavior.Strict);
        var resolver = new WorkflowManagedDestinationPolicyResolver(functional.Object, tokens.Object);
        var result = await resolver.ResolveAsync(new WorkflowTerminationPolicyRequest(), new WorkflowPreviewIdentity(1, 2, 3, 4, "WF"), new WorkflowPreviewTaskRow(), CancellationToken.None);
        Assert.False(result.Success); Assert.Equal(expected, result.Diagnostic!.Reason);
        Assert.Equal(RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, result.ErrorCode);
        tokens.VerifyNoOtherCalls();
    }
}
