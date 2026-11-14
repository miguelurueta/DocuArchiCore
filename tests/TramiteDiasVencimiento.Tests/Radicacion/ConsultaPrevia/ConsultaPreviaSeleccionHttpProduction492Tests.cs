using System.Collections.Concurrent;
using System.Data.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using DocuArchi.Api.Controllers.Radicacion.ConsultaPrevia;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Estructura;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Acciones;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Detalle;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// HTTP serializado Production con controller/DI/servicios/repositorio de catálogo productivos.
// Motor, metadata y contexto de claims controlados: esta matriz ERR no es E2E con MySQL real.
public sealed class ConsultaPreviaSeleccionHttpProduction492Tests
{
    public static IEnumerable<object[]> Casos =>
        from operation in new[] { "estructura", "query", "autocomplete", "detalle" }
        from cause in new[] { "timeout", "proveedor", "desconocida", "no_disponible" }
        from logFailure in new[] { false, true }
        select new object[] { operation, cause, logFailure };

    [Theory]
    [MemberData(nameof(Casos))]
    public async Task FalloCatalogo_ConservaContratoCausaCorrelacionYSanitizacionEnProduction(
        string operation, string cause, bool logFailure)
    {
        const string canary = "SECRETO_NO_PUBLICAR_492";
        var raw = new string('x', 700) + " password=" + canary + " SELECT * FROM tabla_privada C:\\privado\\archivo.pdf";
        Exception? original = cause switch
        {
            "timeout" => new InvalidOperationException(raw, new TimeoutException(raw)),
            "proveedor" => new ProveedorControlado(raw),
            "desconocida" => new InvalidOperationException(raw),
            _ => null
        };
        var result = new QueryResult<RegistroSeleccionConsultaPrevia> { Success = false, ErrorMessage = raw };
        typeof(QueryResult<RegistroSeleccionConsultaPrevia>).GetProperty("Cause", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(result, original);
        var engine = new Mock<IDapperCrudEngine>();
        engine.Setup(r => r.GetAllAsync<RegistroSeleccionConsultaPrevia>(It.IsAny<QueryOptions>())).ReturnsAsync(result);
        var metadata = new Mock<IConsultaPreviaRadicadoEstructuraRepository>();
        metadata.Setup(r => r.GetCamposEstructuraAsync(It.IsAny<ConsultaPreviaRadicadoEstructuraQuery>(), "DA", It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new() { IdPlantilla = 10, NombreCampo = "GRUPOSOCIAL", TipoCampo = "VARCHAR", ComportamientoCampo = "SELECCION", Visible = true, CampoSistema = 0 }]);
        var captures = new ConcurrentQueue<DatabaseOperationDiagnostics>();
        var logs = new RegistroLogs(logFailure);
        var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        var requestId = "492:production:" + operation + ":" + cause + ":" + logFailure;
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
        builder.WebHost.UseTestServer();builder.Logging.ClearProviders();builder.Logging.AddProvider(logs);
        builder.Services.AddControllers().ConfigureApplicationPartManager(parts =>
        {
            parts.FeatureProviders.Clear();parts.FeatureProviders.Add(new SoloConsultaPrevia());
        }).AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new()
        {
            ValidateIssuerSigningKey = true, IssuerSigningKey = key, ValidateIssuer = true, ValidIssuer = "scrum492-controlado",
            ValidateAudience = true, ValidAudience = "scrum492-controlado", ValidateLifetime = true, ClockSkew = TimeSpan.Zero
        });
        builder.Services.AddAuthorization();builder.Services.AddConsultaPreviaRadicado(new ConfigurationBuilder().Build());
        ConsultaPreviaDependenciasPrueba.Registrar(builder.Services);
        builder.Services.AddSingleton(engine.Object);builder.Services.AddSingleton(metadata.Object);
        builder.Services.AddScoped<ICatalogoSeleccionConsultaPreviaRepository>(_ => new CatalogoObservado(new CatalogoSeleccionConsultaPreviaRepository(engine.Object), captures));
        builder.Services.AddSingleton(Mock.Of<IConsultaPreviaRadicadoActionService>());
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(c => c.ValidateClaim<string>("defaulalias")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });
        claims.Setup(c => c.ValidateClaim<string>("usuarioid")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "5" });
        builder.Services.AddSingleton(claims.Object);
        await using var app = builder.Build();
        Assert.True(app.Environment.IsProduction());
        app.Use(async (context, next) => { context.TraceIdentifier = requestId; context.Response.Headers["X-Correlation-ID"] = requestId; await next(); });
        app.UseAuthentication();app.UseAuthorization();app.MapControllers();await app.StartAsync();
        using var http = app.GetTestClient();
        var jwt = new JwtSecurityToken("scrum492-controlado", "scrum492-controlado", [new Claim("usuarioid", "5"), new Claim("defaulalias", "DA")],
            expires: DateTime.UtcNow.AddMinutes(2), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(jwt));
        using var response = operation switch
        {
            "estructura" => await http.GetAsync("/api/radicacion/consulta-previa/plantillas/10/estructura?tipo=entrante"),
            "autocomplete" => await http.PostAsJsonAsync("/api/radicacion/consulta-previa/plantillas/10/campos/radicado/autocomplete", new { Tipo = "entrante", Texto = "AB", Limite = 3 }),
            "detalle" => await http.GetAsync("/api/radicacion/consulta-previa/RAD-492/detalle?idPlantilla=10&tipo=entrante"),
            _ => await http.PostAsJsonAsync("/api/radicacion/consulta-previa/query", new { IdPlantilla = 10, Tipo = "entrante", Page = 1, PageSize = 25, Filtros = Array.Empty<object>() })
        };
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();using var json = JsonDocument.Parse(body);var root = json.RootElement;
        var code = operation switch { "query" => ConsultaPreviaRadicadoErrorCatalog.QueryRepositoryError,
            "autocomplete" => ConsultaPreviaRadicadoErrorCatalog.AutocompleteRepositoryError,
            "detalle" => ConsultaPreviaRadicadoErrorCatalog.DetalleRepositoryError, _ => ConsultaPreviaRadicadoErrorCatalog.RepositoryError };
        var descriptor = ConsultaPreviaRadicadoErrorCatalog.Get(code);
        Assert.False(root.GetProperty("success").GetBoolean());Assert.Equal(JsonValueKind.Null, root.GetProperty("data").ValueKind);
        Assert.Equal(code, root.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(descriptor.UserMessage, root.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        Assert.Equal(descriptor.TechnicalMessage + " | code=" + code + " | requestId=" + requestId, root.GetProperty("message").GetString());
        var meta = root.GetProperty("meta");var diagnostic = meta.GetProperty("Metadata");
        Assert.Equal(requestId, meta.GetProperty("RequestId").GetString());
        Assert.Equal(requestId, response.Headers.GetValues("X-Correlation-ID").Single());
        Assert.Equal("lookup", diagnostic.GetProperty("Stage").GetString());
        Assert.Equal("consulta-previa." + operation, diagnostic.GetProperty("Operation").GetString());
        Assert.Equal(cause switch { "timeout" => "DOCUMENTAL_CONSULTA_TIMEOUT", "proveedor" => "DB_1146",
            "desconocida" => "DOCUMENTAL_CAUSA_NO_CLASIFICADA", _ => "DOCUMENTAL_CAUSA_NO_DISPONIBLE" }, diagnostic.GetProperty("TechnicalCode").GetString());
        Assert.False(string.IsNullOrWhiteSpace(diagnostic.GetProperty("TechnicalDetail").GetString()));
        var capture = Assert.Single(captures);Assert.Same(original, capture.Cause);
        if (logFailure) Assert.NotEmpty(capture.Secondary);
        else
        {
            Assert.NotEmpty(logs.Eventos);
            foreach (var log in logs.Eventos)
            {
                Assert.Equal(requestId, log.Fields["RequestId"]);Assert.Null(log.Exception);
                Assert.Equal(5L, log.Fields["UsuarioId"]);Assert.True(Convert.ToInt64(log.Fields["DurationMs"]) >= 0);
                foreach (var name in new[] { "Stage", "Operation", "ErrorCode", "MetaStatus" }) Assert.NotNull(log.Fields[name]);
            }
        }
        var publicText = body + JsonSerializer.Serialize(logs.Eventos.Select(e => e.Fields));
        foreach (var forbidden in new[] { canary, "tabla_privada", "archivo.pdf", "SELECT", "password", "InnerException", "StackTrace" }) Assert.DoesNotContain(forbidden, publicText, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class SoloConsultaPrevia : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
            => feature.Controllers.Add(typeof(ConsultaPreviaRadicadoController).GetTypeInfo());
    }
    private sealed class CatalogoObservado(ICatalogoSeleccionConsultaPreviaRepository inner, ConcurrentQueue<DatabaseOperationDiagnostics> captures) : ICatalogoSeleccionConsultaPreviaRepository
    {
        public async Task<IReadOnlyList<RegistroSeleccionConsultaPrevia>> ConsultarOpcionesCampoSeleccionAsync(long idPlantilla, string nombreCampo, string alias, CancellationToken cancellationToken)
        {
            try { return await inner.ConsultarOpcionesCampoSeleccionAsync(idPlantilla, nombreCampo, alias, cancellationToken); }
            catch (DatabaseOperationDiagnosticException error) { captures.Enqueue(error.Diagnostic);throw; }
        }
    }
    private sealed class ProveedorControlado(string raw) : DbException(raw) { public override int ErrorCode => 1146; }
    private sealed record Evento(IReadOnlyDictionary<string, object?> Fields, Exception? Exception);
    private sealed class RegistroLogs(bool fails) : ILoggerProvider
    {
        public ConcurrentQueue<Evento> Eventos { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName, fails);
        public void Dispose() { }
        private sealed class Logger(RegistroLogs owner, string category, bool fails) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => category.Contains("ConsultaPrevia", StringComparison.Ordinal) && logLevel >= LogLevel.Warning;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (!IsEnabled(logLevel)) return;
                if (fails) throw new InvalidOperationException("Fallo secundario controlado");
                if (state is IEnumerable<KeyValuePair<string, object?>> fields)
                    owner.Eventos.Enqueue(new(fields.ToDictionary(p => p.Key, p => p.Value), exception));
            }
        }
    }
}
