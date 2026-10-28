using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using DocuArchi.Api.Controllers.Email.Despacho;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Email.Core;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Email;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Email;
using MiApp.Services.Service.Email;
using MiApp.Services.Service.Email.Queue;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace EmailRepository.Tests;

public sealed class EmailErrorProductionHttpTests
{
    private const string Private = "password=CANARY_PASSWORD;Server=CANARY_SERVER; SELECT CANARY_SQL; C:\\CANARY_PATH\\secret " + "CANARY_DOCUMENT";

    [EmailErrorMySqlFact]
    public async Task Production_real_mysql_failed_result_preserves_numeric_provider_cause()
    {
        var connection = Environment.GetEnvironmentVariable("EMAIL_TEST_MYSQL_CONNECTION")!;
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
            ["DbEngine"] = "mysql", ["ConnectionStrings:mysqlconnection_email"] = connection
        }).Build();
        var actual = new DapperCrudEngine(new DbConnectionFactoryImpl(configuration, "email"));
        var missing = "scrum245_missing_" + Guid.NewGuid().ToString("N");
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        engine.Setup(e => e.GetAllAsync<RaEmailProceso>(It.IsAny<QueryOptions>())).Returns((QueryOptions query) => {
            query.DefaultAlias = "email"; query.TableName = missing;
            return actual.GetAllAsync<RaEmailProceso>(query);
        });
        await using var host = await Host.Start(engine.Object);
        using var response = await host.Client.PostAsJsonAsync("/api/correo/enviar", Request());
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        using var document = JsonDocument.Parse(json);
        Assert.Equal("MYSQL_1146", document.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain(missing, json + string.Join('\n', host.Logs.Messages));
        Assert.False(json.Contains(connection, StringComparison.Ordinal), "Connection string must not reach HTTP.");
    }

    [Theory]
    [InlineData("known", "EMAIL_DEPENDENCY_TIMEOUT")]
    [InlineData("unknown", null)]
    [InlineData("failed-result", null)]
    [InlineData("secondary", null)]
    [InlineData("thrown", "EMAIL_DEPENDENCY_TIMEOUT")]
    public async Task Production_Post_preserves_failure_cause_contract_and_safe_correlated_logs(string scenario, string? technicalCode)
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(e => e.CreateQuery()).Returns(() => new QueryOptions());
        Exception? cause = scenario switch {
            "known" => new TimeoutException(Private),
            "unknown" => new InvalidOperationException(new string('x', 20000) + Private),
            "secondary" => Secondary(), _ => null
        };
        var failed = new QueryResult<RaEmailProceso> { Success = false, ErrorCode = 500, Message = Private, ErrorMessage = Private };
        typeof(QueryResult<RaEmailProceso>).GetProperty("Cause", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(failed, cause);
        if (scenario == "thrown") engine.Setup(e => e.GetAllAsync<RaEmailProceso>(It.IsAny<QueryOptions>())).ThrowsAsync(new TimeoutException(Private));
        else engine.Setup(e => e.GetAllAsync<RaEmailProceso>(It.IsAny<QueryOptions>())).ReturnsAsync(failed);
        await using var host = await Host.Start(engine.Object);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/correo/enviar") { Content = JsonContent.Create(Request()) };
        request.Headers.Add("x-request-id", "scrum245-err-" + scenario);
        using var response = await host.Client.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        using var document = JsonDocument.Parse(json);
        var body = document.RootElement;
        Assert.False(body.GetProperty("success").GetBoolean());
        Assert.Equal("No fue posible completar la solicitud.", body.GetProperty("message").GetString());
        var error = body.GetProperty("errors")[0];
        Assert.Equal("EMAIL_REPOSITORY_ERROR", error.GetProperty("Code").GetString());
        Assert.Equal("Revise la solicitud o contacte soporte con el identificador de seguimiento.", error.GetProperty("UserMessage").GetString());
        var meta = body.GetProperty("meta");
        var requestId = meta.GetProperty("RequestId").GetString()!;
        Assert.False(string.IsNullOrWhiteSpace(requestId));
        var details = meta.GetProperty("Metadata");
        Assert.Equal("catalogs", details.GetProperty("Stage").GetString());
        Assert.Equal("ObtenerProcesoAsync", details.GetProperty("Operation").GetString());
        Assert.Equal("scrum245-err-" + scenario, details.GetProperty("xRequestId").GetString());
        Assert.False(string.IsNullOrWhiteSpace(details.GetProperty("TechnicalDetail").GetString()));
        if (technicalCode is null) Assert.False(details.TryGetProperty("TechnicalCode", out _));
        else Assert.Equal(technicalCode, details.GetProperty("TechnicalCode").GetString());
        if (scenario == "secondary") {
            Assert.Equal(1, details.GetProperty("SecondaryFailureCount").GetInt32());
            Assert.Equal("EMAIL_DEPENDENCY_TIMEOUT", details.GetProperty("SecondaryTechnicalCodes")[0].GetString());
        }
        var logs = string.Join('\n', host.Logs.Messages);
        Assert.Contains("Email HTTP requestId=" + requestId, logs);
        Assert.Contains("Email dispatch requestId=" + requestId, logs);
        foreach (var field in new[] { "stage=", "operation=", "errorCode=EMAIL_REPOSITORY_ERROR", "metaStatus=ERROR", "durationMs=", "usuarioId=42" }) Assert.Contains(field, logs);
        foreach (var secret in new[] { "CANARY", "password=", "Server=", "SELECT ", "C:\\", "System.InvalidOperationException", "System.TimeoutException" }) Assert.DoesNotContain(secret, json + logs);
        engine.Verify(e => e.GetAllAsync<RaEmailProceso>(It.Is<QueryOptions>(q => !q.EnableAudit)), Times.Once);
    }

    [Fact]
    public void Repository_diagnostic_is_safe_even_when_serialized_before_the_service()
    {
        var cause = new TimeoutException(Private);
        var response = new AppResponses<int> { success = false, errors = [new EmailRepositoryDiagnostic {
            Type = "Technical", Code = "EMAIL_REPOSITORY_EXCEPTION", Message = "Repository operation failed.",
            Cause = cause, Operation = "CANARY_INTERNAL_OPERATION"
        }] };
        var json = JsonSerializer.Serialize(response);
        Assert.DoesNotContain("CANARY", json); Assert.DoesNotContain("Cause", json); Assert.DoesNotContain("Operation", json);
        Assert.DoesNotContain("CANARY", Newtonsoft.Json.JsonConvert.SerializeObject(response));
        Assert.Same(cause, ((EmailRepositoryDiagnostic)response.errors[0]).Cause);
    }

    [Fact]
    public async Task Production_controller_exception_is_controlled_without_logging_provider_details()
    {
        var service = new Mock<IServiceDespachoCorreo>(MockBehavior.Strict);
        service.Setup(s => s.SolicitarEnvioAsync(It.IsAny<SolicitudEnvioCorreoDto>(), "DA", 2, It.IsAny<CancellationToken>())).ThrowsAsync(new TimeoutException(Private));
        await using var host = await Host.Start(null, service.Object);
        using var response = await host.Client.PostAsJsonAsync("/api/correo/enviar", Request());
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        using var document = JsonDocument.Parse(json);
        var body = document.RootElement;
        Assert.Equal("EMAIL_CONTROLLER_ERROR", body.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal("No fue posible procesar la solicitud de correo.", body.GetProperty("message").GetString());
        var metadata = body.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("controller", metadata.GetProperty("Stage").GetString());
        Assert.Equal("EnviarAsync", metadata.GetProperty("Operation").GetString());
        Assert.Equal("EMAIL_DEPENDENCY_TIMEOUT", metadata.GetProperty("TechnicalCode").GetString());
        Assert.DoesNotContain("CANARY", json + string.Join('\n', host.Logs.Messages));
    }

    private static DatabaseOperationDiagnosticException Secondary()
    {
        var diagnostics = new DatabaseOperationDiagnostics();
        diagnostics.Capture("read", new InvalidOperationException(Private));
        diagnostics.CaptureSecondary("rollback", new TimeoutException(Private));
        Assert.IsType<InvalidOperationException>(diagnostics.Cause);
        return new(diagnostics);
    }
    private static SolicitudEnvioCorreoDto Request() => new() {
        CodigoProceso = "LOGIN_OTP", EntidadNegocio = "usuarios", IdEntidadNegocio = "42",
        CorrelationId = "scrum245-err", IdempotencyKey = "scrum245-err", Subject = "Synthetic",
        TextBody = "Synthetic", To = [new() { Email = "recipient@example.invalid" }]
    };

    private sealed class Host(WebApplication app, HttpClient client, Capture logs) : IAsyncDisposable
    {
        public HttpClient Client { get; } = client;
        public Capture Logs { get; } = logs;
        public static async Task<Host> Start(IDapperCrudEngine? engine, IServiceDespachoCorreo? service = null)
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production, Args = [] });
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            var logs = new Capture(); builder.Logging.ClearProviders(); builder.Logging.AddProvider(logs);
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<IClaimValidationService, ClaimValidationService>();
            builder.Services.AddControllers().AddApplicationPart(typeof(ControladorCorreo).Assembly).AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);
            builder.Services.AddAuthentication("Synthetic").AddScheme<AuthenticationSchemeOptions, SyntheticAuthentication>("Synthetic", _ => { });
            builder.Services.AddAuthorization();
            if (service is not null) builder.Services.AddSingleton(service);
            else {
                builder.Services.AddSingleton(engine!);
                builder.Services.AddScoped<IRepositorioCorreo, RepositorioCorreo>();
                builder.Services.AddSingleton(Options.Create(new EmailDispatchOptions { DefaultDbAlias = "DA" }));
                builder.Services.AddSingleton<IIdempotencyKeyFactory, IdempotencyKeyFactory>();
                builder.Services.AddSingleton(new Mock<IServicioColaCorreo>(MockBehavior.Strict).Object);
                builder.Services.AddScoped<IServiceDespachoCorreo, ServicioDespachoCorreo>();
            }
            var app = builder.Build();
            Assert.True(app.Environment.IsProduction());
            app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
            await app.StartAsync();
            return new(app, new HttpClient { BaseAddress = new Uri(app.Urls.Single()) }, logs);
        }
        public async ValueTask DisposeAsync() { Client.Dispose(); await app.StopAsync(); await app.DisposeAsync(); }
    }
    private sealed class Capture : ILoggerProvider
    {
        public System.Collections.Concurrent.ConcurrentQueue<string> Messages { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Sink(Messages,
            categoryName.StartsWith("MiApp.", StringComparison.Ordinal) || categoryName.StartsWith("DocuArchi.Api.", StringComparison.Ordinal));
        public void Dispose() { }
        private sealed class Sink(System.Collections.Concurrent.ConcurrentQueue<string> messages, bool application) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel level) => application;
            public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            { if (application) messages.Enqueue(formatter(state, exception) + (exception is null ? "" : exception.ToString())); }
        }
    }
}

public sealed class SyntheticAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(
        new ClaimsPrincipal(new ClaimsIdentity([new("defaulalias", "DA"), new("emp", "2"), new("usuarioid", "42")], Scheme.Name)), Scheme.Name)));
}

public sealed class EmailErrorMySqlFactAttribute : FactAttribute
{
    public EmailErrorMySqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EMAIL_TEST_MYSQL_CONNECTION")))
            Skip = "Requiere el MySQL desechable de Run-LocalMySql.ps1; no usa bases habituales.";
    }
}
