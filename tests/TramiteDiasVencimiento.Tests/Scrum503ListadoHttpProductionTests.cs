using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using DocuArchi.Api.Controllers.GestorDocumental.Documentos;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.SessionHelper;
using MiApp.Services.Service.Workflow.BandejaCorrespondencia;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class Scrum503ListadoHttpProductionTests
{
    private const string Operacional = "/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query";
    private const string Consulta = "/api/GestorDocumental/Documentos/ListaDocumentosRadicados/query";
    private const string SecretoPrueba = "scrum503-clave-sintetica-exclusiva-de-pruebas-jwt-2026";
    private const string Privado = "PRIVATE_SENTINEL password=secreto-sintetico SELECT dato FROM tabla_privada C:\\privado\\archivo.pdf";

    [Theory]
    [InlineData(Operacional, true)]
    [InlineData(Operacional, false)]
    [InlineData(Consulta, true)]
    [InlineData(Consulta, false)]
    public async Task POST_Production_serializa_tabla_o_filas_sin_matriz_de_permisos(string ruta, bool configuracion)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(ruta, configuracion: configuracion);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var raiz = json.RootElement;
        Assert.True(raiz.GetProperty("success").GetBoolean());
        var datos = raiz.GetProperty("data");
        Assert.False(datos.TryGetProperty("Config", out _));
        var fila = datos.GetProperty("Rows")[0];
        Assert.Equal(fila.GetProperty("Id").GetString(), fila.GetProperty("RowId").GetString());
        Assert.Equal(fila.GetProperty("Values").GetRawText(), fila.GetProperty("Cells").GetRawText());
        Assert.False(fila.GetProperty("Meta").GetProperty("CanDelete").GetBoolean());
        Assert.False(fila.GetProperty("Meta").TryGetProperty("DocumentActions", out _));
        Assert.Equal(ruta == Operacional ? "WORKFLOW" : "CONSULTA", fila.GetProperty("Values").GetProperty("SOURCE_MODULE").GetString());
        Assert.Equal(933, fila.GetProperty("Meta").GetProperty("DocumentContext").GetProperty("IdTareaWorkflow").GetInt32());
        if (configuracion)
        {
            var ids = datos.GetProperty("MenuActions").EnumerateArray().Select(x => x.GetProperty("ActionId").GetString()).ToArray();
            Assert.Equal(ruta == Operacional
                ? ["eliminar_item", "cambiar_tipologia", "firmar_documento", "ver_versiones", "reemplazar_documento"]
                : new[] { "ver_versiones" }, ids);
        }
        else Assert.False(datos.TryGetProperty("Columns", out _));
        Assert.Equal("2.0", raiz.GetProperty("meta").GetProperty("ResponseVersion").GetString());
        Assert.Equal(Environments.Production, host.App.Environment.EnvironmentName);
        using var scope = host.App.Services.CreateScope();
        Assert.IsType<ListaDocumentosRadicadosRepository>(scope.ServiceProvider.GetRequiredService<IListaDocumentosRadicadosRepository>());
        Assert.IsType<ListaDocumentosRadicadosOperacionalService>(scope.ServiceProvider.GetRequiredService<IListaDocumentosRadicadosOperacionalService>());
    }

    [Theory]
    [InlineData(Operacional)]
    [InlineData(Consulta)]
    public async Task POST_vacio_conserva_version_sin_fabricar_documento(string ruta)
    {
        await using var host = await Host.CrearAsync("empty");
        using var respuesta = await host.EnviarAsync(ruta, configuracion: false);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Empty(json.RootElement.GetProperty("data").GetProperty("Rows").EnumerateArray());
        Assert.Equal(2, json.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("DocumentActionsVersion").GetInt32());
    }

    [Theory]
    [InlineData(Operacional, null)]
    [InlineData(Operacional, 1)]
    [InlineData(Consulta, null)]
    [InlineData(Consulta, 1)]
    public async Task POST_cliente_anterior_conserva_menu_y_shape(string ruta, int? version)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(ruta, version: version);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var menu = json.RootElement.GetProperty("data").GetProperty("MenuActions");
        Assert.Equal("ver_documento", Assert.Single(menu.EnumerateArray()).GetProperty("ActionId").GetString());
        Assert.Equal("1.0", json.RootElement.GetProperty("meta").GetProperty("ResponseVersion").GetString());
    }

    [Theory]
    [InlineData(Operacional)]
    [InlineData(Consulta)]
    public async Task POST_version_no_soportada_es_validacion_sin_consulta(string ruta)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(ruta, version: 3);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal("DocumentActionsVersion", json.RootElement.GetProperty("errors")[0].GetProperty("Field").GetString());
        Assert.Equal(0, host.Consultas);
        Assert.Equal("scrum503-http", json.RootElement.GetProperty("meta").GetProperty("RequestId").GetString());
    }

    [Theory]
    [InlineData(Operacional, HttpStatusCode.InternalServerError)]
    [InlineData(Consulta, HttpStatusCode.BadRequest)]
    public async Task POST_resultado_fallido_sin_excepcion_preserva_codigo_seguro(string ruta, HttpStatusCode estado)
    {
        await using var host = await Host.CrearAsync("result-failure");
        using var respuesta = await host.EnviarAsync(ruta);
        using var json = await ComprobarFalloSeguro(respuesta, estado);
        var meta = json.RootElement.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("read-rows", meta.GetProperty("Stage").GetString());
        Assert.Equal("RESULTADO_1064", meta.GetProperty("TechnicalCode").GetString());
        Assert.Equal(JsonValueKind.Null, meta.GetProperty("TechnicalDetail").ValueKind);
        ComprobarCorrelacion(host, "read-rows");
    }

    [Theory]
    [InlineData(Operacional, HttpStatusCode.InternalServerError)]
    [InlineData(Consulta, HttpStatusCode.BadRequest)]
    public async Task POST_causa_interna_timeout_se_clasifica_sin_texto_crudo(string ruta, HttpStatusCode estado)
    {
        await using var host = await Host.CrearAsync("timeout");
        using var respuesta = await host.EnviarAsync(ruta);
        using var json = await ComprobarFalloSeguro(respuesta, estado);
        Assert.Equal("TIMEOUT", json.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("TechnicalCode").GetString());
        ComprobarCorrelacion(host, "read-rows");
    }

    [Theory]
    [InlineData(Operacional, HttpStatusCode.InternalServerError)]
    [InlineData(Consulta, HttpStatusCode.BadRequest)]
    public async Task POST_causa_desconocida_no_inventa_diagnostico(string ruta, HttpStatusCode estado)
    {
        await using var host = await Host.CrearAsync("unknown");
        using var respuesta = await host.EnviarAsync(ruta);
        using var json = await ComprobarFalloSeguro(respuesta, estado);
        var meta = json.RootElement.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal(JsonValueKind.Null, meta.GetProperty("TechnicalCode").ValueKind);
        Assert.Equal(JsonValueKind.Null, meta.GetProperty("TechnicalDetail").ValueKind);
        ComprobarCorrelacion(host, "read-rows");
    }

    [Theory]
    [InlineData(Operacional, HttpStatusCode.InternalServerError)]
    [InlineData(Consulta, HttpStatusCode.BadRequest)]
    public async Task POST_fallo_de_conteo_conserva_su_etapa(string ruta, HttpStatusCode estado)
    {
        await using var host = await Host.CrearAsync("count-failure");
        using var respuesta = await host.EnviarAsync(ruta);
        using var json = await ComprobarFalloSeguro(respuesta, estado);
        Assert.Equal("read-total", json.RootElement.GetProperty("meta").GetProperty("Metadata").GetProperty("Stage").GetString());
        ComprobarCorrelacion(host, "read-total");
    }

    [Theory]
    [InlineData(Operacional)]
    [InlineData(Consulta)]
    public async Task POST_sin_jwt_conserva_challenge_401(string ruta)
    {
        await using var host = await Host.CrearAsync();
        using var respuesta = await host.EnviarAsync(ruta, autenticado: false);
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal(0, host.Consultas);
    }

    [Theory]
    [InlineData(Operacional, HttpStatusCode.InternalServerError)]
    [InlineData(Consulta, HttpStatusCode.BadRequest)]
    public async Task POST_fallo_de_frontera_conserva_http_y_diagnostico(string ruta, HttpStatusCode estado)
    {
        await using var host = await Host.CrearAsync("boundary");
        using var respuesta = await host.EnviarAsync(ruta);
        using var json = await ComprobarFalloSeguro(respuesta, estado);
        var meta = json.RootElement.GetProperty("meta").GetProperty("Metadata");
        Assert.Equal("boundary", meta.GetProperty("Stage").GetString());
        Assert.Equal("TIMEOUT", meta.GetProperty("TechnicalCode").GetString());
        Assert.Equal(0, host.Consultas);
        ComprobarCorrelacion(host, "boundary");
    }

    [Fact]
    public async Task Repository_conserva_causa_y_cadena_sin_serializarlas()
    {
        var causa = new InvalidOperationException(Privado, new TimeoutException(Privado));
        var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        motor.Setup(x => x.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>())).ThrowsAsync(causa);
        var repositorio = new ListaDocumentosRadicadosRepository(motor.Object);
        var respuesta = await repositorio.SolicitaDocumentosRelacionadosAsync(new ListaDocumentosRadicadosTreeQueryRequestDto
        {
            NombreGabinete = "GAB_FIXTURE", CampoRadicado = "ENLASE", Radicado = "R-1"
        }, "DA");
        var interno = Assert.IsType<ResultadoLecturaListadoDocumental>(respuesta);
        Assert.Same(causa, interno.DiagnosticoInterno.Cause);
        Assert.Same(causa.InnerException, interno.DiagnosticoInterno.Cause!.InnerException);
        var serializado = JsonSerializer.Serialize<object>(interno);
        Assert.DoesNotContain("PRIVATE_SENTINEL", serializado);
        Assert.DoesNotContain("DiagnosticoInterno", serializado);
        Assert.DoesNotContain("MensajeOrigen", serializado);
    }

    private static async Task<JsonDocument> ComprobarFalloSeguro(HttpResponseMessage respuesta, HttpStatusCode estado)
    {
        Assert.Equal(estado, respuesta.StatusCode);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        Assert.DoesNotContain("PRIVATE_SENTINEL", cuerpo);
        Assert.DoesNotContain("password=", cuerpo);
        Assert.DoesNotContain("tabla_privada", cuerpo);
        Assert.DoesNotContain(new string('X', 100), cuerpo);
        var json = JsonDocument.Parse(cuerpo);
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("scrum503-http", json.RootElement.GetProperty("meta").GetProperty("RequestId").GetString());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("errors")[0].GetProperty("Code").GetString()));
        return json;
    }

    private static void ComprobarCorrelacion(Host host, string etapa)
    {
        Assert.Contains(host.Log.Eventos, evento =>
            Equals(evento.GetValueOrDefault("RequestId"), "scrum503-http") &&
            Equals(evento.GetValueOrDefault("Stage"), etapa) && evento.ContainsKey("Operation") &&
            evento.ContainsKey("ErrorCode") && evento.ContainsKey("MetaStatus") && evento.ContainsKey("DurationMs"));
        Assert.All(host.Log.Excepciones, excepcion => Assert.Null(excepcion));
        Assert.DoesNotContain(host.Log.Mensajes, mensaje => mensaje.Contains("PRIVATE_SENTINEL", StringComparison.Ordinal));
    }

    private sealed class Host : IAsyncDisposable
    {
        public required WebApplication App { get; init; }
        public required HttpClient Cliente { get; init; }
        public required CapturaLogs Log { get; init; }
        public required Mock<IContextoDocumentalRadicadoService> ContextoDoble { get; init; }
        public int Consultas;
        public List<QueryOptions> ConsultasListado { get; } = [];
        public List<QueryOptions> ConsultasReferencias { get; } = [];

        public static async Task<Host> CrearAsync(string escenario = "ok", string? origen = null, IDapperCrudEngine? motorReal = null)
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                EnvironmentName = Environments.Production, ContentRootPath = Path.GetTempPath()
            });
            builder.WebHost.UseTestServer();
            var log = new CapturaLogs();
            builder.Logging.ClearProviders();
            builder.Logging.AddProvider(log);
            builder.Services.AddControllers()
                .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null)
                .AddApplicationPart(typeof(ListaDocumentosRadicadoController).Assembly)
                .ConfigureApplicationPartManager(manager => manager.FeatureProviders.Add(new SoloListado()));
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true, ValidIssuer = "scrum503-contract", ValidateAudience = true,
                    ValidAudience = "scrum503-contract", ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretoPrueba))
                };
            });
            builder.Services.AddAuthorization();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<IClaimValidationService, ClaimValidationService>();
            if (escenario == "boundary")
            {
                var claimsFallidos = new Mock<IClaimValidationService>();
                claimsFallidos.Setup(x => x.ValidateClaim<string>(It.IsAny<string>()))
                    .Throws(new InvalidOperationException(Privado, new TimeoutException(Privado)));
                builder.Services.Replace(ServiceDescriptor.Singleton(claimsFallidos.Object));
            }
            builder.Services.AddGestorDocumental(new ConfigurationBuilder().Build());
            // La identidad WF tiene sus pruebas propias; no debe consultarse para PR/DA/MIG.
            builder.Services.Replace(ServiceDescriptor.Singleton(new Mock<IWorkflowInboxContextResolverService>(MockBehavior.Strict).Object));
            var contexto = new Mock<IContextoDocumentalRadicadoService>();
            contexto.Setup(x => x.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, string.Empty,
                    new ContextoDocumentalRadicadoDto { Radicado = "R-1", NombreGabinete = "GAB_FIXTURE", CampoRadicado = "ENLASE" }));
            if (origen is null) builder.Services.Replace(ServiceDescriptor.Singleton(contexto.Object));
            var pipeline = new Mock<IStorageDeleteRestrictionPipeline>();
            pipeline.Setup(x => x.EvaluateAsync(It.IsAny<StorageDeleteRestrictionContext>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(StorageDeleteRestrictionResult.Block([]));
            builder.Services.AddSingleton(pipeline.Object);
            var ip = new Mock<IIpHelper>();
            ip.Setup(x => x.ObtenerDireccionIP(It.IsAny<Microsoft.AspNetCore.Http.HttpContext>())).Returns("127.0.0.1");
            builder.Services.AddSingleton(ip.Object);
            Host host = null!;
            var motor = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
            motor.Setup(x => x.GetAllAsync<ListaDocumentosRadicadosLegacyRowDto>(It.IsAny<QueryOptions>()))
                .Returns<QueryOptions>(consulta =>
                {
                    var numero = Interlocked.Increment(ref host.Consultas);
                    host.ConsultasListado.Add(consulta);
                    if (escenario == "timeout") throw new InvalidOperationException(Privado + new string('X', 2000), new TimeoutException(Privado));
                    if (escenario == "unknown") throw new InvalidOperationException(Privado + new string('X', 2000));
                    if (escenario == "result-failure" || escenario == "count-failure" && numero == 2)
                        return Task.FromResult(new QueryResult<ListaDocumentosRadicadosLegacyRowDto>
                        { Success = false, ErrorCode = 1064, Message = Privado, ErrorMessage = Privado });
                    return Task.FromResult(new QueryResult<ListaDocumentosRadicadosLegacyRowDto>
                    {
                        Success = true,
                        Data = escenario == "empty" ? [] : [new ListaDocumentosRadicadosLegacyRowDto { ID = 100, TIPODOCUMENTO = "Factura", ENLASE = origen is null ? "R-1" : null }]
                    });
                });
            if (origen is not null)
            {
                motor.Setup(x => x.GetAllAsync<ReferenciaPersistidaListado>(It.IsAny<QueryOptions>()))
                    .Returns<QueryOptions>(consulta =>
                    {
                        host.ConsultasReferencias.Add(consulta);
                        var fila = new ReferenciaPersistidaListado
                        {
                            IdRegistro = ulong.MaxValue.ToString(), NombreGabinete = "GAB_FIXTURE",
                            GabineteRegistrado = "GAB_FIXTURE", IdDocumento = 100, IdExpediente = origen == "PRODUCCION" ? 575 : null
                        };
                        return Task.FromResult(new QueryResult<ReferenciaPersistidaListado>
                        {
                            Success = escenario != "context-result", ErrorCode = escenario == "context-result" ? 1064 : 0,
                            ErrorMessage = escenario == "context-result" ? Privado : string.Empty,
                            Data = escenario == "context-empty" ? [] : escenario == "context-ambiguous" && consulta.TableName == "registro_producion_documental"
                                ? [fila, fila] : [fila]
                        });
                    });
                motor.Setup(x => x.GetAllAsync<CampoGabineteListado>(It.IsAny<QueryOptions>()))
                    .Returns<QueryOptions>(consulta =>
                    {
                        host.ConsultasReferencias.Add(consulta);
                        return Task.FromResult(new QueryResult<CampoGabineteListado> { Success = true,
                            Data = new[] { "ID", "DBT", "PAG", "TIPODOCUMENTO", "ESTADO_FIRMA_DIGITAL" }.Select(campo => new CampoGabineteListado { Nombre = campo }) });
                    });
                motor.Setup(x => x.GetAllAsync<DocumentoIdentidadListado>(It.IsAny<QueryOptions>()))
                    .Returns<QueryOptions>(consulta =>
                    {
                        host.ConsultasReferencias.Add(consulta);
                        return Task.FromResult(new QueryResult<DocumentoIdentidadListado> { Success = true, Data = [new DocumentoIdentidadListado { ID = 100 }] });
                    });
            }
            builder.Services.AddSingleton(motorReal ?? motor.Object);
            var app = builder.Build();
            app.Use((context, next) => { context.TraceIdentifier = "scrum503-http"; return next(context); });
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            await app.StartAsync();
            host = new Host { App = app, Cliente = app.GetTestClient(), Log = log, ContextoDoble = contexto };
            return host;
        }

        public async Task<HttpResponseMessage> EnviarAsync(string ruta, bool configuracion = true, int? version = 2, bool autenticado = true,
            ListaDocumentosRadicadosTreeQueryRequestDto? solicitudOrigen = null, string? cuerpoOriginal = null)
        {
            var solicitud = solicitudOrigen ?? new ListaDocumentosRadicadosTreeQueryRequestDto
            {
                DocumentActionsVersion = version, IncludeConfig = configuracion, Radicado = "R-1",
                SourceModule = "WORKFLOW", ResolutionSource = "WORKFLOW", WorkflowAccessMode = "WORKFLOW_INBOX",
                IdRutaWorkflow = 9, IdTareaWorkflow = 933
            };
            using var peticion = new HttpRequestMessage(HttpMethod.Post, ruta)
            {
                Content = new StringContent(cuerpoOriginal ?? JsonSerializer.Serialize(solicitud), Encoding.UTF8, "application/json")
            };
            peticion.Headers.Add("X-Request-ID", "PRIVATE_SENTINEL-no-confiable");
            if (autenticado)
            {
                var claims = new[] { new Claim("usuarioid", "7"), new Claim("login", "ACTOR_FIXTURE"),
                    new Claim("defaulalias", "DA"), new Claim("defaulaliaswf", "WF") };
                var jwt = new JwtSecurityToken("scrum503-contract", "scrum503-contract", claims,
                    DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5),
                    new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretoPrueba)), SecurityAlgorithms.HmacSha256));
                peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(jwt));
            }
            return await Cliente.SendAsync(peticion);
        }

        public async ValueTask DisposeAsync() { Cliente.Dispose(); await App.DisposeAsync(); }
    }

    private sealed class SoloListado : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
        {
            var permitidos = new[] { typeof(ListaDocumentosRadicadoController), typeof(ListaDocumentosRadicadosOperacionalController) };
            for (var i = feature.Controllers.Count - 1; i >= 0; i--)
                if (!permitidos.Contains(feature.Controllers[i].AsType())) feature.Controllers.RemoveAt(i);
        }
    }

    private sealed class CapturaLogs : ILoggerProvider
    {
        public ConcurrentQueue<Dictionary<string, object?>> Eventos { get; } = new();
        public ConcurrentQueue<string> Mensajes { get; } = new();
        public ConcurrentQueue<Exception?> Excepciones { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Logger(this,
            categoryName.Contains("ListaDocumentos", StringComparison.Ordinal));
        public void Dispose() { }
        private sealed class Logger(CapturaLogs destino, bool registrar) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => registrar;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (!registrar) return;
                destino.Excepciones.Enqueue(exception);
                destino.Mensajes.Enqueue(formatter(state, exception));
                if (state is IEnumerable<KeyValuePair<string, object?>> campos)
                    destino.Eventos.Enqueue(campos.ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase));
            }
        }
    }
}
