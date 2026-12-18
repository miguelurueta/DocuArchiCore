using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class SolicitudContextoBaseRealAttribute : FactAttribute
{
    public SolicitudContextoBaseRealAttribute()
    {
        if (Environment.GetEnvironmentVariable("SCRUM432_BASE_REAL") != "1")
            Skip = "Requiere SCRUM432_BASE_REAL=1, configuracion local existente y esquema aplicado por el usuario; nunca ejecuta DDL.";
    }
}

public sealed class SolicitudContextoPersistenciaMySqlTests
{
    private static readonly JsonSerializerOptions Formato = new() { WriteIndented = true };

    [SolicitudContextoBaseReal]
    public async Task Persistencia_RecorridoRealConRollbackConcurrenciaYTablas()
    {
        var carpeta = Environment.GetEnvironmentVariable("SCRUM432_EVIDENCIAS")
            ?? throw new InvalidOperationException("SCRUM432_EVIDENCIAS_REQUIRED");
        Directory.CreateDirectory(carpeta);
        var pasos = new List<object>();
        var estado = "failed";
        var fase = "configuracion";
        var ejecucion = "scrum432-" + Guid.NewGuid().ToString("N");
        var ambito = new StorageProcessingScope("DA", ejecucion);
        try
        {
            var ruta = Environment.GetEnvironmentVariable("SCRUM432_CONFIGURACION")
                ?? throw new InvalidOperationException("SCRUM432_CONFIGURACION_REQUIRED");
            fase = "configuracion-leer-json";
            var configuracion = new ConfigurationBuilder()
                .AddJsonFile(Path.Combine(Path.GetDirectoryName(ruta)!, "appsettings.json"))
                .AddJsonFile(ruta).Build();
            fase = "configuracion-cadena";
            var cadena = new MySqlConnectionStringBuilder(configuracion.GetConnectionString("MySqlConnection_DA"));
            fase = "configuracion-host-local";
            Assert.Contains(cadena.Server, new[] { "127.0.0.1", "localhost", "::1" });
            fase = "configuracion-base";
            Assert.Equal("docuarchi", cadena.Database, ignoreCase: true);
            fase = "configuracion-factoria";
            var conexiones = new DbConnectionFactoryImpl(configuracion, "DA");
            var motor = new DapperCrudEngine(conexiones);
            var indice = new SolicitudDocumentalContextIndexRepository(conexiones, motor);
            var eventos = new SolicitudDocumentalContextEventRepository(conexiones, motor);
            fase = "conexion-lectura";
            using var lectura = await conexiones.GetOpenConnectionAsync("DA");
            fase = "fuente-real";
            var idReal = await lectura.QueryFirstAsync<long>("SELECT ID FROM CORRESPO ORDER BY ID LIMIT 1");
            var servidor = await lectura.QuerySingleAsync("SELECT DATABASE() AS Base,VERSION() AS Version");
            await File.WriteAllTextAsync(Path.Combine(carpeta, "entorno.json"), JsonSerializer.Serialize(new {
                executionKind = "live_mysql_repository_e2e", server = servidor, scope = ambito.ScopeKey,
                source = new { cabinet = "CORRESPO", documentId = idReal, existsChecked = true },
                syntheticOwnedContext = true, syntheticReferenceFixtures = true, preparedResultReaderVerified = false,
                ocrExecuted = false, httpExecuted = false, ddlExecuted = false,
                retainedFixtures = "Solo filas del ambito propio; sin cambios ni borrados en CORRESPO ni tablas de procesamiento."
            }, Formato));
            var documento = new StorageProcessingIdentity(ambito, "CORRESPO", idReal);
            var pendiente = new SolicitudDocumentoProyeccion { Identidad = documento };
            var preparado1 = DocumentoPreparado(documento, "fixture-v1", "fixture-extraction-1", "fixture-fragment-1");
            var preparado2 = DocumentoPreparado(documento, "fixture-v2", "fixture-extraction-2", "fixture-fragment-2");
            var inicial = Proyeccion("contexto-A", "evento-compartido", 0, pendiente, 0, 1);

            async Task<object> TablasAsync()
            {
                var scope = SolicitudContextoReglas.ObtenerClaveAmbito(ambito).Digest;
                return new {
                    context_index = (await lectura.QueryAsync("SELECT * FROM ra_contex_solic_context_index WHERE scope_key=@scope ORDER BY id", new { scope })).ToArray(),
                    document_index = (await lectura.QueryAsync("SELECT d.* FROM ra_contex_solic_document_index d JOIN ra_contex_solic_context_index c ON c.id=d.context_id WHERE c.scope_key=@scope ORDER BY d.id", new { scope })).ToArray(),
                    document_fragment = (await lectura.QueryAsync("SELECT f.* FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id JOIN ra_contex_solic_context_index c ON c.id=d.context_id WHERE c.scope_key=@scope ORDER BY f.id", new { scope })).ToArray(),
                    document_event = (await lectura.QueryAsync("SELECT * FROM ra_contex_solic_document_event WHERE scope_key=@scope ORDER BY id", new { scope })).ToArray(),
                    checkpoint = (await lectura.QueryAsync("SELECT * FROM ra_contex_solic_checkpoint WHERE scope_key=@scope ORDER BY id", new { scope })).ToArray()
                };
            }

            async Task<SolicitudContextoFila?> PasoAsync(string nombre, SolicitudContextoProyeccion entrada, string? errorEsperado = null, bool sinCambios = false)
            {
                fase = nombre;
                var antes = await TablasAsync();
                SolicitudContextoFila? salida = null;
                string? codigo = null;
                try { salida = await indice.GuardarProyeccionAsync(ambito, entrada); }
                catch (Exception error)
                {
                    var causa = error is DatabaseOperationDiagnosticException diagnostico ? diagnostico.Diagnostic.Cause : error;
                    codigo = causa is StorageProcessingException controlado ? controlado.Code : "UNEXPECTED_PRIVATE_FAILURE";
                }
                var despues = await TablasAsync();
                pasos.Add(new { nombre, entrada, salida, error = codigo, tablasAntes = antes, tablasDespues = despues });
                await File.WriteAllTextAsync(Path.Combine(carpeta, "entradas-salidas-tablas.json"), JsonSerializer.Serialize(pasos, Formato));
                Assert.Equal(errorEsperado, codigo);
                if (sinCambios) Assert.Equal(JsonSerializer.Serialize(antes), JsonSerializer.Serialize(despues));
                return salida;
            }

            var fila = await PasoAsync("01-inventario-pendiente", inicial);
            Assert.Equal("partial", fila!.ContextStatus);
            Assert.Equal(1, fila.DocumentsPending);
            await PasoAsync("02-reintento-idempotente", inicial, sinCambios: true);
            await PasoAsync("03-evento-incompatible", Proyeccion("contexto-A", "evento-compartido", 0, preparado1, 0, 1),
                "SOLICITUD_CONTEXTO_EVENTO_CONFLICTO", true);
            await PasoAsync("04-documento-compartido", Proyeccion("contexto-B", "evento-compartido", 0, pendiente));
            var contextoA = await indice.ConsultarContextoAsync(ambito, "contexto-A");
            var contextoB = await indice.ConsultarContextoAsync(ambito, "contexto-B");
            Assert.Equal(contextoA!.Documentos.Single().StableSourceId, contextoB!.Documentos.Single().StableSourceId);
            Assert.NotEqual(contextoA.Documentos.Single().Id, contextoB.Documentos.Single().Id);
            fila = await PasoAsync("05-referencias-controladas-v1", Proyeccion("contexto-A", "preparado-1", 1, preparado1, 1, 2));
            Assert.Equal("ready", fila!.ContextStatus);
            await PasoAsync("06-sustitucion-atomica-v2", Proyeccion("contexto-A", "preparado-2", 2, preparado2, 2, 3));
            var vigente = await indice.ConsultarContextoAsync(ambito, "contexto-A");
            Assert.Equal("fixture-fragment-2", vigente!.Fragmentos.Single().FragmentId);
            Assert.Null(vigente.Fragmentos.Single().PageNumber);
            Assert.Equal(DateTimeKind.Utc, vigente.Contexto.UpdatedAt.Kind);
            await PasoAsync("07-checkpoint-retroceso-rollback", Proyeccion("contexto-A", "fallo-cursor", 3, pendiente, 3, 1),
                "SOLICITUD_CONTEXTO_CURSOR_RETROCESO", true);
            var invalido = new SolicitudDocumentoProyeccion { Identidad = documento, Estado = "ready", VersionOrigen = "fixture-v3",
                ReferenciaExtraccion = "fixture-extraction-3", Fragmentos = [new() { ReferenciaExtraccion = "otra", IdFragmento = "fixture-fragment-3" }] };
            await PasoAsync("08-fragmento-inconsistente", Proyeccion("contexto-A", "invalido", 3, invalido), "SOLICITUD_CONTEXTO_FRAGMENTO_INVALIDO", true);

            fase = "09-concurrencia-revision";
            var antesCarrera = await TablasAsync();
            var competidores = new[] { Proyeccion("contexto-A", "competidor-A", 3, preparado2), Proyeccion("contexto-A", "competidor-B", 3, preparado2) };
            var carrera = await Task.WhenAll(competidores.Select(async entrada => {
                try { return new { entrada, salida = await indice.GuardarProyeccionAsync(ambito, entrada), error = (string?)null }; }
                catch (DatabaseOperationDiagnosticException error) { return new { entrada, salida = (SolicitudContextoFila?)null,
                    error = (error.Diagnostic.Cause as StorageProcessingException)?.Code ?? "UNEXPECTED_PRIVATE_FAILURE" }; }
            }));
            pasos.Add(new { nombre = fase, entradasSalidas = carrera, tablasAntes = antesCarrera, tablasDespues = await TablasAsync() });
            Assert.Single(carrera.Where(c => c.error is null));
            Assert.Equal("SOLICITUD_CONTEXTO_REVISION_CONFLICTO", carrera.Single(c => c.error is not null).error);
            var omitirParcial = new SolicitudContextoProyeccion { IdentidadResuelta = "contexto-A", EventoOrigen = "inventario-parcial", RevisionEsperada = 4 };
            fila = await PasoAsync("10-inventario-parcial-conserva", omitirParcial);
            Assert.Equal("partial", fila!.ContextStatus);
            Assert.Equal(1, fila.DocumentsReady);
            fila = await PasoAsync("11-desvinculacion-completa", new() { IdentidadResuelta = "contexto-A", EventoOrigen = "desvincular", RevisionEsperada = 5, InventarioCompleto = true });
            Assert.Equal("empty", fila!.ContextStatus);
            vigente = await indice.ConsultarContextoAsync(ambito, "contexto-A");
            Assert.Empty(vigente!.Documentos);
            Assert.Empty(vigente.Fragmentos);
            var auditoria = await eventos.ConsultarEventosAsync(ambito, "contexto-A");
            Assert.Contains(auditoria, e => e.EventType == "unlink" && e.PayloadJson!.Contains("fixture-fragment-2"));
            var ajeno = ambito with { ScopeKey = ejecucion + "-ajeno" };
            Assert.Null(await indice.ConsultarContextoAsync(ajeno, "contexto-A"));
            Assert.Empty(await eventos.ConsultarEventosAsync(ajeno, "contexto-A"));
            Assert.Null(await eventos.ConsultarCheckpointAsync(ajeno, "particion-A", "scrum432", "reconcile"));
            pasos.Add(new { nombre = "12-aislamiento-ambito", entrada = ajeno, contexto = (object?)null, eventos = Array.Empty<object>(), checkpoint = (object?)null });
            await PasoAsync("13-revision-obsoleta", Proyeccion("contexto-A", "obsoleto", 1, pendiente), "SOLICITUD_CONTEXTO_REVISION_CONFLICTO", true);
            await PasoAsync("14-checkpoint-particion-independiente", new() { IdentidadResuelta = "contexto-B", EventoOrigen = "particion-B", RevisionEsperada = 1,
                InventarioCompleto = true, Documentos = [pendiente], Checkpoint = new() { Particion = "particion-B", Proceso = "scrum432", Tipo = "reconcile", Cursor = 10 } });
            var checkpointA = await eventos.ConsultarCheckpointAsync(ambito, "particion-A", "scrum432", "reconcile");
            var checkpointB = await eventos.ConsultarCheckpointAsync(ambito, "particion-B", "scrum432", "reconcile");
            Assert.Equal(3, checkpointA!.Revision);
            Assert.Equal(1, checkpointB!.Revision);
            foreach (var disponibilidad in new[] { "excluded", "failed", "stale", "unsupported", "paused", "processing", "partial" })
            {
                fila = await PasoAsync("15-cobertura-" + disponibilidad, Proyeccion("cobertura-" + disponibilidad, "estado-" + disponibilidad, 0,
                    new() { Identidad = documento, Estado = disponibilidad }));
                Assert.Equal(1, fila!.DocumentsFound);
                Assert.Equal(0, fila.DocumentsReady);
                Assert.Equal(1, fila.DocumentsPending + fila.DocumentsProcessing + fila.DocumentsPaused + fila.DocumentsExcluded +
                    fila.DocumentsPartial + fila.DocumentsFailed + fila.DocumentsUnsupported + fila.DocumentsStale);
            }
            await File.WriteAllTextAsync(Path.Combine(carpeta, "tablas-finales.json"), JsonSerializer.Serialize(await TablasAsync(), Formato));
            estado = "passed";
        }
        catch { throw new Xunit.Sdk.XunitException("SCRUM432_BASE_REAL_FALLO etapa=" + fase + "; consultar evidencia sanitizada."); }
        finally
        {
            await File.WriteAllTextAsync(Path.Combine(carpeta, "entradas-salidas-tablas.json"), JsonSerializer.Serialize(pasos, Formato));
            await File.WriteAllTextAsync(Path.Combine(carpeta, "resultado.json"), JsonSerializer.Serialize(new { status = estado, phase = fase,
                atUtc = DateTime.UtcNow, scope = ejecucion, steps = pasos.Count, ddlExecuted = false, mocks = false,
                boundary = "Persistencia real en MySQL con documento existente y referencias fixture explicitas; no acredita emision/lectura de resultados OCR ni HTTP." }, Formato));
        }
    }

    private static SolicitudContextoProyeccion Proyeccion(string contexto, string evento, long revision, SolicitudDocumentoProyeccion documento,
        long? revisionCheckpoint = null, long cursor = 0) => new() { IdentidadResuelta = contexto, EventoOrigen = evento, RevisionEsperada = revision,
            InventarioCompleto = true, Documentos = [documento], Checkpoint = revisionCheckpoint.HasValue ? new() {
                Particion = "particion-A", Proceso = "scrum432", Tipo = "reconcile", RevisionEsperada = revisionCheckpoint.Value, Cursor = cursor } : null };

    private static SolicitudDocumentoProyeccion DocumentoPreparado(StorageProcessingIdentity identidad, string version, string extraccion, string fragmento) =>
        new() { Identidad = identidad, Estado = "ready", VersionOrigen = version, ReferenciaExtraccion = extraccion,
            Fragmentos = [new() { ReferenciaExtraccion = extraccion, IdFragmento = fragmento, Orden = 0 }] };
}
