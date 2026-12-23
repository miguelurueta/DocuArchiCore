using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using Microsoft.IdentityModel.Tokens;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.DataAccess;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class IndexacionWorkerE2EAttribute : FactAttribute
{
    public IndexacionWorkerE2EAttribute()
    {
        if (Environment.GetEnvironmentVariable("SCRUM433_WORKER_E2E") != "1")
            Skip = "Requiere runner de worker real y frame controlado. Admite datos existentes con JWT de login normal validado; nunca ejecuta DDL.";
    }
}

public sealed class SolicitudIndexacionWorkerE2ETests
{
    [IndexacionWorkerE2E]
    public async Task Frame_IndexacionReutilizaServiciosRealesYVerificaReferenciasDeWorker()
    {
        var framePath = Environment.GetEnvironmentVariable("SCRUM433_WORKER_FRAME") ?? throw new InvalidOperationException("WORKER_FRAME_REQUIRED");
        var configPath = Environment.GetEnvironmentVariable("SCRUM433_WORKER_CONFIG") ?? throw new InvalidOperationException("WORKER_CONFIG_REQUIRED");
        var salida = Environment.GetEnvironmentVariable("SCRUM433_WORKER_SALIDA") ?? throw new InvalidOperationException("WORKER_OUTPUT_REQUIRED");
        Directory.CreateDirectory(salida);
        var fase = "frame";
        try
        {
            var frame = JsonSerializer.Deserialize<Frame>(await File.ReadAllTextAsync(framePath), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
            Assert.True(frame.Scope.StartsWith("scrum433-worker-") || frame.Scope.StartsWith("scrum433-e2ed-"));
            Assert.StartsWith("scrum433-", frame.EventOrigin);
            var config = new ConfigurationBuilder().AddJsonFile(configPath).Build();
            var cadena = new MySqlConnectionStringBuilder(config.GetConnectionString("MySqlConnection_DA"));
            Assert.Contains(cadena.Server, new[] { "127.0.0.1", "localhost", "::1" });
            Assert.Equal(frame.NormalLoginTokenFile is null ? "scrum433_e2e" : "docuarchi", cadena.Database, ignoreCase: true);
            using var db = await new DbConnectionFactoryImpl(config, "DA").GetOpenConnectionAsync("DA");
            fase = "fixture-actor";
            var usuario = await db.QuerySingleAsync<Actor>("SELECT id_Remit_Dest_Int AS Id,Login_Usuario AS Login,Relacion_Da AS UsuarioDa,Relacion_Id_Usuario_Radicacion AS Radicador,Empresa_Gestion_Documental_Id_Empresa AS Empresa FROM remit_dest_interno WHERE id_Remit_Dest_Int=@id AND Estado_Usuario=1", new { id = frame.ActorId });
            Assert.True(usuario.UsuarioDa > 0 && usuario.Empresa > 0);
            ClaimsPrincipal actor;
            if (frame.NormalLoginTokenFile is not null)
            {
                fase = "validate-real-login-token";
                var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
                actor = handler.ValidateToken(await File.ReadAllTextAsync(frame.NormalLoginTokenFile), new TokenValidationParameters {
                    ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
                    ValidateIssuer = true, ValidIssuer = config["Jwt:Issuer"], ValidateAudience = true, ValidAudience = config["Jwt:Audience"], ValidateLifetime = true, ClockSkew = TimeSpan.Zero
                }, out _);
                Assert.Equal(usuario.Id.ToString(CultureInfo.InvariantCulture), actor.FindFirst("usuarioid")?.Value);
                Assert.Equal(usuario.UsuarioDa.ToString(CultureInfo.InvariantCulture), actor.FindFirst("IdUsuarioDa")?.Value);
                Assert.Equal("DA", actor.FindFirst("defaulalias")?.Value);
            }
            else actor = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("usuarioid", usuario.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim("IdUsuarioDa", usuario.UsuarioDa.ToString(CultureInfo.InvariantCulture)), new Claim("IdUsuarioRadicador", usuario.Radicador.ToString(CultureInfo.InvariantCulture)),
                new Claim("emp", usuario.Empresa.ToString(CultureInfo.InvariantCulture)), new Claim("defaulalias", "DA"), new Claim("defaulaliaswf", "WF"),
                new Claim("login", usuario.Login), new Claim("perm", "ra.gestion.respuesta") }, "isolated-owned-fixture-actor"));
            var escenario = ComposicionIndexacionReal.CrearEscenarioIndexacionReal(config, actor, frame.Scope, frame.PreparationEnabled);
            if (frame.VerifyPreparedResults)
            {
                fase = "scrum434-real-prepared-results";
                Assert.NotNull(frame.NormalLoginTokenFile); Assert.False(frame.PreparationEnabled);
                await LecturaPreparadaSolicitudE2E.EjecutarAsync(escenario, config, actor, frame.Scope,
                    frame.Request!, frame.AdditionalPreparedRequest, frame.EventOrigin, salida, frame.ExpectedDocuments,
                    frame.VerifyPreparedPermissionRevocation);
                return;
            }
            if (frame.VerifyReversibleSourceInvalidations)
            {
                fase = "real-reversible-source-invalidations";
                Assert.NotNull(frame.NormalLoginTokenFile); Assert.False(frame.PreparationEnabled);
                await InvalidacionesReversiblesSolicitudE2E.EjecutarAsync(escenario, config, actor,
                    frame.ReversibleFixturePath!, frame.ApiBaseUrl!, frame.NormalLoginTokenFile, frame.EventOrigin, salida);
                return;
            }
            if (frame.PreflightDeleteOnly)
            {
                fase = "read-only-real-delete-pipeline";
                Assert.NotNull(frame.NormalLoginTokenFile);
                Assert.NotNull(frame.AdditionalLoginTokenFile);
                var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
                var administrador = handler.ValidateToken(await File.ReadAllTextAsync(frame.AdditionalLoginTokenFile), new TokenValidationParameters {
                    ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
                    ValidateIssuer = true, ValidIssuer = config["Jwt:Issuer"], ValidateAudience = true, ValidAudience = config["Jwt:Audience"], ValidateLifetime = true, ClockSkew = TimeSpan.Zero
                }, out _);
                Assert.Equal("141", administrador.FindFirst("usuarioid")?.Value);
                var resultadoPreflight = await EvaluarRestriccionesRealesSinMutacionAsync(config, db, actor, administrador, frame.EventOrigin);
                await File.WriteAllTextAsync(Path.Combine(salida, "resultado.json"), JsonSerializer.Serialize(new { status = "passed", stage = frame.Stage,
                    normalLoginTokenValidated = true, indexerInvoked = false, deletionUseCaseInvoked = false, repositoryDoubles = false, serviceDoubles = false,
                    preflight = resultadoPreflight }, new JsonSerializerOptions { WriteIndented = true }));
                return;
            }
            if (frame.CommonDocumentOnly)
            {
                Assert.NotNull(frame.NormalLoginTokenFile);
                var conexiones = new DbConnectionFactoryImpl(config, "DA");
                var motor = new MiApp.Repository.DataAccess.DapperCrudEngine(conexiones);
                var permisos = new MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingReadAuthorizationRepository(motor, conexiones);
                Assert.True(await permisos.PuedeLeerDocumentoAsync(usuario.UsuarioDa, frame.Cabinet!, frame.DocumentId, "DA"));
                var identidad = await escenario.Identidades.ResolveAsync("DA", frame.Cabinet!, frame.DocumentId);
                var disponibilidad = await escenario.Disponibilidad.ConsultarDisponibilidadPersistidaAsync(identidad, 2000);
                if (frame.Expected == "pending")
                {
                    var primera = await escenario.Preparaciones.SolicitarPreparacionDocumentoAsync(identidad, disponibilidad.Sello, frame.ActorId, frame.EventOrigin);
                    Assert.NotNull(primera);
                    var repetida = await escenario.Preparaciones.SolicitarPreparacionDocumentoAsync(identidad, disponibilidad.Sello, frame.ActorId, frame.EventOrigin);
                    Assert.Equal(primera.Id, repetida!.Id);
                    disponibilidad = await escenario.Disponibilidad.ConsultarDisponibilidadPersistidaAsync(identidad, 2000);
                }
                Assert.Equal(frame.Expected, disponibilidad.Estado);
                var chunks = (await db.QueryAsync<FragmentoOcr>("SELECT c.id AS Id,c.chunk_index AS Secuencia,c.page_number AS Pagina,c.char_start AS Inicio,c.char_end AS Fin,c.chunk_hash AS Hash FROM ra_ocr_text_chunk c JOIN ra_docproc_storage_dispatch d ON d.ocr_job_id=c.ocr_job_id JOIN ra_docproc_storage_intent i ON i.id=d.intent_id WHERE i.scope_key=@scope AND i.document_id=@document ORDER BY c.chunk_index,c.id", new { scope = frame.Scope, document = frame.DocumentId })).ToArray();
                if (frame.Expected == "ready")
                {
                    Assert.NotEmpty(chunks); Assert.Equal(chunks.Length, disponibilidad.Fragmentos.Count);
                    Assert.All(chunks, c => Assert.InRange(c.Pagina ?? 0, 1, frame.ExpectedPhysicalPages));
                    Assert.Equal(chunks.Select(c => c.Pagina), disponibilidad.Fragmentos.Select(f => f.Pagina));
                    Assert.True(chunks.Select(c => c.Pagina).Distinct().Count() > 1);
                }
                await File.WriteAllTextAsync(Path.Combine(salida, "resultado.json"), JsonSerializer.Serialize(new {
                    status = "passed", stage = frame.Stage, association = new { ExtractionStatus = disponibilidad.Estado, SourceVersion = disponibilidad.Version, ExtractionRef = disponibilidad.Extraccion },
                    references = disponibilidad.Fragmentos.Select(f => new { FragmentId = f.Id, PageNumber = f.Pagina }), ocrChunks = chunks,
                    normalLoginTokenValidated = true, commonDocumentOnly = true, requestIndexInvoked = false, sourceAuthorizationVerified = true
                }, new JsonSerializerOptions { WriteIndented = true }));
                return;
            }
            if (frame.VerifyRemovedDocument)
            {
                fase = "real-background-reconciliation-after-delete";
                await VerificarRetiradaConReconciliadorRealAsync(escenario, config, frame, salida);
                return;
            }
            var entrada = frame.Request ?? new SolicitudDocumentalContextRequestDto { IdRespuestaRadicado = frame.ResponseId };
            fase = "index-real";
            var resultado = await escenario.Indexador.IndexarContextoSolicitudAsync(entrada, actor, frame.EventOrigin, frame.EventOrigin);
            Assert.Equal(frame.ResponseId, resultado.IdSolicitud); Assert.Equal(frame.ExpectedDocuments, resultado.DocumentsFound);
            var persistido = await escenario.Indices.ConsultarContextoAsync(new("da", frame.Scope), resultado.SolicitudIdentity);
            Assert.NotNull(persistido);
            Assert.Equal(frame.ExpectedDocuments, persistido.Documentos.Count);
            var documento = Assert.Single(persistido.Documentos, d => frame.DocumentId == 0 || d.IdDocumento == frame.DocumentId);
            var fragmentosDocumento = persistido.Fragmentos.Where(f => f.DocumentContextId == documento.Id).ToArray();
            if (frame.DocumentId > 0) Assert.Equal(frame.DocumentId, documento.IdDocumento);
            if (frame.Cabinet is not null) Assert.Equal(frame.Cabinet, documento.Gabinete);
            Assert.Equal(frame.Expected, documento.ExtractionStatus);
            object[] ocrChunks = [];
            if (frame.Expected is "ready" or "partial")
            {
                Assert.True(fragmentosDocumento.Length > 0); Assert.NotNull(documento.SourceVersion); Assert.NotNull(documento.ExtractionRef);
                var intencion = await db.QuerySingleAsync<Intento>("SELECT id AS Id,content_version AS Version,dedupe_key AS Extraccion FROM ra_docproc_storage_intent WHERE scope_key=@scope AND cabinet=@cabinet AND document_id=@document ORDER BY id DESC LIMIT 1",
                    new { scope = frame.Scope, cabinet = documento.Gabinete, document = documento.IdDocumento });
                Assert.Equal(intencion.Version, documento.SourceVersion); Assert.Equal(intencion.Extraccion, documento.ExtractionRef);
                Assert.All(fragmentosDocumento, f => Assert.Equal(documento.ExtractionRef, f.ExtractionRef));
                Assert.Equal(fragmentosDocumento.Length, fragmentosDocumento.Select(f => f.FragmentId).Distinct().Count());
                if (frame.RequirePageNumbers)
                {
                    var versionExtractor = await db.QuerySingleAsync<string>("SELECT extractor_version FROM ra_docproc_storage_intent WHERE id=@id AND scope_key=@scope", new { id = intencion.Id, scope = frame.Scope });
                    Assert.Equal("storage-files-v2-pages", versionExtractor);
                    var chunks = (await db.QueryAsync<FragmentoOcr>("SELECT c.id AS Id,c.chunk_index AS Secuencia,c.page_number AS Pagina,c.char_start AS Inicio,c.char_end AS Fin,c.chunk_hash AS Hash FROM ra_ocr_text_chunk c JOIN ra_docproc_storage_dispatch d ON d.ocr_job_id=c.ocr_job_id WHERE d.intent_id=@id ORDER BY c.chunk_index,c.id", new { id = intencion.Id })).ToArray();
                    Assert.Equal(fragmentosDocumento.Length, chunks.Length);
                    Assert.All(chunks, c => Assert.InRange(c.Pagina ?? 0, 1, frame.ExpectedPhysicalPages));
                    Assert.Equal(chunks.Select(c => c.Pagina), fragmentosDocumento.OrderBy(f => f.SelectionOrder).Select(f => f.PageNumber));
                    if (frame.ExpectedPhysicalPages > 1) Assert.True(chunks.Select(c => c.Pagina).Distinct().Count() > 1);
                    ocrChunks = chunks.Cast<object>().ToArray();
                }
            }
            else Assert.Empty(persistido.Fragmentos);
            if (frame.Expected == "partial")
            {
                Assert.Equal("partial", resultado.ContextStatus);
                Assert.Equal(0, resultado.DocumentsReady);
                Assert.Equal(frame.ExpectedDocuments, resultado.DocumentsPartial);
                foreach (var filaDocumento in persistido.Documentos)
                {
                    Assert.Equal("partial", filaDocumento.ExtractionStatus);
                    var estados = (await db.QueryAsync<string>("SELECT j.status FROM ra_docproc_storage_intent i JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id JOIN ra_docproc_job j ON j.id=d.docproc_job_id WHERE i.scope_key=@scope AND i.document_id=@id ORDER BY d.id", new { scope = frame.Scope, id = filaDocumento.IdDocumento })).ToArray();
                    Assert.Equal(2, estados.Length);
                    Assert.Contains("ready", estados); Assert.Contains("low_quality", estados);
                }
            }
            object? seguimientoInterrumpido = null;
            if (frame.ReserveFollowUpBeforeExit)
            {
                fase = "reserve-followup-before-exit";
                var conexionesSeguimiento = new DbConnectionFactoryImpl(config, "DA");
                var motorSeguimiento = new DapperCrudEngine(conexionesSeguimiento);
                var seguimientos = new SeguimientoIndexacionSolicitudRepository(conexionesSeguimiento, motorSeguimiento);
                var ambitoSeguimiento = new StorageProcessingScope("da", frame.Scope);
                var reservado = await seguimientos.ReservarSiguienteAsync(ambitoSeguimiento, frame.EventOrigin + "-interrupted");
                Assert.NotNull(reservado); Assert.Equal(resultado.Id, reservado.Evento.ContextId);
                fase = "revalidate-actor-from-persisted-followup";
                var cuentaActual = await new ActorIndexacionSolicitudRepository(motorSeguimiento)
                    .ConsultarActorVigenteAsync(ambitoSeguimiento, reservado.Seguimiento);
                Assert.NotNull(cuentaActual); Assert.True(cuentaActual.CuentaVigente);
                Assert.Equal(usuario.Id, reservado.Seguimiento.UsuarioGestion);
                seguimientoInterrumpido = new { eventId = reservado.Evento.Id, contextId = reservado.Evento.ContextId,
                    owner = reservado.Evento.LeaseOwner, leaseUntil = reservado.Evento.LeaseUntil, cycle = reservado.Ciclo,
                    actorRevalidated = true, tokenRetained = false, processExitsWithoutCompletingLease = true };
            }
            var version = resultado.ContextVersion;
            fase = "idempotency-real";
            var eventoAntes = await escenario.Eventos.ConsultarEventoOrigenAsync(new("da", frame.Scope),
                persistido.Contexto.SolicitudIdentity, frame.EventOrigin);
            var repetido = await escenario.Indexador.IndexarContextoSolicitudAsync(entrada, actor, frame.EventOrigin, frame.EventOrigin);
            var eventoDespues = await escenario.Eventos.ConsultarEventoOrigenAsync(new("da", frame.Scope),
                persistido.Contexto.SolicitudIdentity, frame.EventOrigin);
            Assert.NotNull(eventoAntes); Assert.Equal(eventoAntes.Id, eventoDespues!.Id);
            Assert.True(repetido.ContextVersion >= version);
            object? revisionEventos = null;
            if (frame.ReplayEventOrigin is not null)
            {
                fase = "duplicate-late-and-stale-revision";
                Assert.NotNull(frame.NormalLoginTokenFile);
                Assert.False(frame.PreparationEnabled);
                revisionEventos = await VerificarEventosDuplicadosYTardiosAsync(escenario, db, frame, entrada, actor, persistido, salida);
            }
            await File.WriteAllTextAsync(Path.Combine(salida, "resultado.json"), JsonSerializer.Serialize(new {
                status = "passed", stage = frame.Stage, request = entrada, eventOrigin = frame.EventOrigin,
                output = resultado, association = documento, references = fragmentosDocumento, ocrChunks,
                idempotentRetryVersion = repetido.ContextVersion, normalLoginTokenValidated = frame.NormalLoginTokenFile is not null,
                httpContextPreparationEndpointUsed = false, repositoryDoubles = false, serviceDoubles = false,
                interruptedFollowUp = seguimientoInterrumpido, idempotentProjectionEventId = eventoDespues.Id,
                eventReplayVerification = revisionEventos
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception causa)
        {
            var codigo = causa is StorageProcessingException error ? error.Code : causa.GetType().Name;
            var diagnosticos = new List<object>();
            for (var actual = causa; actual is not null; actual = actual.InnerException!)
                diagnosticos.Add(new { type = actual.GetType().Name,
                    controlledCode = actual is StorageProcessingException controlada ? controlada.Code : null,
                    providerNumber = actual is MySqlException mysql ? (int?)mysql.Number : null,
                    testFrames = new System.Diagnostics.StackTrace(actual, true).GetFrames()?
                        .Where(f => f.GetMethod()?.DeclaringType?.Namespace == "TramiteDiasVencimiento.Tests")
                        .Select(f => new { method = f.GetMethod()!.Name, line = f.GetFileLineNumber() }).ToArray() });
            await File.WriteAllTextAsync(Path.Combine(salida, "resultado.json"), JsonSerializer.Serialize(new {
                status = "failed", stage = fase, errorCode = codigo, diagnostics = diagnosticos }));
            throw new Xunit.Sdk.XunitException("SCRUM433_WORKER_FRAME_FAILED stage=" + fase + " code=" + codigo);
        }
    }

    private static async Task<object> VerificarEventosDuplicadosYTardiosAsync(EscenarioIndexacionReal escenario,
        System.Data.IDbConnection db, Frame frame, SolicitudDocumentalContextRequestDto entrada, ClaimsPrincipal actor,
        SolicitudContextoPersistido persistido, string salida)
    {
        var ambito = new StorageProcessingScope("da", frame.Scope);
        var contexto = persistido.Contexto;
        var eventoAntiguo = await escenario.Eventos.ConsultarEventoOrigenAsync(ambito, contexto.SolicitudIdentity, frame.ReplayEventOrigin!);
        Assert.NotNull(eventoAntiguo);
        using var payload = JsonDocument.Parse(eventoAntiguo.PayloadJson!);
        var revisionAntigua = payload.RootElement.GetProperty("Revision").GetInt64();
        Assert.True(revisionAntigua < contexto.ContextVersion);
        var particion = "solicitud-index:" + contexto.SolicitudIdentity;
        var checkpoint = await escenario.Eventos.ConsultarCheckpointAsync(ambito, particion, "solicitud-index", "revision");
        Assert.NotNull(checkpoint);
        async Task<string> LeerTablasAsync() => JsonSerializer.Serialize(new {
            context = (await db.QueryAsync("SELECT * FROM ra_contex_solic_context_index WHERE id=@id AND scope_key=@scope", new { id = contexto.Id, scope = contexto.ScopeKey })).ToArray(),
            documents = (await db.QueryAsync("SELECT * FROM ra_contex_solic_document_index WHERE context_id=@id ORDER BY id", new { id = contexto.Id })).ToArray(),
            fragments = (await db.QueryAsync("SELECT f.* FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id WHERE d.context_id=@id ORDER BY f.id", new { id = contexto.Id })).ToArray(),
            events = (await db.QueryAsync("SELECT id,event_key,event_type,event_status,retry_count,lease_owner,lease_until,processed_at,error_code,MD5(payload_json) AS payload_hash FROM ra_contex_solic_document_event WHERE context_id=@id ORDER BY id", new { id = contexto.Id })).ToArray(),
            checkpoints = (await db.QueryAsync("SELECT * FROM ra_contex_solic_checkpoint WHERE scope_key=@scope ORDER BY id", new { scope = contexto.ScopeKey })).ToArray(),
            jobs = (await db.QueryAsync("SELECT i.id AS intent_id,i.document_id,i.status AS intent_status,i.content_version,i.dedupe_key,d.id AS dispatch_id,d.docproc_job_id,j.processor_job_id,j.status AS job_status FROM ra_docproc_storage_intent i JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id JOIN ra_docproc_job j ON j.id=d.docproc_job_id WHERE i.scope_key=@scope ORDER BY i.id,d.id", new { scope = frame.Scope })).ToArray()
        }, new JsonSerializerOptions { WriteIndented = true });
        var antes = await LeerTablasAsync();
        await File.WriteAllTextAsync(Path.Combine(salida, "tablas-antes-eventos.json"), antes);
        var resultados = new List<object>();
        foreach (var origen in new[] { frame.EventOrigin, frame.EventOrigin, frame.ReplayEventOrigin!, frame.ReplayEventOrigin! })
        {
            var actual = await escenario.Indexador.IndexarContextoSolicitudAsync(entrada, actor, origen, frame.EventOrigin);
            Assert.Equal(contexto.Id, actual.Id);
            Assert.Equal(contexto.ContextVersion, actual.ContextVersion);
            Assert.Equal(contexto.ContextStatus, actual.ContextStatus);
            var tablas = await LeerTablasAsync();
            Assert.Equal(antes, tablas);
            resultados.Add(new { eventOrigin = origen, returnedVersion = actual.ContextVersion, returnedState = actual.ContextStatus, tablesUnchanged = true });
        }
        var obsoleta = new SolicitudContextoProyeccion {
            IdentidadResuelta = contexto.SolicitudIdentity, EventoOrigen = frame.EventOrigin + "-stale-cas",
            RevisionEsperada = revisionAntigua, Radicado = contexto.Radicado, IdTareaWf = contexto.IdTareaWf,
            IdSolicitud = contexto.IdSolicitud, InventarioCompleto = contexto.InventoryComplete,
            Documentos = persistido.Documentos.Select(d => new SolicitudDocumentoProyeccion {
                Identidad = new StorageProcessingIdentity(ambito, d.Gabinete, d.IdDocumento), Estado = d.ExtractionStatus,
                MotivoDisponibilidad = d.AvailabilityReason, VersionOrigen = d.SourceVersion, ReferenciaExtraccion = d.ExtractionRef,
                Fragmentos = persistido.Fragmentos.Where(f => f.DocumentContextId == d.Id).Select(f => new SolicitudFragmentoReferencia {
                    ReferenciaExtraccion = f.ExtractionRef, IdFragmento = f.FragmentId, ReferenciaArchivo = f.SourceFileRef,
                    Pagina = f.PageNumber, Orden = f.SelectionOrder, TokensEstimados = f.TokenEstimate
                }).ToArray()
            }).ToArray(),
            Checkpoint = new() { Particion = particion, Proceso = "solicitud-index", Tipo = "revision",
                Cursor = contexto.ContextVersion + 1, RevisionEsperada = checkpoint.Revision }
        };
        await File.WriteAllTextAsync(Path.Combine(salida, "entrada-cas-obsoleto.json"), JsonSerializer.Serialize(obsoleta, new JsonSerializerOptions { WriteIndented = true }));
        var error = await Assert.ThrowsAnyAsync<Exception>(() => escenario.Indices.GuardarProyeccionAsync(ambito, obsoleta));
        var codigos = new List<string>();
        for (Exception? causa = error; causa is not null; causa = causa.InnerException)
            if (causa is StorageProcessingException controlada) codigos.Add(controlada.Code);
        Assert.Contains("SOLICITUD_CONTEXTO_REVISION_CONFLICTO", codigos);
        Assert.Null(await escenario.Eventos.ConsultarEventoOrigenAsync(ambito, contexto.SolicitudIdentity, obsoleta.EventoOrigen));
        var despues = await LeerTablasAsync(); Assert.Equal(antes, despues);
        await File.WriteAllTextAsync(Path.Combine(salida, "tablas-despues-eventos.json"), despues);
        var resultado = new { status = "passed", currentRevision = contexto.ContextVersion, oldEventRevision = revisionAntigua,
            currentEvent = frame.EventOrigin, oldEvent = frame.ReplayEventOrigin, replays = resultados,
            staleWriteCode = "SOLICITUD_CONTEXTO_REVISION_CONFLICTO", staleEventPersisted = false,
            checkpointRevision = checkpoint.Revision, allScopedTablesUnchanged = true,
            fragmentsPreserved = persistido.Fragmentos.Count, documentsPreserved = persistido.Documentos.Count,
            normalLoginTokenValidated = true, repositoryDoubles = false, serviceDoubles = false,
            businessPermissionsChanged = false, originalDocumentsChanged = false, businessInvalidationsProven = false,
            note = "Replays de eventos reales y CAS sobre referencias reales; no acredita reemplazo, borrado, desvinculación ni revocación de negocio." };
        await File.WriteAllTextAsync(Path.Combine(salida, "revision-eventos.json"), JsonSerializer.Serialize(resultado, new JsonSerializerOptions { WriteIndented = true }));
        return resultado;
    }

    private static async Task VerificarRetiradaConReconciliadorRealAsync(EscenarioIndexacionReal escenario,
        IConfiguration configuracion, Frame frame, string salida)
    {
        Assert.NotNull(frame.NormalLoginTokenFile); Assert.NotNull(frame.ExpectedContextIdentity);
        Assert.False(frame.PreparationEnabled);
        var ambito = new StorageProcessingScope("da", frame.Scope);
        var previo = await escenario.Indices.ConsultarContextoAsync(ambito, frame.ExpectedContextIdentity);
        Assert.NotNull(previo); Assert.Equal(44, previo.Contexto.Id);
        var conexiones = new DbConnectionFactoryImpl(configuracion, "DA"); var motor = new DapperCrudEngine(conexiones);
        var trabajador = new MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.Indexing.ReconciliacionIndexacionSolicitudService(
            new SeguimientoIndexacionSolicitudRepository(conexiones, motor), new ActorIndexacionSolicitudRepository(motor), escenario.Indexador,
            Microsoft.Extensions.Options.Options.Create(new StorageProcessingOptions { Enabled = true, BaseScopes = new() { ["DA"] = frame.Scope } }),
            escenario.Http, Microsoft.Extensions.Logging.Abstractions.NullLogger<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.Indexing.ReconciliacionIndexacionSolicitudService>.Instance);
        var anterior = escenario.Http.HttpContext;
        using var lecturaSql = await conexiones.GetOpenConnectionAsync("DA");
        async Task<SolicitudDocumentoFila> LeerAsociacionHistoricaAsync() =>
            await lecturaSql.QuerySingleAsync<SolicitudDocumentoFila>(
                "SELECT d.id AS Id,d.context_id AS ContextId,d.id_documento AS IdDocumento,d.gabinete AS Gabinete," +
                "d.extraction_status AS ExtractionStatus,d.source_version AS SourceVersion,d.extraction_ref AS ExtractionRef," +
                "d.fragment_count AS FragmentCount,d.metadata_json AS MetadataJson " +
                "FROM ra_contex_solic_document_index d JOIN ra_contex_solic_context_index c ON c.id=d.context_id " +
                "WHERE c.id=@contexto AND c.scope_key=@scope AND d.id_documento=@documento AND d.gabinete=@gabinete",
                new { contexto = previo.Contexto.Id, scope = previo.Contexto.ScopeKey, documento = frame.DocumentId, gabinete = frame.Cabinet });
        SolicitudContextoPersistido? actual = null;
        var reservas = 0;
        try
        {
            escenario.Http.HttpContext = null;
            var limite = DateTime.UtcNow.AddMinutes(3);
            while (DateTime.UtcNow < limite)
            {
                reservas += await trabajador.ReconciliarPendientesAsync("DA");
                actual = await escenario.Indices.ConsultarContextoAsync(ambito, frame.ExpectedContextIdentity);
                Assert.NotNull(actual);
                // La consulta productiva omite Linked=false; comprobar la fila histórica requiere SELECT independiente.
                var fila = await LeerAsociacionHistoricaAsync();
                using var meta = JsonDocument.Parse(fila.MetadataJson!);
                if (fila.ExtractionStatus == "stale" && !meta.RootElement.GetProperty("Linked").GetBoolean()
                    && actual.Fragmentos.Count == 0 && actual.Contexto.ContextVersion > previo.Contexto.ContextVersion) break;
                await Task.Delay(750);
            }
            Assert.True(reservas > 0);
            Assert.NotNull(actual);
            Assert.Empty(actual.Documentos);
            var retirada = await LeerAsociacionHistoricaAsync();
            Assert.Equal("stale", retirada.ExtractionStatus); Assert.Null(retirada.SourceVersion); Assert.Null(retirada.ExtractionRef);
            using var metadata = JsonDocument.Parse(retirada.MetadataJson!);
            Assert.False(metadata.RootElement.GetProperty("Linked").GetBoolean()); Assert.Empty(actual.Fragmentos);
            Assert.True(actual.Contexto.ContextVersion > previo.Contexto.ContextVersion);
            Assert.Equal(0, actual.Contexto.DocumentsReady);
            if (actual.Contexto.ContextStatus == "empty") { Assert.True(actual.Contexto.InventoryComplete); Assert.Equal(0, actual.Contexto.DocumentsFound); }
            else { Assert.Equal("stale", actual.Contexto.ContextStatus); Assert.False(actual.Contexto.InventoryComplete); }
            var checkpoint = await escenario.Eventos.ConsultarCheckpointAsync(ambito, "solicitud-index:" + actual.Contexto.SolicitudIdentity, "solicitud-index", "revision");
            Assert.NotNull(checkpoint); using var cursor = JsonDocument.Parse(checkpoint.CursorJson!);
            var cursorConfirmado = cursor.RootElement.GetProperty("Cursor").GetInt64(); Assert.Equal(actual.Contexto.ContextVersion, cursorConfirmado);
            await trabajador.ReconciliarPendientesAsync("DA");
            Assert.Equal(actual.Contexto.ContextVersion, (await escenario.Indices.ConsultarContextoAsync(ambito, frame.ExpectedContextIdentity))!.Contexto.ContextVersion);
            await File.WriteAllTextAsync(Path.Combine(salida, "resultado.json"), JsonSerializer.Serialize(new {
                status = "passed", stage = frame.Stage, output = actual.Contexto, association = retirada, references = actual.Fragmentos,
                reservationsProcessed = reservas, previousVersion = previo.Contexto.ContextVersion,
                returnedLiveDocuments = actual.Documentos.Count, historicalAssociationReadOnlySql = true,
                checkpointRevision = checkpoint.Revision, checkpointCursor = cursorConfirmado, removedDocumentVerified = true,
                realBackgroundReconcilerInvoked = true, tokenRebuiltFromCurrentDatabase = true, idempotencyVerified = true,
                normalLoginTokenValidated = true, repositoryDoubles = false, serviceDoubles = false,
                producer454NotificationProven = false, clockOrLeaseRowsModifiedByTest = false
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
        finally { escenario.Http.HttpContext = anterior; }
    }

    private static async Task<object> EvaluarRestriccionesRealesSinMutacionAsync(IConfiguration configuracion, System.Data.IDbConnection db,
        ClaimsPrincipal lector, ClaimsPrincipal administrador, string requestId)
    {
        var servicios = new ServiceCollection();
        servicios.AddLogging(b => b.ClearProviders());
        servicios.AddSingleton(configuracion);
        var http = new Microsoft.AspNetCore.Http.HttpContextAccessor();
        servicios.AddSingleton<Microsoft.AspNetCore.Http.IHttpContextAccessor>(http);
        servicios.AddSingleton<IDbConnectionFactory>(new DbConnectionFactoryImpl(configuracion, "DA"));
        servicios.AddScoped<IDapperCrudEngine, DapperCrudEngine>();
        servicios.AddScoped<MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService, MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.CurrentUserService>();
        servicios.AddScoped<MiApp.Repository.Repositorio.Docuarchi.Grupo.IRelacionUsuGrupR>(sp => new MiApp.Repository.Repositorio.Docuarchi.Grupo.RelacionUsuGrupR(new EntidadBuilder(), sp.GetRequiredService<IDapperCrudEngine>()));
        servicios.AddScoped<MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf.IReemplazoPdfDocumentLocationRepository, MiApp.Repository.Repositorio.GestorDocumental.Documentos.ReemplazoPdf.ReemplazoPdfDocumentLocationRepository>();
        servicios.AddScoped<MiApp.Repository.Repositorio.GestorDocumental.Documentos.FirmaElectronica.IFirmaElectronicaDocumentoRepository, MiApp.Repository.Repositorio.GestorDocumental.Documentos.FirmaElectronica.FirmaElectronicaDocumentoRepository>();
        servicios.AddScoped<MiApp.Services.Service.GestorDocumental.Documentos.FirmaElectronica.IFirmaElectronicaDocumentoService, MiApp.Services.Service.GestorDocumental.Documentos.FirmaElectronica.FirmaElectronicaDocumentoService>();
        DocuArchi.Api.Infrastructure.DependencyInjection.StorageServiceCollectionExtensions.AddStorageEngine(servicios, configuracion);
        using var proveedor = servicios.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        async Task<string> LeerEstadoAsync() => JsonSerializer.Serialize(new {
            documents = (await db.QueryAsync("SELECT * FROM CORRESPO WHERE ID IN (10077,9701,9702) ORDER BY ID")).ToArray(),
            production = (await db.QueryAsync("SELECT * FROM registro_producion_documental WHERE UPPER(NOMBRE_GABINETE)='CORRESPO' AND ID_DOCUMENTO_DOCUARCHI_ALMACEN IN (10077,9701,9702) ORDER BY ID_REGISTRO_PRODUCION_DOCUMENTAL")).ToArray(),
            projections = (await db.QueryAsync("SELECT * FROM ra_contex_solic_document_index WHERE UPPER(gabinete)='CORRESPO' AND id_documento IN (10077,9701,9702) ORDER BY id")).ToArray(),
            audit = await db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM logdocuarchi WHERE UPPER(GABINETE)='CORRESPO' AND id_tran IN (10077,9701,9702)")
        });
        var antes = await LeerEstadoAsync(); var filas = new List<object>();
        foreach (var actor in new[] { lector, administrador })
        foreach (var documento in new long[] { 10077, 9701, 9702 })
        {
            http.HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = actor };
            using var scope = proveedor.CreateScope();
            var reglas = scope.ServiceProvider.GetServices<MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.IStorageDeleteRestriction>().OrderBy(r => r.Order).ToArray();
            Assert.NotEmpty(reglas);
            var contexto = new MiApp.Models.Models.GestorDocumental.EliminarDocumento.StorageDeleteRestrictionContext {
                IdAlmacen = documento, NombreGabinete = "CORRESPO", SourceModule = "WORKFLOW",
                UsuarioId = long.Parse(actor.FindFirst("usuarioid")!.Value, CultureInfo.InvariantCulture),
                UsuarioLogin = actor.FindFirst("login")?.Value ?? "", DefaultDbAlias = "DA", WorkflowDbAlias = "WF", RequestId = requestId
            };
            var decision = await scope.ServiceProvider.GetRequiredService<MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction.IStorageDeleteRestrictionPipeline>().EvaluateAsync(contexto);
            filas.Add(new { documentId = documento, actorId = contexto.UsuarioId, sourceModule = contexto.SourceModule, canDelete = decision.CanDelete,
                codes = decision.Errors.Select(e => e.Code).ToArray(),
                registeredRules = reglas.Select(r => new { name = r.GetType().Name, order = r.Order, code = r.Code }).ToArray(),
                snapshot = contexto.Snapshot is { } s ? new { s.Disco, s.Carpeta, s.Paginas, s.HasProduccionRecord, s.HasRadicadoRelacion,
                    s.HasExpedienteLink, s.IsExpedienteClosed, s.IsSignedDocument, s.SignedVersionsCount, s.HasSharedDocumentRelation,
                    s.IsSharedDocumentRecordActive, s.IdTareaWorkflow, s.WorkflowRelationState.IsPrincipalDocument,
                    s.WorkflowRelationState.HasReplacementCandidate, s.WorkflowRelationState.ReplacementDocumentId } : null });
        }
        http.HttpContext = null;
        Assert.Equal(antes, await LeerEstadoAsync());
        return new { cases = filas, domainRowsUnchanged = true, transactionInvoked = false, physicalExecutorInvoked = false,
            note = "Preflight con DI/reglas/repositories reales y JWT normal; no es ejecución HTTP de DELETE ni prueba de invalidación." };
    }

    private sealed class Frame
    {
        public string Scope { get; set; } = "";
        public string Stage { get; set; } = "";
        public int ActorId { get; set; }
        public long? ResponseId { get; set; }
        public bool ReserveFollowUpBeforeExit { get; set; }
        public string EventOrigin { get; set; } = "";
        public string Expected { get; set; } = "";
        public string? NormalLoginTokenFile { get; set; }
        public long DocumentId { get; set; }
        public string? Cabinet { get; set; }
        public bool PreparationEnabled { get; set; } = true;
        public bool RequirePageNumbers { get; set; }
        public int ExpectedPhysicalPages { get; set; }
        public int ExpectedDocuments { get; set; } = 1;
        public bool CommonDocumentOnly { get; set; }
        public string? ReplayEventOrigin { get; set; }
        public bool PreflightDeleteOnly { get; set; }
        public bool VerifyRemovedDocument { get; set; }
        public bool VerifyReversibleSourceInvalidations { get; set; }
        public bool VerifyPreparedResults { get; set; }
        public bool VerifyPreparedPermissionRevocation { get; set; }
        public SolicitudDocumentalContextRequestDto? AdditionalPreparedRequest { get; set; }
        public string? ReversibleFixturePath { get; set; }
        public string? ApiBaseUrl { get; set; }
        public string? ExpectedContextIdentity { get; set; }
        public string? AdditionalLoginTokenFile { get; set; }
        public SolicitudDocumentalContextRequestDto? Request { get; set; }
    }
    private sealed class Actor
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public int UsuarioDa { get; set; }
        public int Radicador { get; set; }
        public int Empresa { get; set; }
    }
    private sealed class Intento
    {
        public long Id { get; set; }
        public string? Version { get; set; }
        public string? Extraccion { get; set; }
    }
    private sealed class FragmentoOcr
    {
        public long Id { get; set; }
        public int Secuencia { get; set; }
        public int? Pagina { get; set; }
        public int Inicio { get; set; }
        public int Fin { get; set; }
        public string Hash { get; set; } = "";
    }
}
