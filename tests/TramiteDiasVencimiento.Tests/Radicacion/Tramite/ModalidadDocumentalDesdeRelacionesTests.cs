using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.Repository.Repositorio.GestorDocumental.Expedientes;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed partial class RegistrarRadicacionEntranteServiceTests
{
    [Fact]
    public async Task ModalidadDocumental_ConfiguracionSigueModuloFuncionalAunqueRelacionadoSeaTres()
    {
        var fx = await PrepararFixtureRelacionadoAsync();
        fx.ConfiguracionPlantillaService.Invocations.Clear();
        var request = BuildRequest();
        request.radicadoRelacionados = [new() { consecutivoRelacionadohijo = "REF-1" }];
        var respuesta = await fx.Service.RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 2);
        Assert.True(respuesta.success, respuesta.message);
        fx.ConfiguracionPlantillaService.Verify(r => r.SolicitaConfiguracionPlantillaAsync(100, 2, "DA"), Times.Once);
        fx.ConfiguracionPlantillaService.Verify(r => r.SolicitaConfiguracionPlantillaAsync(100, 3, "DA"), Times.Never);
    }

    public static IEnumerable<object[]> CombinacionesModalidadDocumental()
    {
        foreach (var expediente in new[] { false, true })
        foreach (var relacionados in new[] { false, true })
        foreach (var internaExterna in new[] { 1, 2 })
        foreach (var modalidadRecibida in new[] { 1, 2 })
            yield return [expediente, relacionados, internaExterna, modalidadRecibida];
    }

    [Theory]
    [MemberData(nameof(CombinacionesModalidadDocumental))]
    public async Task ModalidadDocumental_DerivaVinculosValidadosSinUsarlosComoClaveDeConfiguracion(
        bool expediente, bool relacionados, int internaExterna, int modalidadRecibida)
    {
        var fx = await PrepararFixtureRelacionadoAsync();
        fx.ConfiguracionPlantillaService.Invocations.Clear();
        var lector = new Mock<IExpedienteRepository>();
        lector.Setup(r => r.GetByIdAsync(90, "DA")).ReturnsAsync(ExpedienteDePrueba());
        fx.RepositorioExpediente = lector.Object;
        var request = BuildRequest();
        request.TipoRadicado.IdTipoRadicado = internaExterna;
        request.TipoRadicado.TipoRadicacion = internaExterna == 1 ? "EXTERNA" : "INTERNA";
        request.TipoPlantillaRadicado.IdTipoPlantillaRdicado = modalidadRecibida;
        request.TipoPlantillaRadicado.TipoPlantillaRadicado = "VALOR-CLIENTE";
        request.Campos.Add(new() { NombreCampo = "PLACA", Valor = "ABC123" });
        if (expediente) request.expedienteRelacionado = new() { idExpediente = 90 };
        if (relacionados) request.radicadoRelacionados = [new() { consecutivoRelacionadohijo = "REF-1" }];

        var respuesta = await CrearServicioConContexto(fx).RegistrarRadicacionEntranteAsync(request, 10, "DA", "127.0.0.1", 1);

        Assert.True(respuesta.success, respuesta.message);
        var llamada = Assert.Single(fx.RegistrarRepo.Invocations.Where(i => i.Method.Name == "RegistrarRadicacionEntranteAsync"));
        var canonica = Assert.IsType<RegistrarRadicacionEntranteRequestDto>(llamada.Arguments[0]);
        var modalidad = relacionados ? 3 : expediente ? 2 : 1;
        Assert.Equal(modalidad, canonica.TipoPlantillaRadicado.IdTipoPlantillaRdicado);
        Assert.Equal(modalidad == 3 ? "RELACIONADO" : modalidad == 2 ? "ANEXO" : "NUEVO", canonica.TipoPlantillaRadicado.TipoPlantillaRadicado);
        Assert.Equal(internaExterna, canonica.TipoRadicado.IdTipoRadicado);
        Assert.Equal(request.TipoRadicado.TipoRadicacion, canonica.TipoRadicado.TipoRadicacion);
        Assert.Equal(expediente ? 90 : 0, canonica.expedienteRelacionado.idExpediente);
        Assert.Equal(relacionados ? 1 : 0, canonica.radicadoRelacionados.Count);
        if (expediente) Assert.Equal("EXP-90", canonica.expedienteRelacionado.Expediente);
        if (relacionados) Assert.Equal(200, canonica.radicadoRelacionados[0].idregistroradicadohijo);
        Assert.Equal(modalidadRecibida, request.TipoPlantillaRadicado.IdTipoPlantillaRdicado);
        Assert.Equal("VALOR-CLIENTE", request.TipoPlantillaRadicado.TipoPlantillaRadicado);
        Assert.Equal("ABC123", Assert.Single(canonica.Campos.Where(c => c.NombreCampo == "PLACA")).Valor);
        Assert.Equal("ABC123", Assert.Single(request.Campos.Where(c => c.NombreCampo == "PLACA")).Valor);
        fx.ConfiguracionPlantillaService.Verify(r => r.SolicitaConfiguracionPlantillaAsync(100, 1, "DA"), Times.Once);
        Assert.Single(fx.ConfiguracionPlantillaService.Invocations);
    }
}
