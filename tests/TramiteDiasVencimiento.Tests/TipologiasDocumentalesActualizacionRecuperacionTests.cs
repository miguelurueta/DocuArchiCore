using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales.Actualizacion;
using MiApp.Services.Service.GestorDocumental.TipologiasDocumentales.Actualizacion;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionRecuperacionTests
{
    [Fact]
    public async Task Documento_sin_expediente_y_sin_journals_no_bloquea_ni_invoca_archivos_o_sql_de_recuperacion()
    {
        var ubicaciones = new Mock<IUbicacionesRecuperacionTipologiaRepository>(MockBehavior.Strict);
        ubicaciones.Setup(x => x.ConsultarUbicacionesConfiguradasAsync("DA_TEST", It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<UbicacionRecuperacionTipologia>());
        var archivos = new Mock<IRegistroDurableXmlTipologia>(MockBehavior.Strict);
        var sql = new Mock<IUnidadSqlActualizacionTipologia>(MockBehavior.Strict);
        var explorador = new Mock<IExploradorManifiestosTipologia>(MockBehavior.Strict);
        await new RecuperadorActualizacionTipologia(ubicaciones.Object, explorador.Object, archivos.Object, sql.Object)
            .RecuperarAntesDeOperacionAsync(Preparacion(), default);
        archivos.VerifyNoOtherCalls(); sql.VerifyNoOtherCalls(); explorador.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Ruta_de_journal_no_acreditada_en_los_recursos_sql_no_se_abre()
    {
        var preparacion = Preparacion();
        var ubicaciones = new Mock<IUbicacionesRecuperacionTipologiaRepository>(MockBehavior.Strict);
        ubicaciones.Setup(x => x.ConsultarUbicacionesConfiguradasAsync("DA_TEST", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new("DA_TEST", Path.GetTempPath())]);
        var candidato = new CandidatoRecuperacionTipologia(Path.Combine(Path.GetTempPath(), "otra-ubicacion", Guid.NewGuid().ToString("N") + ".json"), new()
        { Identidad = new() { IdOperacion = Guid.NewGuid(), AliasDocumental = "DA_TEST", NombreGabinete = "gab_prueba", IdDocumento = 123 } });
        var explorador = new Mock<IExploradorManifiestosTipologia>(MockBehavior.Strict);
        explorador.Setup(x => x.ExplorarManifiestosPendientesAsync(It.IsAny<UbicacionRecuperacionTipologia>(), It.IsAny<CancellationToken>())).Returns(Candidatos(candidato));
        var sql = new Mock<IUnidadSqlActualizacionTipologia>(MockBehavior.Strict);
        sql.Setup(x => x.ResolverRecursosRecuperacionAsync("DA_TEST", candidato.Manifiesto, It.IsAny<CancellationToken>()))
            .ReturnsAsync([new() { IdExpediente = 1, AplicaXml = true, RutaXml = Path.Combine(Path.GetTempPath(), "autorizado.xml") }]);
        var archivos = new Mock<IRegistroDurableXmlTipologia>(MockBehavior.Strict);
        var error = await Assert.ThrowsAsync<FalloActualizacionTipologiaException>(() =>
            new RecuperadorActualizacionTipologia(ubicaciones.Object, explorador.Object, archivos.Object, sql.Object)
                .RecuperarAntesDeOperacionAsync(preparacion, default));
        Assert.Equal("TIPDOC-UPD-RECOVERY-PENDING", error.Codigo);
        archivos.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Servicio_propio_invoca_recuperacion_al_arrancar_y_se_detiene_sin_worker_de_almacenamiento()
    {
        var inicio = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var recuperador = new Mock<IRecuperadorActualizacionTipologia>(MockBehavior.Strict);
        recuperador.Setup(x => x.RecuperarUbicacionesConfiguradasAsync(It.IsAny<CancellationToken>())).Returns(() =>
        { inicio.TrySetResult(); return Task.FromResult(new ResultadoBarridoRecuperacionTipologia()); });
        using var servicios = new ServiceCollection().AddScoped(_ => recuperador.Object).BuildServiceProvider();
        using var worker = new ServicioInicioRecuperacionTipologia(servicios.GetRequiredService<IServiceScopeFactory>(), NullLogger<ServicioInicioRecuperacionTipologia>.Instance);
        await worker.StartAsync(default);
        await inicio.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await worker.StopAsync(default);
        recuperador.Verify(x => x.RecuperarUbicacionesConfiguradasAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static PreparacionTransaccionalTipologia Preparacion() => new()
    {
        Actor = new() { AliasDocumental = "DA_TEST", UsuarioGestionId = 7, Contexto = "RADICACION" },
        Plan = new() { Anterior = new() { IdDocumento = 123, IdRegistroProduccionDocumental = 456, NombreGabinete = "gab_prueba" } }
    };

    private static async IAsyncEnumerable<CandidatoRecuperacionTipologia> Candidatos(CandidatoRecuperacionTipologia candidato)
    { yield return candidato; await Task.CompletedTask; }
}
