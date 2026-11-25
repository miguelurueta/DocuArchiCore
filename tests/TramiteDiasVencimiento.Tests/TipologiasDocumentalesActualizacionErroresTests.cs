using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionErroresTests
{
    private const string Privado = "PRIVATE_SENTINEL password=secreto-ficticio token=ficticio SELECT dato FROM tabla_privada C:\\privado\\archivo.pdf /home/privado/documento.pdf PersonaFicticia";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HTTP_Production_expone_diagnostico_controlado_y_correlaciona_log_sin_causa_cruda(bool codigoConocido)
    {
        var logger = new LoggerCaptura();
        var fallo = new FalloActualizacionTipologiaException("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", "restrictions",
            "ConsultarExigenciaTipologia", causa: new InvalidOperationException(Privado + new string('x', 5000) + Privado),
            mensajeInterno: Privado, codigoTecnico: codigoConocido ? "1064" : null);
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        { EnvironmentName = Environments.Production, ContentRootPath = Path.GetTempPath() });
        builder.WebHost.UseTestServer();
        builder.Logging.ClearProviders();
        builder.Services.AddSingleton<ILogger<ErrorActualizacionTipologiaFactory>>(logger);
        builder.Services.AddSingleton<IErrorActualizacionTipologiaFactory, ErrorActualizacionTipologiaFactory>();
        await using var app = builder.Build();
        app.MapGet("/fixture/tipologia/error", async (HttpContext contexto, IErrorActualizacionTipologiaFactory fabrica) =>
        {
            contexto.TraceIdentifier = "scrum500-correlacion";
            var resultado = fabrica.CrearRespuestaError(fallo.Codigo, contexto.TraceIdentifier, "endpoint",
                "ActualizarTipologiaWorkflowRadicacion", 17, 93, new Exception(Privado, fallo));
            contexto.Response.StatusCode = resultado.EstadoHttp;
            await contexto.Response.WriteAsJsonAsync(resultado.Respuesta, new JsonSerializerOptions { PropertyNamingPolicy = null });
        });
        await app.StartAsync();
        Assert.Equal(Environments.Production, app.Environment.EnvironmentName);
        using var cliente = app.GetTestClient();
        using var respuesta = await cliente.GetAsync("/fixture/tipologia/error");
        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        var texto = await respuesta.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(texto);
        var raiz = json.RootElement;
        Assert.False(raiz.GetProperty("success").GetBoolean());
        Assert.Equal(fallo.Codigo, raiz.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
        var error = Assert.Single(raiz.GetProperty("errors").EnumerateArray());
        Assert.Equal(fallo.Codigo, error.GetProperty("Code").GetString());
        Assert.Equal("No fue posible comprobar las restricciones del documento.", error.GetProperty("UserMessage").GetString());
        var meta = raiz.GetProperty("meta");
        Assert.Equal("scrum500-correlacion", meta.GetProperty("RequestId").GetString());
        var diagnostico = meta.GetProperty("Metadata");
        Assert.Equal("restrictions", diagnostico.GetProperty("Stage").GetString());
        Assert.Equal("ConsultarExigenciaTipologia", diagnostico.GetProperty("Operation").GetString());
        if (codigoConocido) Assert.Equal("1064", diagnostico.GetProperty("TechnicalCode").GetString());
        else Assert.Equal(JsonValueKind.Null, diagnostico.GetProperty("TechnicalCode").ValueKind);
        Assert.InRange(diagnostico.GetProperty("TechnicalDetail").GetString()!.Length, 1, 300);
        foreach (var sensible in new[] { "PRIVATE_SENTINEL", "secreto-ficticio", "tabla_privada", "archivo.pdf", "documento.pdf", "PersonaFicticia" })
            Assert.DoesNotContain(sensible, texto);
        var evento = Assert.Single(logger.Eventos);
        Assert.Equal("scrum500-correlacion", evento["RequestId"]);
        Assert.Equal("restrictions", evento["Stage"]);
        Assert.Equal("ConsultarExigenciaTipologia", evento["Operation"]);
        Assert.Equal(fallo.Codigo, evento["ErrorCode"]);
        Assert.Equal("error", evento["MetaStatus"]);
        Assert.Equal(17L, evento["DurationMs"]);
        Assert.Equal(93, evento["UsuarioId"]);
        Assert.Null(logger.ExcepcionRecibida);
        Assert.DoesNotContain("PRIVATE_SENTINEL", string.Join(" ", evento.Values));
        Assert.Contains("PRIVATE_SENTINEL", fallo.InnerException!.Message);
    }

    [Fact]
    public void Resultado_fallido_sin_excepcion_conserva_su_diagnostico_privado_y_no_inventa_codigo()
    {
        var fallo = new FalloActualizacionTipologiaException("TIPDOC-UPD-RESTRICTION-CHECK-FAILED", "restrictions",
            "ConsultarExigenciaTipologia", mensajeInterno: Privado);
        var resultado = new ErrorActualizacionTipologiaFactory(new LoggerCaptura()).CrearRespuestaError(fallo.Codigo,
            "corr-resultado", "endpoint", "ActualizarTipologiaWorkflowRadicacion", 1, causa: fallo);
        Assert.Null(resultado.Respuesta.meta!.Metadata!["TechnicalCode"]);
        Assert.Equal(Privado, fallo.MensajeInterno);
        Assert.DoesNotContain("PRIVATE_SENTINEL", JsonSerializer.Serialize(resultado.Respuesta));
    }

    [Fact]
    public void Codigo_y_contexto_no_controlados_no_se_reflejan_y_logging_fallido_no_sustituye_el_error()
    {
        var logger = new LoggerCaptura { Fallar = true };
        var resultado = new ErrorActualizacionTipologiaFactory(logger).CrearRespuestaError(Privado, "token=privado",
            Privado, Privado, 3, causa: new IOException(Privado), campo: Privado);
        Assert.Equal(500, resultado.EstadoHttp);
        Assert.Equal("TIPDOC-UPD-UNEXPECTED", resultado.Respuesta.message);
        Assert.Null(resultado.Respuesta.meta!.Metadata!["Stage"]);
        Assert.Null(resultado.Respuesta.meta.Metadata["Operation"]);
        Assert.Equal("unavailable", resultado.Respuesta.meta.Metadata["LoggingStatus"]);
        Assert.NotEqual("token=privado", resultado.Respuesta.meta.RequestId);
        Assert.DoesNotContain("PRIVATE_SENTINEL", JsonSerializer.Serialize(resultado.Respuesta));
    }

    private sealed class LoggerCaptura : ILogger<ErrorActualizacionTipologiaFactory>
    {
        public List<Dictionary<string, object?>> Eventos { get; } = [];
        public Exception? ExcepcionRecibida { get; private set; }
        public bool Fallar { get; init; }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (Fallar) throw new IOException(Privado);
            ExcepcionRecibida = exception;
            Eventos.Add(((IEnumerable<KeyValuePair<string, object?>>)state!).ToDictionary(x => x.Key, x => x.Value));
        }
    }
}
