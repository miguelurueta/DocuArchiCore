extern alias DocuArchiApi;

using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.Terminar;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicacion.Terminar;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using MiApp.Services.Service.Radicacion.Terminar;
using MiApp.Services.Service.Radicacion.Terminar.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Usuario;
using MiApp.Services.Service.Workflow.Terminar;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FeatureService = DocuArchiApi::DocuArchi.Api.Infrastructure.Features.IFeatureToggleService;

namespace TramiteDiasVencimiento.Tests.Radicacion.Terminar;

// HTTP Production con controlador, servicio, repositorio, gateway y preparación reales.
// Solo los lectores de datos, identidad y emisión de token son dobles. No acredita E2E live.
public sealed class RadicationCompletionPolicyErrorHostingTests
{
    [Theory]
    [InlineData("disabled", 503, RadicationCompletionPolicyErrorCatalog.Disabled, "RADICATION_POLICY_FEATURE_DISABLED")]
    [InlineData("claim", 403, RadicationCompletionPolicyErrorCatalog.AccessDenied, "RADICATION_POLICY_CLAIM_INVALID")]
    [InlineData("invalid-id", 400, RadicationCompletionPolicyErrorCatalog.NotConfigured, "RADICATION_STATE_ID_INVALID")]
    [InlineData("identity-missing", 403, RadicationCompletionPolicyErrorCatalog.AccessDenied, "RADICATION_IDENTITY_UNAVAILABLE")]
    [InlineData("identity-relation", 403, RadicationCompletionPolicyErrorCatalog.AccessDenied, "RADICATION_IDENTITY_RELATION_INVALID")]
    [InlineData("identity-failed", 403, RadicationCompletionPolicyErrorCatalog.AccessDenied, "RADICATION_IDENTITY_READ_FAILED")]
    [InlineData("missing", 404, RadicationCompletionPolicyErrorCatalog.RecordUnavailable, "RADICATION_RECORD_NOT_FOUND")]
    [InlineData("ambiguous", 404, RadicationCompletionPolicyErrorCatalog.RecordUnavailable, "RADICATION_RECORD_AMBIGUOUS")]
    [InlineData("failed", 404, RadicationCompletionPolicyErrorCatalog.RecordUnavailable, "RADICATION_RECORD_READ_FAILED")]
    [InlineData("timeout", 404, RadicationCompletionPolicyErrorCatalog.RecordUnavailable, "WORKFLOW_DEPENDENCY_TIMEOUT")]
    [InlineData("unknown", 404, RadicationCompletionPolicyErrorCatalog.RecordUnavailable, "RADICATION_RECORD_READ_FAILED")]
    [InlineData("inactive", 404, RadicationCompletionPolicyErrorCatalog.RecordUnavailable, "RADICATION_RECORD_NOT_ACTIVE")]
    [InlineData("owner-da", 403, RadicationCompletionPolicyErrorCatalog.AccessDenied, "RADICATION_RECORD_OWNER_DENIED")]
    [InlineData("configuration", 400, RadicationCompletionPolicyErrorCatalog.NotConfigured, "RADICATION_POLICY_CONFIGURATION_INVALID")]
    [InlineData("conflict", 409, RadicationCompletionPolicyErrorCatalog.Conflict, "RADICATION_POLICY_CONFIGURATION_INVALID")]
    [InlineData("task-link", 409, RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, "RADICATION_TASK_LINK_MISSING")]
    [InlineData("lookup-empty", 409, RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, "WORKFLOW_TASK_LOOKUP_EMPTY")]
    [InlineData("lookup-ambiguous", 409, RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, "WORKFLOW_TASK_LOOKUP_AMBIGUOUS")]
    [InlineData("owner-wf", 409, RadicationCompletionPolicyErrorCatalog.WorkflowTaskNotActive, "WORKFLOW_TASK_OWNER_DENIED")]
    [InlineData("response-required", 503, RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, "WORKFLOW_MANAGED_RESPONSE_REQUIRED")]
    [InlineData("response-ambiguous", 503, RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, "WORKFLOW_MANAGED_RESPONSE_AMBIGUOUS")]
    [InlineData("response-incomplete", 503, RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, "WORKFLOW_MANAGED_RESPONSE_INCOMPLETE")]
    [InlineData("approval", 503, RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, "WORKFLOW_MANAGED_APPROVAL_PENDING")]
    [InlineData("destination", 503, RadicationCompletionPolicyErrorCatalog.ManagedDestinationUnavailable, "WORKFLOW_MANAGED_DESTINATION_INVALID")]
    [InlineData("unexpected", 500, RadicationCompletionPolicyErrorCatalog.Unexpected, "RADICATION_POLICY_UNEXPECTED")]
    public async Task ProductionGet_ConservaContratoMotivoYCorrelacion(string scenario, int status, string code, string technicalCode)
    {
        await using var factory = new Scrum488HttpFactory(scenario);
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using var response = await client.GetAsync($"/api/radicacion/estados/{(scenario == "invalid-id" ? 0 : 99)}/politica-terminacion");
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(status, (int)response.StatusCode);
        using var parsed = JsonDocument.Parse(json);
        var root = parsed.RootElement;
        var descriptor = RadicationCompletionPolicyErrorCatalog.Get(code);
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("data").ValueKind);
        Assert.Equal(code, root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(descriptor.TechnicalMessage, root.GetProperty("errors")[0].GetProperty("Message").GetString());
        Assert.Equal(RadicationCompletionPolicyDockerTests.ObtenerMensajeUsuarioEsperado(scenario), root.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        Assert.Equal($"{descriptor.TechnicalMessage} Code={code}; requestId={Scrum488HttpFactory.RequestId}", root.GetProperty("message").GetString());
        var meta = root.GetProperty("meta");
        Assert.Equal(Scrum488HttpFactory.RequestId, meta.GetProperty("RequestId").GetString());
        Assert.Equal(descriptor.MetaStatus, meta.GetProperty("Status").GetString());
        var metadata = meta.GetProperty("Metadata");
        Assert.Equal(technicalCode, metadata.GetProperty("TechnicalCode").GetString());
        Assert.Contains("(motivo:", metadata.GetProperty("TechnicalDetail").GetString());
        Assert.InRange(metadata.GetProperty("TechnicalDetail").GetString()!.Length, 20, 512);
        Assert.False(metadata.TryGetProperty("TecnicalDetail", out _));
        var entry = Assert.Single(factory.Log.Entries.Where(x => x.Category.EndsWith("RadicationCompletionPolicyController")));
        Assert.Equal(Scrum488HttpFactory.RequestId, entry.Fields["RequestId"]);
        Assert.Equal(metadata.GetProperty("Stage").GetString(), entry.Fields["Stage"]);
        Assert.Equal(metadata.GetProperty("Operation").GetString(), entry.Fields["Operation"]);
        Assert.Equal(code, entry.Fields["ErrorCode"]);
        Assert.Equal(descriptor.MetaStatus, entry.Fields["MetaStatus"]);
        Assert.IsType<long>(entry.Fields["DurationMs"]);
        if (scenario is not "disabled" and not "claim" and not "unexpected") Assert.Equal(10, entry.Fields["UsuarioId"]);
        var output = json + factory.Log.Text;
        foreach (var secret in new[] { "private-sentinel", "Password=", "SELECT secret", "C:\\private", "synthetic-token" }) Assert.DoesNotContain(secret, output);
        factory.AssertNoWrites();
    }

    [Theory]
    [InlineData("manual", "WorkflowConnectorSelection")]
    [InlineData("managed", "WorkflowManagedDestination")]
    [InlineData("close", "CloseRadication")]
    public async Task ProductionGet_ConservaTresExitosSinEscrituras(string scenario, string mode)
    {
        await using var factory = new Scrum488HttpFactory(scenario);
        using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using var response = await client.GetAsync("/api/radicacion/estados/99/politica-terminacion");
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(200, (int)response.StatusCode);
        using var parsed = JsonDocument.Parse(json);
        var root = parsed.RootElement;
        Assert.True(root.GetProperty("success").GetBoolean());
        var data = root.GetProperty("data");
        Assert.Equal(mode, data.GetProperty("Mode").GetString());
        if (scenario == "managed")
        {
            var preview = data.GetProperty("Workflow").GetProperty("ManagedDestinationPreview");
            Assert.Equal("synthetic-token", preview.GetProperty("PreviewToken").GetString());
            Assert.Equal("synthetic-user - synthetic-activity", preview.GetProperty("DestinationLabel").GetString());
        }
        if (scenario == "manual") Assert.Equal("/api/workflow/tareas/123/transiciones", data.GetProperty("Workflow").GetProperty("TransitionsPreviewUri").GetString());
        Assert.DoesNotContain("synthetic-token", factory.Log.Text);
        factory.AssertNoWrites();
    }
}

internal sealed class Scrum488HttpFactory : WebApplicationFactory<DocuArchiApi::Program>
{
    internal const string RequestId = "0HN488:00000001";
    internal readonly Scrum488LogProvider Log = new();
    private readonly string scenario;
    private readonly Mock<IDapperCrudEngine> engine = new(MockBehavior.Strict);
    private readonly string runtime = Path.Combine(Path.GetTempPath(), "scrum488-http", Guid.NewGuid().ToString("N"));
    internal Scrum488HttpFactory(string scenario) => this.scenario = scenario;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Production);
        builder.ConfigureLogging(logging => { logging.ClearProviders(); logging.AddProvider(Log); });
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DbEngine"] = "mysql", ["EmailDispatch:EnableDispatchService"] = "false",
            ["RuntimePaths:Root"] = runtime, ["StoragePaths:Logs"] = Path.Combine(runtime, "logs"),
            ["DataProtection:KeysPath"] = Path.Combine(runtime, "keys")
        }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IHostedService>();
            services.AddSingleton<IStartupFilter, Scrum488TraceFilter>();
            var feature = new Mock<FeatureService>();
            feature.Setup(x => x.IsEnabledAsync("RADICACION_TERMINATION_POLICY")).ReturnsAsync(scenario != "disabled");
            if (scenario == "unexpected") feature.Setup(x => x.IsEnabledAsync(It.IsAny<string>())).ThrowsAsync(new InvalidOperationException(Poison));
            services.RemoveAll<FeatureService>(); services.AddSingleton(feature.Object);
            var claims = new Mock<IClaimValidationService>();
            foreach (var (key, value) in new[] { ("defaulalias", "DA"), ("usuarioid", "10"), ("defaulaliaswf", "WF") })
                claims.Setup(x => x.ValidateClaim<string>(key)).Returns(new ClaimValidationResult<string> { Success = scenario != "claim", ClaimValue = value });
            services.RemoveAll<IClaimValidationService>(); services.AddSingleton(claims.Object);
            services.RemoveAll<IRadicationCompletionPolicyService>();
            services.AddSingleton<IRadicationCompletionPolicyService>(provider => BuildService(provider.GetRequiredService<ILoggerFactory>()));
            services.AddAuthentication(options => { options.DefaultAuthenticateScheme = "Scrum488"; options.DefaultChallengeScheme = "Scrum488"; })
                .AddScheme<AuthenticationSchemeOptions, TramiteDiasVencimiento.Tests.Workflow.Terminar.Scrum428Authentication>("Scrum488", _ => { });
        });
    }

    private static string Poison => "private-sentinel SELECT secret Password=hidden C:\\private\\file " + new string('X', 2000) + " private-sentinel-after-limit";

    private IRadicationCompletionPolicyService BuildService(ILoggerFactory logging)
    {
        var record = new RadicationCompletionPolicyRecord { IdEstadoRadicado = 99, IdUsuarioRadicador = 55, IdPlantilla = 100, IdTipoDocEntrante = 9, IdPlantillaTipoDocEntrante = 100, Estado = 0, UtilTipoModuloEnvio = 2, IdTareaWorkflow = 123 };
        var managed = scenario is "managed" or "response-required" or "response-ambiguous" or "response-incomplete" or "approval" or "destination";
        record.RequiereRespuesta = managed ? 1 : 0;
        if (scenario == "close") record.UtilTipoModuloEnvio = 3;
        if (scenario == "inactive") record.Estado = 1;
        if (scenario == "owner-da") record.IdUsuarioRadicador = 56;
        if (scenario == "configuration") record.IdPlantilla = 0;
        if (scenario == "conflict") record.IdPlantillaTipoDocEntrante = 101;
        if (scenario == "task-link") record.IdTareaWorkflow = 0;
        var query = new QueryResult<RadicationCompletionPolicyRecord> { Success = scenario is not "failed" and not "timeout" and not "unknown", Data = scenario == "missing" ? [] : scenario == "ambiguous" ? [record, record] : [record] };
        if (scenario is "timeout" or "unknown")
            typeof(QueryResult<RadicationCompletionPolicyRecord>).GetProperty("Cause", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(query,
                scenario == "timeout" ? new InvalidOperationException(Poison, new TimeoutException(Poison)) : new InvalidOperationException(Poison));
        engine.Setup(x => x.GetAllAsync<RadicationCompletionPolicyRecord>(It.IsAny<QueryOptions>())).ReturnsAsync(query);
        var identity = new Mock<IRemitDestInternoR>(MockBehavior.Strict);
        identity.Setup(x => x.SolicitaEstructuraIdUsuarioGestion(10, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .Callback<int, string, DatabaseOperationDiagnostics>((_, _, capture) => { if (scenario == "identity-failed") capture.Capture("read-da-user", null); })
            .ReturnsAsync(new AppResponses<MiApp.Models.Models.GestorDocumental.usuario.RemitDestInterno> { success = scenario != "identity-missing", data = RadicationCompletionPolicyTests.CrearIdentidadDiagnostico(scenario == "identity-relation" ? 0 : 55) });
        var authorization = new Mock<IWorkflowPreviewAuthorizationService>(MockBehavior.Strict);
        authorization.Setup(x => x.ResolveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new WorkflowPreviewAuthorizationResult(WorkflowPreviewAuthorizationStatus.Authorized, new WorkflowPreviewIdentity(10, 11, 2, 3, "WF")));
        var tasks = new Mock<IWorkflowTaskPreviewRepository>(MockBehavior.Strict);
        var task = new WorkflowPreviewTaskRow { StateId = 900, TaskId = 123, RouteId = 3, ActivityId = 4, WorkflowUserId = scenario == "owner-wf" ? 12 : 11, FlowWorkflowUserId = scenario == "owner-wf" ? 12 : 11 };
        IReadOnlyList<WorkflowPreviewTaskRow> rows = scenario == "lookup-empty" ? [] : scenario == "lookup-ambiguous" ? [task, task] : [task];
        tasks.Setup(x => x.FindSelectedActiveAsync(123, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(rows);
        tasks.Setup(x => x.FindActiveAsync(123, "WF", It.IsAny<CancellationToken>())).ReturnsAsync(rows);
        var link = new Mock<IWorkflowRadicacionPreparationRepository>(MockBehavior.Strict);
        link.Setup(x => x.ResolveAsync(true, 123, 0, 0, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(new WorkflowRadicacionPreparationResult(WorkflowRadicacionPreparationStatus.Ready, new TrustedRadicacionStateTransition(99, 123, 0, 0)));
        var repository = new Mock<IWorkflowManagedDestinationRepository>(MockBehavior.Strict);
        repository.Setup(x => x.ResolveRadicacionAsync(99, 123, 100, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedRadicacionRow>(WorkflowManagedRepositoryStatus.Ready, new(99, 123, 0, 100, "synthetic-template", "RAD-OWN")));
        repository.Setup(x => x.ResolveResponseAsync(123, "RAD-OWN", "DA", It.IsAny<CancellationToken>())).ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedResponseRow>(
            scenario == "response-required" ? WorkflowManagedRepositoryStatus.Missing : scenario == "response-ambiguous" ? WorkflowManagedRepositoryStatus.Ambiguous : WorkflowManagedRepositoryStatus.Ready,
            new(601, "RAD-OWN", 123, 10, scenario == "response-incomplete" ? null : DateTime.UnixEpoch, "RESP-OWN", 2, "DUMMY", "ELECTRONICO", null, null, null, 2, null, null, null, 3)));
        repository.Setup(x => x.HasPendingApprovalAsync(601, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(scenario == "approval");
        repository.Setup(x => x.ResolveDestinationAsync(10, 3, "DA", "WF", It.IsAny<CancellationToken>())).ReturnsAsync(new WorkflowManagedRepositoryResult<WorkflowManagedDestinationRow>(scenario == "destination" ? WorkflowManagedRepositoryStatus.Missing : WorkflowManagedRepositoryStatus.Ready, new(10, 12, 2, 4, "synthetic-user", "synthetic-activity")));
        var token = new Mock<IManagedDestinationPreviewTokenService>(MockBehavior.Strict);
        token.Setup(x => x.Issue(It.IsAny<WorkflowManagedDestinationResolution>())).Returns("synthetic-token");
        var resolver = new WorkflowManagedDestinationPolicyResolver(new WorkflowManagedDestinationResolver(repository.Object, new WorkflowManagedResponseEvaluator(), new WorkflowManagedDestinationFingerprint()), token.Object);
        var gateway = new WorkflowTerminationPolicyGateway(authorization.Object, tasks.Object, link.Object, resolver, logging.CreateLogger<WorkflowTerminationPolicyGateway>());
        return new RadicationCompletionPolicyService(identity.Object, new RadicationCompletionPolicyRepository(engine.Object), gateway);
    }

    internal void AssertNoWrites()
    {
        Assert.All(engine.Invocations, invocation => Assert.Equal("GetAllAsync", invocation.Method.Name));
        Assert.InRange(engine.Invocations.Count, 0, 1);
    }
}

internal sealed class Scrum488TraceFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(async (context, continuation) => { context.TraceIdentifier = Scrum488HttpFactory.RequestId; await continuation(); });
        next(app);
    };
}

internal sealed class Scrum488LogProvider : ILoggerProvider
{
    internal sealed record Entry(string Category, Dictionary<string, object?> Fields, string Message);
    internal ConcurrentQueue<Entry> Entries { get; } = new();
    internal string Text => string.Join(Environment.NewLine, Entries.Select(x => x.Message));
    public ILogger CreateLogger(string categoryName) => new Capture(categoryName, Entries);
    public void Dispose() { }
    private sealed class Capture(string category, ConcurrentQueue<Entry> entries) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var fields = state is IEnumerable<KeyValuePair<string, object?>> pairs ? pairs.ToDictionary(x => x.Key, x => x.Value) : [];
            entries.Enqueue(new(category, fields, formatter(state, exception)));
        }
    }
}
