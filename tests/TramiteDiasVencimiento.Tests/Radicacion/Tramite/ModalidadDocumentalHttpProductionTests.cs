using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    // HTTP serializado en Production con repositorios dobles; no crea radicados en la base de negocio.
    [Theory]
    [InlineData(false, false, 1, 1)]
    [InlineData(true, false, 1, 2)]
    [InlineData(false, true, 1, 3)]
    [InlineData(true, true, 1, 3)]
    [InlineData(false, false, 2, 1)]
    [InlineData(true, false, 2, 2)]
    [InlineData(false, true, 2, 3)]
    [InlineData(true, true, 2, 3)]
    public async Task ModalidadHttpProduction_ConservaContratoYSeparaVinculosDeConfiguracion(
        bool expediente, bool relacionados, int moduloFuncional, int modalidadEsperada)
    {
        var fx = await PrepararFixtureRelacionadoAsync();
        var lector = new Mock<IExpedienteRepository>();
        lector.Setup(r => r.GetByIdAsync(90, "DA")).ReturnsAsync(ExpedienteDePrueba());
        fx.RepositorioExpediente = lector.Object;
        var request = BuildRequest();
        request.TipoRadicado.IdTipoRadicado = 2;
        request.TipoRadicado.TipoRadicacion = "INTERNA";
        request.TipoPlantillaRadicado.IdTipoPlantillaRdicado = modalidadEsperada == 1 ? 2 : 1;
        var modalidadCliente = request.TipoPlantillaRadicado.IdTipoPlantillaRdicado;
        if (expediente) request.expedienteRelacionado = new() { idExpediente = 90 };
        if (relacionados) request.radicadoRelacionados = [new() { consecutivoRelacionadohijo = "REF-1" }];
        var (app, cliente, logs) = await IniciarHostPropietario(fx);
        await using var servidor = app;
        using var http = cliente;

        using var respuesta = await http.PostAsJsonAsync(
            $"/api/radicacion/registrar-entrante?tipoModuloRadicacion={moduloFuncional}", request);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var raiz = json.RootElement;
        Assert.True(raiz.GetProperty("success").GetBoolean());
        Assert.Equal("RAD-TEST-1", raiz.GetProperty("data").GetProperty("ConsecutivoRadicado").GetString());
        Assert.True(raiz.TryGetProperty("message", out _));
        Assert.True(raiz.TryGetProperty("errors", out _));
        var alta = Assert.Single(fx.RegistrarRepo.Invocations.Where(i => i.Method.Name == "RegistrarRadicacionEntranteAsync"));
        var canonica = Assert.IsType<RegistrarRadicacionEntranteRequestDto>(alta.Arguments[0]);
        Assert.Equal(modalidadEsperada, canonica.TipoPlantillaRadicado.IdTipoPlantillaRdicado);
        Assert.Equal(2, canonica.TipoRadicado.IdTipoRadicado);
        Assert.Equal("INTERNA", canonica.TipoRadicado.TipoRadicacion);
        Assert.Equal(moduloFuncional, canonica.tipoModuloRadicacion);
        Assert.Equal(expediente ? 90 : 0, canonica.expedienteRelacionado.idExpediente);
        Assert.Equal(relacionados ? 1 : 0, canonica.radicadoRelacionados.Count);
        fx.ConfiguracionPlantillaService.Verify(r => r.SolicitaConfiguracionPlantillaAsync(100, moduloFuncional, "DA"), Times.Once);
        Assert.Single(fx.ConfiguracionPlantillaService.Invocations);
        Assert.Equal(modalidadCliente, request.TipoPlantillaRadicado.IdTipoPlantillaRdicado);
        // El fixture usa soporte documental con requiere_respuesta=1: su aviso preexistente debe conservarse.
        var aviso = Assert.Single(logs.Entries);
        Assert.Equal("RADICACION_SOPORTE_RESPUESTA_OMITIDA", aviso.Fields["ErrorCode"]);
        Assert.Equal("WARNING", aviso.Fields["MetaStatus"]);
        Assert.Null(aviso.Exception);
    }

    [Theory]
    [InlineData(true, "RADICACION_EXPEDIENTE_NOT_FOUND")]
    [InlineData(false, "RADICACION_RELACION_INCONSISTENT")]
    public async Task ModalidadHttpProduction_AmbosVinculosInvalidosNoPermiteAltaParcial(
        bool expedienteInexistente, string codigoEsperado)
    {
        var fx = await PrepararFixtureRelacionadoAsync();
        var lector = new Mock<IExpedienteRepository>();
        lector.Setup(r => r.GetByIdAsync(90, "DA"))
            .ReturnsAsync(expedienteInexistente ? null : ExpedienteDePrueba());
        fx.RepositorioExpediente = lector.Object;
        var request = BuildRequest();
        request.expedienteRelacionado = new() { idExpediente = 90 };
        request.radicadoRelacionados = [new() { consecutivoRelacionadohijo = "REF-1", idregistroradicadohijo = 999 }];
        var (app, cliente, logs) = await IniciarHostPropietario(fx);
        await using var servidor = app;
        using var http = cliente;

        using var respuesta = await http.PostAsJsonAsync("/api/radicacion/registrar-entrante?tipoModuloRadicacion=1", request);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var raiz = json.RootElement;
        Assert.False(raiz.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
        var error = raiz.GetProperty("errors")[0];
        Assert.Equal(codigoEsperado, error.GetProperty("Code").GetString());
        Assert.Equal(raiz.GetProperty("message").GetString(), error.GetProperty("UserMessage").GetString());
        var meta = raiz.GetProperty("meta");
        var evento = Assert.Single(logs.Entries);
        Assert.Equal(meta.GetProperty("RequestId").GetString(), evento.Fields["RequestId"]);
        foreach (var campo in new[] { "Stage", "Operation", "TechnicalCode", "TechnicalDetail" })
            Assert.False(string.IsNullOrWhiteSpace(meta.GetProperty("Metadata").GetProperty(campo).GetString()));
        Assert.Empty(fx.ParametrosService.Invocations);
        Assert.Empty(fx.ConfiguracionPlantillaService.Invocations);
        ComprobarSinEscrituras(fx);
    }
}
