using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using DocuArchi.Api.Controllers.Radicacion.Tramite;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Workflow.Usuario;
using MiApp.Models.Models.Workflow.Grupo;
using MiApp.Models.Models.Workflow.Terminar;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Services.Service.Radicacion.Tramite;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.SessionHelper;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    // HTTP real en Production; las lecturas/escrituras se doblan explícitamente.
    // Estas pruebas no se presentan como E2E de autenticación ni persistencia real.
    private static async Task<(WebApplication App, HttpClient Client, CloseRadicationHttpTests.CaptureProvider Logs)>
        IniciarHostPropietario(Fixture fx, IFechaLimiteRespuestaService? vencimiento = null,
            string filtroLogs = nameof(RegistrarRadicacionEntranteService))
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Production });
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        var logs = new CloseRadicationHttpTests.CaptureProvider(filtroLogs);
        builder.Logging.ClearProviders();
        builder.Logging.AddProvider(logs);
        // Coincide con DocuArchi.Api/Program.cs: PropertyNamingPolicy=null.
        builder.Services.AddControllers().AddApplicationPart(typeof(RadicacionController).Assembly)
            .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);
        builder.Services.AddAuthentication("PropietarioTest")
            .AddScheme<AuthenticationSchemeOptions, AutenticacionPropietarioPrueba>("PropietarioTest", _ => { });
        builder.Services.AddAuthorization();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
        builder.Services.AddScoped<IClaimValidationService, ClaimValidationService>();
        var ip = new Mock<IIpHelper>();
        ip.Setup(x => x.ObtenerDireccionIP(It.IsAny<HttpContext>())).Returns("127.0.0.1");
        builder.Services.AddSingleton(ip.Object);
        builder.Services.AddSingleton(Mock.Of<IValidarRadicacionEntranteService>());
        builder.Services.AddSingleton(Mock.Of<IFlujoInicialRadicacionService>());
        builder.Services.AddSingleton(vencimiento ?? Mock.Of<IFechaLimiteRespuestaService>());
        builder.Services.AddSingleton(Mock.Of<IFlujosRelacionadosTramiteService>());
        builder.Services.AddSingleton(Mock.Of<IRelacionTipoRestriccionService>());
        builder.Services.AddSingleton(Mock.Of<ITotalDiasVencimientoTramiteService>());
        builder.Services.AddSingleton(Mock.Of<IListaDiasFeriadosTramiteService>());
        builder.Services.AddSingleton(Mock.Of<IListaRadicadosPendientesService>());
        builder.Services.AddScoped<IRegistrarRadicacionEntranteService>(provider => CrearServicioConContexto(fx,
            provider.GetRequiredService<ICurrentUserService>(), provider.GetRequiredService<ILogger<RegistrarRadicacionEntranteService>>(),
            provider.GetRequiredService<IHttpContextAccessor>()));
        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        await app.StartAsync();
        Assert.True(app.Environment.IsProduction());
        var url = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        var client = new HttpClient { BaseAddress = new Uri(url) };
        client.DefaultRequestHeaders.Add("Authorization", "PropietarioTest");
        return (app, client, logs);
    }

    [Theory]
    [InlineData("sin-relacion", "ACTOR_SIN_RELACION")]
    [InlineData("ambigua", "IDENTIDAD_AMBIGUA")]
    [InlineData("timeout", "CONSULTA_FALLIDA")]
    [InlineData("desconocida", "CONSULTA_FALLIDA")]
    [InlineData("fallo-sin-excepcion", "CONSULTA_FALLIDA")]
    [InlineData("resultado-con-causa", "CONSULTA_FALLIDA")]
    [InlineData("grupo-con-causa", "CONSULTA_FALLIDA")]
    [InlineData("secundario", "CONSULTA_FALLIDA")]
    public async Task PropietarioHttp_ProductionDiagnosticaSinFiltrarCausaCruda(string caso, string motivo)
    {
        var fx = PrepararFixtureWorkflow();
        const string marcador = "PRIVATE_DOCUMENT_SENTINEL";
        var sensible = new string('x', 1200) + " SELECT password FROM private_table; C:\\private\\secret.txt; token=secret-token; " + marcador;
        if (caso == "sin-relacion")
            fx.RemitRepo.Setup(r => r.SolicitaEstructuraIdUsuarioGestion(10, "DA"))
                .ReturnsAsync(new MiApp.DTOs.DTOs.Utilidades.AppResponses<RemitDestInterno> { success = true, data = BuildRemitDestInterno(55, 0) });
        if (caso == "ambigua")
            fx.IdentityRepo.Setup(r => r.FindByManagementUserAsync(10, "WF", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new[] { new WorkflowPreviewIdentityRow(), new WorkflowPreviewIdentityRow() });
        if (caso is "timeout" or "desconocida" or "secundario")
        {
            var causa = new WorkflowPersistenceFailureException(WorkflowFailureOperation.ReadIdentity,
                caso == "desconocida" ? new InvalidOperationException(sensible) : new TimeoutException(sensible));
            if (caso == "secundario") causa.Data[WorkflowFailureEvidence.RollbackFailedKey] = true;
            fx.IdentityRepo.Setup(r => r.FindByManagementUserAsync(10, "WF", It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        }
        if (caso is "fallo-sin-excepcion" or "resultado-con-causa")
            fx.UsuarioWorkflowRepository.Setup(r => r.SolicitaEstructuraIdUsuarioWorkflowId(901, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
                .Callback<int, string, DatabaseOperationDiagnostics>((_, _, d) =>
                { if (caso == "resultado-con-causa") d.Capture("read-wf-user", new TimeoutException(sensible)); })
                .ReturnsAsync(new AppResponse<UsuarioWorkflow> { Success = false, Message = sensible, ErrorMessage = sensible });
        if (caso == "grupo-con-causa")
            fx.GruposWorkflowRepository.Setup(r => r.ConsultarGrupoConActividadEnRutaHabilitadaAsync(7, 1, "WF", It.IsAny<DatabaseOperationDiagnostics>()))
                .Callback<int, int, string, DatabaseOperationDiagnostics>((_, _, _, d) => d.Capture("read-wf-group", new TimeoutException(sensible)))
                .ReturnsAsync(new AppResponse<GruposWorkflow> { Success = false, Message = sensible, ErrorMessage = sensible });
        var (app, client, logs) = await IniciarHostPropietario(fx);
        await using var servidor = app;
        using var http = client;

        using var respuesta = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", BuildRequest());
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var texto = await respuesta.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(texto);
        var root = json.RootElement;
        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("data").ValueKind);
        var error = root.GetProperty("errors")[0];
        Assert.Equal("RADICACION_PROPIETARIO_INICIAL_" + motivo, error.GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("UserMessage").GetString()));
        Assert.Equal(root.GetProperty("message").GetString(), error.GetProperty("UserMessage").GetString());
        var meta = root.GetProperty("meta");
        var metadata = meta.GetProperty("Metadata");
        var correlacion = meta.GetProperty("RequestId").GetString();
        Assert.False(string.IsNullOrWhiteSpace(correlacion));
        Assert.Equal("ERROR", meta.GetProperty("Status").GetString());
        Assert.False(string.IsNullOrWhiteSpace(metadata.GetProperty("Stage").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(metadata.GetProperty("Operation").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(metadata.GetProperty("TechnicalCode").GetString()));
        var detalle = metadata.GetProperty("TechnicalDetail").GetString()!;
        Assert.InRange(detalle.Length, 1, 300);
        if (caso is "timeout" or "resultado-con-causa" or "secundario" or "grupo-con-causa") Assert.Contains("tiempo", detalle);
        if (caso == "grupo-con-causa")
        {
            Assert.Equal("WORKFLOW_ACTIVITY_QUERY_FAILED", metadata.GetProperty("TechnicalCode").GetString());
            Assert.Equal("validar-grupo-actividad-ruta", metadata.GetProperty("Operation").GetString());
        }
        if (caso == "desconocida") Assert.Contains("causa más precisa", detalle);
        if (caso == "fallo-sin-excepcion") Assert.Contains("causa más precisa", detalle);
        if (caso == "secundario")
        {
            Assert.True(metadata.GetProperty("RollbackFailed").GetBoolean());
            Assert.Equal("WORKFLOW_ROLLBACK_FAILED", metadata.GetProperty("SecondaryTechnicalCode").GetString());
            Assert.Contains("tiempo", detalle);
        }
        var evento = Assert.Single(logs.Entries);
        Assert.Null(evento.Exception);
        Assert.Equal(correlacion, evento.Fields["RequestId"]);
        Assert.Equal(metadata.GetProperty("Operation").GetString(), evento.Fields["Operation"]);
        Assert.Equal(metadata.GetProperty("Stage").GetString(), evento.Fields["Stage"]);
        Assert.Equal(error.GetProperty("Code").GetString(), evento.Fields["ErrorCode"]);
        Assert.Equal("ERROR", evento.Fields["MetaStatus"]);
        Assert.Equal(10, evento.Fields["UsuarioId"]);
        Assert.True(Convert.ToInt64(evento.Fields["DurationMs"]) >= 0);
        foreach (var prohibido in new[] { marcador, "private_table", "secret.txt", "secret-token", "SELECT password", "System.TimeoutException" })
        {
            Assert.DoesNotContain(prohibido, texto);
            Assert.DoesNotContain(prohibido, evento.Message);
        }
        ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData("valido", 200)]
    [InlineData("sin-auth", 401)]
    [InlineData("tramite-invalido", 400)]
    public async Task PropietarioHttp_ConservaFronteraYValidacionPreexistente(string caso, int status)
    {
        var fx = PrepararFixtureWorkflow();
        var (app, client, logs) = await IniciarHostPropietario(fx);
        await using var servidor = app;
        using var http = client;
        if (caso == "sin-auth") http.DefaultRequestHeaders.Remove("Authorization");
        var request = BuildRequest();
        if (caso == "tramite-invalido") request.Tipo_tramite.tipo_doc_entrante = 0;
        using var respuesta = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", request);
        Assert.Equal(status, (int)respuesta.StatusCode);
        if (caso == "sin-auth") { ComprobarSinEscrituras(fx); return; }
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        if (caso == "tramite-invalido")
        {
            Assert.Equal("Tipo_tramite.tipo_doc_entrante requerido", json.RootElement.GetProperty("message").GetString());
            Assert.Equal("tipo_doc_entrante", json.RootElement.GetProperty("errors")[0].GetProperty("Field").GetString());
            ComprobarSinEscrituras(fx);
        }
        else
        {
            Assert.True(json.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("RAD-TEST-1", json.RootElement.GetProperty("data").GetProperty("ConsecutivoRadicado").GetString());
            var tarea = Assert.Single(fx.RegistroTareaWorkflowRepository.Invocations);
            Assert.Equal(901, tarea.Arguments[5]);
            Assert.Equal(18, tarea.Arguments[4]);
            var alta = Assert.Single(fx.RegistrarRepo.Invocations);
            Assert.Equal(10, alta.Arguments[2]);
            Assert.Equal(33, Assert.IsType<RegistrarRadicacionEntranteRequestDto>(alta.Arguments[0]).Destinatario.id_Remit_Dest_Int);
        }
        Assert.Empty(logs.Entries);
    }

    private sealed class AutenticacionPropietarioPrueba(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync() => Task.FromResult(
            Request.Headers.Authorization == "PropietarioTest"
                ? AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(
                    [new Claim("usuarioid", "10"), new Claim("defaulalias", "DA"), new Claim("defaulaliaswf", "WF")], Scheme.Name)), Scheme.Name))
                : AuthenticateResult.NoResult());
    }
}
