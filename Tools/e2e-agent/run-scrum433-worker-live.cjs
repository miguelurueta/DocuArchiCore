'use strict';

// Reutiliza cliente HTTP, oráculo SQL, PDF escaneado y generadores de los E2E 431/452/453.
// Requiere que el usuario aplique Sql/001-preparar-entorno-e2e-aislado.sql.
// Este runner no crea, altera, trunca ni elimina tablas o bases.
const fs = require('node:fs');
const path = require('node:path');
const os = require('node:os');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const net = require('node:net');
const { once } = require('node:events');
const { parseJsonc } = require('./src/parseLocalJsonc.cjs');
const { createHttpClient } = require('./src/httpClient');
const { crearZipArchivo } = require('./src/archivosSinteticosProcesamiento.cjs');
const { leerSql } = require('./run-scrum495-contextos-real.cjs');

const root = path.resolve(__dirname, '../..');
const api = path.resolve(root, '../DocuArchi.Api');
const documentation = 'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud';
const sha = value => crypto.createHash('sha256').update(value).digest('hex');
const wait = ms => new Promise(resolve => setTimeout(resolve, ms));
const field = (value, key) => value?.[key] ?? value?.[key[0].toLowerCase() + key.slice(1)];
const literal = value => 'CONVERT(0x' + Buffer.from(String(value), 'utf8').toString('hex') + ' USING utf8)';
const identifier = value => { if (!/^[A-Za-z0-9_]{1,80}$/.test(value)) throw Error('SCRUM433_IDENTIFIER_INVALID'); return '`' + value + '`'; };
function requireCondition(condition, code) { if (!condition) throw Error('SCRUM433_' + code); }

async function main() {
  if (!process.argv.includes('--live')) {
    console.log('node Tools/e2e-agent/run-scrum433-worker-live.cjs --live [--inspect]');
    return;
  }
  const production = parseJsonc(fs.readFileSync(path.join(api, 'appsettings.Production.json'), 'utf8').replace(/^\uFEFF/, ''));
  const sourceConnection = production.ConnectionStrings.MySqlConnection_DA;
  requireCondition(/(?:server|host)\s*=\s*(?:127\.0\.0\.1|localhost)\s*;/i.test(sourceConnection), 'LOCAL_DATABASE_REQUIRED');
  const targetConnection = sourceConnection.replace(/(?:database|initial\s+catalog)\s*=\s*[^;]+/i, 'database=scrum433_e2e');
  requireCondition(/(?:database|initial\s+catalog)\s*=\s*scrum433_e2e\s*(?:;|$)/i.test(targetConnection), 'ISOLATED_DATABASE_REQUIRED');
  const runId = 'scrum433-worker-' + crypto.randomUUID();
  const owned = path.join(root, '.tmp', runId);
  const output = path.join(root, documentation, 'Evidencias', 'E2E-Worker', runId);
  fs.mkdirSync(owned, { recursive: true }); fs.mkdirSync(output, { recursive: true });
  let currentStage = 'schema-preflight', child;
  const report = { issueKey: 'SCRUM-433', status: 'running', runId, startedAtUtc: new Date().toISOString(),
    database: 'scrum433_e2e', ddlExecuted: false, productionDatabaseWrites: false,
    fixtureDocumentsSynthetic: true, databaseAndWorkersReal: false, syntheticJwt: true, loginTested: false,
    repositoryDoubles: false, serviceDoubles: false, http: [], frames: [], documents: [], sql: [],
    preparedContextHttpReadingTested: false };
  const save = () => fs.writeFileSync(path.join(output, 'resultado.json'), JSON.stringify(report, null, 2));
  function db(statement) {
    requireCondition(!/\b(?:CREATE|ALTER|DROP|TRUNCATE|GRANT)\b/i.test(statement), 'DDL_FORBIDDEN_IN_RUNNER');
    report.sql.push({ stage: currentStage, sql: statement });
    try { return leerSql(targetConnection, [statement])[0]; }
    catch { throw Error('SCRUM433_DATABASE_OPERATION_FAILED'); }
  }
  async function stop() {
    if (child && child.exitCode === null && child.signalCode === null) {
      child.kill();
      await Promise.race([once(child, 'exit'), wait(5000)]);
      requireCondition(child.exitCode !== null || child.signalCode !== null, 'OWNED_HOST_STOP_FAILED');
    }
  }
  try {
    const existing = leerSql(sourceConnection, ["SELECT SCHEMA_NAME AS name FROM information_schema.SCHEMATA WHERE SCHEMA_NAME='scrum433_e2e'"])[0];
    if (!existing.length) { report.status = 'blocked'; report.errorCode = 'SCRUM433_E2E_SCHEMA_NOT_APPLIED';
      report.requiredSql = documentation + '/Sql/001-preparar-entorno-e2e-aislado.sql'; save(); console.log(JSON.stringify({ status: report.status, errorCode: report.errorCode, report: path.relative(root, path.join(output, 'resultado.json')) })); process.exitCode = 2; return; }
    const schema = db('SELECT DATABASE() AS name,VERSION() AS version')[0];
    requireCondition(schema.name === 'scrum433_e2e', 'DATABASE_MISMATCH'); report.serverVersion = schema.version;
    const tables = db("SELECT TABLE_NAME AS name FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE'").map(row => row.name.toLowerCase());
    for (const table of ['ra_contex_solic_context_index', 'ra_contex_solic_document_index', 'ra_contex_solic_document_fragment',
      'ra_contex_solic_document_event', 'ra_contex_solic_checkpoint', 'ra_respuesta_radicado', 'correspo', 'ra_docproc_storage_backfill']) requireCondition(tables.includes(table), 'SCHEMA_INCOMPLETE');
    if (process.argv.includes('--inspect')) { report.status = 'preflight_passed'; report.tableCount = tables.length; save(); console.log(JSON.stringify({ status: report.status, tables: tables.length })); return; }
    currentStage = 'fixture-metadata';
    const source431 = JSON.parse(fs.readFileSync(path.join(root, 'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Evidencias/E2E-Datos-Existentes/2026-12-18T04-38-35.689Z-2ddcdb/resultado.json'), 'utf8'));
    const actorId = Number(source431.actor.usuarioId), daId = Number(source431.actor.idUsuarioDa);
    requireCondition(Number.isSafeInteger(actorId) && actorId > 0 && Number.isSafeInteger(daId) && daId > 0, 'FIXTURE_ACTOR_REQUIRED');
    const [actor] = db('SELECT id_Remit_Dest_Int AS id,Areas_Dep_Radicacion_id_Areas_Dep AS area,Empresa_Gestion_Documental_Id_Empresa AS company,Relacion_Id_Usuario_Radicacion AS radicator FROM remit_dest_interno WHERE id_Remit_Dest_Int=' + actorId + ' AND Estado_Usuario=1');
    requireCondition(actor && Number(actor.area) > 0 && Number(actor.company) > 0, 'COPIED_ACTOR_NOT_ACTIVE');
    const cabinet = 'CORRESPO'; const cabinetSql = identifier(cabinet);
    const storageRoot = path.join(os.tmpdir(), 's433-' + crypto.randomBytes(4).toString('hex'));
    fs.mkdirSync(storageRoot, { recursive: true });
    const next = Math.max(700001, Number(db('SELECT IFNULL(MAX(ID),0)+1 AS value FROM ' + cabinetSql)[0].value));
    db('UPDATE system1 SET DISCO=1,PROXID=' + next + ',NUMCARP=1,NUMPAG_CARP=0,TAMDISC=572523149,INVENTARIO_DOCUMENTAL=0,APLICA_TRD=0,ASIGNA_UNIDAD=0 WHERE UPPER(NOMBRE)=' + literal(cabinet));
    db('UPDATE system1rut SET ruta_gabi=' + literal(storageRoot) + ' WHERE UPPER(gabinete)=' + literal(cabinet));
    db('UPDATE detalle_gabienete SET IS_REQUIRED_BACKEND=0 WHERE UPPER(GABINETE)=' + literal(cabinet));
    db('UPDATE disco_detalle SET NUMERO_IMAGENES=1,NUMPAG_CARP=0 WHERE UPPER(GABINETE)=' + literal(cabinet));
    requireCondition(db('SELECT ruta_gabi AS root FROM system1rut WHERE UPPER(gabinete)=' + literal(cabinet)).every(row => row.root === storageRoot), 'STORAGE_ROOT_NOT_ISOLATED');
    const existingEngine = db('SELECT engine_key AS name FROM ra_ocr_engine_config WHERE id=1000');
    if (!existingEngine.length) {
      db("INSERT INTO ra_ocr_engine_config(id,engine_key,provider,display_name,languages,timeout_seconds,max_parallel_jobs,created_at) VALUES(1000,'scrum433-worker','OcrMyPdfLocal','SCRUM433 owned E2E','eng',90,1,UTC_TIMESTAMP())");
      db("INSERT INTO ra_ocr_profile_config(id,profile_key,engine_config_id,source_kind,file_extensions,force_ocr,redo_ocr,skip_text,deskew,optimize_level,min_text_length,min_mean_confidence,created_at) VALUES(1000,'scrum433-worker',1000,'generic','*',1,0,0,0,0,10,0,UTC_TIMESTAMP())");
    } else requireCondition(existingEngine[0].name === 'scrum433-worker', 'UNOWNED_PROFILE_COLLISION');
    const canonical = (domain, ...parts) => sha(Buffer.concat([domain, ...parts].flatMap(value => { const bytes = Buffer.from(value); const length = Buffer.alloc(4); length.writeUInt32BE(bytes.length); return [length, bytes]; })));
    db('INSERT INTO ra_docproc_storage_policy(scope_key,cabinet,policy_key,mode,profile_key,paused,revision,updated_by,request_id,created_at) VALUES(' + literal(runId) + ",''," + literal(canonical('storage-policy-v1', runId, '')) + ",'enabled','scrum433-worker',0,1," + actorId + ',' + literal(runId) + ',UTC_TIMESTAMP())');
    report.fixture = { actorId, daId, cabinet, sourceActorCopied: true, scope: runId };
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    const baseUrl = 'http://127.0.0.1:' + listener.address().port; await new Promise(resolve => listener.close(resolve));
    const key = crypto.randomBytes(48).toString('base64');
    const encode = value => Buffer.from(JSON.stringify(value)).toString('base64url'); const now = Math.floor(Date.now() / 1000);
    const jwtBody = encode({ alg: 'HS256', typ: 'JWT' }) + '.' + encode({ iss: 'scrum433-owned', aud: 'scrum433-owned', sub: String(actorId),
      usuarioid: String(actorId), uid: String(actorId), login: 'scrum433-owned-fixture', defaulalias: 'DA', defaulaliaswf: 'WF',
      IdUsuarioDa: String(daId), IdUsuarioRadicador: String(actor.radicator), emp: String(actor.company), perm: ['ra.gestion.respuesta'], iat: now, nbf: now - 5, exp: now + 3600 });
    const token = jwtBody + '.' + crypto.createHmac('sha256', key).update(jwtBody).digest('base64url');
    const binary = path.join(api, 'bin/Debug/net10.0/DocuArchi.Api.dll');
    const testDirectory = path.join(root, 'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0');
    for (const name of ['MiApp.Services', 'MiApp.Repository', 'MiApp.Models', 'MiApp.DTOs']) requireCondition(sha(fs.readFileSync(path.join(path.dirname(binary), name + '.dll'))) === sha(fs.readFileSync(path.join(testDirectory, name + '.dll'))), 'RUNTIME_ASSEMBLY_MISMATCH');
    report.runtimeHashes = Object.fromEntries(['DocuArchi.Api', 'MiApp.Services', 'MiApp.Repository', 'MiApp.Models', 'MiApp.DTOs'].map(name => [name, sha(fs.readFileSync(path.join(path.dirname(binary), name + '.dll')))]));
    const environment = {
      ...process.env, DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production', DbEngine: 'mysql',
      Jwt__Key: key, Jwt__Issuer: 'scrum433-owned', Jwt__Audience: 'scrum433-owned',
      FeatureFlags__StorageEngineV2: 'true', EmailDispatch__EnableDispatchService: 'false', EmailDispatch__Broker__UseAzureServiceBus: 'false',
      StorageUpload__AllowedExtensions__0: '.pdf', StorageUpload__AllowedExtensions__1: '.docx',
      DocumentProcessing__StorageIntegration__BaseScopes__DA: runId,
      DocumentProcessing__OcrWorker__DefaultDbAlias: 'DA', DocumentProcessing__OcrWorker__PollIntervalSeconds: '1',
      DocumentProcessing__OfficeWorker__DefaultDbAlias: 'DA', DocumentProcessing__OfficeWorker__PollIntervalSeconds: '1',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__Enabled: 'true',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__TesseractExecutablePath: 'C:/Program Files/Tesseract-OCR/tesseract.exe',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__OcrMyPdfExecutablePath: 'C:/Python314/Scripts/ocrmypdf.exe',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__GhostscriptExecutablePath: 'C:/Program Files/gs/gs10.07.1/bin/gswin64c.exe',
      RespuestaHistoricalContext__DocumentExtraction__Ocr__ArtifactsRootPath: path.join(owned, 'native'),
      RespuestaHistoricalContext__DocumentExtraction__Ocr__ArtifactStorage__RootPath: path.join(owned, 'ocr'),
      RespuestaHistoricalContext__DocumentExtraction__Office__ArtifactStorage__RootPath: path.join(owned, 'office'),
      StoragePaths__Temp: path.join(owned, 'uploads'), RuntimePaths__Root: path.join(owned, 'runtime'),
      StoragePaths__Logs: path.join(owned, 'logs'), DataProtection__KeysPath: path.join(owned, 'keys'),
      Logging__LogLevel__Default: 'Warning', Logging__EventLog__LogLevel__Default: 'None'
    };
    const connections = { ...production.ConnectionStrings };
    for (const file of ['appsettings.json', 'appsettings.Development.json', 'appsettings.Production.json']) {
      const config = parseJsonc(fs.readFileSync(path.join(api, file), 'utf8').replace(/^\uFEFF/, ''));
      for (const name of Object.keys(config.ConnectionStrings || {}).filter(name => /^MySqlConnection_/.test(name))) { environment['ConnectionStrings__' + name] = targetConnection; connections[name] = targetConnection; }
    }
    const configPath = path.join(owned, 'driver.private.json');
    fs.writeFileSync(configPath, JSON.stringify({ DbEngine: 'mysql', ConnectionStrings: connections }));
    const http = createHttpClient({ baseUrl, probe: { timeoutMs: 120000, disableKeepAlive: true } });
    async function start(enabled) {
      await stop();
      const log = fs.openSync(path.join(owned, 'api.private.log'), 'a');
      child = cp.spawn('dotnet', [binary, '--urls', baseUrl, '--environment', 'Production'], { cwd: api, windowsHide: true,
        stdio: ['ignore', log, log], env: { ...environment,
          DocumentProcessing__StorageIntegration__Enabled: String(enabled), DocumentProcessing__StorageIntegration__Dispatch__Enabled: String(enabled),
          DocumentProcessing__OcrWorker__Enabled: String(enabled), DocumentProcessing__OfficeWorker__Enabled: String(enabled) } }); fs.closeSync(log);
      child.on('error', () => {});
      for (let attempt = 0; attempt < 120; attempt++) {
        requireCondition(child.exitCode === null && child.signalCode === null, 'OWNED_HOST_EXITED');
        try { if ((await fetch(baseUrl + '/swagger/v1/swagger.json')).status === 200) { report.ownedHostPid = child.pid; return; } } catch {}
        await wait(500);
      }
      throw Error('SCRUM433_OWNED_HOST_NOT_READY');
    }
    async function request(method, route, body, extra = {}) {
      const response = await http.request({ method, url: baseUrl + route, headers: { Authorization: 'Bearer ' + token, 'Content-Type': 'application/json', ...extra }, data: body });
      const codes = (response.data?.errors || []).map(e => e.Code || e.code).filter(v => /^[A-Z0-9_]+$/.test(v || ''));
      report.http.push({ stage: currentStage, method, route, input: Buffer.isBuffer(body) ? { transmittedBytes: body.length, sha256: sha(body) } : body,
        output: { status: response.statusCode, success: response.data?.success, requestId: response.data?.meta?.RequestId ?? response.data?.meta?.requestId, codes } }); save();
      requireCondition(response.statusCode > 0 && response.statusCode < 400 && response.data?.success === true, 'HTTP_REQUEST_FAILED');
      return response.data;
    }
    async function store(name, extension, bytes) {
      const inputPath = path.join(output, 'inputs', name + extension); fs.mkdirSync(path.dirname(inputPath), { recursive: true }); fs.writeFileSync(inputPath, bytes);
      const init = await request('POST', '/api/gestor-documental/almacenamiento/upload-temporal/init', { NombreOriginal: name + extension, TamanoBytes: bytes.length, Extension: extension, HashSha256Esperado: sha(bytes), NumeroChunks: 1 });
      const upload = field(init.data, 'RutaTemporalId'), file = field(init.data, 'ArchivoTemporalId');
      const prefix = '/api/gestor-documental/almacenamiento/upload-temporal/' + upload + '/' + file;
      await request('PUT', prefix + '/chunk/0', bytes, { 'Content-Type': 'application/octet-stream', 'X-Total-Chunks': '1' });
      await request('POST', prefix + '/complete', {});
      const stored = await request('POST', '/api/gestor-documental/almacenamiento', { NombreGabinete: cabinet, RutaTemporalId: upload,
        NombreDocumento: name, RequestId: runId + '-' + name, Documentos: [{ IdDocumento: name, ArchivoTemporalId: file, NombreOriginal: name + extension, Extension: extension, NumeroPaginas: 1 }],
        NumeroPaginasDeclaradas: 1, CamposIndexacion: [{ NombreCampo: 'REMITENTE', Valor: 'SCRUM433 OWNED SYNTHETIC FIXTURE', EsObligatorio: false }] });
      const documentId = Number(field(field(stored.data, 'Documento'), 'IdAlmacen'));
      requireCondition(Number.isSafeInteger(documentId) && documentId > 0, 'DOCUMENT_ID_MISSING');
      const radicado = runId + '-' + name;
      db('UPDATE ' + cabinetSql + ' SET ENLASE=' + literal(radicado) + ' WHERE ID=' + documentId);
      db('INSERT INTO ra_respuesta_radicado(ID_REMIT_DEST_INT,ID_AREA,RADICADO,FECHA_REGISTRO,FECHA_VENCE,GABINETE,ID_IMAGEN) VALUES(' + actorId + ',' + Number(actor.area) + ',' + literal(radicado) + ',UTC_TIMESTAMP(),DATE_ADD(UTC_DATE(),INTERVAL 1 DAY),' + literal(cabinet) + ',' + documentId + ')');
      const [response] = db('SELECT ID_RESPUESTA_RADICADO AS id FROM ra_respuesta_radicado WHERE RADICADO=' + literal(radicado));
      requireCondition(response && Number(response.id) > 0, 'RESPONSE_REFERENCE_MISSING');
      const document = { name, extension, documentId, responseId: Number(response.id), inputFile: path.relative(root, inputPath).replaceAll('\\', '/'), sha256: sha(bytes), byteLength: bytes.length };
      report.documents.push(document); save(); return document;
    }
    function snapshot(label) {
      const scope = literal(runId);
      const data = {
        context_index: db('SELECT * FROM ra_contex_solic_context_index ORDER BY id'), document_index: db('SELECT * FROM ra_contex_solic_document_index ORDER BY id'),
        document_fragment: db('SELECT * FROM ra_contex_solic_document_fragment ORDER BY id'), document_event: db('SELECT * FROM ra_contex_solic_document_event ORDER BY id'),
        checkpoint: db('SELECT * FROM ra_contex_solic_checkpoint ORDER BY id'),
        intents: db('SELECT id,scope_key,cabinet,document_id,content_version,dedupe_key,status,revision,last_error_code FROM ra_docproc_storage_intent WHERE scope_key=' + scope + ' ORDER BY id'),
        demands: db('SELECT id,operation_key,scope_key,cabinet,status,last_document_id,upper_document_id,batch_size,processed_count,failed_count,revision,last_error_code FROM ra_docproc_storage_backfill WHERE scope_key=' + scope + ' ORDER BY id')
      };
      fs.writeFileSync(path.join(output, label + '.json'), JSON.stringify(data, null, 2)); return data;
    }
    async function frame(document, expected, stage) {
      currentStage = stage;
      const frameDirectory = path.join(output, stage); fs.mkdirSync(frameDirectory, { recursive: true });
      const framePath = path.join(owned, stage + '.json');
      fs.writeFileSync(framePath, JSON.stringify({ scope: runId, stage, actorId, responseId: document.responseId, expected, eventOrigin: runId + '-' + stage }));
      snapshot(stage + '-antes');
      const execution = cp.spawnSync('dotnet', ['test', path.join(root, 'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'), '--no-build', '--no-restore', '--configuration', 'Debug',
        '--filter', 'FullyQualifiedName~SolicitudIndexacionWorkerE2ETests', '--logger', 'trx;LogFileName=' + stage + '.trx', '--results-directory', path.join(root, '.tmp/scrum433-worker-results')],
      { cwd: root, encoding: 'utf8', windowsHide: true, env: { ...process.env, SCRUM433_WORKER_E2E: '1', SCRUM433_WORKER_CONFIG: configPath, SCRUM433_WORKER_FRAME: framePath, SCRUM433_WORKER_SALIDA: frameDirectory }, maxBuffer: 16 * 1024 * 1024 });
      fs.writeFileSync(path.join(owned, stage + '.private.log'), execution.stdout || '');
      requireCondition(execution.status === 0 && fs.existsSync(path.join(frameDirectory, 'resultado.json')), 'INDEXER_FRAME_NOT_EXECUTED_OR_FAILED');
      const result = JSON.parse(fs.readFileSync(path.join(frameDirectory, 'resultado.json'), 'utf8'));
      requireCondition(result.status === 'passed' && result.association.ExtractionStatus === expected, 'INDEXER_FRAME_EXPECTATION_FAILED');
      report.frames.push({ stage, expected, resultFile: path.relative(root, path.join(frameDirectory, 'resultado.json')).replaceAll('\\', '/') });
      snapshot(stage + '-despues'); save(); console.log('SCRUM433_INDEX_FRAME ' + stage + ' ' + expected);
    }
    async function waitReady(document) {
      const deadline = Date.now() + 240000;
      while (Date.now() < deadline) {
        const rows = db('SELECT i.id AS intentId,i.status AS intentStatus,d.docproc_job_id AS jobId,j.status AS jobStatus FROM ra_docproc_storage_intent i LEFT JOIN ra_docproc_storage_dispatch d ON d.intent_id=i.id LEFT JOIN ra_docproc_job j ON j.id=d.docproc_job_id WHERE i.scope_key=' + literal(runId) + ' AND i.cabinet=' + literal(cabinet) + ' AND i.document_id=' + document.documentId + ' ORDER BY i.id DESC,d.id');
        if (rows.length > 0 && rows.every(row => row.jobStatus === 'ready')) { document.jobs = rows; report.databaseAndWorkersReal = true; return; }
        requireCondition(!rows.some(row => ['failed', 'unsupported', 'cancelled', 'dead_letter'].includes(row.jobStatus)), 'EXTRACTION_JOB_FAILED');
        await wait(1000);
      }
      throw Error('SCRUM433_REAL_WORKER_TIMEOUT');
    }
    currentStage = 'ready-ocr-storage'; await start(true);
    const ready = await store('ready-ocr', '.pdf', fs.readFileSync(path.join(__dirname, 'fixtures/files/scrum451-ocr-scanned.pdf')));
    await waitReady(ready); await stop(); await frame(ready, 'ready', 'ready-ocr');
    currentStage = 'pending-office-storage'; await start(false);
    const office = crearZipArchivo('word/document.xml', '<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body><w:p><w:r><w:t>SCRUM 433 real durable single document preparation. Shared Office extraction is reused by the request index without copying authoritative text.</w:t></w:r></w:p></w:body></w:document>');
    const pending = await store('pending-office', '.docx', office); await stop();
    requireCondition(Number(db('SELECT COUNT(*) AS value FROM ra_docproc_storage_intent WHERE scope_key=' + literal(runId) + ' AND document_id=' + pending.documentId)[0].value) === 0, 'OFFLINE_STORAGE_SHOULD_NOT_ADMIT_EXTRACTION');
    await frame(pending, 'pending', 'pending-durable-demand');
    const demands = db('SELECT last_document_id AS lowerBound,upper_document_id AS upperBound,batch_size AS size FROM ra_docproc_storage_backfill WHERE scope_key=' + literal(runId));
    requireCondition(demands.length === 1 && Number(demands[0].lowerBound) === pending.documentId - 1 && Number(demands[0].upperBound) === pending.documentId && Number(demands[0].size) === 1, 'DURABLE_RANGE_NOT_EXACT_DOCUMENT');
    currentStage = 'resume-common-workers'; await start(true); await waitReady(pending); await stop();
    await frame(pending, 'ready', 'office-worker-converged');
    currentStage = 'policy-disabled';
    db("UPDATE ra_docproc_storage_policy SET mode='disabled',revision=revision+1 WHERE scope_key=" + literal(runId) + " AND cabinet=''");
    await start(true); const excluded = await store('excluded-policy', '.pdf', fs.readFileSync(path.join(__dirname, 'fixtures/files/scrum451-ocr-scanned.pdf'))); await stop();
    await frame(excluded, 'excluded', 'excluded-by-policy');
    await frame(ready, 'ready', 'ready-reused-policy-disabled');
    requireCondition(Number(db('SELECT COUNT(*) AS value FROM ra_docproc_storage_intent WHERE scope_key=' + literal(runId) + ' AND document_id=' + excluded.documentId)[0].value) === 0, 'EXCLUDED_DOCUMENT_CREATED_INTENT');
    const final = snapshot('tablas-finales');
    report.status = 'passed'; report.workerConvergenceVerified = true; report.finalCounters = { contexts: final.context_index.length, associations: final.document_index.length, references: final.document_fragment.length };
  } catch (error) {
    report.status = 'failed'; report.errorCode = /^SCRUM433_[A-Z0-9_]+$/.test(error.message || '') ? error.message : 'SCRUM433_WORKER_E2E_FAILED';
    report.failureStage = currentStage;
  } finally {
    try { await stop(); } catch { report.status = 'failed'; report.errorCode = 'SCRUM433_OWNED_HOST_STOP_FAILED'; }
    report.ownedHostStopped = !child || child.exitCode !== null || child.signalCode !== null; report.finishedAtUtc = new Date().toISOString();
    report.runnerSha256 = sha(fs.readFileSync(__filename)); report.fixtureHelperSha256 = sha(fs.readFileSync(path.join(__dirname, 'src/archivosSinteticosProcesamiento.cjs'))); save();
  }
  console.log(JSON.stringify({ status: report.status, errorCode: report.errorCode, frames: report.frames.length, report: path.relative(root, path.join(output, 'resultado.json')) }));
  process.exitCode = report.status === 'passed' || report.status === 'preflight_passed' ? 0 : 1;
}

if (require.main === module) main().catch(() => { console.error('SCRUM433_WORKER_RUNNER_FAILED'); process.exitCode = 1; });
