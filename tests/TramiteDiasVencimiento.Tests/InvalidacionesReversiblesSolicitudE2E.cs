using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.Indexing;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Driver del E2E existente. Los cambios SQL son precondiciones explícitas; la proyección usa solo código productivo.
internal static class InvalidacionesReversiblesSolicitudE2E
{
    internal static async Task EjecutarAsync(EscenarioIndexacionReal escenario, IConfiguration configuracion,
        ClaimsPrincipal actor, string fixturePath, string apiBase, string tokenPath, string evento, string salida)
    {
        Assert.Equal("1", Environment.GetEnvironmentVariable("SCRUM433_AUTORIZA_CAMBIOS_REVERSIBLES"));
        var formato = new JsonSerializerOptions { WriteIndented = true };
        var entrada = JsonSerializer.Deserialize<Entrada>(await File.ReadAllTextAsync(fixturePath), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Equal(43, entrada.ContextId); Assert.Equal(136, entrada.ActorId); Assert.Equal(8, entrada.DaUserId);
        Assert.Equal("CORRESPO", entrada.Cabinet); Assert.Equal(8259, entrada.DocumentToUnlink); Assert.Equal(8258, entrada.DocumentToPreserve);
        Assert.Equal("1800466703200", entrada.OriginalRelation); Assert.Equal("136", actor.FindFirst("usuarioid")?.Value);
        Assert.Equal("8", actor.FindFirst("IdUsuarioDa")?.Value);
        Assert.True(Uri.TryCreate(apiBase, UriKind.Absolute, out var uri) && uri.IsLoopback && uri.Scheme == "http");
        var ambito = new StorageProcessingScope("da", entrada.Scope);
        var conexiones = new DbConnectionFactoryImpl(configuracion, "DA");
        using var db = await conexiones.GetOpenConnectionAsync("DA");
        Assert.Equal(1, await db.ExecuteScalarAsync<int>("SELECT GET_LOCK('SCRUM433_INVALIDACIONES_8259_DA8',0)"));
        var cambios = new List<object>(); var llamadas = new List<object>(); var pasos = new List<object>();
        var enlaceTemporal = false; var permisoTemporal = false; var restituidoEnlace = false; var restituidoPermiso = false;
        var motor = new DapperCrudEngine(conexiones);
        var trabajador = new ReconciliacionIndexacionSolicitudService(new SeguimientoIndexacionSolicitudRepository(conexiones, motor),
            new ActorIndexacionSolicitudRepository(motor), escenario.Indexador,
            Options.Create(new StorageProcessingOptions { Enabled = true, BaseScopes = new() { ["DA"] = entrada.Scope } }),
            escenario.Http, NullLogger<ReconciliacionIndexacionSolicitudService>.Instance);
        using var cliente = new HttpClient { BaseAddress = uri, Timeout = TimeSpan.FromSeconds(90) };
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", (await File.ReadAllTextAsync(tokenPath)).Trim());
        async Task GuardarAsync(string nombre, object valor) => await File.WriteAllTextAsync(Path.Combine(salida, nombre), JsonSerializer.Serialize(valor, formato));
        async Task<SolicitudContextoPersistido> LeerAsync() => (await escenario.Indices.ConsultarContextoAsync(ambito, entrada.ContextIdentity))!;
        async Task<SolicitudDocumentoFila[]> LeerHistoricasAsync() => (await db.QueryAsync<SolicitudDocumentoFila>(
            "SELECT id AS Id,id_documento AS IdDocumento,extraction_status AS ExtractionStatus,availability_reason AS AvailabilityReason," +
            "source_version AS SourceVersion,extraction_ref AS ExtractionRef,fragment_count AS FragmentCount,metadata_json AS MetadataJson " +
            "FROM ra_contex_solic_document_index WHERE context_id=43 ORDER BY id")).ToArray();
        async Task CapturarAsync(string paso)
        {
            var actual = await LeerAsync();
            pasos.Add(new { step = paso, output = actual.Contexto, liveDocuments = actual.Documentos, references = actual.Fragmentos,
                historicalAssociations = await LeerHistoricasAsync(),
                sourceRows = (await db.QueryAsync("SELECT ID,ENLASE,ID_INVENTARIO_DOCUMENTAL FROM CORRESPO WHERE ID IN (8258,8259) ORDER BY ID")).ToArray(),
                permissionRows = (await db.QueryAsync("SELECT USUARIOS_DA_Clave_Usuario,NOMBRE_GABINETE,CONSULTA_IMAGEN FROM permisos_usuarios_gabinetes WHERE USUARIOS_DA_Clave_Usuario=8 AND NOMBRE_GABINETE='CORRESPO'")).ToArray(),
                followUp = (await db.QueryAsync("SELECT id,event_status,retry_count,next_attempt_at,error_code,lease_owner,lease_until FROM ra_contex_solic_document_event WHERE context_id=43 AND event_type='solicitud-reconcile'")).ToArray(),
                checkpoints = (await db.QueryAsync("SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key=@scope ORDER BY id", new { scope = entrada.ScopeHash })).ToArray() });
            await GuardarAsync("pasos-tablas.json", pasos); await GuardarAsync("progreso.json", new { step = paso, atUtc = DateTime.UtcNow });
        }
        async Task HttpAsync(string paso, int estado, int? documentos)
        {
            const string ruta = "/api/GestionCorrespondencia/solicitudes/contexto-documental";
            using var request = new HttpRequestMessage(HttpMethod.Post, ruta) { Content = JsonContent.Create(entrada.Request) };
            request.Headers.Add("X-Correlation-ID", evento + "-" + paso);
            using var response = await cliente.SendAsync(request);
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            llamadas.Add(new { step = paso, input = new { method = "POST", path = ruta, actorId = 136, body = entrada.Request }, output = new { status = (int)response.StatusCode, body = body.RootElement.Clone() } });
            await GuardarAsync("intercambios-http.json", llamadas);
            Assert.Equal(estado, (int)response.StatusCode);
            if (documentos.HasValue) Assert.Equal(documentos.Value, body.RootElement.GetProperty("data").GetProperty("sourceCoverage").GetProperty("documentsReturned").GetInt32());
            else Assert.Contains("SOL_CTX_FORBIDDEN", body.RootElement.GetRawText());
        }
        async Task CambiarAsync(string paso, string sql, object parametros)
        {
            var filas = await db.ExecuteAsync(sql, parametros);
            if (paso == "desvincular") enlaceTemporal = filas > 0;
            if (paso == "revocar") permisoTemporal = filas > 0;
            cambios.Add(new { step = paso, sql, parameters = parametros, affectedRows = filas, atUtc = DateTime.UtcNow });
            await GuardarAsync("mutaciones-precondicion.json", cambios); Assert.Equal(1, filas);
        }
        async Task RestituirEnlaceAsync()
        {
            if (!enlaceTemporal) return;
            await CambiarAsync("restituir-enlace", "UPDATE CORRESPO SET ENLASE=@original WHERE ID=@id AND ENLASE IS NULL", new { original = entrada.OriginalRelation, id = 8259 });
            enlaceTemporal = false; restituidoEnlace = true;
        }
        async Task RestituirPermisoAsync()
        {
            if (!permisoTemporal) return;
            await CambiarAsync("restituir-permiso", "UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=1 WHERE USUARIOS_DA_Clave_Usuario=8 AND NOMBRE_GABINETE='CORRESPO' AND CONSULTA_IMAGEN=0", new { });
            permisoTemporal = false; restituidoPermiso = true;
        }
        async Task<long> EjecutarWorkerAsync(bool revocacion, long revision)
        {
            var anterior = escenario.Http.HttpContext;
            var reservas = 0; var limite = DateTime.UtcNow.AddMinutes(3);
            try
            {
                escenario.Http.HttpContext = null;
                while (DateTime.UtcNow < limite)
                {
                    reservas += await trabajador.ReconciliarPendientesAsync("DA");
                    var actual = await LeerAsync();
                    if (actual.Contexto.ContextVersion > revision && (revocacion ? actual.Contexto.ContextStatus == "stale" && actual.Documentos.Count == 0 && actual.Fragmentos.Count == 0 : actual.Documentos.Count == 1 && actual.Documentos[0].IdDocumento == 8258 && actual.Fragmentos.Count == 2)) break;
                    await Task.Delay(500);
                }
                Assert.True(reservas > 0); var final = await LeerAsync(); Assert.True(final.Contexto.ContextVersion > revision);
                var checkpoint = await escenario.Eventos.ConsultarCheckpointAsync(ambito, "solicitud-index:" + entrada.ContextIdentity, "solicitud-index", "revision");
                Assert.NotNull(checkpoint); using var cursor = JsonDocument.Parse(checkpoint.CursorJson!);
                Assert.Equal(final.Contexto.ContextVersion, cursor.RootElement.GetProperty("Cursor").GetInt64());
                if (revocacion) { Assert.Equal("stale", final.Contexto.ContextStatus); Assert.False(final.Contexto.InventoryComplete); Assert.Empty(final.Documentos); Assert.Empty(final.Fragmentos); }
                else { Assert.True(final.Contexto.InventoryComplete); Assert.Equal(1, final.Contexto.DocumentsFound); Assert.Equal(8258, Assert.Single(final.Documentos).IdDocumento); Assert.Equal(2, final.Fragmentos.Count); }
                var historicas = await LeerHistoricasAsync(); var retiradas = revocacion ? historicas : historicas.Where(d => d.IdDocumento == 8259);
                Assert.All(retiradas, d => { Assert.Equal("stale", d.ExtractionStatus); Assert.Null(d.SourceVersion); Assert.Null(d.ExtractionRef); Assert.Equal(0, d.FragmentCount); using var meta = JsonDocument.Parse(d.MetadataJson!); Assert.False(meta.RootElement.GetProperty("Linked").GetBoolean()); if (revocacion) Assert.Equal("access_revoked", d.AvailabilityReason); });
                await trabajador.ReconciliarPendientesAsync("DA"); Assert.Equal(final.Contexto.ContextVersion, (await LeerAsync()).Contexto.ContextVersion);
                await GuardarAsync(revocacion ? "worker-revocacion.json" : "worker-desvinculacion.json", new { status = "passed", reservationsProcessed = reservas, output = final.Contexto, historicalAssociations = historicas, references = final.Fragmentos, checkpointRevision = checkpoint.Revision, checkpointCursor = final.Contexto.ContextVersion, idempotencyVerified = true, currentActorRebuilt = true, clockOrLeaseForced = false });
                return final.Contexto.ContextVersion;
            }
            finally { escenario.Http.HttpContext = anterior; }
        }
        string Huella(object valor) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(valor)));
        async Task<string> HuellaNegocioAsync() => Huella(new {
            documents = (await db.QueryAsync("SELECT * FROM CORRESPO WHERE ID IN (8258,8259) ORDER BY ID")).ToArray(),
            production = (await db.QueryAsync("SELECT * FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL IN (1580,1581) ORDER BY ID_REGISTRO_PRODUCION_DOCUMENTAL")).ToArray(),
            permission = (await db.QueryAsync("SELECT * FROM permisos_usuarios_gabinetes WHERE USUARIOS_DA_Clave_Usuario=8 AND NOMBRE_GABINETE='CORRESPO'")).ToArray()
        });
        try
        {
            Assert.Equal(1, await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='CORRESPO' AND COLUMN_NAME='ENLASE' AND IS_NULLABLE='YES'"));
            Assert.Equal(2, await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM CORRESPO WHERE ID IN (8258,8259) AND ENLASE=@original", new { original = entrada.OriginalRelation }));
            Assert.Equal(1, await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM permisos_usuarios_gabinetes WHERE USUARIOS_DA_Clave_Usuario=8 AND NOMBRE_GABINETE='CORRESPO' AND CONSULTA_IMAGEN=1"));
            Assert.Equal(1, await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM relacion_usu_grup WHERE USUARIOS_DA_Clave_Usuario=8"));
            Assert.Equal(0, await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM permisos_grupos_gabinetes p JOIN relacion_usu_grup r ON r.GRUPOS_DA_Clave_Grupo=p.GRUPOS_DA_Clave_Grupo WHERE r.USUARIOS_DA_Clave_Usuario=8 AND p.NOMBRE_GABINETE='CORRESPO'"));
            var baseline = await LeerAsync(); Assert.Equal(43, baseline.Contexto.Id); Assert.Equal(entrada.ScopeHash, baseline.Contexto.ScopeKey);
            Assert.True(baseline.Contexto.InventoryComplete); Assert.Equal(2, baseline.Documentos.Count); Assert.Equal(4, baseline.Fragmentos.Count);
            var referencias = baseline.Fragmentos.Select(f => f.FragmentId).Order().ToArray(); var huellaAntes = await HuellaNegocioAsync();
            await HttpAsync("antes", 200, 2); await CapturarAsync("antes");
            enlaceTemporal = true;
            await CambiarAsync("desvincular", "UPDATE CORRESPO SET ENLASE=NULL WHERE ID=@id AND ENLASE=@original", new { id = 8259, original = entrada.OriginalRelation });
            await HttpAsync("desvinculado", 200, 1); await EjecutarWorkerAsync(false, baseline.Contexto.ContextVersion); await CapturarAsync("desvinculado");
            Assert.Equal(baseline.Fragmentos.Where(f => f.DocumentContextId == baseline.Documentos.Single(d => d.IdDocumento == 8258).Id).Select(f => f.FragmentId).Order(), (await LeerAsync()).Fragmentos.Select(f => f.FragmentId).Order());
            await RestituirEnlaceAsync();
            escenario.Http.HttpContext = new DefaultHttpContext { User = actor };
            await escenario.Indexador.IndexarContextoSolicitudAsync(entrada.Request, actor, evento + "-restaurar-enlace", evento + "-restaurar-enlace");
            Assert.Equal(referencias, (await LeerAsync()).Fragmentos.Select(f => f.FragmentId).Order().ToArray()); await HttpAsync("enlace-restituido", 200, 2); await CapturarAsync("enlace-restituido");
            var antesRevocar = await LeerAsync(); permisoTemporal = true;
            await CambiarAsync("revocar", "UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=0 WHERE USUARIOS_DA_Clave_Usuario=8 AND NOMBRE_GABINETE='CORRESPO' AND CONSULTA_IMAGEN=1", new { });
            await HttpAsync("revocado", 403, null); await EjecutarWorkerAsync(true, antesRevocar.Contexto.ContextVersion); await CapturarAsync("revocado");
            Assert.Equal(1, await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_contex_solic_document_event WHERE context_id=43 AND event_type='solicitud-reconcile' AND event_status='failed' AND error_code='SOLICITUD_INDEXACION_ACTOR_REVOCADO'"));
            await RestituirPermisoAsync();
            escenario.Http.HttpContext = new DefaultHttpContext { User = actor };
            await escenario.Indexador.IndexarContextoSolicitudAsync(entrada.Request, actor, evento + "-restaurar-permiso", evento + "-restaurar-permiso");
            Assert.Equal(referencias, (await LeerAsync()).Fragmentos.Select(f => f.FragmentId).Order().ToArray()); await HttpAsync("permiso-restituido", 200, 2); await CapturarAsync("final");
            Assert.Equal(huellaAntes, await HuellaNegocioAsync());
            await GuardarAsync("resultado-invalidaciones.json", new { status = "passed", contextId = 43, cases = new[] { "desvinculacion_real", "revocacion_real" }, sourcePreconditionsChangedByParameterizedSql = true, producerApiInvoked = false, producer454NotificationProven = false, serviceDoubles = false, repositoryDoubles = false, extractionTriggered = false, realBackgroundReconciler = true, originalReferenceIds = referencias, restoredReferenceIds = (await LeerAsync()).Fragmentos.Select(f => f.FragmentId).Order().ToArray(), sourceRowsRestored = true, sourceRowsBeforeSha256 = huellaAntes, sourceRowsAfterSha256 = await HuellaNegocioAsync(), relationRestored = restituidoEnlace, permissionRestored = restituidoPermiso });
        }
        finally
        {
            try { await RestituirPermisoAsync(); }
            finally
            {
                try { await RestituirEnlaceAsync(); }
                finally { await GuardarAsync("cleanup.json", new { relationRestored = !enlaceTemporal, permissionRestored = !permisoTemporal, pendingRelationMutation = enlaceTemporal, pendingPermissionMutation = permisoTemporal }); await db.ExecuteScalarAsync<int>("SELECT RELEASE_LOCK('SCRUM433_INVALIDACIONES_8259_DA8')"); }
            }
        }
    }

    private sealed class Entrada
    {
        public string Scope { get; set; } = "";
        public string ScopeHash { get; set; } = "";
        public string ContextIdentity { get; set; } = "";
        public int ContextId { get; set; }
        public int ActorId { get; set; }
        public int DaUserId { get; set; }
        public string Cabinet { get; set; } = "";
        public int DocumentToUnlink { get; set; }
        public int DocumentToPreserve { get; set; }
        public string OriginalRelation { get; set; } = "";
        public SolicitudDocumentalContextRequestDto Request { get; set; } = new();
    }
}
