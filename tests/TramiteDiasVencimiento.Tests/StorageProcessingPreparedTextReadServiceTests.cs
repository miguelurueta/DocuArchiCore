using MiApp.Models.Models.DocumentProcessing.Core;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Pruebas de unidad con dobles de interfaces; no se presentan como integración SQL ni E2E.
public sealed class StorageProcessingPreparedTextReadServiceTests
{
    [Theory]
    [InlineData("OCR")]
    [InlineData("OFFICE")]
    public async Task Resultado_comun_conserva_referencias_orden_y_pagina_desconocida(string procesador)
    {
        var f = new Escenario(procesador);
        var resultado = await f.LeerAsync(["fragmento-b", "fragmento-a"]);
        Assert.Equal(new[] { "fragmento-b", "fragmento-a" }, resultado.Select(r => r.ReferenceKey));
        Assert.Null(resultado[0].PageNumber); Assert.Equal(2, resultado[1].PageNumber);
        Assert.All(resultado, r => Assert.Equal(procesador, r.Processor));
        f.Autorizacion.Verify(a => a.PuedeLeerDocumentoAsync(31, "gab", 7, "da", It.IsAny<CancellationToken>()), Times.Exactly(2));
        f.Consultas.Verify(q => q.ConsultarFragmentosAsync(f.Identidad, 10, 41, 80, procesador, null, 3, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Referencia_ajena_no_lee_texto_ni_fabrica_un_fragmento()
    {
        var f = new Escenario();
        Assert.Equal("STORAGE_PROCESSING_PREPARED_REFERENCE_INVALID", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.LeerAsync(["ajeno"]))).Code);
        f.Consultas.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("otra-version", "e1")]
    [InlineData("v1", "otra-extraccion")]
    public async Task Version_o_extraccion_distinta_no_lee_resultados_historicos(string version, string extraccion)
    {
        var f = new Escenario();
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => f.Servicio.LeerFragmentosPreparadosAsync(f.Identidad, 31, version, extraccion, ["fragmento-a"]));
        Assert.Equal("STORAGE_PROCESSING_PREPARED_STALE", error.Code); f.Consultas.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Artefacto_ausente_se_rechaza_y_no_se_convierte_en_texto_vacio_exitoso()
    {
        var f = new Escenario(); f.Trabajos.Setup(j => j.ListArtifactsAsync(20, "da")).ReturnsAsync(Array.Empty<DocumentProcessingArtifact>());
        Assert.Equal("STORAGE_PROCESSING_PREPARED_ARTIFACT_MISSING", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.LeerAsync(["fragmento-a"]))).Code);
        f.Consultas.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Filas_de_otro_artefacto_o_pagina_no_se_entregan()
    {
        var f = new Escenario(); f.Filas[0].ArtifactId = 999;
        Assert.Equal("STORAGE_PROCESSING_PREPARED_REFERENCE_INVALID", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.LeerAsync(["fragmento-a"]))).Code);
    }

    [Fact]
    public async Task Revocacion_antes_de_consultar_no_lee_disponibilidad()
    {
        var f = new Escenario(); f.Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(31, "gab", 7, "da", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.Equal("SOL_CTX_FORBIDDEN", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.LeerAsync(["fragmento-a"]))).Code);
        f.Disponibilidad.VerifyNoOtherCalls(); f.Consultas.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Revocacion_durante_la_lectura_descarta_el_texto_ya_consultado()
    {
        var f = new Escenario(); f.Autorizacion.SetupSequence(a => a.PuedeLeerDocumentoAsync(31, "gab", 7, "da", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true).ReturnsAsync(false);
        Assert.Equal("SOL_CTX_FORBIDDEN", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.LeerAsync(["fragmento-a"]))).Code);
        f.Consultas.Verify(q => q.ConsultarFragmentosAsync(f.Identidad, 10, 41, 80, "OCR", null, 3, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Cambio_de_observacion_durante_lectura_rechaza_toda_la_entrega()
    {
        var f = new Escenario(); f.Disponibilidad.SetupSequence(d => d.ConsultarDisponibilidadPersistidaAsync(f.Identidad, 2000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(f.Estado).ReturnsAsync(f.Estado with { Sello = "nuevo-sello" });
        Assert.Equal("STORAGE_PROCESSING_OBSERVATION_CONFLICT", (await Assert.ThrowsAsync<StorageProcessingException>(() => f.LeerAsync(["fragmento-a"]))).Code);
    }

    [Fact]
    public async Task Causa_inesperada_se_conserva_sin_usar_su_mensaje_como_codigo()
    {
        var f = new Escenario(); var causa = new InvalidOperationException("password=secreto-controlado; C:\\privado\\archivo.pdf");
        f.Consultas.Setup(q => q.ConsultarFragmentosAsync(f.Identidad, 10, 41, 80, "OCR", null, 3, It.IsAny<CancellationToken>())).ThrowsAsync(causa);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => f.LeerAsync(["fragmento-a"]));
        Assert.Equal("STORAGE_PROCESSING_PREPARED_READ_FAILED", error.Code); Assert.Same(causa, error.InnerException);
    }

    [Fact]
    public async Task Cancelacion_no_se_convierte_en_fallo_documental()
    {
        var f = new Escenario(); using var cancelacion = new CancellationTokenSource(); cancelacion.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Servicio.LeerFragmentosPreparadosAsync(f.Identidad, 31, "v1", "e1", ["fragmento-a"], cancelacion.Token));
        f.Autorizacion.VerifyNoOtherCalls(); f.Consultas.VerifyNoOtherCalls();
    }

    private sealed class Escenario
    {
        internal readonly StorageProcessingIdentity Identidad = new(new("da", "scope"), "gab", 7);
        internal readonly Mock<IDisponibilidadPersistidaProcesamientoService> Disponibilidad = new(MockBehavior.Strict);
        internal readonly Mock<IStorageProcessingIntentRepository> Intenciones = new(MockBehavior.Strict);
        internal readonly Mock<IStorageProcessingDispatchRepository> Despachos = new(MockBehavior.Strict);
        internal readonly Mock<IDocumentProcessingRepository> Trabajos = new(MockBehavior.Strict);
        internal readonly Mock<IStorageProcessingTextQueryRepository> Consultas = new(MockBehavior.Strict);
        internal readonly Mock<IStorageProcessingReadAuthorizationRepository> Autorizacion = new(MockBehavior.Strict);
        internal readonly DisponibilidadPersistidaDocumento Estado = new("ready", null, "v1", "e1", [new("fragmento-a", "41", 2, 0), new("fragmento-b", "41", null, 1)], false, "sello");
        internal readonly StorageProcessingQueryChunk[] Filas;
        internal readonly StorageProcessingPreparedTextReadService Servicio;

        internal Escenario(string procesador = "OCR")
        {
            Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(31, "gab", 7, "da", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            Disponibilidad.Setup(d => d.ConsultarDisponibilidadPersistidaAsync(Identidad, 2000, It.IsAny<CancellationToken>())).ReturnsAsync(Estado);
            Intenciones.Setup(i => i.LatestAsync(Identidad, It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingIntent
                { Id = 10, ScopeKey = "scope", Cabinet = "gab", DocumentId = 7, ManifestId = 5, ContentVersion = "v1", DedupeKey = "e1", Status = "ready" });
            Despachos.Setup(d => d.GetAsync(Identidad, 10, 41, It.IsAny<CancellationToken>())).ReturnsAsync(new StorageProcessingDispatch { DocprocJobId = 20, ProcessorType = procesador });
            Trabajos.Setup(j => j.ListArtifactsAsync(20, "da")).ReturnsAsync(new[] { new DocumentProcessingArtifact { Id = 70, DocprocJobId = 20, ArtifactType = "plain_text", ProcessorArtifactId = 80 } });
            Filas = new[] { (Id: "fragmento-a", Page: (int?)2), (Id: "fragmento-b", Page: (int?)null) }.Select((r, i) => new StorageProcessingQueryChunk
                { IntentId = 10, ManifestFileId = 41, DocprocJobId = 20, ArtifactId = 80, Processor = procesador, ChunkId = i + 1,
                    ReferenceKey = r.Id, PageNumber = r.Page, Text = "evidencia común " + r.Id }).ToArray();
            Consultas.Setup(q => q.ConsultarFragmentosAsync(Identidad, 10, 41, 80, procesador, null, 3, It.IsAny<CancellationToken>())).ReturnsAsync(Filas);
            Servicio = new(Disponibilidad.Object, Intenciones.Object, Despachos.Object, Trabajos.Object, Consultas.Object, Autorizacion.Object);
        }
        internal Task<IReadOnlyList<StorageProcessingQueryChunk>> LeerAsync(IReadOnlyList<string> refs) => Servicio.LeerFragmentosPreparadosAsync(Identidad, 31, "v1", "e1", refs);
    }
}
