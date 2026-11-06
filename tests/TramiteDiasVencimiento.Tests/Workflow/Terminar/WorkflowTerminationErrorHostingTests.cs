extern alias DocuArchiApi;

using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Workflow.Terminar;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

// Actual evaluator/preparation/service with controlled source repositories/readers and authentication.
// Technical-fault cases inject preparation exceptions explicitly; this is not a live-DB E2E.
public sealed class WorkflowTerminationErrorHostingTests
{
    [Theory]
    [InlineData(WorkflowFailureCause.Unknown, "WORKFLOW_UNEXPECTED_FAILURE")]
    [InlineData(WorkflowFailureCause.Timeout, "WORKFLOW_DEPENDENCY_TIMEOUT")]
    [InlineData(WorkflowFailureCause.PersistenceContract, "WORKFLOW_AUDIT_INSERT_FAILED")]
    public async Task ProductionPost_TechnicalAndSecondaryFailuresRemainDescribedAndSanitized(
        WorkflowFailureCause cause, string expectedCode)
    {
        await using var factory = new Scrum428HttpFactory(cause);
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        client.DefaultRequestHeaders.Add("X-Correlation-ID", "http.428.technical." + cause);
        client.DefaultRequestHeaders.Add("Idempotency-Key", "private-idempotency-key");
        using var response = await client.PostAsJsonAsync("/api/workflow/tareas/100/terminaciones", new { tokenVersion = 9, idConector = 7 });
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        using var parsed = JsonDocument.Parse(json);
        var metadata = parsed.RootElement.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal(expectedCode, metadata.GetProperty("TechnicalCode").GetString());
        Assert.False(string.IsNullOrWhiteSpace(metadata.GetProperty("TechnicalDetail").GetString()));
        if (cause == WorkflowFailureCause.PersistenceContract)
        {
            Assert.True(metadata.GetProperty("RollbackFailed").GetBoolean());
            Assert.True(metadata.GetProperty("CleanupFailed").GetBoolean());
            Assert.False(string.IsNullOrWhiteSpace(metadata.GetProperty("SecondaryTechnicalDetail").GetString()));
        }
        Assert.DoesNotContain("private-sentinel", json + factory.Logs());
        Assert.DoesNotContain("private-idempotency-key", factory.Logs());
        factory.AssertNoWrites();
    }

    [Theory]
    [InlineData(WorkflowFailureCause.Unsatisfied, 422, "WORKFLOW_DOCUMENT_REQUIREMENT_UNSATISFIED")]
    [InlineData(WorkflowFailureCause.ReaderMissing, 409, "WORKFLOW_DOCUMENT_READER_MISSING")]
    [InlineData(WorkflowFailureCause.ReaderAmbiguous, 409, "WORKFLOW_DOCUMENT_READER_AMBIGUOUS")]
    [InlineData(WorkflowFailureCause.Indeterminate, 409, "WORKFLOW_DOCUMENT_REQUIREMENT_INDETERMINATE")]
    public async Task ProductionPost_PreservesTypedFailureAndCorrelationWithoutWrites(
        WorkflowFailureCause cause, int status, string technicalCode)
    {
        await using var factory = new Scrum428HttpFactory(cause);
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        var requestId = "trace.428." + cause;
        client.DefaultRequestHeaders.Add("X-Correlation-ID", requestId);
        client.DefaultRequestHeaders.Add("Idempotency-Key", "private-idempotency-key");
        using var response = await client.PostAsJsonAsync("/api/workflow/tareas/100/terminaciones", new
        { tokenVersion = 9, idConector = 7 });
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(status, (int)response.StatusCode);
        using var parsed = JsonDocument.Parse(json);
        var root = parsed.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(requestId, response.Headers.GetValues("X-Correlation-ID").Single());
        Assert.Equal(requestId, root.GetProperty("meta").GetProperty("RequestId").GetString());
        Assert.Equal(technicalCode, root.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalDetail").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
        Assert.Contains(requestId, factory.Logs());
        Assert.DoesNotContain("private-idempotency-key", factory.Logs());
        Assert.DoesNotContain("private-sentinel", json + factory.Logs());
        factory.AssertNoWrites();
    }
}

public sealed class Scrum428HttpFactory : WebApplicationFactory<DocuArchiApi::Program>
{
    private readonly ICompleteWorkflowTaskService service;
    public Action AssertNoWrites { get; }
    public Func<string> Logs { get; }
    private readonly string runtime = Path.Combine(Path.GetTempPath(), "scrum428-http", Guid.NewGuid().ToString("N"));

    public Scrum428HttpFactory(WorkflowFailureCause cause)
    {
        service = CompleteWorkflowTaskServiceTests.BuildScrum428FailureService(cause, out var noWrites, out var logs);
        AssertNoWrites = noWrites;
        Logs = logs;
    }

    public Scrum428HttpFactory(ICompleteWorkflowTaskService customService, Action assertNoWrites, Func<string> logs)
    {
        service = customService;
        AssertNoWrites = assertNoWrites;
        Logs = logs;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Production);
        // Isolated test logging: the application service logger is captured by the harness.
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DbEngine"] = "mysql", ["EmailDispatch:EnableDispatchService"] = "false",
            ["RuntimePaths:Root"] = runtime, ["StoragePaths:Logs"] = Path.Combine(runtime, "logs"),
            ["DataProtection:KeysPath"] = Path.Combine(runtime, "keys")
        }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IHostedService>();
            services.RemoveAll<ICompleteWorkflowTaskService>();
            services.AddSingleton(service);
            var claims = new Mock<IClaimValidationService>();
            claims.Setup(x => x.ValidateClaim<string>("IdUsuarioWorkflow")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "71" });
            claims.Setup(x => x.ValidateClaim<string>("emp")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "10" });
            services.RemoveAll<IClaimValidationService>();
            services.AddSingleton(claims.Object);
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Scrum428";
                options.DefaultChallengeScheme = "Scrum428";
            }).AddScheme<AuthenticationSchemeOptions, Scrum428Authentication>("Scrum428", _ => { });
        });
    }
}

public sealed class Scrum428Authentication(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(AuthenticateResult.Success(
        new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "scrum428-controlled")], Scheme.Name)), Scheme.Name)));
}

public sealed partial class CompleteWorkflowTaskServiceTests
{
    internal static ICompleteWorkflowTaskService BuildScrum428FailureService(WorkflowFailureCause cause,
        out Action assertNoWrites, out Func<string> logs)
    {
        var configuration = cause != WorkflowFailureCause.Unsatisfied;
        var status = configuration ? WorkflowTerminationPreparationStatus.ConfigurationIncomplete : WorkflowTerminationPreparationStatus.RuleValidationFailed;
        var preparation = CreatePreparation(status) with
        {
            RuleViolations = [new(configuration ? "WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE" : "WORKFLOW_RULE_VALIDATION_FAILED", "private-sentinel", "digitalSignature", "Error")],
            Diagnostic = new(WorkflowFailureOperation.EvaluateDocumentRequirements, cause)
        };
        var documentary = cause is WorkflowFailureCause.Unsatisfied or WorkflowFailureCause.ReaderMissing or WorkflowFailureCause.ReaderAmbiguous or WorkflowFailureCause.Indeterminate;
        var harness = CreateReadyHarness(status: status, preparationOverride: preparation,
            preparationResolverOverride: documentary ? WorkflowTerminationPreparationResolverTests.BuildScrum428ActualPreparation(cause) : null);
        if (cause is WorkflowFailureCause.Unknown or WorkflowFailureCause.Timeout or WorkflowFailureCause.PersistenceContract)
        {
            Exception exception = cause == WorkflowFailureCause.Timeout ? new TimeoutException("private-sentinel")
                : cause == WorkflowFailureCause.PersistenceContract
                    ? new WorkflowPersistenceFailureException(WorkflowFailureOperation.WriteAudit,
                        new InvalidOperationException("private-sentinel"), WorkflowFailureCause.PersistenceContract)
                    : new InvalidOperationException("private-sentinel");
            if (cause == WorkflowFailureCause.PersistenceContract)
            {
                exception.Data[WorkflowFailureEvidence.RollbackFailedKey] = true;
                exception.Data[WorkflowFailureEvidence.CleanupFailedKey] = true;
            }
            harness.Preparation.Setup(x => x.ResolveAsync(It.IsAny<CompleteWorkflowTaskCommand>(), It.IsAny<CancellationToken>())).ThrowsAsync(exception);
        }
        assertNoWrites = () =>
        {
            harness.Tasks.VerifyNoOtherCalls(); harness.Successor.VerifyNoOtherCalls();
            harness.Radicacion.VerifyNoOtherCalls(); harness.Audit.VerifyNoOtherCalls();
            harness.Outbox.VerifyNoOtherCalls(); harness.Idempotency.VerifyNoOtherCalls();
            harness.NotificationDispatcher.VerifyNoOtherCalls();
            harness.Session.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
            if (!documentary)
                Assert.Contains(harness.Logger.Invocations, call => call.Method.Name == nameof(ILogger.Log)
                    && (LogLevel)call.Arguments[0] == LogLevel.Error);
        };
        logs = () => string.Join(Environment.NewLine, harness.Logger.Invocations.Where(x => x.Method.Name == nameof(ILogger.Log)).Select(x => x.Arguments[2]?.ToString()));
        return harness.Service;
    }
}

public sealed partial class WorkflowTerminationPreparationResolverTests
{
    internal static IWorkflowTerminationPreparationResolver BuildScrum428ActualPreparation(WorkflowFailureCause cause)
    {
        var reader = new Scrum428Reader(cause == WorkflowFailureCause.Indeterminate
            ? WorkflowRequirementReadStatus.Indeterminate : WorkflowRequirementReadStatus.Unsatisfied);
        IWorkflowDocumentRequirementReader[] readers = cause switch
        {
            WorkflowFailureCause.ReaderMissing => [],
            WorkflowFailureCause.ReaderAmbiguous => [reader, reader],
            _ => [reader]
        };
        var connector = CreateConnector();
        connector = connector with { Rules = connector.Rules with { RequiresAuthorization = true } };
        return CreateHarness(CreateTask(), connector: connector,
            evaluatorOverride: new WorkflowDocumentRequirementEvaluator(readers)).Resolver;
    }

    private sealed class Scrum428Reader(WorkflowRequirementReadStatus status) : IWorkflowDocumentRequirementReader
    {
        public string RequirementCode => WorkflowDocumentRequirementCodes.Authorization;
        public Task<WorkflowRequirementReadResult> ReadAsync(WorkflowDocumentRequirementContext context, CancellationToken cancellationToken) =>
            Task.FromResult(new WorkflowRequirementReadResult(status));
    }
}
