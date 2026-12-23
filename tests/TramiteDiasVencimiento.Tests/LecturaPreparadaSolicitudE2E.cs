using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.DocumentExtraction;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

// Extensión del frame E2E 433: JWT real validado por su runner, servicios/repositorios productivos y MySQL existente.
internal static class LecturaPreparadaSolicitudE2E
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    internal static async Task EjecutarAsync(EscenarioIndexacionReal escenario, IConfiguration configuracion, ClaimsPrincipal actor,
        string scope, SolicitudDocumentalContextRequestDto entrada, SolicitudDocumentalContextRequestDto? adicional,
        string evento, string salida, int documentosEsperados, bool revocarPermiso)
    {
        var conexiones = new DbConnectionFactoryImpl(configuracion, "DA");
        using var db = await conexiones.GetOpenConnectionAsync("DA");
        var ambito = new StorageProcessingScope("da", scope);
        var usuario = long.Parse(actor.FindFirst("IdUsuarioDa")!.Value, CultureInfo.InvariantCulture);
        var motor = new DapperCrudEngine(conexiones); var store = new StorageProcessingStore(conexiones, motor);
        var lector = new StorageProcessingPreparedTextReadService(escenario.Disponibilidad, new StorageProcessingIntentRepository(store),
            new StorageProcessingDispatchRepository(store), new DocumentProcessingRepository(motor, conexiones),
            new StorageProcessingTextQueryRepository(store, motor), new StorageProcessingReadAuthorizationRepository(motor, conexiones));
        var claves = new Dictionary<string, object> { ["scope"] = scope };
        var scopeContexto = new { scope = MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoReglas.ObtenerClaveAmbito(ambito).Digest };
        var consultasContexto = new[] {
            "SELECT id,context_key,context_version,context_status,inventory_complete,documents_found FROM ra_contex_solic_context_index WHERE scope_key=@scope ORDER BY id",
            "SELECT d.id,d.context_id,d.id_documento,d.source_key,d.source_version,d.extraction_ref,d.extraction_status,d.fragment_count FROM ra_contex_solic_document_index d JOIN ra_contex_solic_context_index c ON c.id=d.context_id WHERE c.scope_key=@scope ORDER BY d.id",
            "SELECT f.id,f.document_context_id,f.fragment_id,f.extraction_ref,f.source_file_ref,f.page_number,f.selection_order FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id JOIN ra_contex_solic_context_index c ON c.id=d.context_id WHERE c.scope_key=@scope ORDER BY f.id",
            "SELECT id,context_id,document_context_id,event_type,event_status,event_key FROM ra_contex_solic_document_event WHERE scope_key=@scope ORDER BY id",
            "SELECT id,revision,cursor_json FROM ra_contex_solic_checkpoint WHERE scope_key=@scope ORDER BY id"
        };
        var consultas = new[] {
            "SELECT id,document_id,status,content_version,dedupe_key,revision FROM ra_docproc_storage_intent WHERE scope_key=@scope ORDER BY id",
            "SELECT d.id,d.intent_id,d.manifest_file_id,d.docproc_job_id,d.processor_type,d.ocr_job_id,d.office_job_id FROM ra_docproc_storage_dispatch d JOIN ra_docproc_storage_intent i ON i.id=d.intent_id WHERE i.scope_key=@scope ORDER BY d.id",
            "SELECT j.id,j.status,j.processor_type,j.processor_job_id FROM ra_docproc_job j JOIN ra_docproc_storage_dispatch d ON d.docproc_job_id=j.id JOIN ra_docproc_storage_intent i ON i.id=d.intent_id WHERE i.scope_key=@scope ORDER BY j.id"
        };
        async Task<object[]> SnapshotComunAsync()
        {
            var filas = new List<object>();
            foreach (var sql in consultas) filas.Add(new { query = sql, parameters = claves,
                rows = (await db.QueryAsync(sql, claves)).Select(r => new Dictionary<string, object?>((IDictionary<string, object?>)r)).ToArray() });
            return filas.ToArray();
        }
        async Task GuardarAsync(string nombre, object contenido) => await File.WriteAllTextAsync(Path.Combine(salida, nombre), JsonSerializer.Serialize(contenido, Json));
        async Task GuardarContextoAsync(string nombre)
        {
            var tablas = new List<object>();
            foreach (var sql in consultasContexto) tablas.Add(new { query = sql, parameters = scopeContexto,
                rows = (await db.QueryAsync(sql, scopeContexto)).Select(r => new Dictionary<string, object?>((IDictionary<string, object?>)r)).ToArray() });
            await GuardarAsync(nombre, tablas);
        }
        await GuardarContextoAsync("proyeccion-antes.json");
        var antes = await SnapshotComunAsync(); await GuardarAsync("nucleo-antes.json", antes);
        await GuardarAsync("entrada-adaptador.json", new { method = "ISolicitudDocumentalExtractionService.LeerReferenciasPreparadasAsync",
            request = entrada, additionalRequest = adicional, actorId = actor.FindFirst("usuarioid")!.Value, requestId = evento,
            preparationEnabled = false, existingScope = scope });
        var indexado = await escenario.Indexador.IndexarContextoSolicitudAsync(entrada, actor, evento + "-index", evento);
        var persistido = (await escenario.Indices.ConsultarContextoAsync(ambito, indexado.SolicitudIdentity))!;
        Assert.Equal(documentosEsperados, persistido.Documentos.Count);
        await GuardarAsync("indice-preparado.json", persistido);
        var lectura = await escenario.Extraccion.LeerReferenciasPreparadasAsync(entrada, actor, evento + "-read");
        Assert.Equal(documentosEsperados, lectura.Documents.Count);
        Assert.All(lectura.Documents, d => Assert.Null(d.Summary));
        await GuardarAsync("salida-adaptador.json", lectura);
        var comparaciones = new List<object>();
        foreach (var documento in lectura.Documents)
        {
            var asociacion = Assert.Single(persistido.Documentos, d => d.StableSourceId == documento.StableSourceId);
            Assert.Equal(asociacion.SourceVersion, documento.SourceVersion); Assert.Equal(asociacion.ExtractionRef, documento.ExtractionRef);
            var referencias = persistido.Fragmentos.Where(f => f.DocumentContextId == asociacion.Id).ToDictionary(f => f.FragmentId, StringComparer.Ordinal);
            var identidad = new StorageProcessingIdentity(ambito, asociacion.Gabinete, asociacion.IdDocumento);
            foreach (var fragmento in documento.Fragments)
            {
                Assert.True(referencias.TryGetValue(fragmento.FragmentId, out var preparada));
                Assert.Equal(preparada.PageNumber, fragmento.Page);
                var sql = """
                    SELECT c.id AS ChunkId,c.artifact_id AS ArtifactId,c.chunk_text AS Text,c.chunk_hash AS Hash,c.page_number AS PageNumber,d.dispatch_key AS DispatchKey
                    FROM ra_ocr_text_chunk c JOIN ra_docproc_storage_dispatch d ON d.ocr_job_id=c.ocr_job_id
                    JOIN ra_docproc_storage_intent i ON i.id=d.intent_id JOIN ra_docproc_storage_manifest_file f ON f.id=d.manifest_file_id AND f.manifest_id=i.manifest_id
                    JOIN ra_ocr_artifact a ON a.id=c.artifact_id AND a.ocr_job_id=c.ocr_job_id
                    WHERE i.scope_key=@scope AND i.cabinet=@cabinet AND i.document_id=@document AND i.content_version=@version AND i.dedupe_key=@extraction AND f.id=@file
                    UNION ALL
                    SELECT c.id,c.artifact_id,c.chunk_text,c.chunk_hash,c.page_number,d.dispatch_key
                    FROM ra_office_text_chunk c JOIN ra_docproc_storage_dispatch d ON d.office_job_id=c.office_job_id
                    JOIN ra_docproc_storage_intent i ON i.id=d.intent_id JOIN ra_docproc_storage_manifest_file f ON f.id=d.manifest_file_id AND f.manifest_id=i.manifest_id
                    JOIN ra_office_artifact a ON a.id=c.artifact_id AND a.office_job_id=c.office_job_id
                    WHERE i.scope_key=@scope AND i.cabinet=@cabinet AND i.document_id=@document AND i.content_version=@version AND i.dedupe_key=@extraction AND f.id=@file
                    """;
                var filas = await db.QueryAsync<FragmentoSql>(sql, new { scope, cabinet = asociacion.Gabinete, document = asociacion.IdDocumento,
                    version = documento.SourceVersion, extraction = documento.ExtractionRef, file = long.Parse(preparada.SourceFileRef!, CultureInfo.InvariantCulture) });
                var fuente = Assert.Single(filas, f => StorageProcessingCanonicalIdentity.Encode("storage-fragment-v1", f.DispatchKey,
                    StorageProcessingCanonicalIdentity.Number(f.ArtifactId), StorageProcessingCanonicalIdentity.Number(f.ChunkId), f.Hash).Digest == fragmento.FragmentId);
                var textoSanitizado = string.Concat(fuente.Text.Where(c => !char.IsControl(c) || c is '\n' or '\r' or '\t'));
                Assert.True(textoSanitizado.StartsWith(fragmento.Text, StringComparison.Ordinal));
                if (!lectura.AgentContext.Limits.Truncated) Assert.Equal(textoSanitizado, fragmento.Text);
                Assert.Equal(fuente.PageNumber, fragmento.Page);
                comparaciones.Add(new { documentId = asociacion.IdDocumento, fragmentId = fragmento.FragmentId, page = fragmento.Page,
                    characters = fragmento.Text.Length, completeCommonText = textoSanitizado == fragmento.Text, sqlSourceValidated = true,
                    textSha256 = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(fragmento.Text))) });
            }
            if (documento.Availability == "ready") Assert.NotEmpty(documento.Fragments);
        }
        await GuardarAsync("oraculo-fragmentos.json", comparaciones);
        var revisionDespuesLectura = (await escenario.Indices.ConsultarContextoAsync(ambito, indexado.SolicitudIdentity))!.Contexto.ContextVersion;
        Assert.Equal(indexado.ContextVersion, revisionDespuesLectura);
        var acotadaEntrada = JsonSerializer.Deserialize<SolicitudDocumentalContextRequestDto>(JsonSerializer.Serialize(entrada, Json), Json)!;
        acotadaEntrada = new() { ResolutionSource = acotadaEntrada.ResolutionSource, Radicado = acotadaEntrada.Radicado,
            IdRespuestaRadicado = acotadaEntrada.IdRespuestaRadicado, Tipo = acotadaEntrada.Tipo, IdRutaWorkflow = acotadaEntrada.IdRutaWorkflow,
            IdTareaWorkflow = acotadaEntrada.IdTareaWorkflow, WorkflowAccessMode = acotadaEntrada.WorkflowAccessMode,
            Limits = new() { MaxDocuments = 1, MaxFragmentsPerDocument = 1, MaxCharacters = 32 } };
        var acotada = await escenario.Extraccion.LeerReferenciasPreparadasAsync(acotadaEntrada, actor, evento + "-limited");
        Assert.InRange(acotada.Documents.Sum(d => d.Fragments.Sum(f => f.Text.Length)), 0, 32);
        await GuardarAsync("salida-limitada.json", acotada);
        var casos = new List<object> { new { name = "real_existing_common_result", status = "passed" }, new { name = "limited_prepared_read", status = "passed" } };
        if (adicional is not null)
        {
            var segundo = await escenario.Indexador.IndexarContextoSolicitudAsync(adicional, actor, evento + "-other", evento);
            Assert.NotEqual(indexado.SolicitudIdentity, segundo.SolicitudIdentity);
            var compartida = await escenario.Extraccion.LeerReferenciasPreparadasAsync(adicional, actor, evento + "-shared");
            Assert.Equal(lectura.Documents.Select(d => (d.StableSourceId, d.SourceVersion, d.ExtractionRef)), compartida.Documents.Select(d => (d.StableSourceId, d.SourceVersion, d.ExtractionRef)));
            Assert.Equal(lectura.Documents.SelectMany(d => d.Fragments).Select(f => (f.FragmentId, f.Text)), compartida.Documents.SelectMany(d => d.Fragments).Select(f => (f.FragmentId, f.Text)));
            await GuardarAsync("salida-contexto-compartido.json", compartida);
            casos.Add(new { name = "two_real_contexts_share_extraction", status = "passed", firstContextId = indexado.Id, secondContextId = segundo.Id });
        }
        var documentoConTexto = lectura.Documents.FirstOrDefault(d => d.Fragments.Count > 0);
        if (documentoConTexto is not null)
        {
            var revisionLector = CrearConControl(async () => { await escenario.Indexador.IndexarContextoSolicitudAsync(entrada, actor, evento + "-race", evento); });
            var error = await Assert.ThrowsAsync<StorageProcessingException>(() => revisionLector.LeerReferenciasPreparadasAsync(entrada, actor, evento + "-revision"));
            Assert.Equal("SOLICITUD_CONTEXTO_REVISION_CONFLICTO", error.Code);
            casos.Add(new { name = "real_cas_revision_change_discards_output", status = "passed", errorCode = error.Code });
            var otro = lectura.Documents.FirstOrDefault(d => d.StableSourceId != documentoConTexto.StableSourceId && d.Fragments.Count > 0);
            if (otro is not null)
            {
                var fila = persistido.Documentos.Single(d => d.StableSourceId == otro.StableSourceId);
                var ajena = await Assert.ThrowsAsync<StorageProcessingException>(() => lector.LeerFragmentosPreparadosAsync(new(ambito, fila.Gabinete, fila.IdDocumento),
                    usuario, otro.SourceVersion!, otro.ExtractionRef!, [documentoConTexto.Fragments[0].FragmentId]));
                Assert.Equal("STORAGE_PROCESSING_PREPARED_REFERENCE_INVALID", ajena.Code);
                casos.Add(new { name = "real_reference_from_other_document_rejected", status = "passed", errorCode = ajena.Code });
            }
            if (revocarPermiso)
            {
                Assert.Equal("1", Environment.GetEnvironmentVariable("SCRUM434_AUTORIZA_REVOCACION_REVERSIBLE"));
                Assert.Equal(8, usuario);
                var permiso = await db.QuerySingleAsync<int>("SELECT CONSULTA_IMAGEN FROM permisos_usuarios_gabinetes WHERE USUARIOS_DA_Clave_Usuario=@usuario AND NOMBRE_GABINETE='CORRESPO'", new { usuario });
                Assert.Equal(1, permiso);
                var alterado = false;
                try
                {
                    var revocacionLector = CrearConControl(async () => { Assert.Equal(1, await db.ExecuteAsync("UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=0 WHERE USUARIOS_DA_Clave_Usuario=@usuario AND NOMBRE_GABINETE='CORRESPO' AND CONSULTA_IMAGEN=1", new { usuario })); alterado = true; });
                    var revocado = await Assert.ThrowsAsync<StorageProcessingException>(() => revocacionLector.LeerReferenciasPreparadasAsync(entrada, actor, evento + "-revoked"));
                    Assert.Equal("SOL_CTX_FORBIDDEN", revocado.Code);
                    casos.Add(new { name = "real_permission_revoked_after_shared_read", status = "passed", errorCode = revocado.Code });
                }
                finally
                {
                    if (alterado) Assert.Equal(1, await db.ExecuteAsync("UPDATE permisos_usuarios_gabinetes SET CONSULTA_IMAGEN=1 WHERE USUARIOS_DA_Clave_Usuario=@usuario AND NOMBRE_GABINETE='CORRESPO' AND CONSULTA_IMAGEN=0", new { usuario }));
                    Assert.Equal(1, await db.QuerySingleAsync<int>("SELECT CONSULTA_IMAGEN FROM permisos_usuarios_gabinetes WHERE USUARIOS_DA_Clave_Usuario=@usuario AND NOMBRE_GABINETE='CORRESPO'", new { usuario }));
                    await GuardarAsync("restitucion-permiso.json", new { restored = true, actorDa = usuario, cabinet = "CORRESPO", field = "CONSULTA_IMAGEN", before = 1, temporary = 0, after = 1 });
                }
                var restituida = await escenario.Extraccion.LeerReferenciasPreparadasAsync(entrada, actor, evento + "-restored");
                Assert.Equal(lectura.Documents.SelectMany(d => d.Fragments).Select(f => f.FragmentId), restituida.Documents.SelectMany(d => d.Fragments).Select(f => f.FragmentId));
                await GuardarAsync("salida-restituida.json", restituida);
            }
        }
        var despues = await SnapshotComunAsync(); await GuardarAsync("nucleo-despues.json", despues);
        Assert.Equal(JsonSerializer.Serialize(antes, Json), JsonSerializer.Serialize(despues, Json));
        await GuardarAsync("resultado.json", new { status = "passed", issue = "SCRUM-434", cases = casos, documents = lectura.Documents.Count,
            fragments = lectura.Documents.Sum(d => d.Fragments.Count), characters = lectura.Documents.Sum(d => d.Fragments.Sum(f => f.Text.Length)),
            aggregateState = lectura.AgentContext.ContextStatus, originalContextId = indexado.Id, scope, normalLoginTokenValidated = true,
            mocks = false, newJobs = 0, newOcr = false, ddlExecuted = false, preparedReadPersisted = false,
            backgroundIndexProjectionWritten = true, contextRevisionAfterPureRead = revisionDespuesLectura,
            publicPreparedHttpEndpointIntegrated = false, sqlOracleValidated = true });
        await GuardarContextoAsync("proyeccion-despues.json");

        SolicitudDocumentalExtractionService CrearConControl(Func<Task> accion) => new(escenario.Consulta, escenario.Indices,
            escenario.Identidades, escenario.Disponibilidad, new DespuesDeLecturaReal(lector, accion),
            Options.Create(new StorageProcessingOptions { Enabled = false, BaseScopes = new() { ["DA"] = scope } }),
            NullLogger<SolicitudDocumentalExtractionService>.Instance);
    }

    private sealed class DespuesDeLecturaReal(IStorageProcessingPreparedTextReadService real, Func<Task> despues) : IStorageProcessingPreparedTextReadService
    {
        private bool _ejecutado;
        public async Task<IReadOnlyList<StorageProcessingQueryChunk>> LeerFragmentosPreparadosAsync(StorageProcessingIdentity identidad, long usuarioDocumental,
            string versionOrigen, string referenciaExtraccion, IReadOnlyList<string> referencias, CancellationToken cancelacion = default)
        {
            var resultado = await real.LeerFragmentosPreparadosAsync(identidad, usuarioDocumental, versionOrigen, referenciaExtraccion, referencias, cancelacion);
            if (!_ejecutado) { _ejecutado = true; await despues(); }
            return resultado;
        }
    }

    private sealed class FragmentoSql
    {
        public long ChunkId { get; set; }
        public long ArtifactId { get; set; }
        public string Text { get; set; } = "";
        public string? Hash { get; set; }
        public int? PageNumber { get; set; }
        public string DispatchKey { get; set; } = "";
    }
}
