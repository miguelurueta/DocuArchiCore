using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using DocuArchi.Api.Infrastructure.Observability;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Kestrel, JWT, filtros y serializador reales en Production; casos de uso dobles. No certifica E2E.
public sealed class StorageProcessingAdministrationHttpTests
{
    private const string Prefix = "/api/document-processing/storage";
    private const string Id = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private const string Secret = @"private-sentinel password=private-sentinel SELECT confidential FROM docs C:\private\secret Bearer private person@example.test";

    public static IEnumerable<object[]> Rutas => new[]
    {
        new object[] { "GET", "/policy", "", 200 },
        new object[] { "PUT", "/policy", "{\"mode\":\"disabled\",\"expectedRevision\":0}", 200 },
        new object[] { "PUT", "/pause", "{\"paused\":true,\"expectedRevision\":1}", 200 },
        new object[] { "GET", "/intents?gabinete=G", "", 200 },
        new object[] { "GET", "/intents/9", "", 200 },
        new object[] { "POST", "/intents/9/retry", "{\"expectedRevision\":1,\"idempotencyKey\":\"k\"}", 202 },
        new object[] { "POST", "/backfills", "{\"gabinete\":\"G\",\"idempotencyKey\":\"k\",\"batchSize\":25}", 202 },
        new object[] { "GET", "/operations/" + Id, "", 200 },
        new object[] { "POST", "/operations/" + Id + "/resume", "{\"expectedRevision\":1,\"idempotencyKey\":\"k\"}", 202 },
        new object[] { "GET", "/documents/1/text?gabinete=G", "", 200 },
        new object[] { "GET", "/search?gabinete=G&query=factura", "", 200 }
    };

    [Theory]
    [MemberData(nameof(Rutas))]
    public async Task Once_rutas_serializan_envelope_con_correlacion_y_location(string method, string route, string body, int status)
    {
        await using var host = await HostPrueba.CrearAsync();
        using var response = await host.EnviarAsync(method, route, body);
        Assert.Equal(status, (int)response.StatusCode);
        using var parsed = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); var root = parsed.RootElement;
        Assert.True(root.GetProperty("success").GetBoolean());
        Assert.Equal(status == 202 ? "Accepted" : "OK", root.GetProperty("message").GetString());
        Assert.Equal("scrum453-http", root.GetProperty("meta").GetProperty("RequestId").GetString());
        Assert.Equal("scrum453-http", response.Headers.GetValues("X-Correlation-ID").Single());
        if (status == 202)
        {
            var data = root.GetProperty("data");
            Assert.Equal(Id, data.GetProperty("operationId").GetString());
            Assert.Equal(Prefix + "/operations/" + Id, data.GetProperty("statusUrl").GetString());
            Assert.Equal(data.GetProperty("statusUrl").GetString(), response.Headers.Location!.OriginalString);
        }
        var log = Assert.Single(host.Logs.Events);
        Assert.Equal("scrum453-http", log.Data["RequestId"]); Assert.Equal("success", log.Data["MetaStatus"]);
        Assert.Null(log.Error);
    }

    [Theory]
    [InlineData("known", 409, "STORAGE_PROCESSING_REVISION_CONFLICT", "STORAGE_PROCESSING_REVISION_CONFLICT")]
    [InlineData("unknown", 500, "STORAGE_PROCESSING_REQUEST_FAILED", null)]
    [InlineData("secondary", 409, "STORAGE_PROCESSING_REVISION_CONFLICT", "STORAGE_PROCESSING_REVISION_CONFLICT")]
    [InlineData("failed-result", 500, "STORAGE_PROCESSING_AUTHORIZATION_FAILED", "STORAGE_PROCESSING_PROFILE_INVALID")]
    [InlineData("failed-result-unknown", 500, "STORAGE_PROCESSING_AUTHORIZATION_FAILED", null)]
    public async Task Production_preserva_causa_principal_y_diagnostico_seguro_en_http_y_log(string scenario, int status, string code, string? technicalCode)
    {
        await using var host = await HostPrueba.CrearAsync(scenario);
        using var response = await host.EnviarAsync("GET", "/documents/1/text?gabinete=G");
        var raw = await response.Content.ReadAsStringAsync(); using var parsed = JsonDocument.Parse(raw); var root = parsed.RootElement;
        Assert.Equal(status, (int)response.StatusCode); Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("data").ValueKind);
        Assert.Equal(code, root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(root.GetProperty("message").GetString(), root.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        var meta = root.GetProperty("meta"); var diagnostic = meta.GetProperty("Metadata");
        Assert.Equal("lookup", diagnostic.GetProperty("Stage").GetString());
        Assert.Equal("ConsultarTextoDocumento", diagnostic.GetProperty("Operation").GetString());
        Assert.Equal(technicalCode, diagnostic.GetProperty("TechnicalCode").GetString());
        if (technicalCode is null) Assert.Equal(JsonValueKind.Null, diagnostic.GetProperty("TechnicalDetail").ValueKind);
        else Assert.False(string.IsNullOrWhiteSpace(diagnostic.GetProperty("TechnicalDetail").GetString()));
        Assert.Equal(scenario == "secondary", diagnostic.GetProperty("SecondaryFailure").GetBoolean());
        var log = Assert.Single(host.Logs.Events);
        Assert.Equal(meta.GetProperty("RequestId").GetString(), log.Data["RequestId"]);
        Assert.Equal(code, log.Data["ErrorCode"]); Assert.Equal("lookup", log.Data["Stage"]);
        Assert.Equal("ConsultarTextoDocumento", log.Data["Operation"]); Assert.Equal("error", log.Data["MetaStatus"]);
        Assert.Equal(77, log.Data["UsuarioId"]); Assert.True(Convert.ToInt64(log.Data["DurationMs"]) >= 0); Assert.Null(log.Error);
        VerificarSinSecretos(raw + JsonSerializer.Serialize(log.Data));
    }

    [Theory]
    [InlineData("PUT", "/pause", "{\"expectedRevision\":1}", "STORAGE_PROCESSING_PAUSE_INVALID")]
    [InlineData("PUT", "/policy", "{\"mode\":\"enabled\",\"expectedRevision\":0,\"alias\":\"private\"}", "STORAGE_PROCESSING_POLICY_INVALID")]
    [InlineData("GET", "/policy?alias=private", "", "STORAGE_PROCESSING_POLICY_INVALID")]
    [InlineData("GET", "/search?gabinete=G&query=ab", "", "STORAGE_PROCESSING_QUERY_INVALID")]
    [InlineData("GET", "/intents?gabinete=G&pageSize=101", "", "STORAGE_PROCESSING_QUERY_INVALID")]
    [InlineData("POST", "/backfills", "{broken", "STORAGE_PROCESSING_BACKFILL_INVALID")]
    public async Task Binding_invalido_y_selectores_privados_no_invocan_caso_de_uso(string method, string route, string body, string expectedCode)
    {
        await using var host = await HostPrueba.CrearAsync();
        using var response = await host.EnviarAsync(method, route, body);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var parsed = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(expectedCode, parsed.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
        var message = parsed.RootElement.GetProperty("errors")[0].GetProperty("UserMessage").GetString();
        Assert.False(string.IsNullOrWhiteSpace(message));
        if (route.StartsWith("/pause", StringComparison.Ordinal)) Assert.Contains("pausar", message);
        if (route.StartsWith("/backfills", StringComparison.Ordinal)) Assert.Contains("lote", message);
        host.Admin.VerifyNoOtherCalls(); host.Queries.VerifyNoOtherCalls();
        Assert.Equal("error", Assert.Single(host.Logs.Events).Data["MetaStatus"]);
    }

    [Fact]
    public async Task Jwt_ausente_no_invoca_servicios_y_conserva_challenge_401()
    {
        await using var host = await HostPrueba.CrearAsync();
        using var response = await host.EnviarAsync("GET", "/policy", authenticated: false);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        host.Admin.VerifyNoOtherCalls(); host.Queries.VerifyNoOtherCalls(); Assert.Empty(host.Logs.Events);
    }

    [Fact]
    public async Task Extraccion_fallida_conserva_200_de_consulta_y_causa_segura_en_Production()
    {
        await using var host = await HostPrueba.CrearAsync("job-failed");
        using var response = await host.EnviarAsync("GET", "/documents/1/text?gabinete=G");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var parsed = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); var root = parsed.RootElement;
        Assert.True(root.GetProperty("success").GetBoolean()); Assert.Equal("OK", root.GetProperty("message").GetString());
        Assert.Equal("failed", root.GetProperty("data").GetProperty("availability").GetString());
        Assert.Equal("OCR_TIMEOUT", root.GetProperty("data").GetProperty("diagnostics")[0].GetProperty("technicalCode").GetString());
        Assert.Equal("OCR_TIMEOUT", root.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        Assert.Equal("success", Assert.Single(host.Logs.Events).Data["MetaStatus"]);
    }

    [Fact]
    public void Sanitizador_compartido_limpia_antes_de_truncar()
    {
        var safe = StorageErrorResponseFactory.Sanitize("password=" + new string('s', 400) + " SAFE_SUFFIX");
        Assert.Contains("SAFE_SUFFIX", safe); Assert.DoesNotContain(new string('s', 10), safe); Assert.InRange(safe.Length, 0, 300);
    }

    private static void VerificarSinSecretos(string text)
    {
        foreach (var value in new[] { "private-sentinel", "SELECT confidential", "password=", @"C:\private", "Bearer private", "person@example.test", "StackTrace" })
            Assert.DoesNotContain(value, text);
    }

    private sealed class HostPrueba(WebApplication app, HttpClient client, byte[] key, CapturaLogs logs,
        Mock<IStorageProcessingAdministrationService> admin, Mock<IStorageProcessingTextQueryService> queries) : IAsyncDisposable
    {
        public CapturaLogs Logs => logs;
        public Mock<IStorageProcessingAdministrationService> Admin => admin;
        public Mock<IStorageProcessingTextQueryService> Queries => queries;

        public static async Task<HostPrueba> CrearAsync(string scenario = "success")
        {
            var key = RandomNumberGenerator.GetBytes(64);
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
            builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
            var logs = new CapturaLogs(); builder.Logging.ClearProviders(); builder.Logging.AddProvider(logs);
            builder.Services.AddControllers().AddApplicationPart(typeof(StorageProcessingController).Assembly)
                .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
            builder.Services.AddHttpContextAccessor(); builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<IRequestCorrelationContext, RequestCorrelationContext>();
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new() { ValidateIssuer = true, ValidIssuer = "scrum453-test", ValidateAudience = true,
                    ValidAudience = "scrum453-test", ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(key), ValidateLifetime = true };
            });
            builder.Services.AddAuthorization();
            var admin = new Mock<IStorageProcessingAdministrationService>(MockBehavior.Strict);
            admin.Setup(x => x.ConsultarPoliticaAsync(It.IsAny<StorageProcessingPolicyQueryDto>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingPolicyDto());
            admin.Setup(x => x.ActualizarPoliticaAsync(It.IsAny<UpdateStorageProcessingPolicyRequestDto>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingPolicyDto());
            admin.Setup(x => x.ActualizarPausaAsync(It.IsAny<UpdateStorageProcessingPauseRequestDto>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingPauseDto());
            admin.Setup(x => x.ConsultarIntencionesAsync(It.IsAny<StorageProcessingIntentQueryDto>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingIntentPageDto());
            admin.Setup(x => x.ConsultarIntencionAsync(It.IsAny<long>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingIntentSummaryDto());
            var accepted = new StorageProcessingOperationAcceptedDto { OperationId = Id, Status = "accepted", StatusUrl = Prefix + "/operations/" + Id };
            admin.Setup(x => x.SolicitarReintentoIntencionAsync(It.IsAny<long>(), It.IsAny<RetryStorageProcessingIntentRequestDto>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(accepted);
            admin.Setup(x => x.IniciarBackfillAsync(It.IsAny<StartStorageProcessingBackfillRequestDto>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(accepted);
            admin.Setup(x => x.ReanudarOperacionAsync(It.IsAny<string>(), It.IsAny<ResumeStorageProcessingOperationRequestDto>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(accepted);
            admin.Setup(x => x.ConsultarOperacionAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingOperationStatusDto());
            var queries = new Mock<IStorageProcessingTextQueryService>(MockBehavior.Strict);
            queries.Setup(x => x.BuscarTextoGabineteAsync(It.IsAny<StorageProcessingSearchQueryDto>(), It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingSearchPageDto());
            var text = queries.Setup(x => x.ConsultarTextoDocumentoAsync(It.IsAny<long>(), It.IsAny<StorageProcessingTextQueryDto>(), It.IsAny<CancellationToken>()));
            if (scenario == "success") text.ReturnsAsync(new StorageProcessingDocumentTextDto());
            else if (scenario == "job-failed") text.ReturnsAsync(new StorageProcessingDocumentTextDto { Availability = "failed",
                Diagnostics = [new() { DocumentId = 1, LogicalFileId = "7.pdf", Code = "STORAGE_PROCESSING_EXTRACTION_FAILED",
                    UserMessage = "La extracción no produjo texto disponible.", TechnicalCode = "OCR_TIMEOUT", TechnicalDetail = "La extracción OCR agotó su tiempo de ejecución." }] });
            else if (scenario.StartsWith("failed-result", StringComparison.Ordinal))
            {
                var connections = new Mock<IDbConnectionFactory>(MockBehavior.Strict);
                connections.Setup(x => x.GetAvailableAliases()).Returns(["da"]);
                var engine = new Mock<IDapperCrudEngine> { DefaultValueProvider = new FalloSinExcepcion(scenario == "failed-result") };
                var authorization = new StorageProcessingReadAuthorizationRepository(engine.Object, connections.Object);
                text.Returns(async () => { await authorization.ConsultarGabineteVisibleAsync("da", 42, "G"); return new(); });
            }
            else
            {
                var known = new StorageProcessingException("STORAGE_PROCESSING_REVISION_CONFLICT", new Exception(Secret + new string('x', 2000) + Secret));
                var diagnostic = new DatabaseOperationDiagnostics(); diagnostic.Capture("query", known); diagnostic.CaptureSecondary("rollback", new Exception(Secret));
                text.ThrowsAsync(scenario == "secondary" ? new DatabaseOperationDiagnosticException(diagnostic)
                    : scenario == "known" ? known : new InvalidOperationException(Secret + new string('x', 2000) + Secret));
            }
            builder.Services.AddSingleton(admin.Object); builder.Services.AddSingleton(queries.Object);
            var app = builder.Build(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); await app.StartAsync();
            var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
            return new(app, new HttpClient { BaseAddress = new(address) }, key, logs, admin, queries);
        }

        public Task<HttpResponseMessage> EnviarAsync(string method, string route, string body = "", bool authenticated = true)
        {
            var request = new HttpRequestMessage(new HttpMethod(method), Prefix + route);
            if (body.Length > 0) request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            request.Headers.Add("X-Correlation-ID", "scrum453-http");
            if (authenticated)
            {
                var token = new JwtSecurityToken("scrum453-test", "scrum453-test", [new Claim("usuarioid", "77"), new Claim("defaulalias", "da")],
                    expires: DateTime.UtcNow.AddMinutes(5), signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256));
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
            }
            return client.SendAsync(request);
        }

        public async ValueTask DisposeAsync() { client.Dispose(); await app.StopAsync(); await app.DisposeAsync(); }
    }

    private sealed class FalloSinExcepcion(bool known) : DefaultValueProvider
    {
        protected override object GetDefaultValue(Type type, Mock mock)
        {
            Assert.True(type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Task<>));
            var resultType = type.GenericTypeArguments.Single(); var result = Activator.CreateInstance(resultType)!;
            resultType.GetProperty("Cause", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(result,
                known ? new StorageProcessingException("STORAGE_PROCESSING_PROFILE_INVALID", new Exception(Secret)) : new Exception(Secret));
            resultType.GetProperty("ErrorMessage")!.SetValue(result, Secret);
            return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(resultType).Invoke(null, [result])!;
        }
    }

    private sealed class CapturaLogs : ILoggerProvider
    {
        public readonly ConcurrentQueue<(Dictionary<string, object?> Data, Exception? Error)> Events = new();
        public ILogger CreateLogger(string categoryName) => new Captura(this, categoryName);
        public void Dispose() { }
        private sealed class Captura(CapturaLogs owner, string category) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel level) => true;
            public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error, Func<TState, Exception?, string> formatter)
            {
                if (category == typeof(StorageProcessingHttpBoundaryAttribute).FullName)
                    owner.Events.Enqueue((((IEnumerable<KeyValuePair<string, object?>>)state!).ToDictionary(pair => pair.Key, pair => pair.Value), error));
            }
        }
    }
}
