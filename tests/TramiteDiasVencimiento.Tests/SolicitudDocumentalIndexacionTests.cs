using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.DocumentExtraction;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.BandejaCorrespondencia;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.Indexing;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.Workflow.BandejaCorrespondencia;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Unidad y aceptación con dobles de interfaces. No se declara E2E ni base real.
public sealed class SolicitudDocumentalIndexacionTests
{
    [Fact]
    public async Task Inventario_vacio_autorizado_confirma_empty_y_checkpoint_sin_preparar()
    {
        var f = new Escenario(); f.Listar([]);
        var resultado = await f.EjecutarAsync();
        Assert.Equal("empty", resultado.ContextStatus);
        Assert.True(f.Proyeccion!.InventarioCompleto);
        Assert.Empty(f.Proyeccion.Documentos);
        Assert.Null(f.Proyeccion.IdSolicitud);
        Assert.Equal(1, f.Proyeccion.Checkpoint!.Cursor);
        f.Preparacion.VerifyNoOtherCalls(); f.Disponibilidad.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("excluded", "policy_disabled")]
    [InlineData("paused", "operational_pause")]
    [InlineData("processing", null)]
    [InlineData("unsupported", null)]
    [InlineData("failed", "extraction_failed")]
    public async Task Estados_comunes_son_exclusivos_y_no_crean_preparacion(string estado, string? motivo)
    {
        var f = new Escenario(); f.Estado(estado, motivo);
        await f.EjecutarAsync();
        var documento = Assert.Single(f.Proyeccion!.Documentos);
        Assert.Equal(estado, documento.Estado); Assert.Equal(motivo, documento.MotivoDisponibilidad);
        f.Preparacion.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Resultado_vigente_reutiliza_referencias_comunes_sin_texto_ni_nuevos_jobs()
    {
        var f = new Escenario();
        f.Disponibilidad.Setup(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("ready", null, "version-comun", "extraccion-comun",
                [new("fragmento-comun", "41", null, 0)], false, "sello-comun"));
        await f.EjecutarAsync();
        var documento = Assert.Single(f.Proyeccion!.Documentos);
        Assert.Equal("ready", documento.Estado); Assert.Equal("version-comun", documento.VersionOrigen);
        var fragmento = Assert.Single(documento.Fragmentos);
        Assert.Equal("fragmento-comun", fragmento.IdFragmento); Assert.Null(fragmento.Pagina);
        Assert.Equal("extraccion-comun", fragmento.ReferenciaExtraccion);
        f.Preparacion.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Ausencia_habilitada_admite_preparacion_durable_antes_de_guardar_pending()
    {
        var f = new Escenario(); f.Estado("pending", "preparation_required", preparar: true);
        f.Preparacion.Setup(p => p.SolicitarPreparacionDocumentoAsync(It.IsAny<StorageProcessingIdentity>(), "sello-comun", 11, "scrum433-test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingBackfill { Id = 88, Status = "accepted", LastDocumentId = 6, UpperDocumentId = 7 });
        f.Disponibilidad.SetupSequence(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("pending", "preparation_required", null, null, [], true, "sello-comun"))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("pending", "durable_preparation_requested", null, null, [], false, "sello-demanda"))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("pending", "durable_preparation_requested", null, null, [], false, "sello-demanda"));
        await f.EjecutarAsync();
        var documento = Assert.Single(f.Proyeccion!.Documentos);
        Assert.Equal("pending", documento.Estado); Assert.Equal("durable_preparation_requested", documento.MotivoDisponibilidad);
        f.Preparacion.Verify(p => p.SolicitarPreparacionDocumentoAsync(It.IsAny<StorageProcessingIdentity>(), "sello-comun", 11, "scrum433-test", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Politica_cambia_durante_admision_rechaza_sin_avanzar_contexto()
    {
        var f = new Escenario(); f.Estado("pending", "preparation_required", preparar: true);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => f.EjecutarAsync());
        Assert.Equal("STORAGE_PROCESSING_OBSERVATION_CONFLICT", error.Code); Assert.Null(f.Proyeccion);
    }

    [Theory]
    [InlineData(201, 201)]
    [InlineData(1, 201)]
    public async Task Inventario_201_o_incompleto_rechaza_antes_de_preparacion_y_escrituras(int filas, int total)
    {
        var f = new Escenario(); f.Listar(Enumerable.Range(1, filas).Select(i => (long)i).ToArray(), total);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => f.EjecutarAsync());
        Assert.Equal("SOLICITUD_INDEXACION_INVENTARIO_INCOMPLETO", error.Code);
        Assert.Null(f.Proyeccion); f.Preparacion.VerifyNoOtherCalls(); f.Disponibilidad.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Error_listado_no_se_convierte_en_empty_y_conserva_causa()
    {
        var f = new Escenario(); var causa = new InvalidOperationException("CANARY_PRIVADO_NO_PUBLICAR");
        f.Documentos.Setup(d => d.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA")).ThrowsAsync(causa);
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => f.EjecutarAsync());
        Assert.NotNull(error.InnerException); Assert.Null(f.Proyeccion);
    }

    [Fact]
    public async Task Revocacion_entre_inventarios_no_confirma_asociaciones_o_cursor()
    {
        var f = new Escenario(); var llamadas = 0;
        f.Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(31, "gab433", 7, "DA", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => ++llamadas <= 2);
        await Assert.ThrowsAsync<StorageProcessingException>(() => f.EjecutarAsync());
        Assert.Null(f.Proyeccion);
    }

    [Fact]
    public async Task Cambio_version_durante_revalidacion_no_restaura_observacion_anterior()
    {
        var f = new Escenario();
        f.Disponibilidad.SetupSequence(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("pending", null, "v1", null, [], false, "sello1"))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("pending", null, "v2", null, [], false, "sello2"));
        var error = await Assert.ThrowsAsync<StorageProcessingException>(() => f.EjecutarAsync());
        Assert.Equal("STORAGE_PROCESSING_OBSERVATION_CONFLICT", error.Code); Assert.Null(f.Proyeccion);
    }

    [Fact]
    public async Task Evento_ya_confirmado_no_escribe_ni_dispara_preparacion()
    {
        var f = new Escenario();
        f.Indices.Setup(i => i.ConsultarContextoAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SolicitudContextoPersistido { Contexto = new() { ContextVersion = 3 } });
        f.Eventos.Setup(e => e.ConsultarEventoOrigenAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<string>(), "evento-433", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SolicitudEventoFila { Id = 45 });
        Assert.Equal(3, (await f.EjecutarAsync()).ContextVersion);
        Assert.Null(f.Proyeccion); f.Preparacion.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Solo_tarea_deriva_ruta_y_radicado_y_reutiliza_autorizacion_existente()
    {
        var f = new Escenario();
        f.Workflow.Setup(w => w.ResolveAsync(11)).ReturnsAsync(new AppResponses<WorkflowInboxResolvedContextDto> { success = true, data = new() { IdRutaWorkflow = 2 } });
        f.Tareas.Setup(t => t.ConsultarRadicadoTareaAsync(2, 44, "WF", It.IsAny<CancellationToken>())).ReturnsAsync("RAD-433");
        await f.EjecutarAsync(new() { ResolutionSource = "WORKFLOW", IdTareaWorkflow = 44 });
        Assert.Equal(44, f.Proyeccion!.IdTareaWf); Assert.Null(f.Proyeccion.IdSolicitud);
        f.Contextos.Verify(c => c.ResolveAsync(It.Is<ContextoDocumentalRequest>(r => r.IdRutaWorkflow == 2 && r.IdTareaWorkflow == 44 && r.Radicado == "RAD-433"), It.IsAny<CancellationToken>()), Times.AtLeast(2));
    }

    [Fact]
    public async Task Id_respuesta_opcional_se_resuelve_desde_tabla_de_respuestas()
    {
        var f = new Escenario();
        await f.EjecutarAsync(new() { IdRespuestaRadicado = 433 });
        Assert.Equal(433, f.Proyeccion!.IdSolicitud); Assert.Equal("RAD-433", f.Proyeccion.Radicado);
    }

    [Fact]
    public async Task Referencia_respuesta_opcional_no_inyecta_ruta_tarea_legacy_en_identidad_RA()
    {
        var sin = new Escenario(); await sin.EjecutarAsync();
        var con = new Escenario(); await con.EjecutarAsync(new() { ResolutionSource = "RADICACION", Radicado = "RAD-433", IdRespuestaRadicado = 433 });
        Assert.Equal(sin.Proyeccion!.IdentidadResuelta, con.Proyeccion!.IdentidadResuelta);
        Assert.Null(con.Proyeccion.IdTareaWf); Assert.Equal(433, con.Proyeccion.IdSolicitud);
    }

    [Fact]
    public async Task Inventario_interno_y_causa_no_aparecen_en_JSON_publico()
    {
        var f = new Escenario();
        var respuesta = await f.Consulta.ConsultarContextoSolicitudAsync(new() { ResolutionSource = "RADICACION", Radicado = "RAD-433" }, f.Actor, "test");
        var json = JsonSerializer.Serialize(respuesta, respuesta.GetType());
        Assert.DoesNotContain("Inventario", json); Assert.DoesNotContain("gab433", json); Assert.DoesNotContain("Causa", json);
    }

    [Fact]
    public async Task Cancelacion_no_guarda_failed_ni_avanza_cursor()
    {
        var f = new Escenario(); using var cancelacion = new CancellationTokenSource(); cancelacion.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.EjecutarAsync(cancelacion: cancelacion.Token));
        Assert.Null(f.Proyeccion);
    }

    [Fact]
    public async Task Log_confirmado_incluye_cobertura_persistida_completa_y_correlacion_sin_radicado_crudo()
    {
        var f = new Escenario();
        f.SalidaPersistida = new() { Id = 24, Radicado = "RAD-433", IdTareaWf = 832, ContextVersion = 3,
            ContextStatus = "partial", InventoryComplete = true, DocumentsFound = 9, DocumentsIndexed = 9,
            DocumentsReady = 1, DocumentsPending = 1, DocumentsProcessing = 1, DocumentsPaused = 1,
            DocumentsExcluded = 1, DocumentsPartial = 1, DocumentsFailed = 1, DocumentsUnsupported = 1, DocumentsStale = 1 };
        var salida = await f.EjecutarAsync();
        var registro = Assert.Single(f.Logs.Entradas.Where(e => Equals(e.Campos.GetValueOrDefault("Stage"), "commit")));
        Assert.Equal(LogLevel.Information, registro.Nivel);
        var esperados = new Dictionary<string, object?> { ["RequestId"] = "scrum433-test", ["UsuarioId"] = 11,
            ["Operation"] = "IndexarContextoSolicitud", ["ErrorCode"] = "NONE", ["MetaStatus"] = salida.ContextStatus,
            ["ContextId"] = 24L, ["ContextVersion"] = 3L, ["IdTareaWf"] = 832L, ["InventoryComplete"] = true,
            ["DocumentsFound"] = 9, ["DocumentsIndexed"] = 9, ["DocumentsReady"] = 1, ["DocumentsPending"] = 1,
            ["DocumentsProcessing"] = 1, ["DocumentsPaused"] = 1, ["DocumentsExcluded"] = 1, ["DocumentsPartial"] = 1,
            ["DocumentsFailed"] = 1, ["DocumentsUnsupported"] = 1, ["DocumentsStale"] = 1 };
        foreach (var (campo, valor) in esperados) Assert.Equal(valor, registro.Campos[campo]);
        Assert.InRange(Assert.IsType<long>(registro.Campos["DurationMs"]), 0, long.MaxValue);
        Assert.Equal(StorageProcessingCanonicalIdentity.Encode("solicitud-log-radicado-v1", "scope433", "RAD-433").Digest,
            registro.Campos["RadicadoRef"]);
        Assert.DoesNotContain("RAD-433", registro.Mensaje);
        Assert.Null(registro.Excepcion);
    }

    [Theory]
    [InlineData("ready", "result_reused")]
    [InlineData("partial", "result_reused")]
    [InlineData("excluded", "excluded")]
    [InlineData("paused", "paused")]
    [InlineData("pending", "observed")]
    [InlineData("processing", "observed")]
    [InlineData("failed", "observed")]
    [InlineData("unsupported", "observed")]
    [InlineData("stale", "observed")]
    public async Task Log_documental_conserva_decision_y_referencias_opacas_sin_contenido(string estado, string decision)
    {
        var f = new Escenario();
        f.Disponibilidad.Setup(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento(estado, "MOTIVO_CANARY_PRIVADO", "VERSION_CANARY_PRIVADA", "EXTRACCION_CANARY_PRIVADA",
                estado is "ready" or "partial" ? [new("fragmento-canary", "41", 1, 0)] : [], false, "sello-canary"));
        await f.EjecutarAsync();
        var registro = Assert.Single(f.Logs.Entradas.Where(e => Equals(e.Campos.GetValueOrDefault("Stage"), "document")));
        Assert.Equal(LogLevel.Debug, registro.Nivel);
        Assert.Equal("scrum433-test", registro.Campos["RequestId"]);
        Assert.Equal(7L, registro.Campos["DocumentId"]);
        Assert.Equal(estado, registro.Campos["MetaStatus"]);
        Assert.Equal(decision, registro.Campos["PolicyDecision"]);
        Assert.Equal(StorageProcessingCanonicalIdentity.Document(new(new("da", "scope433"), "gab433", 7)).Digest, registro.Campos["SourceId"]);
        Assert.Equal(StorageProcessingCanonicalIdentity.Encode("solicitud-log-version-v1", "VERSION_CANARY_PRIVADA").Digest, registro.Campos["VersionRef"]);
        Assert.Equal(StorageProcessingCanonicalIdentity.Encode("solicitud-log-extraction-v1", "EXTRACCION_CANARY_PRIVADA").Digest, registro.Campos["ExtractionRef"]);
        Assert.DoesNotContain("CANARY", registro.Mensaje);
        Assert.DoesNotContain("gab433", registro.Mensaje);
        Assert.DoesNotContain("fragmento-canary", registro.Mensaje);
        Assert.Null(registro.Excepcion);
    }

    [Fact]
    public async Task Log_de_preparacion_conserva_decision_original_y_no_inventa_version_o_extraccion()
    {
        var f = new Escenario();
        f.Preparacion.Setup(p => p.SolicitarPreparacionDocumentoAsync(It.IsAny<StorageProcessingIdentity>(), "sello-comun", 11, "scrum433-test", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StorageProcessingBackfill { Id = 88, Status = "accepted" });
        f.Disponibilidad.SetupSequence(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("pending", "preparation_required", null, null, [], true, "sello-comun"))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("pending", "durable_preparation_requested", null, null, [], false, "sello-demanda"))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento("pending", "durable_preparation_requested", null, null, [], false, "sello-demanda"));
        await f.EjecutarAsync();
        var registro = Assert.Single(f.Logs.Entradas.Where(e => Equals(e.Campos.GetValueOrDefault("Stage"), "document")));
        Assert.Equal("preparation_requested", registro.Campos["PolicyDecision"]);
        Assert.Null(registro.Campos["VersionRef"]);
        Assert.Null(registro.Campos["ExtractionRef"]);
        Assert.False(registro.Campos.ContainsKey("JobId"));
    }

    [Fact]
    public async Task Fallo_documental_registra_codigo_y_documento_sin_causa_privada_ni_interrumpir_lote()
    {
        var f = new Escenario(); f.Listar([7, 8]);
        f.Disponibilidad.Setup(d => d.ConsultarDisponibilidadPersistidaAsync(It.Is<StorageProcessingIdentity>(i => i.DocumentId == 7), 2000, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StorageProcessingException("STORAGE_PROCESSING_REFERENCE_BUDGET", new InvalidOperationException("CANARY password=secreto C:\\privado\\ocr.pdf SELECT chunk_text")));
        await f.EjecutarAsync();
        var fallo = Assert.Single(f.Logs.Entradas.Where(e => e.Nivel == LogLevel.Warning));
        Assert.Equal("STORAGE_PROCESSING_REFERENCE_BUDGET", fallo.Campos["ErrorCode"]);
        Assert.Equal(7L, fallo.Campos["DocumentId"]);
        Assert.Equal("failed", fallo.Campos["MetaStatus"]);
        Assert.Null(fallo.Excepcion);
        Assert.DoesNotContain("CANARY", string.Join("\n", f.Logs.Entradas.Select(e => e.Mensaje)));
        Assert.Contains(f.Proyeccion!.Documentos, d => d.Identidad.DocumentId == 8);
        Assert.Contains(f.Logs.Entradas, e => Equals(e.Campos.GetValueOrDefault("Stage"), "commit"));
    }

    [Fact]
    public async Task Conflicto_de_persistencia_no_anuncia_commit_exitoso()
    {
        var f = new Escenario();
        f.Indices.Setup(i => i.GuardarProyeccionAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudContextoProyeccion>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StorageProcessingException("SOLICITUD_CONTEXTO_REVISION_CONFLICTO"));
        await Assert.ThrowsAsync<StorageProcessingException>(() => f.EjecutarAsync());
        Assert.DoesNotContain(f.Logs.Entradas, e => Equals(e.Campos.GetValueOrDefault("Stage"), "commit"));
    }

    internal sealed record EntradaRegistro(LogLevel Nivel, Dictionary<string, object?> Campos, string Mensaje, Exception? Excepcion);

    internal sealed class RegistroIndexacion : ILogger<SolicitudDocumentalContextIndexingService>
    {
        public List<EntradaRegistro> Entradas { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var campos = ((IEnumerable<KeyValuePair<string, object?>>)state!).ToDictionary(p => p.Key, p => p.Value);
            Entradas.Add(new(logLevel, campos, formatter(state, exception), exception));
        }
    }

    internal sealed class Escenario
    {
        public readonly Mock<IContextoDocumentalRadicadoService> Contextos = new();
        public readonly Mock<IListaDocumentosRadicadosRepository> Documentos = new();
        public readonly Mock<IStorageProcessingReadAuthorizationRepository> Autorizacion = new();
        public readonly Mock<ISolicitudDocumentalContextIndexRepository> Indices = new();
        public readonly Mock<ISolicitudDocumentalContextEventRepository> Eventos = new();
        public readonly Mock<IDisponibilidadPersistidaProcesamientoService> Disponibilidad = new();
        public readonly Mock<IPreparacionDocumentoProcesamientoRepository> Preparacion = new();
        public readonly Mock<IReferenciaTareaIndexacionRepository> Tareas = new();
        public readonly Mock<IWorkflowInboxContextResolverService> Workflow = new();
        public readonly ClaimsPrincipal Actor = new(new ClaimsIdentity(new[] { new Claim("usuarioid", "11"), new Claim("defaulalias", "DA"),
            new Claim("IdUsuarioDa", "31"), new Claim("IdUsuarioRadicador", "11"), new Claim("defaulaliaswf", "WF"),
            new Claim("login", "usuario433"), new Claim("emp", "2"), new Claim("mod", "1"), new Claim("perm", "ra.gestion.respuesta") }, "test"));
        public SolicitudContextoProyeccion? Proyeccion;
        public SolicitudContextoFila? SalidaPersistida;
        public RegistroIndexacion Logs { get; } = new();
        public SolicitudDocumentalContextService Consulta { get; }
        public readonly Mock<IStorageProcessingIdentityResolver> Identidades = new();
        public readonly Mock<IStorageProcessingPreparedTextReadService> Lector = new(MockBehavior.Strict);
        public SolicitudDocumentalExtractionService Extraccion { get; }
        private readonly SolicitudDocumentalContextIndexingService _servicio;

        public Escenario()
        {
            Contextos.Setup(c => c.ResolveAsync(It.IsAny<ContextoDocumentalRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ContextoDocumentalServiceResult(true, 200, "GD_DOCUMENT_CONTEXT_READY", new() { Radicado = "RAD-433", NombreGabinete = "gab433", CampoRadicado = "ENLASE" }));
            Listar([7]);
            Autorizacion.Setup(a => a.ConsultarGabineteVisibleAsync("DA", 31, "gab433", It.IsAny<CancellationToken>())).ReturnsAsync("gab433");
            Autorizacion.Setup(a => a.PuedeLeerDocumentoAsync(31, "gab433", It.IsAny<long>(), "DA", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            var identidades = Identidades;
            identidades.Setup(i => i.ResolveAsync(It.Is<string>(a => a.Equals("DA", StringComparison.OrdinalIgnoreCase)), "gab433", It.IsAny<long>(), It.IsAny<CancellationToken>()))
                .Returns((string _, string _, long id, CancellationToken _) => Task.FromResult(new StorageProcessingIdentity(new("DA", "scope433"), "gab433", id)));
            var respuestas = new Mock<ISolicitudDocumentalContextRepository>();
            respuestas.Setup(r => r.ConsultarContextosRespuestaAsync(It.IsAny<string?>(), It.IsAny<long?>(), "DA", It.IsAny<CancellationToken>()))
                .ReturnsAsync([new() { IdRespuestaRadicado = 433, Radicado = "RAD-433", IdResponsable = 11, IdArea = 4,
                    IdRutaWorkflow = 999, IdTareaWorkflow = 888, GabineteOrigen = "gabinete_legacy_descartado", IdDocumentoOrigen = -1 }]);
            var identidad = new Mock<IPreparacionRespuestaRepository>();
            identidad.Setup(i => i.Identidad(11, "DA", It.IsAny<CancellationToken>())).ReturnsAsync(new IdentidadPreparacionRow { Id = 11, IdArea = 4, IdEmpresa = 2 });
            var configuracion = new Mock<IContextoDocumentalRepository>();
            configuracion.Setup(c => c.HasDocumentRelationFieldAsync("gab433", "DA", It.IsAny<CancellationToken>())).ReturnsAsync(true);
            Consulta = new(new SolicitudDocumentalConsultaAdapter(Contextos.Object, Documentos.Object), Contextos.Object, respuestas.Object,
                identidad.Object, configuracion.Object, Documentos.Object, Autorizacion.Object, identidades.Object,
                new(NullLogger<SolicitudDocumentalContextErrorResponseFactory>.Instance), NullLogger<SolicitudDocumentalContextService>.Instance);
            Estado("excluded", "policy_disabled");
            Indices.Setup(i => i.GuardarProyeccionAsync(It.IsAny<StorageProcessingScope>(), It.IsAny<SolicitudContextoProyeccion>(), It.IsAny<CancellationToken>()))
                .Returns((StorageProcessingScope _, SolicitudContextoProyeccion p, CancellationToken _) => {
                    SolicitudContextoReglas.ValidarProyeccion(new("da", "scope433"), p); Proyeccion = p;
                    return Task.FromResult(SalidaPersistida ?? new SolicitudContextoFila { ContextVersion = p.RevisionEsperada + 1,
                        ContextStatus = p.Documentos.Count == 0 ? "empty" : "partial", DocumentsFound = p.Documentos.Count }); });
            Extraccion = new(Consulta, Indices.Object, identidades.Object, Disponibilidad.Object, Lector.Object,
                Options.Create(new StorageProcessingOptions { BaseScopes = new() { ["DA"] = "scope433" } }), NullLogger<SolicitudDocumentalExtractionService>.Instance);
            _servicio = new(Consulta, identidades.Object, Disponibilidad.Object, Preparacion.Object, Indices.Object, Eventos.Object,
                Tareas.Object, Workflow.Object, Options.Create(new StorageProcessingOptions { BaseScopes = new() { ["DA"] = "scope433" } }),
                Logs, Extraccion);
        }

        public void Listar(long[] ids, int? total = null) => Documentos.Setup(d => d.SolicitaDocumentosRelacionadosAsync(It.IsAny<ListaDocumentosRadicadosTreeQueryRequestDto>(), "DA"))
            .ReturnsAsync(new AppResponses<ListaDocumentosRadicadosQueryResultDto> { success = true, data = new() { Rows = ids.Select(i => new ListaDocumentosRadicadosLegacyRowDto { ID = i, ENLASE = "RAD-433" }).ToArray(), TotalRecords = total ?? ids.Length } });
        public void Estado(string estado, string? motivo, bool preparar = false) => Disponibilidad
            .Setup(d => d.ConsultarDisponibilidadPersistidaAsync(It.IsAny<StorageProcessingIdentity>(), 2000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DisponibilidadPersistidaDocumento(estado, motivo, null, null, [], preparar, "sello-comun"));
        public Task<SolicitudContextoFila> EjecutarAsync(SolicitudDocumentalContextRequestDto? entrada = null, CancellationToken cancelacion = default) =>
            _servicio.IndexarContextoSolicitudAsync(entrada ?? new() { ResolutionSource = "RADICACION", Radicado = "RAD-433" }, Actor, "evento-433", "scrum433-test", cancelacion);
    }
}
