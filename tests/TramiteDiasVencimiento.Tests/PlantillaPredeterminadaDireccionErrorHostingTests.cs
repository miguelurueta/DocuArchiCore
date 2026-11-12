using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using DocuArchi.Api.Controllers.Radicacion.PlantillaRadicado;
using DocuArchi.Api.Controllers.Radicacion.Tramite;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using DocuArchi.Api.Infrastructure.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Models.Models.Radicacion.Tramite;
using MiApp.Models.Models.Radicacion.TipoTramite;
using MiApp.DTOs.DTOs.General;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.PlantillaRadicado;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Usuario;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Frontera HTTP real + servicios/selector productivos. El motor y otras lecturas son dobles; no es E2E.
public sealed class PlantillaPredeterminadaDireccionErrorHostingTests
{
    public static IEnumerable<object[]> Rutas => new[]
    {
        ("GET", "/api/PlantillaRadicado/plantilla-default", "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND"),
        ("GET", "/api/PlantillaRadicado/listaPlantilla", "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND"),
        ("POST", "/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado", "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND"),
        ("POST", "/api/radicacion/registrar-entrante", "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND"),
        ("GET", "/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=302&fechaBase=2026-11-01", "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND"),
        ("GET", "/api/radicacion/pendientes/estado-activo", "RADICACION_ACTIVO_VALIDATION"),
        ("GET", "/api/radicacion/pendientes/contador", "RADICACION_CONTADOR_VALIDATION"),
        ("GET", "/api/tramite/tramites/apListaRadicadosPendientes", "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND"),
        ("POST", "/api/tramite/tramites/apListaRadicadosPendientes", "PLANTILLA_RADICACION_DEFAULT_NOT_FOUND"),
        ("POST", "/api/radicacion/pendientes/99/enviar-pendiente", "RADICACION_ENVIAR_PENDIENTE_VALIDATION"),
        ("POST", "/api/radicacion/pendientes/99/tomar", "RADICACION_TOMAR_PENDIENTE_VALIDATION")
    }.Select(r => new object[] { r.Item1, r.Item2, r.Item3 });

    public static IEnumerable<object[]> RutasYFallos => Rutas.SelectMany(r =>
        new[] { "sin-activa", "timeout", "desconocido", "sin-excepcion", "resultado-numerico" }
            .Select(caso => r.Concat(new object[] { caso }).ToArray()));

    [Theory]
    [MemberData(nameof(RutasYFallos))]
    public async Task OnceParesPropaganFalloSinExitoVacioYConLogSeguro(string verbo, string ruta, string codigo, string caso)
    {
        await using var host = await HostSeleccionPlantilla.CrearAsync(caso);
        using var respuesta = await host.EnviarAsync(verbo, ruta);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var texto = await respuesta.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(texto);
        var raiz = json.RootElement;
        Assert.False(raiz.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
        Assert.Equal(codigo, raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(raiz.GetProperty("errors")[0].GetProperty("UserMessage").GetString()));
        Assert.DoesNotContain("requestId=", raiz.GetProperty("message").GetString());
        Assert.DoesNotContain("Code=", raiz.GetProperty("message").GetString());
        var meta = raiz.GetProperty("meta");
        var datos = meta.GetProperty("Metadata");
        Assert.Equal("lookup", datos.GetProperty("Stage").GetString());
        Assert.Equal("read-da-template", datos.GetProperty("Operation").GetString());
        Assert.Equal(caso switch { "sin-activa" => "PLANTILLA_SIN_ACTIVA", "timeout" => "PLANTILLA_CONSULTA_TIMEOUT",
            "resultado-numerico" => "RESULTADO_731", _ => "PLANTILLA_CONSULTA_SIN_CAUSA_TECNICA" }, datos.GetProperty("TechnicalCode").GetString());
        Assert.False(string.IsNullOrWhiteSpace(datos.GetProperty("TechnicalDetail").GetString()));
        Assert.Equal(host.RequestId, meta.GetProperty("RequestId").GetString());
        Assert.Equal(host.RequestId, respuesta.Headers.GetValues("X-Correlation-ID").Single());
        var evento = Assert.Single(host.Logs.Eventos);
        Assert.Equal(host.RequestId, evento.Datos["RequestId"]);
        Assert.Equal(codigo, evento.Datos["ErrorCode"]);
        Assert.Equal("lookup", evento.Datos["Stage"]);
        Assert.Equal("read-da-template", evento.Datos["Operation"]);
        Assert.Equal(10, evento.Datos["UsuarioId"]);
        Assert.True(Convert.ToInt64(evento.Datos["DurationMs"]) >= 0);
        Assert.NotNull(evento.Datos["MetaStatus"]);
        Assert.Null(evento.Causa);
        ComprobarSinDatosSensibles(texto + JsonSerializer.Serialize(evento.Datos));
        Assert.DoesNotContain("IdEstadoRadicado", evento.Datos.Keys);
        Assert.Single(host.Diagnosticos);
        var diagnostico = host.Diagnosticos.Single();
        if (caso is "timeout" or "desconocido") Assert.Same(host.CausaInyectada, diagnostico.Cause);
        if (caso is "sin-excepcion" or "resultado-numerico") { Assert.True(diagnostico.Failed); Assert.Null(diagnostico.Cause); }
        host.ConservarEvidencia(verbo, ruta, caso, respuesta, texto);
    }

    [Theory]
    [MemberData(nameof(Rutas))]
    public async Task SinJwtConservaAutorizacionYNoLlamaSelector(string verbo, string ruta, string _)
    {
        await using var host = await HostSeleccionPlantilla.CrearAsync("sin-activa");
        using var respuesta = await host.EnviarAsync(verbo, ruta, token: false);
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Empty(host.Diagnosticos);
        Assert.Empty(host.Logs.Eventos);
        host.ConservarEvidencia(verbo, ruta, "sin-jwt", respuesta, await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task FalloDeLoggingNoReemplazaElRechazoPrimario()
    {
        await using var host = await HostSeleccionPlantilla.CrearAsync("timeout", fallaLog: true);
        using var respuesta = await host.EnviarAsync("GET", "/api/PlantillaRadicado/plantilla-default");
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var texto = await respuesta.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(texto);
        var meta = json.RootElement.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("PLANTILLA_CONSULTA_TIMEOUT", meta.GetProperty("TechnicalCode").GetString());
        Assert.Equal("PLANTILLA_DIAGNOSTICO_LOG_FALLO", meta.GetProperty("DiagnosticLoggingFailure").GetProperty("TechnicalCode").GetString());
        Assert.Equal("PLANTILLA_RADICACION_DEFAULT_NOT_FOUND", json.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString());
        ComprobarSinDatosSensibles(texto);
        host.ConservarEvidencia("GET", "/api/PlantillaRadicado/plantilla-default", "log-fallido", respuesta, texto);
    }

    [Theory]
    [InlineData("POST", "/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado", true)]
    [InlineData("GET", "/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=302", false)]
    [InlineData("GET", "/api/tramite/tramites/apListaRadicadosPendientes", false)]
    [InlineData("POST", "/api/tramite/tramites/apListaRadicadosPendientes", false)]
    public async Task ConfiguracionValidaConservaAusenciaLegitima(string verbo, string ruta, bool listaVacia)
    {
        await using var host = await HostSeleccionPlantilla.CrearAsync("valida-vacia");
        using var respuesta = await host.EnviarAsync(verbo, ruta);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var raiz = json.RootElement;
        Assert.True(raiz.GetProperty("success").GetBoolean());
        if (listaVacia) Assert.Equal(0, raiz.GetProperty("data").GetArrayLength());
        else Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
        Assert.Empty(host.Logs.Eventos);
        Assert.Single(host.Diagnosticos);
        Assert.False(host.Diagnosticos.Single().Failed);
        host.ConservarEvidencia(verbo, ruta, "vacio-valido", respuesta, await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task RevalidacionDelAltaConRollbackFallidoConservaPrimariaYSecundariaEnHttp()
    {
        await using var host = await HostSeleccionPlantilla.CrearAsync("rollback");
        using var respuesta = await host.EnviarAsync("POST", "/api/radicacion/registrar-entrante");
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var texto = await respuesta.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(texto);
        var meta = json.RootElement.GetProperty("meta");
        Assert.Equal(host.RequestId, meta.GetProperty("RequestId").GetString());
        var datos = meta.GetProperty("Metadata");
        Assert.Equal("revalidate-da-template", datos.GetProperty("Operation").GetString());
        Assert.Equal("PLANTILLA_CONSULTA_TIMEOUT", datos.GetProperty("TechnicalCode").GetString());
        Assert.Equal("rollback-radicacion", datos.GetProperty("SecondaryErrors")[0].GetProperty("Operation").GetString());
        Assert.Equal("PLANTILLA_FALLO_SECUNDARIO", datos.GetProperty("SecondaryErrors")[0].GetProperty("TechnicalCode").GetString());
        var diagnostico = Assert.Single(host.Diagnosticos.Where(d => d.Failed));
        Assert.Same(host.CausaInyectada, diagnostico.Cause);
        Assert.Single(diagnostico.Secondary);
        var evento = Assert.Single(host.Logs.Eventos.Where(e => e.Datos.GetValueOrDefault("Operation") as string == "revalidate-da-template"));
        Assert.Equal(host.RequestId, evento.Datos["RequestId"]);
        Assert.Equal("validation", evento.Datos["Stage"]);
        foreach (var log in host.Logs.Eventos) ComprobarSinDatosSensibles(texto + JsonSerializer.Serialize(log.Datos));
        host.ConservarEvidencia("POST", "/api/radicacion/registrar-entrante", "rollback-fallido", respuesta, texto);
    }

    internal static void ComprobarSinDatosSensibles(string texto)
    {
        foreach (var prohibido in new[] { "PRIVATE_SENTINEL", "secret-token", "secret-password", "private_table", "C:\\private", "SELECT ", "System.TimeoutException" })
            Assert.DoesNotContain(prohibido, texto, StringComparison.OrdinalIgnoreCase);
    }
}

internal sealed class HostSeleccionPlantilla : IAsyncDisposable
{
    private static readonly byte[] ClavePrueba = RandomNumberGenerator.GetBytes(64);
    private readonly WebApplication _app;
    private readonly HttpClient _cliente;
    public string RequestId { get; } = "scrum496-" + Guid.NewGuid().ToString("N");
    public CapturaSeleccionPlantilla Logs { get; }
    public ConcurrentBag<DatabaseOperationDiagnostics> Diagnosticos { get; private set; } = [];
    public Exception? CausaInyectada { get; private set; }

    private HostSeleccionPlantilla(WebApplication app, HttpClient cliente, CapturaSeleccionPlantilla logs)
        => (_app, _cliente, Logs) = (app, cliente, logs);

    public static async Task<HostSeleccionPlantilla> CrearAsync(string caso, bool fallaLog = false)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        var logs = new CapturaSeleccionPlantilla(fallaLog);
        builder.Logging.ClearProviders();
        builder.Logging.AddProvider(logs);
        builder.Services.AddControllers().AddApplicationPart(typeof(PlantillaRadicacionController).Assembly)
            .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
        {
            o.MapInboundClaims = false;
            o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidIssuer = "scrum496-test",
                ValidateAudience = true, ValidAudience = "scrum496-test", ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(ClavePrueba), ValidateLifetime = true };
        });
        builder.Services.AddAuthorization();
        builder.Services.AddRadicacionCore(builder.Configuration);
        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
        builder.Services.AddScoped<IClaimValidationService, ClaimValidationService>();
        var diagnosticos = new ConcurrentBag<DatabaseOperationDiagnostics>();
        const string privado = "PRIVATE_SENTINEL secret-password SELECT password FROM private_table C:\\private\\secret.txt secret-token";
        Exception? causa = caso is "timeout" or "rollback" ? new TimeoutException(privado + new string('x', 2000) + privado)
            : caso == "desconocido" ? new InvalidOperationException(privado + new string('x', 2000) + privado) : null;
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        var llamada = motor.Setup(m => m.GetAllAsync<SystemPlantillaRadicado>(It.IsAny<QueryOptions>()));
        if (causa is not null && caso != "rollback") llamada.ThrowsAsync(causa);
        else llamada.ReturnsAsync(new QueryResult<SystemPlantillaRadicado> { Success = caso is "sin-activa" or "valida-vacia" or "rollback",
            Data = caso is "valida-vacia" or "rollback" ? [new SystemPlantillaRadicado { id_Plantilla = 100,
                Nombre_Plantilla_Radicado = "ra_plantilla_100", Tipo_Plantilla = "RADICACION ENTRANTE", Estado_Plantilla = 1, util_default_radicado = 1 }] : [],
            ErrorCode = caso == "resultado-numerico" ? 731 : 0, Message = privado, ErrorMessage = privado });
        var selectorReal = new SystemPlantillaRadicadoR(motor.Object);
        var selector = new Mock<ISystemPlantillaRadicadoR>(MockBehavior.Strict);
        selector.Setup(s => s.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante, It.IsAny<DatabaseOperationDiagnostics>()))
            .Returns((string alias, DireccionPlantillaRadicacion direccion, DatabaseOperationDiagnostics diagnostico) =>
            { diagnosticos.Add(diagnostico); return selectorReal.ConsultarPlantillaPredeterminadaPorDireccionAsync(alias, direccion, diagnostico); });
        builder.Services.AddSingleton(selector.Object);
        var remitente = new Mock<IRemitDestInternoR>(MockBehavior.Strict);
        var actor = new AppResponses<RemitDestInterno> { success = true, data = RegistrarRadicacionEntranteServiceTests.ActorSeleccionPlantilla() };
        remitente.Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA")).ReturnsAsync(actor);
        remitente.Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA", It.IsAny<DatabaseOperationDiagnostics>())).ReturnsAsync(actor);
        builder.Services.AddSingleton(remitente.Object);
        if (caso == "valida-vacia")
        {
            var tokens = new Mock<ISolicitaAutoCompleteTokenRadicadoRepository>(MockBehavior.Strict);
            tokens.Setup(t => t.SolicitaAutoCompleteTokenRadicadoRepositoryAsync(It.IsAny<ParameterAutoComplete>(), "ra_plantilla_100", "DA"))
                .ReturnsAsync(new AppResponses<List<rowTomSelect>> { success = true, message = "Sin resultados", data = [] });
            builder.Services.AddSingleton(tokens.Object);
            var dias = new Mock<ITotalDiasVencimientoTramiteRepository>(MockBehavior.Strict);
            dias.Setup(d => d.SolicitaTotalDiasVencimientoTramite(100, 302, "DA"))
                .ReturnsAsync(new AppResponses<int> { success = true, data = 0,
                    meta = new AppMeta { Metadata = new Dictionary<string, object?> { ["TramitePertenecePlantilla"] = true } } });
            builder.Services.AddSingleton(dias.Object);
            var pendientes = new Mock<IListaRadicadosPendientesRepository>(MockBehavior.Strict);
            pendientes.Setup(r => r.SolicitaListaRadicadosPendientes(100, 55, "DA", It.IsAny<int?>(), It.IsAny<int?>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new AppResponses<List<ListaRadicadosPendientesRow>> { success = true, data = [] });
            pendientes.Setup(r => r.CuentaListaRadicadosPendientes(100, 55, "DA", It.IsAny<string>()))
                .ReturnsAsync(new AppResponses<int> { success = true, data = 0 });
            builder.Services.AddSingleton(pendientes.Object);
        }
        var tipos = new (Type Contrato, Type Implementacion)[]
        {
            (typeof(IPlantillaRadicacionDefaultService), typeof(PlantillaRadicacionDefaultService)),
            (typeof(IPlantillaRadicacionL), typeof(PlantillaRadicacionL)),
            (typeof(ISolicitaAutoCompleteTokenRadicadoService), typeof(SolicitaAutoCompleteTokenRadicadoService)),
            (typeof(IFechaLimiteRespuestaService), typeof(FechaLimiteRespuestaService)),
            (typeof(IRadicacionPendienteEstadoActivoService), typeof(RadicacionPendienteEstadoActivoService)),
            (typeof(IRadicacionPendientesContadorService), typeof(RadicacionPendientesContadorService)),
            (typeof(IListaRadicadosPendientesService), typeof(ListaRadicadosPendientesService)),
            (typeof(IEnviarRadicadoPendienteService), typeof(EnviarRadicadoPendienteService)),
            (typeof(ITomarRadicadoPendienteService), typeof(TomarRadicadoPendienteService))
        };
        foreach (var tipo in tipos)
        {
            RegistrarDependenciasDobles(builder.Services, tipo.Implementacion);
            builder.Services.AddScoped(tipo.Contrato, tipo.Implementacion);
        }
        builder.Services.AddScoped<IRegistrarRadicacionEntranteService>(p =>
            RegistrarRadicacionEntranteServiceTests.CrearAltaParaSeleccionPlantilla(p, selector.Object, caso, causa, diagnosticos));
        foreach (var controlador in new[] { typeof(PlantillaRadicacionController), typeof(TramiteController), typeof(RadicacionController), typeof(RadicacionPendientesController) })
            RegistrarDependenciasDobles(builder.Services, controlador);
        var app = builder.Build();
        app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
        await app.StartAsync().WaitAsync(TimeSpan.FromSeconds(20));
        Assert.True(app.Environment.IsProduction());
        var direccion = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        var host = new HostSeleccionPlantilla(app, new HttpClient { BaseAddress = new Uri(direccion), Timeout = TimeSpan.FromSeconds(15) }, logs) { CausaInyectada = causa };
        host.Diagnosticos = diagnosticos;
        return host;
    }

    private static void RegistrarDependenciasDobles(IServiceCollection services, Type tipo)
    {
        foreach (var parametro in tipo.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First().GetParameters())
        {
            var contrato = parametro.ParameterType;
            if (!contrato.IsInterface || services.Any(d => d.ServiceType == contrato)
                || contrato.IsGenericType && contrato.GetGenericTypeDefinition() == typeof(ILogger<>)) continue;
            var doble = (Mock)Activator.CreateInstance(typeof(Mock<>).MakeGenericType(contrato))!;
            services.AddSingleton(contrato, doble.Object);
        }
    }

    public async Task<HttpResponseMessage> EnviarAsync(string verbo, string ruta, bool token = true)
    {
        using var request = new HttpRequestMessage(new HttpMethod(verbo), ruta);
        request.Headers.Add("X-Correlation-ID", RequestId);
        if (token)
        {
            var jwt = new JwtSecurityToken("scrum496-test", "scrum496-test", new[] { new Claim("usuarioid", "10"),
                new Claim("defaulalias", "DA"), new Claim("defaulaliaswf", "WF"), new Claim("login", "scrum496-synthetic") },
                expires: DateTime.UtcNow.AddMinutes(5), signingCredentials: new SigningCredentials(new SymmetricSecurityKey(ClavePrueba), SecurityAlgorithms.HmacSha256));
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(jwt));
        }
        if (verbo == "POST") request.Content = ruta.Contains("registrar-entrante")
            ? JsonContent.Create(RegistrarRadicacionEntranteServiceTests.SolicitudSeleccionPlantilla(), options: new JsonSerializerOptions { PropertyNamingPolicy = null })
            : ruta.Contains("apListaRadicadosPendientes") ? JsonContent.Create(new { Page = 1, PageSize = 0 })
            : JsonContent.Create(new { TextoBuscado = "SCRUM496" });
        var response = await _cliente.SendAsync(request);
        return response;
    }

    public async ValueTask DisposeAsync() { _cliente.Dispose(); await _app.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(20)); }

    public void ConservarEvidencia(string verbo, string ruta, string caso, HttpResponseMessage respuesta, string cuerpo)
    {
        var directorio = Environment.GetEnvironmentVariable("SCRUM496_HTTP_EVIDENCE_DIR");
        if (string.IsNullOrWhiteSpace(directorio)) return;
        PlantillaPredeterminadaDireccionErrorHostingTests.ComprobarSinDatosSensibles(cuerpo);
        JsonElement? body = string.IsNullOrWhiteSpace(cuerpo) ? null : JsonSerializer.Deserialize<JsonElement>(cuerpo);
        var evidencia = new { issueKey = "SCRUM-496", executedAtUtc = DateTime.UtcNow, environment = "Production",
            transport = "http-kestrel", scope = "http_integration_data_dependencies_doubled", result = "passed",
            method = verbo, route = ruta, scenario = caso, profile = "synthetic-jwt-framework-validation", httpStatus = (int)respuesta.StatusCode,
            responseCorrelationId = respuesta.Headers.TryGetValues("X-Correlation-ID", out var ids) ? ids.Single() : null,
            body, logs = Logs.Eventos.Select(e => e.Datos).ToArray(),
            knownCausePreservedInMemory = CausaInyectada is not null && Diagnosticos.Any(d => ReferenceEquals(d.Cause, CausaInyectada)),
            databaseEffects = "No business DB opened; data dependencies are doubles." };
        Directory.CreateDirectory(directorio);
        var clave = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(verbo + ruta + caso))).ToLowerInvariant()[..16];
        File.WriteAllText(Path.Combine(directorio, clave + ".json"), JsonSerializer.Serialize(evidencia, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
    }
}

internal sealed class CapturaSeleccionPlantilla(bool fallar) : ILoggerProvider
{
    private readonly bool _fallar = fallar;
    public ConcurrentQueue<(Dictionary<string, object?> Datos, Exception? Causa)> Eventos { get; } = [];
    public ILogger CreateLogger(string categoryName) => new Capturador(this, categoryName);
    public void Dispose() { }
    private sealed class Capturador(CapturaSeleccionPlantilla propietario, string categoria) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => categoria == typeof(FiltroDiagnosticoSeleccionPlantilla).FullName
            || categoria.StartsWith("MiApp.Services.Service.Radicacion", StringComparison.Ordinal)
            || categoria.StartsWith("DocuArchi.Api.Controllers.Radicacion", StringComparison.Ordinal);
        public void Log<TState>(LogLevel nivel, EventId id, TState estado, Exception? excepcion, Func<TState, Exception?, string> formato)
        {
            if (!IsEnabled(nivel)) return;
            if (propietario._fallar) throw new InvalidOperationException("PRIVATE_SENTINEL secret-password");
            propietario.Eventos.Enqueue((((IEnumerable<KeyValuePair<string, object?>>)estado!).ToDictionary(p => p.Key, p => p.Value), excepcion));
        }
    }
}

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    internal static RemitDestInterno ActorSeleccionPlantilla() => BuildRemitDestInterno(55);
    internal static RegistrarRadicacionEntranteRequestDto SolicitudSeleccionPlantilla() => BuildRequest();
    internal static RegistrarRadicacionEntranteService CrearAltaParaSeleccionPlantilla(IServiceProvider provider, ISystemPlantillaRadicadoR selector,
        string caso, Exception? causa, ConcurrentBag<DatabaseOperationDiagnostics> diagnosticos)
    {
        var fx = BuildFixture();
        fx.PlantillaRepo.Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", DireccionPlantillaRadicacion.Entrante, It.IsAny<DatabaseOperationDiagnostics>()))
            .Returns((string alias, DireccionPlantillaRadicacion direccion, DatabaseOperationDiagnostics diagnostico) =>
                selector.ConsultarPlantillaPredeterminadaPorDireccionAsync(alias, direccion, diagnostico));
        if (caso == "rollback")
        {
            var repositorio = new Mock<IRegistrarRadicacionEntranteConDiagnostico>(MockBehavior.Strict);
            repositorio.Setup(r => r.RegistrarRadicacionEntranteConDiagnosticoAsync(It.IsAny<RegistrarRadicacionEntranteRequestDto>(), 55, 10,
                "DA", It.IsAny<string>(), 1, "RADICACION", It.IsAny<SystemPlantillaRadicado>(), It.IsAny<IReadOnlyCollection<DetallePlantillaRadicado>>(),
                It.IsAny<ParametrosRadicadosDto>(), It.IsAny<TipoDocEntrante>(), It.IsAny<DatabaseOperationDiagnostics>()))
                .Callback(new InvocationAction(i =>
                {
                    var d = (DatabaseOperationDiagnostics)i.Arguments[11]; diagnosticos.Add(d);
                    d.Capture("revalidate-da-template", causa);
                    d.CaptureSecondary("rollback-radicacion", new InvalidOperationException("PRIVATE_SENTINEL secondary secret-password"));
                })).ReturnsAsync(new AppResponses<RegistrarRadicacionEntranteResponseDto> { success = false,
                    meta = new AppMeta { Metadata = new Dictionary<string, object?> {
                        ["Operation"] = "revalidate-da-template", ["TechnicalCode"] = "PLANTILLA_CONSULTA_TIMEOUT" } } });
            fx.RepositorioConDiagnostico = repositorio.Object;
        }
        return CrearServicioConContexto(fx, provider.GetRequiredService<ICurrentUserService>(),
            provider.GetRequiredService<ILogger<RegistrarRadicacionEntranteService>>(), provider.GetRequiredService<IHttpContextAccessor>());
    }
}
