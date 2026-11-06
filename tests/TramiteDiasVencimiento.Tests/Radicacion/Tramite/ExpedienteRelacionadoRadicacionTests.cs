using MiApp.DTOs.DTOs.Errors;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.TipoTramite;
using Moq;
using Xunit;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MiApp.DTOs.DTOs.GestorDocumental.Expedientes;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using MiApp.Services.Service.Radicacion.Tramite;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [Fact]
    public async Task ExpedienteObligatorioAusenteRechazaAntesDePersistir()
    {
        var fx = BuildFixture(RespuestaAltaPrueba());
        var tipo = BuildTipoDocEntrante(3); tipo.obliga_exp_radicado = 1;
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA"))
            .ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = tipo });
        var result = await fx.Service.RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1);
        Assert.False(result.success);
        Assert.Equal("RADICACION_EXPEDIENTE_REQUIRED", Assert.IsType<AppError>(Assert.Single(result.errors!)).Code);
        ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData(1, 3)] [InlineData(2, 1)] [InlineData(3, 2)]
    public async Task ExpedienteObligatorioUsaConfiguracionBackendEnTodasLasModalidades(int moduloBackend, int moduloCliente)
    {
        var fx = PrepararFixtureExpediente(1, moduloBackend);
        var respuesta = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", moduloCliente);
        Assert.Equal("RADICACION_EXPEDIENTE_REQUIRED", Assert.IsType<AppError>(Assert.Single(respuesta.errors!)).Code);
        Assert.Empty(fx.ParametrosService.Invocations);
        ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public async Task ExpedienteOpcionalAusenteConservaAltaSinLector(int modulo)
    {
        var fx = PrepararFixtureExpediente(0, modulo);
        var respuesta = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1);
        Assert.True(respuesta.success);
    }

    [Theory]
    [InlineData(0, 1)] [InlineData(0, 2)] [InlineData(0, 3)]
    [InlineData(1, 1)] [InlineData(1, 2)] [InlineData(1, 3)]
    public async Task ExpedienteValidoUsaCodigoBackendYSoloModificaSolicitudCanonica(int obligatorio, int modulo)
    {
        var fx = PrepararFixtureExpediente(obligatorio, modulo);
        var lector = new Mock<IExpedienteRepository>();
        lector.Setup(r => r.GetByIdAsync(90, "DA")).ReturnsAsync(ExpedienteDePrueba());
        fx.RepositorioExpediente = lector.Object;
        var request = BuildRequest(); request.expedienteRelacionado = new() { idExpediente = 90, Expediente = "texto-cliente-no-confiable" };
        var respuesta = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        Assert.True(respuesta.success);
        var invocacion = Assert.Single(fx.RegistrarRepo.Invocations);
        var canonico = Assert.IsType<RegistrarRadicacionEntranteRequestDto>(invocacion.Arguments[0]);
        Assert.Equal(90, canonico.expedienteRelacionado.idExpediente);
        Assert.Equal("EXP-90", canonico.expedienteRelacionado.Expediente);
        Assert.Equal("texto-cliente-no-confiable", request.expedienteRelacionado.Expediente);
        lector.Verify(r => r.GetByIdAsync(90, "DA"), Times.Once);
    }

    [Fact]
    public async Task ExpedienteOpcionalConCampoDinamicoCeroSigueSinSeleccion()
    {
        var fx = PrepararFixtureExpediente(0, 3); var request = BuildRequest();
        request.Campos.Add(new() { NombreCampo = "id_Expediente", Valor = "0" });
        var respuesta = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        Assert.True(respuesta.success);
    }

    [Theory]
    [InlineData(-1, "", false)] [InlineData(0, "EXP-90", false)] [InlineData(0, "", true)]
    public async Task ExpedienteSinIdentidadValidaNoSeAceptaAunqueSeaOpcional(int id, string texto, bool dinamico)
    {
        var fx = PrepararFixtureExpediente(0, 3);
        var request = BuildRequest(); request.expedienteRelacionado = new() { idExpediente = id, Expediente = texto };
        if (dinamico) request.Campos.Add(new() { NombreCampo = "Expediente", Valor = "EXP-90" });
        var respuesta = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        Assert.Equal("RADICACION_EXPEDIENTE_INVALID", Assert.IsType<AppError>(Assert.Single(respuesta.errors!)).Code);
        ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData("ausente", "NOT_FOUND")]
    [InlineData("inactivo", "NOT_AVAILABLE")]
    [InlineData("otro-id", "INCONSISTENT")]
    [InlineData("sin-codigo", "INCONSISTENT")]
    public async Task ExpedienteInformadoDebeExistirEstarActivoYSerCoherente(string caso, string motivo)
    {
        var fx = PrepararFixtureExpediente(0, 3);
        var lector = new Mock<IExpedienteRepository>();
        lector.Setup(r => r.GetByIdAsync(90, "DA")).ReturnsAsync(caso switch
        {
            "ausente" => null,
            "inactivo" => ExpedienteDePrueba(estado: 0),
            "otro-id" => ExpedienteDePrueba(id: 91),
            _ => ExpedienteDePrueba(codigo: " ")
        });
        fx.RepositorioExpediente = lector.Object;
        var request = BuildRequest(); request.expedienteRelacionado = new() { idExpediente = 90 };
        var respuesta = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        Assert.Equal("RADICACION_EXPEDIENTE_" + motivo, Assert.IsType<AppError>(Assert.Single(respuesta.errors!)).Code);
        ComprobarSinEscrituras(fx);
    }

    [Fact]
    public async Task ExpedienteInformadoSinLectorRechazaDeFormaControlada()
    {
        var fx = PrepararFixtureExpediente(0, 3);
        var request = BuildRequest(); request.expedienteRelacionado = new() { idExpediente = 90 };
        var respuesta = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        Assert.Equal("RADICACION_EXPEDIENTE_DEPENDENCY_UNAVAILABLE", Assert.IsType<AppError>(Assert.Single(respuesta.errors!)).Code);
        ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public async Task ExpedienteConCapacidadDiagnosticaConservaCausaDisponibleOSuAusencia(bool conCausa)
    {
        var fx = PrepararFixtureExpediente(1, 3);
        var lector = new Mock<IExpedienteRepository>();
        var causa = conCausa ? new TimeoutException("password=private-expediente-sentinel") : null;
        lector.As<IConsultaExpedienteRadicacionConDiagnostico>()
            .Setup(r => r.ConsultarExpedienteParaRadicacionAsync(90, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .Callback<int, string, DatabaseOperationDiagnostics>((_, _, d) => d.Capture("read-expediente-radicacion", causa))
            .ReturnsAsync(new AppResponses<ExpedienteDetalleDto?> { success = false, message = "raw-private-expediente-sentinel" });
        fx.RepositorioExpediente = lector.Object;
        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { TraceIdentifier = "expediente-causa" } };
        var request = BuildRequest(); request.expedienteRelacionado = new() { idExpediente = 90 };
        var respuesta = await CrearServicioConContexto(fx, accessor: accessor).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);
        var diagnostico = Assert.IsType<DatabaseOperationDiagnostics>(accessor.HttpContext.Items["RadicacionExpedienteDiagnostico"]);
        Assert.True(diagnostico.Failed); Assert.Same(causa, diagnostico.Cause);
        Assert.Equal("expediente-causa", respuesta.meta!.RequestId);
        Assert.DoesNotContain("private-expediente-sentinel", JsonSerializer.Serialize(respuesta));
        if (conCausa) Assert.Contains("tiempo", respuesta.meta.Metadata!["TechnicalDetail"]!.ToString());
        else Assert.Equal("EXPEDIENTE_LOOKUP_CAUSE_UNAVAILABLE", respuesta.meta.Metadata!["TechnicalCode"]);
        lector.Verify(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        ComprobarSinEscrituras(fx);
    }

    [Fact]
    public async Task FalloDeLoggerNoReemplazaLaCausaDeValidacionDelExpediente()
    {
        var fx = PrepararFixtureExpediente(1, 3);
        var causa = new InvalidOperationException("private-logger-expediente-sentinel");
        var logger = new LoggerSoporteFallido(causa);
        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { TraceIdentifier = "expediente-log-fail" } };
        var respuesta = await CrearServicioConContexto(fx, logger: logger, accessor: accessor).RegistrarRadicacionEntranteAsync(BuildRequest(), 10, "DA", "127.0.0.1", 1);
        Assert.Equal("RADICACION_EXPEDIENTE_REQUIRED", Assert.IsType<AppError>(Assert.Single(respuesta.errors!)).Code);
        Assert.Same(causa, accessor.HttpContext.Items["RadicacionExpedienteLoggingFailure"]);
        Assert.DoesNotContain("private-logger-expediente-sentinel", JsonSerializer.Serialize(respuesta));
        ComprobarSinEscrituras(fx);
    }

    [Theory]
    [InlineData("required", "REQUIRED")]
    [InlineData("invalid", "INVALID")]
    [InlineData("missing", "NOT_FOUND")]
    [InlineData("inactive", "NOT_AVAILABLE")]
    [InlineData("timeout", "QUERY_FAILED")]
    [InlineData("unknown", "QUERY_FAILED")]
    [InlineData("result-without-cause", "QUERY_FAILED")]
    public async Task ExpedienteHttpProductionDevuelveErrorSeguroCorrelacionadoSinPersistir(string caso, string motivo)
    {
        var fx = PrepararFixtureExpediente(1, 3);
        const string secreto = "private-expediente-secret SELECT password C:\\secret\\file.txt token=secret";
        var lector = new Mock<IExpedienteRepository>();
        if (caso == "timeout") lector.Setup(r => r.GetByIdAsync(90, "DA")).ThrowsAsync(new InvalidOperationException(secreto, new TimeoutException(secreto)));
        else if (caso == "unknown") lector.Setup(r => r.GetByIdAsync(90, "DA")).ThrowsAsync(new InvalidOperationException(secreto + new string('x', 600)));
        else if (caso == "result-without-cause") lector.As<IConsultaExpedienteRadicacionConDiagnostico>()
            .Setup(r => r.ConsultarExpedienteParaRadicacionAsync(90, "DA", It.IsAny<DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<ExpedienteDetalleDto?> { success = false, message = secreto });
        else lector.Setup(r => r.GetByIdAsync(90, "DA")).ReturnsAsync(caso == "inactive" ? ExpedienteDePrueba(estado: 2) : null);
        fx.RepositorioExpediente = lector.Object;
        var request = BuildRequest();
        if (caso != "required") request.expedienteRelacionado = new() { idExpediente = caso == "invalid" ? -1 : 90, Expediente = secreto };
        var (app, client, logs) = await IniciarHostPropietario(fx); await using var lifetime = app; using var http = client;
        using var respuesta = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", request);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var body = await respuesta.Content.ReadAsStringAsync(); using var documento = JsonDocument.Parse(body); var raiz = documento.RootElement;
        Assert.False(raiz.GetProperty("success").GetBoolean()); Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
        var error = raiz.GetProperty("errors")[0];
        Assert.Equal("RADICACION_EXPEDIENTE_" + motivo, error.GetProperty("Code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("UserMessage").GetString()));
        Assert.Equal(raiz.GetProperty("message").GetString(), error.GetProperty("UserMessage").GetString());
        Assert.Equal("expedienteRelacionado", error.GetProperty("Field").GetString());
        var meta = raiz.GetProperty("meta"); var metadata = meta.GetProperty("Metadata");
        foreach (var campo in new[] { "Stage", "Operation", "TechnicalCode", "TechnicalDetail" }) Assert.False(string.IsNullOrWhiteSpace(metadata.GetProperty(campo).GetString()));
        var evento = Assert.Single(logs.Entries);
        Assert.Equal(meta.GetProperty("RequestId").GetString(), evento.Fields["RequestId"]);
        Assert.Equal("RADICACION_EXPEDIENTE_" + motivo, evento.Fields["ErrorCode"]);
        Assert.True(Convert.ToInt64(evento.Fields["DurationMs"]) >= 0);
        foreach (var prohibido in new[] { "private-expediente", "SELECT password", "secret", "System.TimeoutException" })
        { Assert.DoesNotContain(prohibido, body); Assert.DoesNotContain(prohibido, evento.Message); }
        if (caso == "timeout") Assert.Contains("tiempo", metadata.GetProperty("TechnicalDetail").GetString());
        ComprobarSinEscrituras(fx);
    }

    [Fact]
    public async Task ExpedienteValidoHttpProductionConservaContratoExitoso()
    {
        var fx = PrepararFixtureExpediente(1, 3);
        var lector = new Mock<IExpedienteRepository>(); lector.Setup(r => r.GetByIdAsync(90, "DA")).ReturnsAsync(ExpedienteDePrueba()); fx.RepositorioExpediente = lector.Object;
        var request = BuildRequest(); request.expedienteRelacionado = new() { idExpediente = 90 };
        var (app, client, _) = await IniciarHostPropietario(fx); await using var lifetime = app; using var http = client;
        using var respuesta = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", request);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("RAD-TEST-1", json.RootElement.GetProperty("data").GetProperty("ConsecutivoRadicado").GetString());
    }

    private static Fixture PrepararFixtureExpediente(int obligatorio, int modulo)
    {
        var fx = PrepararFixtureWorkflow(); var tipo = BuildTipoDocEntrante(modulo); tipo.obliga_exp_radicado = obligatorio;
        fx.TipoDocEntranteRepo.Setup(r => r.SolicitaEstructuraTipoDoEntrante(302, "DA")).ReturnsAsync(new AppResponses<TipoDocEntrante> { success = true, data = tipo });
        return fx;
    }

    private static ExpedienteDetalleDto ExpedienteDePrueba(int id = 90, int estado = 1, string codigo = "EXP-90")
        => new() { IdExpediente = id, EstadoExpediente = estado, CodigoUnico = codigo };
}
