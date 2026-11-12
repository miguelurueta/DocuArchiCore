using System.Net;
using System.Text.Json;
using AutoMapper;
using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using MiApp.Services.Service.Radicacion.Tramite;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [Theory]
    [InlineData("2026-11-01", 1, null, "2026-11-03")]
    [InlineData("2026-11-01", 1, "2026-11-02", "2026-11-04")]
    [InlineData("2026-11-02", 1, null, "2026-11-03")]
    [InlineData("2026-12-31", 1, "2027-01-01", "2027-01-04")]
    [InlineData("2026-11-01", 0, null, null)]
    public async Task VencimientoHttpProductionConservaContratoYCalculaCalendarioExplicito(
        string fechaBase, int dias, string? feriado, string? vencimientoEsperado)
    {
        // Servicio y controlador reales; configuración de calendario doblada, sin Docker.
        var plantilla = new Mock<ISystemPlantillaRadicadoR>();
        plantilla.Setup(r => r.ConsultarPlantillaPredeterminadaPorDireccionAsync("DA", MiApp.Models.Models.Radicacion.PlantillaRadicado.DireccionPlantillaRadicacion.Entrante, Moq.It.IsAny<MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics>()))
            .ReturnsAsync(new AppResponses<SystemPlantillaRadicado> { success = true,
                data = new() { id_Plantilla = 67, Nombre_Plantilla_Radicado = "PRUEBA", Tipo_Plantilla = "GEN" } });
        var configuracion = new Mock<ITotalDiasVencimientoTramiteRepository>();
        configuracion.Setup(r => r.SolicitaTotalDiasVencimientoTramite(67, 3, "DA"))
            .ReturnsAsync(new AppResponses<int> { success = true, data = dias });
        var feriados = new Mock<IListaDiasFeriadosTramiteRepository>();
        feriados.Setup(r => r.SolicitaListaDiasFeriados("DA"))
            .ReturnsAsync(new AppResponses<List<string>> { success = true, data = feriado is null ? [] : [feriado] });
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map<FechaLimiteRespuestaDto>(It.IsAny<object>())).Returns((object origen) =>
        {
            var modelo = (FechaLimiteRespuestaModel)origen;
            return new FechaLimiteRespuestaDto { IdPlantilla = modelo.IdPlantilla, IdTipoTramite = modelo.IdTipoTramite,
                DiasVencimiento = modelo.DiasVencimiento, FechaLimiteRespuesta = modelo.FechaLimiteRespuesta };
        });
        var servicio = new FechaLimiteRespuestaService(plantilla.Object, configuracion.Object, feriados.Object, mapper.Object);
        var (app, cliente, _) = await IniciarHostPropietario(PrepararFixtureWorkflow(), servicio);
        await using var servidor = app;
        using var http = cliente;
        using var respuesta = await http.GetAsync("/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=3&fechaBase=" + fechaBase);
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        var raiz = json.RootElement;
        Assert.True(raiz.GetProperty("success").GetBoolean());
        Assert.Equal(vencimientoEsperado is null ? "Sin resultados" : "OK", raiz.GetProperty("message").GetString());
        if (vencimientoEsperado is null)
            Assert.Equal(JsonValueKind.Null, raiz.GetProperty("data").ValueKind);
        else
        {
            var datos = raiz.GetProperty("data");
            Assert.Equal(vencimientoEsperado, datos.GetProperty("FechaLimiteRespuesta").GetString());
            Assert.Equal(3, datos.GetProperty("IdTipoTramite").GetInt32());
            Assert.Equal(67, datos.GetProperty("IdPlantilla").GetInt32());
            Assert.Equal(dias, datos.GetProperty("DiasVencimiento").GetInt32());
        }
    }
}
