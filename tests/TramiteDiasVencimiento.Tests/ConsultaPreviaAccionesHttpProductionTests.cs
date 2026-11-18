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
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MiApp.Models.Models.Radicacion.ConsultaPrevia;
using MiApp.Models.Models.Radicacion.ResolucionDocumental;
using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Acciones;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Detalle;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Estructura;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Acciones;
using MiApp.Repository.Repositorio.Radicador.ResolucionDocumental;
using MiApp.Services.Service.Radicacion.ConsultaPrevia.Errors;
using MiApp.Services.Service.Seguridad.Autorizacion.Claims;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Matriz HTTP controlada: controller/DI/fachada/servicio reales en Production.
// JWT efímero y repositorio controlados; esta clase no se presenta como E2E de MySQL/login real.
public sealed class ConsultaPreviaAccionesHttpProductionTests
{
    public static IEnumerable<object[]> Fallos =>
        from accion in new[] { "anexar-expediente", "relacionar" }
        from causa in new[] { "timeout", "proveedor", "desconocida", "no_disponible" }
        from fallaLogger in new[] { false, true }
        from frontera in new[] { "repository_throw", "query_result" }
        select new object[] { accion, causa, fallaLogger, frontera };

    [Theory]
    [MemberData(nameof(Fallos))]
    public async Task Error_ConservaCausaSecundariosContratoSanitizacionYCorrelacionProduction(
        string accion, string tipoCausa, bool fallaLogger, string frontera)
    {
        const string secreto = "NO_PUBLICAR_SECRET_493";
        var texto = new string('x', 2000) + " password=" + secreto + " SELECT * FROM tabla_privada C:\\privado\\archivo.pdf usuario@privado.invalid";
        Exception? original = tipoCausa switch
        {
            "timeout" => new InvalidOperationException(texto, new TimeoutException(texto)),
            "proveedor" => new ProveedorControlado(texto),
            "desconocida" => new InvalidOperationException(texto),
            _ => null
        };
        var diagnostico = new DatabaseOperationDiagnostics();
        diagnostico.Capture("consulta-previa-accion-insertar-relacion", original);
        var rollback = new InvalidOperationException("rollback " + texto);
        var dispose = new InvalidOperationException("dispose " + texto);
        diagnostico.CaptureSecondary("consulta-previa-accion-rollback", rollback);
        diagnostico.CaptureSecondary("consulta-previa-accion-dispose-conexion", dispose);
        var repo = new Mock<IConsultaPreviaRadicadoActionRepository>();
        repo.Setup(r => r.GetRadicadoAsync(It.IsAny<string>(), "DA", It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DatabaseOperationDiagnosticException(diagnostico));
        Mock<IDapperCrudEngine>? motor = null;
        Mock<IResolucionDocumentoRadicacionRepository>? resolvedor = null;
        if (frontera == "query_result")
        {
            var resultado = new QueryResult<ConsultaPreviaRadicadoRelacionRadicadoModel> { Success = false, ErrorMessage = texto, Message = texto };
            typeof(QueryResult<ConsultaPreviaRadicadoRelacionRadicadoModel>).GetProperty("Cause", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(resultado, original);
            motor = new Mock<IDapperCrudEngine>();
            motor.Setup(x => x.GetAllAsync<ConsultaPreviaRadicadoRelacionRadicadoModel>(It.IsAny<QueryOptions>())).ReturnsAsync(resultado);
            resolvedor = new Mock<IResolucionDocumentoRadicacionRepository>();
            resolvedor.Setup(x => x.ConsultarIdentidadDocumentoRadicacionAsync("PRUEBA-ORIGEN", "DA", It.IsAny<DatabaseOperationDiagnostics>(), null, null, null, null, false, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ResultadoResolucionDocumental<IdentidadDocumentalRadicacion> { Valor = new() { IdPlantilla = 67, IdDocumento = 137, Consecutivo = "PRUEBA-ORIGEN", Tabla = "RAD_ENTRANTE" } });
        }
        var factory = new ConsultaPreviaRadicadoErrorResponseFactory();
        var logs = new RegistroLogs(fallaLogger);
        var capturas = new ConcurrentQueue<DatabaseOperationDiagnosticException>();
        var clave = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        var correlacion = "493:" + accion + ":" + tipoCausa + ":" + fallaLogger + ":" + frontera;
        await using var app = CrearAplicacion(repo, factory, logs, capturas, clave, correlacion, motor?.Object, resolvedor?.Object);
        Assert.True(app.Environment.IsProduction());await app.StartAsync();
        using var http = app.GetTestClient();Autorizar(http, clave, permiso: true);
        var respuesta = await http.PostAsJsonAsync("/api/radicacion/consulta-previa/" + accion,
            new { RadicadoOrigen = "PRUEBA-ORIGEN", RadicadoDestino = "PRUEBA-DESTINO", Modo = "agrega", TipoRelacion = "relacionado", Confirmar = true });
        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        var json = await respuesta.Content.ReadAsStringAsync();using var doc = JsonDocument.Parse(json);var raiz = doc.RootElement;
        var codigo = ConsultaPreviaRadicadoErrorCatalog.RelacionRepositoryError;
        var descriptor = ConsultaPreviaRadicadoErrorCatalog.Get(codigo);
        Assert.False(raiz.GetProperty("success").GetBoolean());Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
        Assert.Equal(codigo, raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(descriptor.UserMessage, raiz.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        Assert.Equal(descriptor.TechnicalMessage + " | code=" + codigo + " | requestId=" + correlacion, raiz.GetProperty("message").GetString());
        var meta = raiz.GetProperty("meta");var tecnico = meta.GetProperty("Metadata");
        var etapa = frontera == "query_result" ? "lookup" : "persistence";
        Assert.Equal(correlacion, meta.GetProperty("RequestId").GetString());Assert.Equal(etapa, tecnico.GetProperty("Stage").GetString());
        Assert.Equal("consulta-previa." + accion, tecnico.GetProperty("Operation").GetString());
        Assert.Equal(tipoCausa switch { "timeout" => "DOCUMENTAL_CONSULTA_TIMEOUT", "proveedor" => "DB_1452", "desconocida" => "DOCUMENTAL_CAUSA_NO_CLASIFICADA", _ => "DOCUMENTAL_CAUSA_NO_DISPONIBLE" }, tecnico.GetProperty("TechnicalCode").GetString());
        Assert.False(string.IsNullOrWhiteSpace(tecnico.GetProperty("TechnicalDetail").GetString()));
        if (etapa == "persistence") Assert.Contains("escritura", tecnico.GetProperty("TechnicalDetail").GetString());
        foreach (var sensible in new[] { secreto, "tabla_privada", "privado.invalid", "archivo.pdf", "password", "SELECT", new string('x', 200) }) Assert.DoesNotContain(sensible, json);
        var captura = Assert.Single(capturas);Assert.Same(original, captura.Diagnostic.Cause);
        if (frontera == "repository_throw")
        {
            Assert.Same(diagnostico, captura.Diagnostic);
            Assert.Same(rollback, captura.Diagnostic.Secondary[0].Cause);Assert.Same(dispose, captura.Diagnostic.Secondary[1].Cause);
        }
        else Assert.Equal("consulta-previa-accion-proyeccion", captura.Diagnostic.Operation);
        if (fallaLogger) Assert.Contains(captura.Diagnostic.Secondary, s => s.Operation == "consulta-previa-accion-logging");
        else
        {
            var evento = Assert.Single(logs.Eventos);Assert.Null(evento.Exception);
            Assert.Equal(correlacion, evento.Fields["RequestId"]);Assert.Equal(etapa, evento.Fields["Stage"]);
            Assert.Equal("consulta-previa." + accion, evento.Fields["Operation"]);Assert.Equal(codigo, evento.Fields["ErrorCode"]);
            Assert.Equal(descriptor.MetaStatus, evento.Fields["MetaStatus"]);Assert.Equal(5L, evento.Fields["UsuarioId"]);
            Assert.True(Convert.ToInt64(evento.Fields["DurationMs"]) >= 0);
            Assert.DoesNotContain(secreto, JsonSerializer.Serialize(evento.Fields));
        }
    }

    [Theory]
    [InlineData("anexar-expediente", false, 401)]
    [InlineData("relacionar", false, 401)]
    [InlineData("anexar-expediente", true, 403)]
    [InlineData("relacionar", true, 403)]
    public async Task FaltaTokenOPermiso_ConservaHttpSinLlamarRepositorio(string accion, bool autenticado, int esperado)
    {
        var repo = new Mock<IConsultaPreviaRadicadoActionRepository>(MockBehavior.Strict);
        var factory = new ConsultaPreviaRadicadoErrorResponseFactory();var logs = new RegistroLogs(false);
        var clave = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        await using var app = CrearAplicacion(repo, factory, logs, new(), clave, "493:permissions");await app.StartAsync();
        using var http = app.GetTestClient();if (autenticado) Autorizar(http, clave, permiso: false);
        var respuesta = await http.PostAsJsonAsync("/api/radicacion/consulta-previa/" + accion,
            new { RadicadoOrigen = "PRUEBA-ORIGEN", RadicadoDestino = "PRUEBA-DESTINO", Modo = "agrega", TipoRelacion = "relacionado", Confirmar = true });
        Assert.Equal(esperado, (int)respuesta.StatusCode);repo.VerifyNoOtherCalls();
        if (autenticado)
        {
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
            Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.RelacionForbidden, json.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
            Assert.Equal("validation", json.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("Stage").GetString());
        }
    }

    [Theory]
    [InlineData("anexar-expediente", false)]
    [InlineData("relacionar", false)]
    [InlineData("anexar-expediente", true)]
    [InlineData("relacionar", true)]
    public async Task ExcepcionDeFrontera_AntesDeActor_ConservaContratoYSaneaCorrelacion(string accion, bool correlacionInsegura)
    {
        const string secreto = "NO_PUBLICAR_FRONTERA_493";
        var causa = new ProveedorControlado("password=" + secreto + " SELECT * FROM privada C:\\privado\\x.pdf");
        var repo = new Mock<IConsultaPreviaRadicadoActionRepository>(MockBehavior.Strict);
        var factory = new ConsultaPreviaRadicadoErrorResponseFactory();var logs = new RegistroLogs(false);
        var capturas = new ConcurrentQueue<DatabaseOperationDiagnosticException>();var clave = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        var correlacion = correlacionInsegura ? "password=" + secreto + " /ruta/privada" : "493:controller:" + accion;
        await using var app = CrearAplicacion(repo, factory, logs, capturas, clave, correlacion, falloClaims: causa);await app.StartAsync();
        using var http = app.GetTestClient();Autorizar(http, clave, permiso: true);
        var respuesta = await http.PostAsJsonAsync("/api/radicacion/consulta-previa/" + accion,
            new { RadicadoOrigen = "PRUEBA-ORIGEN", RadicadoDestino = "PRUEBA-DESTINO", Modo = "agrega", TipoRelacion = "relacionado", Confirmar = true });
        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        var raw = await respuesta.Content.ReadAsStringAsync();using var json = JsonDocument.Parse(raw);var raiz = json.RootElement;
        var descriptor = ConsultaPreviaRadicadoErrorCatalog.Get(ConsultaPreviaRadicadoErrorCatalog.RelacionUnexpected);
        var requestId = raiz.GetProperty("meta").GetProperty("RequestId").GetString()!;
        Assert.Matches("^[A-Za-z0-9:._-]{1,128}$", requestId);if (!correlacionInsegura) Assert.Equal(correlacion, requestId);
        Assert.Equal(descriptor.Code, raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(descriptor.UserMessage, raiz.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        Assert.Equal(descriptor.TechnicalMessage + " | code=" + descriptor.Code + " | requestId=" + requestId, raiz.GetProperty("message").GetString());
        Assert.DoesNotContain(secreto, raw);Assert.DoesNotContain("SELECT", raw);Assert.DoesNotContain("x.pdf", raw);
        Assert.Same(causa, Assert.Single(capturas).Diagnostic.Cause);
        var evento = Assert.Single(logs.Eventos);Assert.Equal(requestId, evento.Fields["RequestId"]);Assert.Null(evento.Fields["UsuarioId"]);Assert.Null(evento.Exception);
        repo.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("anexar-expediente")]
    [InlineData("relacionar")]
    public async Task DestinoQueExcedeCapacidadDelResolvedor_Conserva400SinAccederALaBase(string accion)
    {
        var repo = new Mock<IConsultaPreviaRadicadoActionRepository>(MockBehavior.Strict);
        var factory = new ConsultaPreviaRadicadoErrorResponseFactory();
        var service = new ConsultaPreviaRadicadoActionService(Mock.Of<IConsultaPreviaRadicadoDetalleService>(), Mock.Of<IConsultaPreviaRadicadoEstructuraService>(), factory, repo.Object);
        string? codigo;
        if (accion == "anexar-expediente")
        {
            var respuesta = await service.AnexarExpedienteAsync(new ConsultaPreviaRadicadoAnexarExpedienteRequestDto { RadicadoOrigen = "ORIGEN", RadicadoDestino = new string('D', 121), Modo = "agrega", Confirmar = true }, "DA", 5, [DocuArchiRAClaims.RadicadoEditar], "493:long", default);
            codigo = respuesta.errors.OfType<AppError>().Single().Code;
        }
        else
        {
            var respuesta = await service.RelacionarAsync(new ConsultaPreviaRadicadoRelacionRequestDto { RadicadoOrigen = "ORIGEN", RadicadoDestino = new string('D', 121), Modo = "agrega", TipoRelacion = "relacionado", Confirmar = true }, "DA", 5, [DocuArchiRAClaims.RadicadoEditar], "493:long", default);
            codigo = respuesta.errors.OfType<AppError>().Single().Code;
        }
        Assert.Equal(ConsultaPreviaRadicadoErrorCatalog.RelacionDestinoInvalido, codigo);
        Assert.Equal(400, ConsultaPreviaRadicadoErrorResponseFactory.ResolveHttpStatus(codigo));repo.VerifyNoOtherCalls();
    }

    private static WebApplication CrearAplicacion(Mock<IConsultaPreviaRadicadoActionRepository> repo,
        ConsultaPreviaRadicadoErrorResponseFactory factory, RegistroLogs logs,
        ConcurrentQueue<DatabaseOperationDiagnosticException> capturas, SymmetricSecurityKey clave, string correlacion,
        IDapperCrudEngine? motor = null, IResolucionDocumentoRadicacionRepository? resolvedor = null, Exception? falloClaims = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
        builder.WebHost.UseTestServer();builder.Logging.ClearProviders();builder.Logging.AddProvider(logs);
        builder.Services.AddControllers(options => options.Filters.Add(new CapturarRespuesta(factory, capturas)))
            .ConfigureApplicationPartManager(parts => { parts.FeatureProviders.Clear();parts.FeatureProviders.Add(new SoloConsultaPrevia()); })
            .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new()
        {
            ValidateIssuerSigningKey = true, IssuerSigningKey = clave, ValidateIssuer = true, ValidIssuer = "scrum493-controlado",
            ValidateAudience = true, ValidAudience = "scrum493-controlado", ValidateLifetime = true, ClockSkew = TimeSpan.Zero
        });
        builder.Services.AddAuthorization();builder.Services.AddConsultaPreviaRadicado(new ConfigurationBuilder().Build());
        ConsultaPreviaDependenciasPrueba.Registrar(builder.Services);
        builder.Services.AddSingleton(motor ?? Mock.Of<IDapperCrudEngine>());
        builder.Services.AddSingleton(Mock.Of<IDbConnectionFactory>());
        if (resolvedor is not null) builder.Services.AddSingleton(resolvedor);
        if (motor is null) builder.Services.AddSingleton(repo.Object);
        builder.Services.AddSingleton(factory);
        var claims = new Mock<IClaimValidationService>();
        claims.Setup(c => c.ValidateClaim<string>("defaulalias")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "DA" });
        claims.Setup(c => c.ValidateClaim<string>("usuarioid")).Returns(new ClaimValidationResult<string> { Success = true, ClaimValue = "5" });
        if (falloClaims is not null) claims.Setup(c => c.ValidateClaim<string>("defaulalias")).Throws(falloClaims);
        builder.Services.AddSingleton(claims.Object);
        var app = builder.Build();app.Use(async (context, next) => { context.TraceIdentifier = correlacion;await next(); });
        app.UseAuthentication();app.UseAuthorization();app.MapControllers();return app;
    }

    private static void Autorizar(HttpClient http, SymmetricSecurityKey clave, bool permiso)
    {
        var claims = new List<Claim> { new("usuarioid", "5"), new("defaulalias", "DA") };
        if (permiso) claims.Add(new("perm", DocuArchiRAClaims.RadicadoEditar));
        var token = new JwtSecurityToken("scrum493-controlado", "scrum493-controlado", claims, expires: DateTime.UtcNow.AddMinutes(3),
            signingCredentials: new SigningCredentials(clave, SecurityAlgorithms.HmacSha256));
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
    }
    private sealed class SoloConsultaPrevia : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature) => feature.Controllers.Add(typeof(ConsultaPreviaRadicadoController).GetTypeInfo());
    }
    private sealed class CapturarRespuesta(ConsultaPreviaRadicadoErrorResponseFactory factory,
        ConcurrentQueue<DatabaseOperationDiagnosticException> capturas) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var resultado = await next();
            if (resultado.Result is ObjectResult { Value: { } respuesta } && factory.ObtenerDiagnosticoAccionConsultaPrevia(respuesta) is { } causa)
                capturas.Enqueue(causa);
        }
    }
    private sealed class ProveedorControlado(string texto) : DbException(texto) { public override int ErrorCode => 1452; }
    private sealed record Evento(IReadOnlyDictionary<string, object?> Fields, Exception? Exception);
    private sealed class RegistroLogs(bool falla) : ILoggerProvider
    {
        public ConcurrentQueue<Evento> Eventos { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName, falla);
        public void Dispose() { }
        private sealed class Logger(RegistroLogs owner, string category, bool falla) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => category.Contains("ConsultaPrevia", StringComparison.Ordinal) && logLevel >= LogLevel.Warning;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (!IsEnabled(logLevel)) return;if (falla) throw new InvalidOperationException("LOGGER_SECUNDARIO_493");
                if (state is IEnumerable<KeyValuePair<string, object?>> fields) owner.Eventos.Enqueue(new(fields.ToDictionary(p => p.Key, p => p.Value), exception));
            }
        }
    }
}
