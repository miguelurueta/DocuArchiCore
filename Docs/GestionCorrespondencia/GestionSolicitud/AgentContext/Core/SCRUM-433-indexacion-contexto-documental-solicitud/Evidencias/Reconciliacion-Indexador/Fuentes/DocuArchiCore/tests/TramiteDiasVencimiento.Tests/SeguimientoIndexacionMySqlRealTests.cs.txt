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

public sealed class SeguimientoSolicitudBaseRealAttribute : FactAttribute
{
    public SeguimientoSolicitudBaseRealAttribute()
    {
        if (Environment.GetEnvironmentVariable("SCRUM433_SEGUIMIENTO_REAL") != "1")
            Skip = "Requiere MySQL docuarchi local existente y evidencia explícita; solo modifica proyecciones/eventos del ámbito propio, nunca DDL ni datos de negocio.";
    }
}

public sealed class SeguimientoIndexacionMySqlRealTests
{
    [SeguimientoSolicitudBaseReal]
    public async Task Leases_concurrentes_fencing_rollback_agotamiento_y_revocacion_en_MySQL_existente()
    {
        var salida = Environment.GetEnvironmentVariable("SCRUM433_SEGUIMIENTO_EVIDENCIA")!;
        Directory.CreateDirectory(salida);
        var fase = "configuration"; var pasos = new List<object>();
        var formato = new JsonSerializerOptions { WriteIndented = true };
        try
        {
            var ruta = Environment.GetEnvironmentVariable("SCRUM433_CONFIGURACION")!;
            var config = new ConfigurationBuilder().AddJsonFile(Path.Combine(Path.GetDirectoryName(ruta)!, "appsettings.json")).AddJsonFile(ruta).Build();
            var cadena = new MySqlConnectionStringBuilder(config.GetConnectionString("MySqlConnection_DA"));
            Assert.Contains(cadena.Server, new[] { "localhost", "127.0.0.1", "::1" }); Assert.Equal("docuarchi", cadena.Database, ignoreCase: true);
            var conexiones = new DbConnectionFactoryImpl(config, "DA"); var motor = new DapperCrudEngine(conexiones);
            var indice = new SolicitudDocumentalContextIndexRepository(conexiones, motor);
            var seguimiento = new SeguimientoIndexacionSolicitudRepository(conexiones, motor);
            var eventos = new SolicitudDocumentalContextEventRepository(conexiones, motor);
            using var db = await conexiones.GetOpenConnectionAsync("DA");
            var coordinador = Environment.GetEnvironmentVariable("SCRUM433_COORDINADOR") ?? throw new InvalidOperationException("SCRUM433_COORDINADOR_REQUIRED");
            using var fixture = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(coordinador, "Tools/e2e-agent/fixtures/scrum-433-indexacion-multipagina.inputs.json")));
            var docId = fixture.RootElement.GetProperty("documentId").GetInt64();
            var radicado = await db.QuerySingleAsync<string>("SELECT ENLASE FROM CORRESPO WHERE ID=@id", new { id = docId });
            Assert.Equal(fixture.RootElement.GetProperty("request").GetProperty("radicado").GetString(), radicado);
            var actor = await db.QuerySingleAsync<FuenteActor>("SELECT id_Remit_Dest_Int AS Usuario,Relacion_Da AS Documental,Empresa_Gestion_Documental_Id_Empresa AS Empresa FROM remit_dest_interno WHERE id_Remit_Dest_Int=@id AND Estado_Usuario=1",
                new { id = fixture.RootElement.GetProperty("actorId").GetInt32() });
            var modulo = await db.QuerySingleAsync<int>("SELECT ID_MODULO FROM gestor_modulos WHERE EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA=@empresa AND TIPO_MODULO='GESTOR DOCUMENTAL' AND ESTADO_MODULO=1",
                new { empresa = actor.Empresa });
            var datos = new SolicitudSeguimientoIndexacion { UsuarioGestion = actor.Usuario, UsuarioDocumental = actor.Documental,
                Empresa = actor.Empresa, Modulo = modulo, Origen = "WORKFLOW", Radicado = radicado,
                RutaWorkflow = fixture.RootElement.GetProperty("request").GetProperty("idRutaWorkflow").GetInt32(),
                TareaWorkflow = fixture.RootElement.GetProperty("request").GetProperty("idTareaWorkflow").GetInt64() };
            var ambito = new StorageProcessingScope("da", "scrum433-lease-" + Guid.NewGuid().ToString("N"));
            var claveScope = SolicitudContextoReglas.ObtenerClaveAmbito(ambito).Digest;
            var identidad = "acceptance-context-one";
            var identidadDocumento = new StorageProcessingIdentity(ambito, "CORRESPO", docId);
            SolicitudContextoProyeccion Proyeccion(string id, string evento, long revision, SolicitudLeaseIndexacion? lease = null) => new()
            {
                IdentidadResuelta = id, EventoOrigen = evento, RevisionEsperada = revision, Radicado = radicado,
                IdTareaWf = datos.TareaWorkflow, InventarioCompleto = true, Seguimiento = datos, ReservaSeguimiento = lease,
                Documentos = [new() { Identidad = identidadDocumento, Estado = "pending" }],
                Checkpoint = new() { Particion = "solicitud-index:" + id, Proceso = "solicitud-index", Tipo = "revision",
                    Cursor = revision + 1, RevisionEsperada = revision }
            };
            async Task GuardarPasoAsync(string paso)
            {
                pasos.Add(new { step = paso,
                    contexts = (await db.QueryAsync("SELECT id,context_status,inventory_complete,documents_found,documents_stale,context_version FROM ra_contex_solic_context_index WHERE scope_key=@scope ORDER BY id", new { scope = claveScope })).ToArray(),
                    events = (await db.QueryAsync("SELECT id,context_id,event_type,event_status,retry_count,lease_owner,lease_until,next_attempt_at,error_code FROM ra_contex_solic_document_event WHERE scope_key=@scope ORDER BY id", new { scope = claveScope })).ToArray(),
                    checkpoints = (await db.QueryAsync("SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key=@scope ORDER BY id", new { scope = claveScope })).ToArray() });
                await File.WriteAllTextAsync(Path.Combine(salida, "pasos.json"), JsonSerializer.Serialize(pasos, formato));
            }
            await File.WriteAllTextAsync(Path.Combine(salida, "entrada.json"), JsonSerializer.Serialize(new {
                executionKind = "live_mysql_repository_acceptance", originalDocumentId = docId, originalDocumentExists = true,
                scope = ambito.ScopeKey, sourceReadOnly = true, controlledContextProjections = true,
                ocrReferencesInvented = false, ocrExecuted = false, businessPermissionsChanged = false, ddlExecuted = false,
                note = "Prueba de repositorio con proyecciones pending controladas; no se presenta como E2E de OCR ni revocación real de permisos.",
                forcedExpiryForAcceptance = true }, formato));
            fase = "atomic-admission";
            await GuardarPasoAsync("before");
            await indice.GuardarProyeccionAsync(ambito, Proyeccion(identidad, "admit-one", 0));
            await GuardarPasoAsync("admitted");
            fase = "concurrent-claims";
            var reservas = await Task.WhenAll(
                new SeguimientoIndexacionSolicitudRepository(conexiones, new DapperCrudEngine(conexiones)).ReservarSiguienteAsync(ambito, "worker-one"),
                new SeguimientoIndexacionSolicitudRepository(conexiones, new DapperCrudEngine(conexiones)).ReservarSiguienteAsync(ambito, "worker-two"));
            var reservado = Assert.Single(reservas.Where(r => r is not null))!;
            var lease = new SolicitudLeaseIndexacion { EventoId = reservado.Evento.Id, Ciclo = reservado.Ciclo, Propietario = reservado.Evento.LeaseOwner! };
            await GuardarPasoAsync("one-concurrent-owner");
            fase = "fencing-rollback";
            var error = await Assert.ThrowsAnyAsync<Exception>(() => indice.GuardarProyeccionAsync(ambito, Proyeccion(identidad, "wrong-owner", 1,
                new() { EventoId = lease.EventoId, Ciclo = lease.Ciclo, Propietario = "another-worker" })));
            Assert.Contains("SOLICITUD_INDEXACION_LEASE_PERDIDO", Codigos(error));
            Assert.Equal(1, (await indice.ConsultarContextoAsync(ambito, identidad))!.Contexto.ContextVersion);
            Assert.Null(await eventos.ConsultarEventoOrigenAsync(ambito, identidad, "wrong-owner"));
            Assert.Equal(1, (await eventos.ConsultarCheckpointAsync(ambito, "solicitud-index:" + identidad, "solicitud-index", "revision"))!.Revision);
            await GuardarPasoAsync("lost-owner-rolled-back");
            fase = "atomic-completion";
            await indice.GuardarProyeccionAsync(ambito, Proyeccion(identidad, "complete-one", 1, lease));
            var trabajoConfirmado = await db.QuerySingleAsync<SolicitudEventoFila>("SELECT id AS Id,event_status AS EventStatus,lease_owner AS LeaseOwner,payload_json AS PayloadJson FROM ra_contex_solic_document_event WHERE scope_key=@scope AND id=@id",
                new { scope = claveScope, id = lease.EventoId });
            Assert.Equal("pending", trabajoConfirmado.EventStatus); Assert.Null(trabajoConfirmado.LeaseOwner);
            using (var sobre = JsonDocument.Parse(trabajoConfirmado.PayloadJson!)) Assert.Equal(2, sobre.RootElement.GetProperty("Ciclo").GetInt64());
            Assert.Equal(2, (await indice.ConsultarContextoAsync(ambito, identidad))!.Contexto.ContextVersion);
            await GuardarPasoAsync("projection-and-next-cycle-committed");
            fase = "old-cycle-rollback";
            error = await Assert.ThrowsAnyAsync<Exception>(() => indice.GuardarProyeccionAsync(ambito, Proyeccion(identidad, "late-cycle", 2, lease)));
            Assert.Contains("SOLICITUD_INDEXACION_LEASE_PERDIDO", Codigos(error));
            Assert.Equal(2, (await indice.ConsultarContextoAsync(ambito, identidad))!.Contexto.ContextVersion);
            fase = "expired-lease";
            await db.ExecuteAsync("UPDATE ra_contex_solic_document_event SET event_status='processing',lease_owner='abandoned-worker',lease_until=DATE_SUB(UTC_TIMESTAMP(),INTERVAL 1 SECOND),next_attempt_at=DATE_SUB(UTC_TIMESTAMP(),INTERVAL 1 SECOND) WHERE scope_key=@scope AND id=@id AND event_type='solicitud-reconcile'",
                new { scope = claveScope, id = lease.EventoId });
            var recuperado = await seguimiento.ReservarSiguienteAsync(ambito, "recovered-worker");
            Assert.NotNull(recuperado); Assert.Equal(lease.EventoId, recuperado.Evento.Id); Assert.Equal(2, recuperado.Ciclo);
            await GuardarPasoAsync("expired-lease-recovered");
            fase = "bounded-retries";
            for (var intento = 1; intento <= 5; intento++)
            {
                Assert.True(await seguimiento.RegistrarFalloAsync(ambito, recuperado!, false));
                if (intento < 5)
                {
                    await db.ExecuteAsync("UPDATE ra_contex_solic_document_event SET next_attempt_at=DATE_SUB(UTC_TIMESTAMP(),INTERVAL 1 SECOND) WHERE scope_key=@scope AND id=@id AND event_type='solicitud-reconcile'",
                        new { scope = claveScope, id = lease.EventoId });
                    recuperado = await seguimiento.ReservarSiguienteAsync(ambito, "retry-worker-" + intento);
                    Assert.NotNull(recuperado);
                }
            }
            var obsoleto = (await indice.ConsultarContextoAsync(ambito, identidad))!;
            Assert.Equal("stale", obsoleto.Contexto.ContextStatus); Assert.False(obsoleto.Contexto.InventoryComplete);
            Assert.Empty(obsoleto.Documentos); Assert.Empty(obsoleto.Fragmentos);
            Assert.Equal(3, (await eventos.ConsultarCheckpointAsync(ambito, "solicitud-index:" + identidad, "solicitud-index", "revision"))!.Revision);
            await GuardarPasoAsync("retry-exhaustion-stale");
            fase = "controlled-revocation-result";
            await indice.GuardarProyeccionAsync(ambito, Proyeccion("acceptance-context-two", "admit-two", 0));
            var segundo = await seguimiento.ReservarSiguienteAsync(ambito, "revocation-worker");
            Assert.NotNull(segundo); Assert.Equal("acceptance-context-two", segundo.IdentidadResuelta);
            Assert.True(await seguimiento.RegistrarFalloAsync(ambito, segundo, true));
            var revocado = (await indice.ConsultarContextoAsync(ambito, segundo.IdentidadResuelta))!;
            Assert.Equal("stale", revocado.Contexto.ContextStatus); Assert.NotEqual("empty", revocado.Contexto.ContextStatus);
            Assert.False(revocado.Contexto.InventoryComplete); Assert.Empty(revocado.Fragmentos);
            await GuardarPasoAsync("controlled-revocation-stale-not-empty");
            Assert.Equal(radicado, await db.QuerySingleAsync<string>("SELECT ENLASE FROM CORRESPO WHERE ID=@id", new { id = docId }));
            await File.WriteAllTextAsync(Path.Combine(salida, "resultado.json"), JsonSerializer.Serialize(new {
                status = "passed", executionKind = "live_mysql_repository_acceptance", scope = ambito.ScopeKey,
                originalDocumentId = docId, controlledContextProjections = true, concurrentOwners = 1,
                wrongOwnerRollback = true, oldCycleRollback = true, expiredLeaseRecovered = true,
                projectionAndFollowUpAtomic = true, retriesExhaustToStale = true, controlledRevocationIsNotEmpty = true,
                businessPermissionsChanged = false, realPermissionRevocationE2E = false, ocrExecuted = false, ddlExecuted = false }, formato));
        }
        catch (Exception causa)
        {
            await File.WriteAllTextAsync(Path.Combine(salida, "resultado.json"), JsonSerializer.Serialize(new {
                status = "failed", stage = fase, controlledCodes = Codigos(causa), errorType = causa.GetType().Name }));
            throw new Xunit.Sdk.XunitException("SCRUM433_SEGUIMIENTO_MYSQL_FAILED stage=" + fase);
        }
    }

    private static string[] Codigos(Exception causa)
    {
        var codigos = new List<string>();
        for (var actual = causa; actual is not null; actual = actual.InnerException!)
            if (actual is StorageProcessingException conocida) codigos.Add(conocida.Code);
        return codigos.ToArray();
    }
    private sealed class FuenteActor
    {
        public int Usuario { get; set; }
        public long Documental { get; set; }
        public int Empresa { get; set; }
    }
}
