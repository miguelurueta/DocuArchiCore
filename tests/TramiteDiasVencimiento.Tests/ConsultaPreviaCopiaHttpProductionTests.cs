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

// HTTP controlado en Production con servicio/controller/DI reales y dependencias de lectura controladas.
// El JWT es efímero de prueba: esta matriz no se presenta como E2E de login o MySQL real.
public sealed class ConsultaPreviaCopiaHttpProductionTests
{
    public static IEnumerable<object[]> Fallos =>
        from causa in new[] { "timeout", "proveedor", "desconocida", "no_disponible" }
        from logger in new[] { false, true }
        from frontera in new[] { "repository_throw", "query_result" }
        select new object[] { causa, logger, frontera };

    [Theory]
    [MemberData(nameof(Fallos))]
    public async Task FalloDeCopiaConservaCausaContratoSanitizacionYCorrelacionEnProduction(string tipo, bool fallaLogger, string frontera)
    {
        const string secreto="NO_PUBLICAR_SECRET_494";
        var texto=new string('x',3000)+" password="+secreto+" SELECT * FROM tabla_privada C:\\privado\\archivo.pdf usuario@privado.invalid";
        Exception? causa=tipo switch
        {
            "timeout"=>new InvalidOperationException(texto,new TimeoutException(texto)),
            "proveedor"=>new ProveedorControlado(texto),
            "desconocida"=>new InvalidOperationException(texto),
            _=>null
        };
        var diagnostico=new DatabaseOperationDiagnostics();diagnostico.Capture("consulta-previa-copia-referencias",causa);
        var secundaria=new InvalidOperationException("SECUNDARIA "+texto);diagnostico.CaptureSecondary("dependencia-secundaria",secundaria);
        var repo=new Mock<IConsultaPreviaRadicadoActionRepository>();
        repo.Setup(x=>x.GetReferenciasEspecialesOrigenAsync("RAD-494",67,"entrante","DA",It.IsAny<string>(),It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DatabaseOperationDiagnosticException(diagnostico));
        Mock<IDapperCrudEngine>? motor=null;Mock<IResolucionDocumentoRadicacionRepository>? resolvedor=null;
        if(frontera=="query_result")
        {
            var resultado=new QueryResult<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>{Success=false,Message=texto,ErrorMessage=texto};
            typeof(QueryResult<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>).GetProperty("Cause",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(resultado,causa);
            motor=new Mock<IDapperCrudEngine>();motor.Setup(x=>x.GetAllAsync<ConsultaPreviaRadicadoReferenciasEspecialesOrigenModel>(It.IsAny<QueryOptions>())).ReturnsAsync(resultado);
            resolvedor=new Mock<IResolucionDocumentoRadicacionRepository>();
            resolvedor.Setup(x=>x.ConsultarIdentidadDocumentoRadicacionAsync("RAD-494","DA",It.IsAny<DatabaseOperationDiagnostics>(),null,null,null,null,false,It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ResultadoResolucionDocumental<IdentidadDocumentalRadicacion>{Valor=ConsultaPreviaCopiaPruebas.Identidad()});
        }
        var factory=new ConsultaPreviaRadicadoErrorResponseFactory();var logs=new RegistroLogs(fallaLogger);
        var capturas=new ConcurrentQueue<DatabaseOperationDiagnosticException>();var clave=new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        var correlacion="494:"+tipo+":"+fallaLogger+":"+frontera;
        await using var app=CrearAplicacion(repo,factory,logs,capturas,clave,correlacion,motor?.Object,resolvedor?.Object);
        Assert.True(app.Environment.IsProduction());await app.StartAsync();using var http=app.GetTestClient();Autorizar(http,clave,false);
        var respuesta=await http.PostAsJsonAsync("/api/radicacion/consulta-previa/copiar-datos",ConsultaPreviaCopiaPruebas.Request());
        Assert.Equal(HttpStatusCode.InternalServerError,respuesta.StatusCode);
        var raw=await respuesta.Content.ReadAsStringAsync();using var doc=JsonDocument.Parse(raw);var raiz=doc.RootElement;
        var descriptor=ConsultaPreviaRadicadoErrorCatalog.Get(ConsultaPreviaRadicadoErrorCatalog.CopiarRepositoryError);
        Assert.False(raiz.GetProperty("success").GetBoolean());Assert.Equal(JsonValueKind.Null,raiz.GetProperty("data").ValueKind);
        Assert.Equal(descriptor.Code,raiz.GetProperty("errors")[0].GetProperty("Code").GetString());
        Assert.Equal(descriptor.UserMessage,raiz.GetProperty("errors")[0].GetProperty("UserMessage").GetString());
        Assert.Equal(descriptor.TechnicalMessage+" | code="+descriptor.Code+" | requestId="+correlacion,raiz.GetProperty("message").GetString());
        var meta=raiz.GetProperty("meta");var tech=meta.GetProperty("Metadata");
        Assert.Equal(correlacion,meta.GetProperty("RequestId").GetString());Assert.Equal("lookup",tech.GetProperty("Stage").GetString());
        Assert.Equal("consulta-previa.copiar-datos",tech.GetProperty("Operation").GetString());
        Assert.Equal(tipo switch{"timeout"=>"DOCUMENTAL_CONSULTA_TIMEOUT","proveedor"=>"DB_1452","desconocida"=>"DOCUMENTAL_CAUSA_NO_CLASIFICADA",_=>"DOCUMENTAL_CAUSA_NO_DISPONIBLE"},tech.GetProperty("TechnicalCode").GetString());
        Assert.False(string.IsNullOrWhiteSpace(tech.GetProperty("TechnicalDetail").GetString()));
        foreach(var s in new[]{secreto,"tabla_privada","privado.invalid","archivo.pdf","password","SELECT",new string('x',200)})Assert.DoesNotContain(s,raw);
        var captura=Assert.Single(capturas);Assert.Same(causa,captura.Diagnostic.Cause);
        if(frontera=="repository_throw"){Assert.Same(diagnostico,captura.Diagnostic);Assert.Same(secundaria,captura.Diagnostic.Secondary[0].Cause);}
        if(fallaLogger)Assert.Contains(captura.Diagnostic.Secondary,s=>s.Operation=="consulta-previa-copia-logging");
        else
        {
            var evento=Assert.Single(logs.Eventos);Assert.Equal(correlacion,evento.Fields["RequestId"]);Assert.Equal(5L,evento.Fields["UsuarioId"]);Assert.Null(evento.Exception);
            Assert.Equal("consulta-previa.copiar-datos",evento.Fields["Operation"]);Assert.Equal(descriptor.Code,evento.Fields["ErrorCode"]);
            Assert.DoesNotContain(secreto,JsonSerializer.Serialize(evento));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FronteraDeClaimsNormalizaCorrelacionYSinActorNoLoInventa(bool insegura)
    {
        var repo=new Mock<IConsultaPreviaRadicadoActionRepository>(MockBehavior.Strict);var factory=new ConsultaPreviaRadicadoErrorResponseFactory();
        var logs=new RegistroLogs(false);var capturas=new ConcurrentQueue<DatabaseOperationDiagnosticException>();var clave=new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        var causa=new InvalidOperationException(new string('x',3000)+" password=NO_PUBLICAR_SECRET_494 SELECT C:\\privado\\x.pdf");
        var correlacion=insegura?"request password=NO_PUBLICAR_SECRET_494":"494:claims";
        await using var app=CrearAplicacion(repo,factory,logs,capturas,clave,correlacion,falloClaims:causa);await app.StartAsync();
        using var http=app.GetTestClient();Autorizar(http,clave,false);
        var respuesta=await http.PostAsJsonAsync("/api/radicacion/consulta-previa/copiar-datos",ConsultaPreviaCopiaPruebas.Request());
        Assert.Equal(HttpStatusCode.InternalServerError,respuesta.StatusCode);var raw=await respuesta.Content.ReadAsStringAsync();using var doc=JsonDocument.Parse(raw);
        var id=doc.RootElement.GetProperty("meta").GetProperty("RequestId").GetString()!;Assert.Matches("^[A-Za-z0-9:._-]{1,128}$",id);
        Assert.Equal("preparation",doc.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("Stage").GetString());
        Assert.DoesNotContain("NO_PUBLICAR_SECRET_494",raw);Assert.DoesNotContain("SELECT",raw);Assert.Same(causa,Assert.Single(capturas).Diagnostic.Cause);
        var evento=Assert.Single(logs.Eventos);Assert.Equal(id,evento.Fields["RequestId"]);Assert.Null(evento.Fields["UsuarioId"]);repo.VerifyNoOtherCalls();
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
            ValidateIssuerSigningKey = true, IssuerSigningKey = clave, ValidateIssuer = true, ValidIssuer = "scrum494-controlado",
            ValidateAudience = true, ValidAudience = "scrum494-controlado", ValidateLifetime = true, ClockSkew = TimeSpan.Zero
        });
        builder.Services.AddAuthorization();builder.Services.AddConsultaPreviaRadicado(new ConfigurationBuilder().Build());
        ConsultaPreviaDependenciasPrueba.Registrar(builder.Services);
        builder.Services.AddSingleton(motor ?? Mock.Of<IDapperCrudEngine>());
        builder.Services.AddSingleton(Mock.Of<IDbConnectionFactory>());
        if (resolvedor is not null) builder.Services.AddSingleton(resolvedor);
        if (motor is null) builder.Services.AddSingleton(repo.Object);
        builder.Services.AddSingleton(factory);
        var deps = ConsultaPreviaCopiaPruebas.Dependencias();
        builder.Services.AddSingleton(deps.Detalle.Object);
        builder.Services.AddSingleton(deps.Estructura.Object);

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
        var token = new JwtSecurityToken("scrum494-controlado", "scrum494-controlado", claims, expires: DateTime.UtcNow.AddMinutes(3),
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
            if (resultado.Result is ObjectResult { Value: { } respuesta } && factory.ObtenerDiagnosticoCopiaConsultaPrevia(respuesta) is { } causa)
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
                if (!IsEnabled(logLevel)) return;if (falla) throw new InvalidOperationException("LOGGER_SECUNDARIO_494");
                if (state is IEnumerable<KeyValuePair<string, object?>> fields) owner.Eventos.Enqueue(new(fields.ToDictionary(p => p.Key, p => p.Value), exception));
            }
        }
    }
}
