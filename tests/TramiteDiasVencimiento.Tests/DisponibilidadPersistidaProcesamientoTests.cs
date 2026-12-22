using Microsoft.Extensions.Options;
using MiApp.Models.Models.DocumentProcessing.Core;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class DisponibilidadPersistidaProcesamientoTests
{
    [Theory]
    [InlineData(false, false, "excluded", false)]
    [InlineData(true, false, "pending", true)]
    [InlineData(true, true, "paused", false)]
    public async Task Ausencia_refleja_politica_sin_crear_trabajos(bool habilitada, bool pausada, string estado, bool preparar)
    {
        var f = new Escenario(); f.Politica(habilitada, pausada);
        f.Intenciones.Setup(i => i.LatestAsync(f.Identidad, It.IsAny<CancellationToken>())).ReturnsAsync((StorageProcessingIntent?)null);
        var resultado = await f.ConsultarAsync();
        Assert.Equal(estado, resultado.Estado); Assert.Equal(preparar, resultado.PuedePreparar);
        Assert.Empty(resultado.Fragmentos); f.Trabajos.VerifyNoOtherCalls(); f.Referencias.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Documento_borrado_no_entrega_referencias_retenidas()
    {
        var f = new Escenario();
        f.Intenciones.Setup(i => i.DocumentExistsAsync(f.Identidad, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var resultado = await f.ConsultarAsync();
        Assert.Equal("stale", resultado.Estado); Assert.Empty(resultado.Fragmentos); f.Referencias.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("accepted", false, "paused")]
    [InlineData("accepted", true, "pending")]
    [InlineData("completed", true, "failed")]
    [InlineData("failed", true, "failed")]
    public async Task Demanda_existente_no_se_duplica_ni_queda_pendiente_tras_finalizar_sin_intencion(string demanda, bool habilitada, string estado)
    {
        var f = new Escenario(); f.Politica(habilitada, false);
        f.Intenciones.Setup(i => i.LatestAsync(f.Identidad, It.IsAny<CancellationToken>())).ReturnsAsync((StorageProcessingIntent?)null);
        f.Preparaciones.Setup(p => p.ConsultarPreparacionDocumentoAsync(f.Identidad, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingBackfill { Id = 25, Revision = 3, Status = demanda });
        var resultado = await f.ConsultarAsync();
        Assert.Equal(estado, resultado.Estado); Assert.False(resultado.PuedePreparar); Assert.Empty(resultado.Fragmentos);
    }

    [Fact]
    public async Task Resultado_vigente_reutiliza_referencias_con_integracion_y_politica_apagadas()
    {
        var f = new Escenario(); f.Politica(false, false); f.Configuracion.Enabled = false;
        var resultado = await f.ConsultarAsync();
        Assert.Equal("ready", resultado.Estado); Assert.False(resultado.PuedePreparar);
        Assert.Equal("content-version", resultado.Version); Assert.Equal("core-dedupe", resultado.Extraccion);
        Assert.Equal("referencia-comun", Assert.Single(resultado.Fragmentos).Id);
        f.Referencias.Verify(r => r.ConsultarFragmentosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Multiarchivo_con_un_pendiente_conserva_cobertura_partial()
    {
        var f = new Escenario();
        f.Despachos.Setup(d => d.FilePageAsync(f.Identidad, 5, 0, 201, It.IsAny<CancellationToken>()))
            .ReturnsAsync([f.Archivo, new() { Id = 9, ManifestId = 3, FileHash = "otro" }]);
        Assert.Equal("partial", (await f.ConsultarAsync()).Estado);
    }

    [Fact]
    public async Task Intencion_cambia_durante_lectura_rechaza_version_anterior()
    {
        var f = new Escenario();
        f.Intenciones.SetupSequence(i => i.LatestAsync(f.Identidad, It.IsAny<CancellationToken>()))
            .ReturnsAsync(f.Intencion).ReturnsAsync(new StorageProcessingIntent { Id = 6, Revision = 1 });
        Assert.Equal("STORAGE_PROCESSING_OBSERVATION_CONFLICT", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.ConsultarAsync())).Code);
    }

    [Fact]
    public async Task Identidad_de_job_ajena_rechaza_antes_de_consultar_fragmentos()
    {
        var f = new Escenario(); f.Trabajo.StoredGabinete = "otro";
        Assert.Equal("STORAGE_PROCESSING_JOB_IDENTITY_MISMATCH", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.ConsultarAsync())).Code);
        f.Referencias.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Referencia_con_texto_se_rechaza_sin_publicar_su_contenido()
    {
        var f = new Escenario(); f.Fragmento.Text = "CANARY_PRIVADO";
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => f.ConsultarAsync());
        Assert.Equal("STORAGE_PROCESSING_REFERENCE_MISMATCH", error.Code); Assert.DoesNotContain("CANARY", error.Message);
    }

    [Fact]
    public async Task Presupuesto_no_trunca_y_declara_ready()
    {
        var f = new Escenario();
        f.Referencias.Setup(r => r.ConsultarReferenciasFragmentosAsync(f.Identidad, 5, 8, 12, "OCR", 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync([f.Fragmento, new() { ReferenceKey = "segundo", IntentId = 5, ManifestFileId = 8, DocprocJobId = 10 }]);
        Assert.Equal("STORAGE_PROCESSING_REFERENCE_BUDGET", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.Servicio.ConsultarDisponibilidadPersistidaAsync(f.Identidad, 1))).Code);
    }

    private sealed class Escenario
    {
        public StorageProcessingIdentity Identidad = new(new("DA", "scope433"), "gab433", 7);
        public StorageProcessingIntent Intencion = new() { Id = 5, ScopeKey = "scope433", Cabinet = "gab433", DocumentId = 7,
            ManifestId = 3, ContentVersion = "content-version", DedupeKey = "core-dedupe", Status = "completed", Revision = 4 };
        public StorageProcessingManifestFile Archivo = new() { Id = 8, ManifestId = 3, FileHash = "hash-confirmado" };
        public DocumentProcessingJob Trabajo = new() { Id = 10, StoredAlias = "DA", StoredGabinete = "gab433", StoredIdDocumento = 7, InputFileHash = "hash-confirmado", Status = "ready" };
        public StorageProcessingQueryChunk Fragmento = new() { ReferenceKey = "referencia-comun", IntentId = 5, ManifestFileId = 8, DocprocJobId = 10 };
        public StorageProcessingOptions Configuracion = new() { Enabled = true, BaseScopes = new() { ["DA"] = "scope433" } };
        public Mock<IStorageProcessingIntentRepository> Intenciones = new();
        public Mock<IStorageProcessingPolicyRepository> Politicas = new();
        public Mock<IStorageProcessingDispatchRepository> Despachos = new();
        public Mock<IDocumentProcessingRepository> Trabajos = new();
        public Mock<IStorageProcessingTextQueryRepository> Referencias = new();
        public Mock<IPreparacionDocumentoProcesamientoRepository> Preparaciones = new();
        public DisponibilidadPersistidaProcesamientoService Servicio;
        public Escenario()
        {
            Politica(true, false);
            Intenciones.Setup(i => i.LatestAsync(Identidad, It.IsAny<CancellationToken>())).ReturnsAsync(Intencion);
            Intenciones.Setup(i => i.DocumentExistsAsync(Identidad, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            Despachos.Setup(d => d.FilePageAsync(Identidad, 5, 0, 201, It.IsAny<CancellationToken>())).ReturnsAsync([Archivo]);
            Despachos.Setup(d => d.GetAsync(Identidad, 5, 8, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new StorageProcessingDispatch { DocprocJobId = 10, ProcessorType = "OCR" });
            Trabajos.Setup(t => t.GetJobAsync(10, "DA")).ReturnsAsync(Trabajo);
            Trabajos.Setup(t => t.ListArtifactsAsync(10, "DA")).ReturnsAsync([new() { Id = 11, DocprocJobId = 10, ArtifactType = "plain_text", ProcessorArtifactId = 12 }]);
            Referencias.Setup(r => r.ConsultarReferenciasFragmentosAsync(Identidad, 5, 8, 12, "OCR", 2001, It.IsAny<CancellationToken>())).ReturnsAsync([Fragmento]);
            Servicio = new(Intenciones.Object, Politicas.Object, Despachos.Object, Trabajos.Object, Referencias.Object, Options.Create(Configuracion), Preparaciones.Object);
        }
        public void Politica(bool habilitada, bool pausada) => Politicas.Setup(p => p.GetAsync(Identidad.Scope, "", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingPolicy { Mode = habilitada ? "enabled" : "disabled", Paused = pausada, Revision = 1 });
        public Task<DisponibilidadPersistidaDocumento> ConsultarAsync() => Servicio.ConsultarDisponibilidadPersistidaAsync(Identidad, 2000);
    }
}
