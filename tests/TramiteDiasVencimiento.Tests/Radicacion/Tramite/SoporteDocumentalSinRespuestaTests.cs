using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.TipoTramite;
using MiApp.Services.Service.Radicacion.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [Theory]
    [InlineData(3, 1, true)]
    [InlineData(3, 0, false)]
    [InlineData(1, 1, false)]
    [InlineData(2, 1, false)]
    [InlineData(0, 1, false)]
    public async Task AdvertenciaSoporteSoloUsaConfiguracionBackendYConservaContrato(int modulo, int requiere, bool advertencia)
    {
        var fx = PrepararFixtureWorkflow();
        var tipo = BuildTipoDocEntrante(modulo); tipo.requiere_respuesta = requiere;
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
            .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = tipo });
        using var provider = new CloseRadicationHttpTests.CaptureProvider(nameof(RegistrarRadicacionEntranteService));
        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { TraceIdentifier = "req-soporte-compat" } };
        using var loggerFactory = new LoggerFactory([provider]);
        var servicio = CrearServicioConContexto(fx, logger: new Logger<RegistrarRadicacionEntranteService>(loggerFactory), accessor: accessor);
        var resultado = await servicio.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 3);
        Assert.True(resultado.success);
        Assert.Equal("RAD-TEST-1", resultado.data.ConsecutivoRadicado);
        Assert.Equal(requiere, tipo.requiere_respuesta);
        if (!advertencia) { Assert.Empty(provider.Entries); return; }
        var evento = Assert.Single(provider.Entries);
        Assert.Equal("req-soporte-compat", evento.Fields["RequestId"]);
        Assert.Equal("RADICACION_SOPORTE_RESPUESTA_OMITIDA", evento.Fields["ErrorCode"]);
        Assert.Equal("policy", evento.Fields["Stage"]);
        Assert.Equal("resolver-respuesta-soporte", evento.Fields["Operation"]);
        Assert.Equal("WARNING", evento.Fields["MetaStatus"]);
        Assert.Equal(10, evento.Fields["UsuarioId"]);
        Assert.Equal(100, evento.Fields["IdPlantilla"]);
        Assert.Equal(302, evento.Fields["IdTipoTramite"]);
        Assert.Equal(true, evento.Fields["ConfiguredRequiresResponse"]);
        Assert.Equal(false, evento.Fields["EffectiveRequiresResponse"]);
        Assert.True(Convert.ToInt64(evento.Fields["DurationMs"]) >= 0);
        Assert.Null(evento.Exception);
        Assert.DoesNotContain("CASO PRUEBA", evento.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FalloExclusivoDelLoggerNoBloqueaSoporteNiSePublica(bool conContexto)
    {
        var fx = BuildFixture(RespuestaAltaPrueba());
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
            .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = BuildTipoDocEntrante(3) });
        var causa = new InvalidOperationException("password=logger-private-sentinel SELECT private");
        var logger = new LoggerSoporteFallido(causa);
        var accessor = new HttpContextAccessor { HttpContext = conContexto ? new DefaultHttpContext { TraceIdentifier = "req-log-fail" } : null };
        var servicio = CrearServicioConContexto(fx, logger: logger, accessor: accessor);
        var resultado = await servicio.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1);
        Assert.True(resultado.success);
        Assert.Equal(1, logger.Intentos);
        Assert.DoesNotContain("logger-private-sentinel", JsonSerializer.Serialize(resultado));
        Assert.Single(fx.RegistrarRepo.Invocations);
        if (conContexto) Assert.Same(causa, accessor.HttpContext!.Items["RadicacionSoporteAdvertenciaLoggingFailure"]);
    }

    [Fact]
    public async Task SoporteHttpProductionConservaRespuestaExitosaYEmiteAdvertenciaSegura()
    {
        var fx = BuildFixture(RespuestaAltaPrueba());
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
            .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = BuildTipoDocEntrante(3) });
        var (app, client, logs) = await IniciarHostPropietario(fx);
        await using var lifetime = app; using var http = client;
        var request = BuildRequest(); request.ASUNTO = "private-documentary-sentinel";
        using var response = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var raw = await response.Content.ReadAsStringAsync(); using var json = JsonDocument.Parse(raw);
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("RAD-TEST-1", json.RootElement.GetProperty("data").GetProperty("ConsecutivoRadicado").GetString());
        Assert.DoesNotContain("RADICACION_SOPORTE_RESPUESTA_OMITIDA", raw);
        var warning = Assert.Single(logs.Entries);
        Assert.False(string.IsNullOrWhiteSpace(warning.Fields["RequestId"]?.ToString()));
        Assert.Equal("RADICACION_SOPORTE_RESPUESTA_OMITIDA", warning.Fields["ErrorCode"]);
        Assert.DoesNotContain("private-documentary-sentinel", warning.Message);
        Assert.Empty(fx.RegistroTareaWorkflowRepository.Invocations);
    }

    private sealed class LoggerSoporteFallido(Exception causa) : ILogger<RegistrarRadicacionEntranteService>
    {
        public int Intentos { get; private set; }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        { Intentos++; throw causa; }
    }
}
