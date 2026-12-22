using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.DataAccess;
using MiApp.Repository.Repositorio.DocumentProcessing.Core;
using MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core.Preparacion;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental;
using MiApp.Repository.Repositorio.GestorDocumental.Documentos.ListaDocumentosRadicados;
using MiApp.Repository.Repositorio.Workflow.Grupo;
using MiApp.Repository.Repositorio.Workflow.RutaTrabajo;
using MiApp.Repository.Repositorio.Workflow.usuario;
using MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext;
using MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.Indexing;
using MiApp.Services.Service.GestorDocumental.ContextoDocumental;
using MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim;
using MiApp.Services.Service.Usuario;
using MiApp.Services.Service.Workflow.BandejaCorrespondencia;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class IndexacionMySqlRealAttribute : FactAttribute
{
    public IndexacionMySqlRealAttribute()
    {
        if (Environment.GetEnvironmentVariable("SCRUM433_BASE_REAL") != "1")
            Skip = "Requiere SCRUM433_BASE_REAL=1, configuración local y fixture existente de 431; sin DDL, OCR ni autenticación HTTP simulada.";
    }
}

public sealed class SolicitudIndexacionMySqlRealTests
{
    private static readonly JsonSerializerOptions Formato = new() { WriteIndented = true };

    [IndexacionMySqlReal]
    public async Task PreparacionDurable_UsaUnDocumentoDeduplicaYRespetaPoliticaEnMySql()
    {
        var carpeta = Path.Combine(Environment.GetEnvironmentVariable("SCRUM433_EVIDENCIAS") ?? throw new InvalidOperationException("EVIDENCE_DIRECTORY_REQUIRED"), "Preparacion-Un-Documento");
        Directory.CreateDirectory(carpeta);
        var fase = "configuration";
        try
        {
            var ruta = Environment.GetEnvironmentVariable("SCRUM433_CONFIGURACION") ?? throw new InvalidOperationException("CONFIGURATION_REQUIRED");
            var configuracion = new ConfigurationBuilder().AddJsonFile(Path.Combine(Path.GetDirectoryName(ruta)!, "appsettings.json")).AddJsonFile(ruta).Build();
            var cadena = new MySqlConnectionStringBuilder(configuracion.GetConnectionString("MySqlConnection_DA"));
            Assert.Contains(cadena.Server, new[] { "127.0.0.1", "localhost", "::1" }); Assert.Equal("docuarchi", cadena.Database, ignoreCase: true);
            using var fixture = JsonDocument.Parse(await File.ReadAllTextAsync(Environment.GetEnvironmentVariable("SCRUM433_FUENTE431")!));
            var referencia = fixture.RootElement.GetProperty("scopeConfiguration").GetProperty("persistedFixture");
            var usuario = fixture.RootElement.GetProperty("actor").GetProperty("usuarioId").GetInt32();
            var scope = new StorageProcessingScope("da", "scrum433-prep-" + Guid.NewGuid().ToString("N"));
            var identidad = new StorageProcessingIdentity(scope, referencia.GetProperty("cabinet").GetString()!, referencia.GetProperty("document_id").GetInt64());
            var conexiones = new DbConnectionFactoryImpl(configuracion, "DA"); var motor = new DapperCrudEngine(conexiones);
            var almacen = new StorageProcessingStore(conexiones, motor);
            var politicas = new StorageProcessingPolicyRepository(almacen);
            var preparacion = new PreparacionDocumentoProcesamientoRepository(almacen);
            var backfills = new StorageProcessingBackfillRepository(almacen, new StorageProcessingIntentRepository(almacen));
            using var lectura = await conexiones.GetOpenConnectionAsync("DA");
            async Task<object> TablasAsync() => new {
                policy = (await lectura.QueryAsync("SELECT * FROM ra_docproc_storage_policy WHERE scope_key=@scope ORDER BY id", new { scope = scope.ScopeKey })).ToArray(),
                backfill = (await lectura.QueryAsync("SELECT * FROM ra_docproc_storage_backfill WHERE scope_key=@scope ORDER BY id", new { scope = scope.ScopeKey })).ToArray(),
                intents = (await lectura.QueryAsync("SELECT id,status FROM ra_docproc_storage_intent WHERE scope_key=@scope ORDER BY id", new { scope = scope.ScopeKey })).ToArray()
            };
            await GuardarAsync("entrada.json", new { scope = scope.ScopeKey, cabinet = identidad.Cabinet, documentId = identidad.DocumentId,
                sourceDocumentAlreadyExists = true, generation = "generation-one", actorId = usuario,
                syntheticOwnedPolicyAndCommand = true, fixtureFromExisting431Evidence = true, ddlExecuted = false, workerExecuted = false, ocrExecuted = false });
            await GuardarAsync("tablas-antes.json", await TablasAsync());
            fase = "create-owned-policy";
            var politica = await politicas.SaveAsync(scope, new() { ScopeKey = scope.ScopeKey, Cabinet = "", Mode = "enabled" }, 0, usuario, "scrum433-prep");
            fase = "admit-exact-document";
            var primero = await preparacion.SolicitarPreparacionDocumentoAsync(identidad, "generation-one", usuario, "scrum433-prep-first");
            Assert.NotNull(primero); Assert.Equal(identidad.DocumentId - 1, primero.LastDocumentId);
            Assert.Equal(identidad.DocumentId, primero.UpperDocumentId); Assert.Equal(1, primero.BatchSize);
            var repetido = await preparacion.SolicitarPreparacionDocumentoAsync(identidad, "generation-one", usuario, "scrum433-prep-other-consumer");
            Assert.Equal(primero.Id, repetido!.Id);
            Assert.Equal(primero.Id, (await preparacion.ConsultarPreparacionDocumentoAsync(identidad, "generation-one"))!.Id);
            Assert.Equal(primero.Id, (await preparacion.ConsultarPreparacionDocumentoAsync(identidad, "other-policy-generation"))!.Id);
            await GuardarAsync("salida-admision.json", new { first = primero, repeated = repetido, sameDurableOperation = true });
            fase = "existing-worker-range-query";
            var claim = await backfills.ClaimAsync(scope, primero.Id, primero.Revision, "scrum433-owned-test", 120);
            Assert.NotNull(claim);
            var pagina = await backfills.DocumentPageAsync(scope, claim);
            Assert.Equal(identidad.DocumentId, Assert.Single(pagina));
            Assert.True(await backfills.ReleaseAsync(scope, claim, true, "SCRUM433_FIXTURE_RETAINED"));
            fase = "disable-owned-policy";
            politica.Mode = "disabled";
            await politicas.SaveAsync(scope, politica, politica.Revision, usuario, "scrum433-prep-disable");
            Assert.Null(await preparacion.SolicitarPreparacionDocumentoAsync(identidad, "generation-two", usuario, "scrum433-prep-disabled"));
            var lector = new DisponibilidadPersistidaProcesamientoService(new StorageProcessingIntentRepository(almacen), politicas,
                new StorageProcessingDispatchRepository(almacen), new DocumentProcessingRepository(motor, conexiones),
                new StorageProcessingTextQueryRepository(almacen, motor), Options.Create(new StorageProcessingOptions { Enabled = false }), preparacion);
            var pausado = await lector.ConsultarDisponibilidadPersistidaAsync(identidad, 2000);
            Assert.Equal("paused", pausado.Estado); Assert.False(pausado.PuedePreparar);
            Assert.Equal(1, await lectura.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM ra_docproc_storage_backfill WHERE scope_key=@scope", new { scope = scope.ScopeKey }));
            Assert.Equal(0, await lectura.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM ra_docproc_storage_intent WHERE scope_key=@scope", new { scope = scope.ScopeKey }));
            await GuardarAsync("tablas-despues.json", await TablasAsync());
            await GuardarAsync("resultado.json", new { status = "passed", executionKind = "live_mysql_existing_backfill_repository_integration",
                exactWorkerRange = pagina, duplicatedDemandReused = true, disabledPolicyCreatesNoCommand = true, existingDemandAvailability = pausado.Estado,
                workerRangeQueryExecuted = true, extractionWorkerExecuted = false, ocrExecuted = false, ddlExecuted = false,
                retainedFixtures = "Owned scope policy disabled and single-document operation paused; no source document mutation." });
        }
        catch (Exception causa)
        {
            var codigo = causa is StorageProcessingException controlado ? controlado.Code : causa.GetType().Name;
            await GuardarAsync("resultado.json", new { status = "failed", stage = fase, errorCode = codigo });
            throw new Xunit.Sdk.XunitException("SCRUM433_PREPARATION_REAL_FAILED stage=" + fase + " code=" + codigo);
        }
        Task GuardarAsync(string nombre, object datos) => File.WriteAllTextAsync(Path.Combine(carpeta, nombre), JsonSerializer.Serialize(datos, Formato));
    }

    [IndexacionMySqlReal]
    public async Task Indexador_ListadoAclMetadataYProyeccionRealesConReintentoYCheckpoint()
    {
        var carpeta = Environment.GetEnvironmentVariable("SCRUM433_EVIDENCIAS") ?? throw new InvalidOperationException("EVIDENCE_DIRECTORY_REQUIRED");
        Directory.CreateDirectory(carpeta);
        var fase = "configuration";
        var pasos = new List<object>();
        var ejecucion = "scrum433-real-" + Guid.NewGuid().ToString("N");
        try
        {
            var ruta = Environment.GetEnvironmentVariable("SCRUM433_CONFIGURACION") ?? throw new InvalidOperationException("CONFIGURATION_REQUIRED");
            var fixture = Environment.GetEnvironmentVariable("SCRUM433_FUENTE431") ?? throw new InvalidOperationException("SOURCE_FIXTURE_REQUIRED");
            var configuracion = new ConfigurationBuilder().AddJsonFile(Path.Combine(Path.GetDirectoryName(ruta)!, "appsettings.json"))
                .AddJsonFile(ruta).Build();
            var cadena = new MySqlConnectionStringBuilder(configuracion.GetConnectionString("MySqlConnection_DA"));
            Assert.Contains(cadena.Server, new[] { "127.0.0.1", "localhost", "::1" }); Assert.Equal("docuarchi", cadena.Database, ignoreCase: true);
            using var historico = JsonDocument.Parse(await File.ReadAllTextAsync(fixture));
            var fuente = historico.RootElement;
            var referencia = fuente.GetProperty("scopeConfiguration").GetProperty("persistedFixture");
            var scope = referencia.GetProperty("scope_key").GetString()!;
            var usuario = fuente.GetProperty("actor").GetProperty("usuarioId").GetInt32();
            var entrada = new SolicitudDocumentalContextRequestDto { ResolutionSource = "RADICACION",
                Radicado = fuente.GetProperty("fixture").GetProperty("radicado").GetString(), Tipo = fuente.GetProperty("fixture").GetProperty("tipo").GetString() };
            var conexiones = new DbConnectionFactoryImpl(configuracion, "DA"); var motor = new DapperCrudEngine(conexiones);
            using var lectura = await conexiones.GetOpenConnectionAsync("DA");
            fase = "actor-current-database";
            var identidadActor = await lectura.QuerySingleAsync<ActorActual>(
                "SELECT id_Remit_Dest_Int AS Id,Login_Usuario AS Login,Relacion_Da AS UsuarioDa,Relacion_Id_Usuario_Radicacion AS Radicador,Empresa_Gestion_Documental_Id_Empresa AS Empresa FROM remit_dest_interno WHERE id_Remit_Dest_Int=@usuario AND Estado_Usuario=1", new { usuario });
            Assert.True(identidadActor.UsuarioDa > 0 && identidadActor.Radicador > 0 && identidadActor.Empresa > 0);
            Assert.Equal(fuente.GetProperty("actor").GetProperty("idUsuarioDa").GetInt32(), identidadActor.UsuarioDa);
            var actor = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("usuarioid", usuario.ToString(CultureInfo.InvariantCulture)),
                new Claim("IdUsuarioDa", identidadActor.UsuarioDa.ToString(CultureInfo.InvariantCulture)),
                new Claim("IdUsuarioRadicador", identidadActor.Radicador.ToString(CultureInfo.InvariantCulture)), new Claim("emp", identidadActor.Empresa.ToString(CultureInfo.InvariantCulture)),
                new Claim("defaulalias", "DA"), new Claim("defaulaliaswf", "WF"), new Claim("login", identidadActor.Login) }, "internal-database-actor"));
            fase = "real-composition";
            var escenario = ComposicionIndexacionReal.CrearEscenarioIndexacionReal(configuracion, actor, scope, false);
            var consultas = escenario.Consulta; var contextos = escenario.Contextos; var indices = escenario.Indices;
            var eventos = escenario.Eventos; var indexador = escenario.Indexador;
            fase = "source-permissions-and-context";
            var consulta = await consultas.ConsultarContextoSolicitudAsync(entrada, actor, ejecucion);
            Assert.True(consulta.success, "REAL_SOURCE_NOT_AUTHORIZED"); Assert.True(consulta.data!.SourceCoverage.InventoryComplete);
            Assert.True(consulta.data.SourceCoverage.AuthorizedDocumentsEvaluated > 0);
            var contexto = await contextos.ResolveAsync(new(entrada.Radicado!, "CONSULTA", "RADICACION", entrada.Tipo, null, null, usuario, "DA", "WF", ejecucion,
                identidadActor.Login, identidadActor.Radicador), default);
            Assert.True(contexto.Success); var gabinete = contexto.Data!.NombreGabinete;
            Assert.Matches(@"\A[A-Za-z0-9_]{1,80}\z", gabinete);
            var ambito = new StorageProcessingScope("da", scope);
            var clave = StorageProcessingCanonicalIdentity.Encode("solicitud-index-context-v1", "RADICACION", gabinete, contexto.Data.Radicado,
                contexto.Data.Tipo, null, null, identidadActor.UsuarioDa.ToString(CultureInfo.InvariantCulture), null).Digest;
            var scopeSql = SolicitudContextoReglas.ObtenerClaveAmbito(ambito).Digest;
            var contextoSql = SolicitudContextoReglas.ObtenerClaveContexto(ambito, clave).Digest;
            fase = "fixture-scope-still-exists";
            Assert.True(await lectura.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM ra_docproc_storage_intent WHERE scope_key=@scope AND cabinet=@cabinet AND document_id=@documentId",
                new { scope, cabinet = referencia.GetProperty("cabinet").GetString(), documentId = referencia.GetProperty("document_id").GetInt64() }) > 0);
            var previo = await indices.ConsultarContextoAsync(ambito, clave);
            if (previo is not null)
            {
                var anteriores = await eventos.ConsultarEventosAsync(ambito, clave);
                Assert.All(anteriores.Where(e => e.EventType == "projection"), e => {
                    using var carga = JsonDocument.Parse(e.PayloadJson!);
                    Assert.Contains("scrum433-real-", Encoding.UTF8.GetString(Convert.FromBase64String(carga.RootElement.GetProperty("CanonicalIdentity").GetString()!)));
                });
            }
            async Task<object> TablasAsync() => new {
                context_index = (await lectura.QueryAsync("SELECT * FROM ra_contex_solic_context_index WHERE scope_key=@scopeSql AND context_key=@contextoSql", new { scopeSql, contextoSql })).ToArray(),
                document_index = (await lectura.QueryAsync("SELECT d.* FROM ra_contex_solic_document_index d JOIN ra_contex_solic_context_index c ON c.id=d.context_id WHERE c.scope_key=@scopeSql AND c.context_key=@contextoSql ORDER BY d.id", new { scopeSql, contextoSql })).ToArray(),
                document_fragment = (await lectura.QueryAsync("SELECT f.* FROM ra_contex_solic_document_fragment f JOIN ra_contex_solic_document_index d ON d.id=f.document_context_id JOIN ra_contex_solic_context_index c ON c.id=d.context_id WHERE c.scope_key=@scopeSql AND c.context_key=@contextoSql ORDER BY f.id", new { scopeSql, contextoSql })).ToArray(),
                document_event = (await lectura.QueryAsync("SELECT e.* FROM ra_contex_solic_document_event e JOIN ra_contex_solic_context_index c ON c.id=e.context_id WHERE c.scope_key=@scopeSql AND c.context_key=@contextoSql ORDER BY e.id", new { scopeSql, contextoSql })).ToArray(),
                checkpoint = (await lectura.QueryAsync("SELECT * FROM ra_contex_solic_checkpoint WHERE scope_key=@scopeSql AND process_name='solicitud-index' AND partition_key=@particion", new { scopeSql, particion = StorageProcessingCanonicalIdentity.Encode("solicitud-partition-v1", scope, "solicitud-index:" + clave).Digest })).ToArray()
            };
            async Task<object> FuenteAsync() => new {
                documents = (await lectura.QueryAsync("SELECT ID,DBT,PAG,TIPODOCUMENTO,ESTADO_FIRMA_DIGITAL,ENLASE FROM `" + gabinete + "` WHERE ENLASE=@Radicado ORDER BY ID", new { Radicado = entrada.Radicado })).ToArray(),
                intents = await lectura.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM ra_docproc_storage_intent WHERE scope_key=@scope", new { scope }),
                backfill = await lectura.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM ra_docproc_storage_backfill WHERE scope_key=@scope", new { scope })
            };
            await GuardarAsync("entrada.json", new { kind = "live_indexer_mysql_integration", request = entrada, actor = new { usuarioId = usuario, idUsuarioDa = identidadActor.UsuarioDa },
                eventOrigin = ejecucion, sourceFixtureSha256 = Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(fixture))).ToLowerInvariant(),
                scopeVerifiedAgainstExistingIntent = true, ddlExecuted = false, httpExecuted = false, loginExecuted = false,
                actorSource = "fresh database identity for trusted internal invocation; no HTTP authentication claim", extractionExecuted = false,
                preparationGateInThisInvocation = false, note = "Existing documents, real ACL/listing/common metadata and five-table writes. Does not certify common worker convergence or prepared HTTP reading." });
            var antes = await TablasAsync(); var fuenteAntes = await FuenteAsync();
            await GuardarAsync("tablas-antes.json", antes); await GuardarAsync("fuentes-antes.json", fuenteAntes);
            fase = "indexing-real";
            var primero = await indexador.IndexarContextoSolicitudAsync(entrada, actor, ejecucion + "-primero", ejecucion);
            Assert.Equal((previo?.Contexto.ContextVersion ?? 0) + 1, primero.ContextVersion);
            Assert.Equal(consulta.data.SourceCoverage.AuthorizedDocumentsEvaluated, primero.DocumentsFound);
            Assert.Null(primero.IdSolicitud); Assert.True(primero.InventoryComplete);
            var despuesPrimero = await TablasAsync(); await GuardarAsync("tablas-despues-primero.json", despuesPrimero);
            pasos.Add(new { operation = "index", input = new { request = entrada, eventOrigin = ejecucion + "-primero" }, output = primero });
            fase = "idempotent-retry-real";
            var repetido = await indexador.IndexarContextoSolicitudAsync(entrada, actor, ejecucion + "-primero", ejecucion);
            Assert.Equal(primero.ContextVersion, repetido.ContextVersion);
            Assert.Equal(JsonSerializer.Serialize(despuesPrimero), JsonSerializer.Serialize(await TablasAsync()));
            pasos.Add(new { operation = "retry-same-event", output = repetido, noTableChange = true });
            fase = "reconciliation-real";
            var segundo = await indexador.IndexarContextoSolicitudAsync(entrada, actor, ejecucion + "-reconciliar", ejecucion);
            Assert.Equal(primero.ContextVersion + 1, segundo.ContextVersion); Assert.Equal(primero.DocumentsFound, segundo.DocumentsFound);
            var persistido = await indices.ConsultarContextoAsync(ambito, clave);
            Assert.NotNull(persistido); Assert.Equal(segundo.DocumentsFound, persistido.Documentos.Count);
            Assert.Equal(segundo.DocumentsFound, segundo.DocumentsReady + segundo.DocumentsPending + segundo.DocumentsProcessing + segundo.DocumentsPaused + segundo.DocumentsExcluded
                + segundo.DocumentsPartial + segundo.DocumentsFailed + segundo.DocumentsUnsupported + segundo.DocumentsStale);
            pasos.Add(new { operation = "reconcile-new-event", output = segundo });
            await GuardarAsync("tablas-despues.json", await TablasAsync());
            var fuenteDespues = await FuenteAsync(); await GuardarAsync("fuentes-despues.json", fuenteDespues);
            Assert.Equal(JsonSerializer.Serialize(fuenteAntes), JsonSerializer.Serialize(fuenteDespues));
            await GuardarAsync("resultado.json", new { status = "passed", executionKind = "live_indexer_mysql_integration", steps = pasos,
                sourceAndCommonAdmissionCountsUnchanged = true, usesRepositoryDoubles = false, usesServiceDoubles = false,
                ddlExecuted = false, httpExecuted = false, ocrExecuted = false, commonWorkerConvergenceVerified = false });
        }
        catch (Exception causa)
        {
            var codigo = causa is StorageProcessingException controlado ? controlado.Code : causa.GetType().Name;
            await GuardarAsync("resultado.json", new { status = "failed", stage = fase, errorCode = codigo, completedSteps = pasos });
            throw new Xunit.Sdk.XunitException("SCRUM433_REAL_FAILED stage=" + fase + " code=" + codigo);
        }
        Task GuardarAsync(string nombre, object datos) => File.WriteAllTextAsync(Path.Combine(carpeta, nombre), JsonSerializer.Serialize(datos, Formato));
    }

    private sealed class ActorActual
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public int UsuarioDa { get; set; }
        public int Radicador { get; set; }
        public int Empresa { get; set; }
    }
}
