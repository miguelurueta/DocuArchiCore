using System.Security.Claims;
using DocuArchi.Api.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.DocumentExtraction;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext;
using Moq;
using Xunit;
using BaseEscenario = TramiteDiasVencimiento.Tests.SolicitudDocumentalIndexacionTests.Escenario;

namespace TramiteDiasVencimiento.Tests;

// Reutiliza el caso de uso de metadata y el indexador reales con repositorios/lector doblados.
public sealed class SolicitudDocumentalExtractionServiceTests
{
    [Fact]
    public async Task Preparacion_conserva_ids_y_lectura_reutiliza_asociaciones_sin_escrituras()
    {
        var f = await PrepararAsync();
        var resultado = await f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Base.Actor, "scrum434-unit");
        var documento = Assert.Single(resultado.Documents);
        Assert.Equal("ready", documento.Availability); Assert.Null(documento.Summary);
        Assert.Equal("v434", documento.SourceVersion); Assert.Equal("e434", documento.ExtractionRef);
        Assert.Equal(new[] { "fragmento-434-a", "fragmento-434-b" }, documento.Fragments.Select(r => r.FragmentId));
        Assert.Equal(2, documento.Fragments[0].Page); Assert.Null(documento.Fragments[1].Page);
        Assert.Equal("ready", resultado.AgentContext.ContextStatus);
        Assert.All(resultado.AgentContext.Sources, r => Assert.Equal(resultado.AgentContext.ContextRequestId, r.ContextRequestId));
        Assert.Equal(1, resultado.SourceCoverage.DocumentsWithFragments); Assert.Equal(0, resultado.SourceCoverage.UnpreparedDocuments);
        f.Base.Preparacion.VerifyNoOtherCalls();
        f.Base.Indices.Verify(i => i.GuardarProyeccionAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudContextoProyeccion>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("excluded", "policy_disabled")]
    [InlineData("paused", "operational_pause")]
    [InlineData("pending", "durable_preparation_requested")]
    [InlineData("failed", "extraction_failed")]
    public async Task Ausencia_exclusion_pausa_y_fallo_no_disparan_preparacion_o_lector(string estado, string motivo)
    {
        var f = new BaseEscenario(); f.Estado(estado, motivo);
        var resultado = await f.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Actor, "scrum434-unit");
        var documento = Assert.Single(resultado.Documents);
        Assert.Equal(estado, documento.Availability); Assert.Equal(motivo, documento.AvailabilityReason);
        Assert.Empty(documento.Fragments); Assert.Null(documento.Summary);
        f.Lector.VerifyNoOtherCalls(); f.Preparacion.VerifyNoOtherCalls();
        f.Indices.Verify(i => i.GuardarProyeccionAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudContextoProyeccion>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Resultado_comun_sin_asociacion_no_se_declara_listo_por_metadata()
    {
        var f = new BaseEscenario(); ConfigurarResultado(f);
        var resultado = await f.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Actor, "scrum434-unit");
        var doc = Assert.Single(resultado.Documents);
        Assert.Equal("pending", doc.Availability); Assert.Equal("references_not_prepared", doc.AvailabilityReason);
        Assert.Equal("partial", resultado.AgentContext.ContextStatus); Assert.Empty(doc.Fragments);
        f.Lector.VerifyNoOtherCalls(); f.Preparacion.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Version_anterior_preparada_no_se_usa_como_respaldo()
    {
        var f = await PrepararAsync(); f.Persistido.Documentos[0].SourceVersion = "version-anterior";
        var resultado = await f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Base.Actor, "scrum434-unit");
        var documento = Assert.Single(resultado.Documents);
        Assert.Equal("stale", documento.Availability); Assert.Empty(documento.Fragments);
        Assert.Equal(1, resultado.SourceCoverage.UnpreparedDocuments);
        f.Base.Lector.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Referencia_que_no_corresponde_a_la_respuesta_comun_se_rechaza()
    {
        var f = await PrepararAsync(); f.Textos[0].ReferenceKey = "fragmento-ajeno";
        Assert.Equal("STORAGE_PROCESSING_PREPARED_REFERENCE_INVALID", (await Assert.ThrowsAsync<StorageProcessingException>(() =>
            f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Base.Actor, "scrum434-unit"))).Code);
    }

    [Fact]
    public async Task Revision_concurrente_rechaza_toda_la_salida()
    {
        var f = await PrepararAsync();
        f.Base.Indices.SetupSequence(i => i.ConsultarContextoAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(f.Persistido).ReturnsAsync(new SolicitudContextoPersistido { Contexto = new() { Id = 1, ContextVersion = 99 } });
        Assert.Equal("SOLICITUD_CONTEXTO_REVISION_CONFLICTO", (await Assert.ThrowsAsync<StorageProcessingException>(() =>
            f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Base.Actor, "scrum434-unit"))).Code);
    }

    [Fact]
    public async Task Revocacion_documental_cambia_inventario_y_descarta_el_texto()
    {
        var f = await PrepararAsync();
        f.Base.Lector.Setup(l => l.LeerFragmentosPreparadosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), "v434", "e434", It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .Callback(() => f.Base.Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(31, "gab433", 7, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(false))
            .ReturnsAsync(f.Textos);
        Assert.Equal("SOLICITUD_INDEXACION_INVENTARIO_CAMBIO", (await Assert.ThrowsAsync<StorageProcessingException>(() =>
            f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Base.Actor, "scrum434-unit"))).Code);
    }

    [Fact]
    public async Task Revocacion_de_gabinete_durante_lector_conserva_el_codigo_forbidden()
    {
        var f = await PrepararAsync();
        f.Base.Lector.Setup(l => l.LeerFragmentosPreparadosAsync(It.IsAny<StorageProcessingIdentity>(), It.IsAny<long>(), "v434", "e434", It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .Callback(() => f.Base.Autorizacion.Setup(a => a.ConsultarGabineteVisibleAsync("DA", 31, "gab433", It.IsAny<CancellationToken>())).ReturnsAsync((string?)null))
            .ReturnsAsync(f.Textos);
        Assert.Equal("SOL_CTX_FORBIDDEN", (await Assert.ThrowsAsync<StorageProcessingException>(() =>
            f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Base.Actor, "scrum434-unit"))).Code);
    }

    [Fact]
    public async Task Limite_de_fragmentos_conserva_procedencia_y_partial()
    {
        var f = await PrepararAsync();
        var salida = await f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(fragmentos: 1), f.Base.Actor, "scrum434-unit");
        var documento = Assert.Single(salida.Documents);
        Assert.Single(documento.Fragments); Assert.True(salida.AgentContext.Limits.Truncated);
        Assert.Equal("fragmento-434-a", documento.Fragments[0].FragmentId);
        Assert.Equal("partial", documento.Availability); Assert.Equal("partial", salida.AgentContext.ContextStatus);
    }

    [Theory]
    [InlineData(2, "A🙂B", "A", true)]
    [InlineData(5, "A🙂B\0C", "A🙂BC", false)]
    public async Task Sanitizacion_y_limite_no_dividen_pares_sustitutos(int caracteres, string texto, string esperado, bool truncado)
    {
        var f = await PrepararAsync(); f.Textos[0].Text = texto;
        var salida = await f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(caracteres, 1), f.Base.Actor, "scrum434-unit");
        Assert.Equal(esperado, Assert.Single(salida.Documents).Fragments[0].Text);
        Assert.DoesNotContain('\0', salida.Documents[0].Fragments[0].Text);
        Assert.Equal(truncado || f.Persistido.Fragmentos.Count > 1, salida.AgentContext.Limits.Truncated);
    }

    [Fact]
    public async Task Presupuesto_de_tokens_estimados_es_global_y_no_depende_de_un_modelo_IA()
    {
        var f = await PrepararAsync(); f.Textos[0].Text = new string('a', 20000);
        var salida = await f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(100000), f.Base.Actor, "scrum434-unit");
        Assert.Equal(16000, salida.Documents.Sum(d => d.Fragments.Sum(r => r.Text.Length)));
        Assert.True(salida.AgentContext.Limits.Truncated); Assert.Equal("partial", salida.AgentContext.ContextStatus);
        Assert.All(salida.Documents, d => Assert.Null(d.Summary));
    }

    [Fact]
    public async Task Contexto_vacio_solo_despues_del_inventario_autorizado_completo()
    {
        var f = new BaseEscenario(); f.Listar([]);
        var salida = await f.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Actor, "scrum434-unit");
        Assert.Equal("empty", salida.AgentContext.ContextStatus); Assert.Empty(salida.Documents);
        Assert.True(salida.SourceCoverage.InventoryComplete); f.Lector.VerifyNoOtherCalls(); f.Preparacion.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Resultado_fallido_sin_excepcion_conserva_codigo_tecnico_disponible_y_logs_seguros()
    {
        var f = new BaseEscenario(); var consulta = new Mock<ISolicitudDocumentalContextService>(MockBehavior.Strict);
        consulta.Setup(c => c.ConsultarContextoSolicitudAsync(It.IsAny<SolicitudDocumentalContextRequestDto>(), f.Actor, "scrum434-causa", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AppResponses<SolicitudDocumentalContextResponseDto> { success = false, message = "GD_LISTA_DOCUMENTOS_QUERY_ERROR",
                meta = new() { RequestId = "scrum434-causa", Metadata = new() { ["TechnicalCode"] = "MYSQL_QUERY_TIMEOUT", ["TechnicalDetail"] = "password=secreto-de-prueba C:\\privado\\archivo.pdf" } } });
        var logs = new RegistroExtraccion();
        var servicio = new SolicitudDocumentalExtractionService(consulta.Object, f.Indices.Object, f.Identidades.Object,
            f.Disponibilidad.Object, f.Lector.Object, Options.Create(new StorageProcessingOptions { BaseScopes = new() { ["DA"] = "scope433" } }), logs);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => servicio.LeerReferenciasPreparadasAsync(Entrada(), f.Actor, "scrum434-causa"));
        Assert.Equal("GD_LISTA_DOCUMENTOS_QUERY_ERROR", error.Code);
        Assert.Equal("MYSQL_QUERY_TIMEOUT", Assert.IsType<StorageProcessingException>(error.InnerException).Code);
        var mensaje = Assert.Single(logs.Mensajes);
        Assert.Contains("requestId=scrum434-causa", mensaje); Assert.Contains("stage=prepared-read", mensaje);
        Assert.Contains("GD_LISTA_DOCUMENTOS_QUERY_ERROR", mensaje);
        Assert.DoesNotContain("secreto-de-prueba", mensaje); Assert.DoesNotContain("C:\\privado", mensaje);
        Assert.All(logs.Excepciones, e => Assert.Null(e)); f.Indices.VerifyNoOtherCalls(); f.Lector.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Texto_sin_caracteres_imprimibles_no_se_presenta_como_documento_listo()
    {
        var f = await PrepararAsync(); foreach (var fila in f.Textos) fila.Text = "\0\u0001\u0002";
        var salida = await f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Base.Actor, "scrum434-vacio");
        var documento = Assert.Single(salida.Documents);
        Assert.Equal("failed", documento.Availability); Assert.Equal("common_text_empty", documento.AvailabilityReason);
        Assert.Empty(documento.Fragments); Assert.Equal("failed", salida.AgentContext.ContextStatus);
        Assert.Equal(1, salida.SourceCoverage.UnpreparedDocuments);
    }

    [Fact]
    public async Task Inventario_incompleto_con_documento_fallido_conserva_partial()
    {
        var f = new BaseEscenario(); f.Listar([7], 2); f.Estado("failed", "extraction_failed");
        var salida = await f.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Actor, "scrum434-parcial");
        Assert.False(salida.SourceCoverage.InventoryComplete);
        Assert.True(salida.AgentContext.Limits.Truncated); Assert.Equal("partial", salida.AgentContext.ContextStatus);
        Assert.Equal("failed", Assert.Single(salida.Documents).Availability);
    }

    [Fact]
    public async Task Texto_compuesto_solo_por_espacios_no_acredita_disponibilidad()
    {
        var f = await PrepararAsync(); foreach (var texto in f.Textos) texto.Text = " \r\n\t";
        var salida = await f.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), f.Base.Actor, "scrum434-blanco");
        Assert.Equal("failed", Assert.Single(salida.Documents).Availability);
        Assert.Equal(1, salida.SourceCoverage.UnpreparedDocuments); Assert.Empty(salida.Documents[0].Fragments);
    }

    [Fact]
    public async Task Dos_contextos_autorizados_reutilizan_los_mismos_fragmentos_sin_nuevo_job()
    {
        var uno = await PrepararAsync(); var otro = await PrepararAsync(32);
        Assert.NotEqual(uno.Persistido.Contexto.SolicitudIdentity, otro.Persistido.Contexto.SolicitudIdentity);
        var a = await uno.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), uno.Base.Actor, "scrum434-uno");
        var b = await otro.Base.Extraccion.LeerReferenciasPreparadasAsync(Entrada(), otro.Base.Actor, "scrum434-otro");
        Assert.Equal(a.Documents[0].ExtractionRef, b.Documents[0].ExtractionRef);
        Assert.Equal(a.Documents[0].Fragments.Select(r => r.FragmentId), b.Documents[0].Fragments.Select(r => r.FragmentId));
        uno.Base.Preparacion.VerifyNoOtherCalls(); otro.Base.Preparacion.VerifyNoOtherCalls();
    }

    [Fact]
    public void DI_registra_lector_y_adaptador_scoped_sin_duplicados()
    {
        var servicios = new ServiceCollection(); servicios.AgregarContextoDocumentalSolicitud(new ConfigurationBuilder().Build());
        servicios.AgregarContextoDocumentalSolicitud(new ConfigurationBuilder().Build());
        Assert.Equal(ServiceLifetime.Scoped, Assert.Single(servicios, d => d.ServiceType == typeof(ISolicitudDocumentalExtractionService)).Lifetime);
        Assert.Equal(typeof(SolicitudDocumentalExtractionService), Assert.Single(servicios, d => d.ServiceType == typeof(ISolicitudDocumentalExtractionService)).ImplementationType);
        Assert.Equal(typeof(StorageProcessingPreparedTextReadService), Assert.Single(servicios, d => d.ServiceType == typeof(IStorageProcessingPreparedTextReadService)).ImplementationType);
    }

    private static SolicitudDocumentalContextRequestDto Entrada(int caracteres = 20000, int fragmentos = 5) =>
        new() { ResolutionSource = "RADICACION", Radicado = "RAD-433", Limits = new() { MaxCharacters = caracteres, MaxFragmentsPerDocument = fragmentos } };

    private static void ConfigurarResultado(BaseEscenario f) => f.Disponibilidad
        .Setup(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
        .ReturnsAsync(new DisponibilidadPersistidaDocumento("ready", null, "v434", "e434",
            [new("fragmento-434-a", "41", 2, 0), new("fragmento-434-b", "41", null, 1)], false, "sello434"));

    private sealed record Preparado(BaseEscenario Base, SolicitudContextoPersistido Persistido, StorageProcessingQueryChunk[] Textos);

    private sealed class RegistroExtraccion : ILogger<SolicitudDocumentalExtractionService>
    {
        internal readonly List<string> Mensajes = [];
        internal readonly List<Exception?> Excepciones = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        { Mensajes.Add(formatter(state, exception)); Excepciones.Add(exception); }
    }

    private static async Task<Preparado> PrepararAsync(long usuarioDocumental = 31)
    {
        var f = new BaseEscenario(); ConfigurarResultado(f);
        if (usuarioDocumental != 31)
        {
            var claims = (ClaimsIdentity)f.Actor.Identity!;
            claims.RemoveClaim(claims.FindFirst("IdUsuarioDa")!); claims.AddClaim(new("IdUsuarioDa", usuarioDocumental.ToString()));
            f.Autorizacion.Setup(a => a.ConsultarGabineteVisibleAsync("DA", usuarioDocumental, "gab433", It.IsAny<CancellationToken>())).ReturnsAsync("gab433");
            f.Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(usuarioDocumental, "gab433", 7, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        }
        await f.EjecutarAsync(); var documento = Assert.Single(f.Proyeccion!.Documentos);
        var fila = new SolicitudDocumentoFila { Id = 50, ContextId = 1, IdDocumento = 7, Gabinete = "gab433", SourceType = "solicitud",
            SourceKey = StorageProcessingCanonicalIdentity.Document(documento.Identidad).Digest, StableSourceId = StorageProcessingCanonicalIdentity.Document(documento.Identidad).Digest,
            SourceVersion = "v434", ExtractionRef = "e434", ExtractionStatus = "ready", ContextVersion = 1 };
        var persistido = new SolicitudContextoPersistido { Contexto = new() { Id = 1, ContextVersion = 1, SolicitudIdentity = f.Proyeccion.IdentidadResuelta },
            Documentos = [fila], Fragmentos = documento.Fragmentos.Select(r => new SolicitudFragmentoFila { DocumentContextId = 50,
                FragmentId = r.IdFragmento, ExtractionRef = r.ReferenciaExtraccion, SourceFileRef = r.ReferenciaArchivo, PageNumber = r.Pagina, SelectionOrder = r.Orden }).ToArray() };
        f.Indices.Setup(i => i.ConsultarContextoAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(persistido);
        var textos = documento.Fragmentos.Select((r, i) => new StorageProcessingQueryChunk { ManifestFileId = 41,
            ReferenceKey = r.IdFragmento, PageNumber = r.Pagina, Text = "texto común " + i }).ToArray();
        f.Lector.Setup(l => l.LeerFragmentosPreparadosAsync(It.IsAny<StorageProcessingIdentity>(), usuarioDocumental, "v434", "e434", It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StorageProcessingIdentity _, long _, string _, string _, IReadOnlyList<string> refs, CancellationToken _) => textos.Where(r => refs.Contains(r.ReferenceKey)).ToArray());
        f.Indices.Invocations.Clear();
        return new(f, persistido, textos);
    }
}
