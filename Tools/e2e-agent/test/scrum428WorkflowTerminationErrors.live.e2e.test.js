// Real JWT + complete API in Production + disposable MySQL. No mocked readers or responses.
// Reuses existing auth/httpClient and the MySQL integration suite's canonical four-table schema.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const crypto = require('node:crypto');
const net = require('node:net');
const { once } = require('node:events');
const test = require('node:test');
const { loadConfig, configForAuthProfile } = require('../src/config');
const { login } = require('../src/auth');
const { createHttpClient } = require('../src/httpClient');
const core = path.resolve(__dirname, '../../..');
const configurationCore = process.env.SCRUM428_CONFIG_CORE || core;
const originalApi = path.resolve(configurationCore, '../DocuArchi.Api');
const binary = path.resolve(core, '../DocuArchi.Api/bin/Debug/net10.0/DocuArchi.Api.dll');
const delay = ms => new Promise(resolve => setTimeout(resolve, ms));

test('SCRUM-428 live: documentary/configuration failures and DB causes survive real HTTP and MySQL', {
  skip: process.env.RUN_SCRUM428_LIVE_E2E !== '1' && 'set RUN_SCRUM428_LIVE_E2E=1', timeout: 300000
}, async () => {
  const marker = 'scrum428-' + Date.now() + '-' + crypto.randomBytes(3).toString('hex');
  const owned = path.join(core, '.tmp', marker);
  const database = 'scrum428_workflow';
  const report = { issueKey: 'SCRUM-428', status: 'preparing', scenarios: [], limitations: [
    'Real authenticated API and database with synthetic isolated Workflow records; not a browser test.',
    'No concrete documentary reader is registered; unsatisfied/duplicate/indeterminate use separately labelled HTTP integration tests.'
  ] };
  const processes = [];
  let started = false;
  const password = crypto.randomBytes(24).toString('hex');
  fs.mkdirSync(owned, { recursive: true });
  const reports = path.join(core, 'Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/evidencias');
  fs.mkdirSync(reports, { recursive: true });
  const save = () => fs.writeFileSync(path.join(reports, 'live-workflow.json'), JSON.stringify(report, null, 2));
  save();
  const run = (exe, args, extra = {}) => cp.execFileSync(exe, args, { windowsHide: true, encoding: 'utf8', stdio: ['pipe', 'pipe', 'pipe'], ...extra });
  const sql = script => {
    assert(started && /^scrum428-\d+-[a-f0-9]+$/.test(marker));
    return run('docker', ['exec', '-i', '-e', 'MYSQL_PWD', marker, 'mysql', '--default-character-set=utf8mb4', '-N', '-B', '-uroot', database],
      { input: script, env: { ...process.env, MYSQL_PWD: password } }).trim();
  };
  const configurationValue = (text, key) => {
    const match = text.match(new RegExp('"' + key + '"\\s*:\\s*("(?:\\\\.|[^"\\\\])*")'));
    return match ? JSON.parse(match[1]) : undefined;
  };
  async function host(name, environment, extra = {}) {
    const listener = net.createServer(); listener.listen(0, '127.0.0.1'); await once(listener, 'listening');
    const port = listener.address().port; await new Promise(resolve => listener.close(resolve));
    const url = 'http://127.0.0.1:' + port;
    const log = path.join(owned, name + '.jsonl'); const fd = fs.openSync(log, 'w');
    const child = cp.spawn('dotnet', [binary, '--urls', url, '--environment', environment], {
      cwd: originalApi, windowsHide: true, stdio: ['ignore', fd, fd], env: { ...process.env,
        DOTNET_ENVIRONMENT: environment, ASPNETCORE_ENVIRONMENT: environment,
        Logging__LogLevel__Default: 'Critical', Logging__LogLevel__Microsoft: 'Critical',
        Logging__EventLog__LogLevel__Default: 'None',
        'Logging__LogLevel__MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskService': 'Information',
        Logging__Console__FormatterName: 'json', EmailDispatch__EnableDispatchService: 'false',
        RuntimePaths__Root: path.join(owned, name), StoragePaths__Logs: path.join(owned, name, 'logs'),
        DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false', ...extra
      }
    });
    fs.closeSync(fd); processes.push(child);
    const probe = createHttpClient({ probe: { timeoutMs: 1000 } });
    for (let attempt = 0; attempt < 100; attempt++) {
      assert.equal(child.exitCode, null, 'owned API exited before readiness');
      const response = await probe.request({ method: 'GET', url: url + '/api/workflow/tareas/501/transiciones' });
      if (response.statusCode === 401) return { url, log };
      await delay(300);
    }
    throw new Error('Owned API readiness failed');
  }
  try {
    require('dotenv').config({ path: path.join(configurationCore, 'Tools/e2e-agent/.env'), quiet: true });
    assert.equal((process.env.E2E_USER || '').toUpperCase(), 'LUZ.AGUILERA');
    for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) {
      process.env[prefix + '_USER'] = process.env.E2E_USER; process.env[prefix + '_PASSWORD'] = process.env.E2E_PASSWORD;
    }
    const loginHost = await host('login', 'Development');
    const config = configForAuthProfile(loadConfig(path.join(configurationCore, 'Tools/e2e-agent/config.scrum402.local.json')), 'instrumentosManager');
    config.baseUrl = loginHost.url;
    const auth = await login(config, createHttpClient(config));
    const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
    const claim = name => Object.entries(claims).find(([key]) => key.toLowerCase() === name.toLowerCase())?.[1];
    const workflowUser = Number(claim('IdUsuarioWorkflow'));
    const user = Number(claim('usuarioid') || claim('uid'));
    const workflowAlias = claim('defaulaliaswf');
    assert(workflowUser > 0 && user > 0 && /^[A-Za-z_][A-Za-z0-9_]*$/.test(workflowAlias), 'real Workflow claims required');
    const jwt = {};
    for (const name of ['appsettings.json', 'appsettings.Development.json']) {
      const file = path.join(originalApi, name); if (!fs.existsSync(file)) continue;
      const text = fs.readFileSync(file, 'utf8'); const section = text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
      if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configurationValue(section[1], key) || jwt[key];
    }
    assert(jwt.Key && jwt.Issuer && jwt.Audience, 'private JWT configuration unavailable');
    run('docker', ['run', '-d', '--name', marker, '--label', 'scrum428.owner=' + marker,
      '-e', 'MYSQL_ROOT_PASSWORD', '-e', 'MYSQL_DATABASE=' + database, '-p', '127.0.0.1::3306', 'mysql:5.7'],
      { env: { ...process.env, MYSQL_ROOT_PASSWORD: password } }); started = true;
    const port = JSON.parse(run('docker', ['inspect', marker]))[0].NetworkSettings.Ports['3306/tcp'][0].HostPort;
    let ready = false;
    for (let i = 0; i < 100; i++) { try { sql('SELECT 1;'); ready = true; break; } catch { await delay(500); } }
    assert(ready, 'isolated MySQL not ready');
    const canonical = fs.readFileSync(path.join(core, 'tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationMySqlIntegrationTests.cs'), 'utf8');
    const existingSchema = canonical.match(/private async Task CreateWorkflowSchemaAsync\(\)[\s\S]*?"""([\s\S]*?)"""\);/);
    assert(existingSchema, 'canonical MySQL integration schema not found'); sql(existingSchema[1]);
    sql(`CREATE TABLE usuario_workflow(idU_suario INT PRIMARY KEY,Relacion_Gestion INT,Grupos_Workflow_Id_Grupo INT,Grupos_Workflow_Rutas_Workflow_id_Ruta INT,ESTADO_USUARIO INT) ENGINE=InnoDB;
      INSERT INTO usuario_workflow VALUES(${workflowUser},${user},1,1,1);
      CREATE TABLE rutas_workflow(ID_RUTA INT PRIMARY KEY,NOMBRE_RUTA VARCHAR(60)); INSERT INTO rutas_workflow VALUES(1,'SCRUM428');
      CREATE TABLE actividades_generales_workflow(Id_Actividad_General INT PRIMARY KEY,Tipo_Actividad INT,Nombre_tipo_actividad VARCHAR(60),Agrupacion_actividad INT);
      INSERT INTO actividades_generales_workflow VALUES(1,2,'NORMAL',0);
      CREATE TABLE listado_actividades_workflow(ID_ACTIVIDAD INT PRIMARY KEY,RUTAS_WORKFLOW_ID_RUTA INT,NOMBRE_ACTIVIDAD VARCHAR(60),Actividades_Generales_Workflow_Id_Actividad_General INT,actividad_final INT);
      INSERT INTO listado_actividades_workflow VALUES(10,1,'Origen',1,0),(20,1,'Destino',1,0),(99,1,'Final',1,1);
      CREATE TABLE grupos_workflow(Id_Grupo INT PRIMARY KEY,Rutas_Workflow_id_Ruta INT,id_Actividad INT,Estado_Grupo INT);
      INSERT INTO grupos_workflow VALUES(1,1,10,1),(2,1,20,1);
      CREATE TABLE DAT_ADIC_TARSCRUM428(INICIO_TAREAS_WORKFLOW_ID_TAREA BIGINT PRIMARY KEY,FLUJO_TRABAJO_WF INT);
      CREATE TABLE actividades_disponibles_envio(id_actividades_disponibles_envio INT PRIMARY KEY,Id_Actividad_Siguiente INT,Listado_Actividades_Workflow_Id_Actividad INT,id_Ruta INT,Prioridad_Actividad INT,Ienti_Grafica_Actividad INT,Estado_evia_correo INT,Estado_soicita_autorizacion INT,Estado_soicita_autorizacion_firma_digital INT,Estado_copia_estructura INT,Estado_asigna_expediente INT,estado_firma_digital INT,estado_valida_balanceo INT);
      INSERT INTO actividades_disponibles_envio VALUES(44,20,10,1,0,0,0,1,0,0,0,0,0);`);
    const connection = `server=127.0.0.1;port=${port};database=${database};uid=root;pwd=${password};SslMode=Preferred;`;
    const settings = { DbEngine: 'mysql', ['ConnectionStrings__MySqlConnection_' + workflowAlias]: connection,
      DataProtection__KeysPath: path.join(owned, 'keys'),
      WorkflowTermination__ManagedDestinationPreviewToken__TimeToLive: '00:05:00',
      WorkflowTermination__ManagedDestinationPreviewToken__SharedKeyRingConfirmed: 'true' };
    if (claim('defaulalias')) settings['ConnectionStrings__MySqlConnection_' + claim('defaulalias')] = connection;
    for (const [key, value] of Object.entries(jwt)) settings['Jwt__' + key] = value;
    const api = await host('production', 'Production', settings);
    const client = createHttpClient({ probe: { timeoutMs: 20000 } });
    const reset = () => sql(`DELETE FROM workflow_terminaciones_idempotencia; DELETE FROM wf_log_workflow; DELETE FROM estados_tarea_workflow; DELETE FROM inicio_tareas_workflow; DELETE FROM DAT_ADIC_TARSCRUM428;
      INSERT INTO inicio_tareas_workflow VALUES(501,1,NOW(),0,1);
      INSERT INTO estados_tarea_workflow VALUES(901,501,1,10,${workflowUser},0,0,0,0,0,NOW(),NOW(),NULL,NULL,NULL,0,0);
      INSERT INTO DAT_ADIC_TARSCRUM428 VALUES(501,0);`);
    const snapshot = () => sql(`SELECT CONCAT_WS(':',(SELECT COUNT(*) FROM inicio_tareas_workflow),(SELECT COUNT(*) FROM estados_tarea_workflow),(SELECT COUNT(*) FROM wf_log_workflow),(SELECT COUNT(*) FROM workflow_terminaciones_idempotencia),(SELECT COUNT(*) FROM estados_tarea_workflow WHERE FECHA_FIN IS NOT NULL));`);
    const post = async (name, key = name, payload = { tokenVersion: 901, idConector: 44 }) => {
      const requestId = 'http.428.' + name;
      const response = await client.request({ method: 'POST', url: api.url + '/api/workflow/tareas/501/terminaciones',
        headers: { Authorization: 'Bearer ' + auth.token, 'Idempotency-Key': key, 'X-Correlation-ID': requestId, 'Content-Type': 'application/json' },
        data: payload });
      let body = response.bodyJson || response.data || response.json;
      if (!body && response.body) body = typeof response.body === 'string' ? JSON.parse(response.body) : response.body;
      assert(body && body.meta, 'structured response required');
      assert.equal(body.meta.RequestId, requestId);
      assert(!JSON.stringify(body).includes(password));
      return { name, http: response.statusCode, body, requestId };
    };
    reset(); const before = snapshot();
    const missing = await post('missing-reader'); assert.equal(missing.http, 409); assert.equal(missing.body.meta.Metadata.TechnicalCode, 'WORKFLOW_DOCUMENT_READER_MISSING');
    assert.equal(snapshot(), before); report.scenarios.push({ ...missing, before, after: snapshot() });
    sql('ALTER TABLE usuario_workflow CHANGE COLUMN Relacion_Gestion unavailable_relation INT;');
    const queryFailure = await post('query-failure'); assert.equal(queryFailure.http, 500);
    assert.equal(queryFailure.body.meta.Metadata.TechnicalCode, 'WORKFLOW_IDENTITY_QUERY_FAILED');
    assert(queryFailure.body.meta.Metadata.TechnicalDetail.includes('esquema'));
    assert.equal(snapshot(), before); report.scenarios.push({ ...queryFailure, before, after: snapshot() });
    sql('ALTER TABLE usuario_workflow CHANGE COLUMN unavailable_relation Relacion_Gestion INT; UPDATE actividades_disponibles_envio SET Estado_soicita_autorizacion=0;');
    const normal = await post('normal', 'same-normal-intent'); assert.equal(normal.http, 200);
    const committed = snapshot(); assert.notEqual(committed, before); report.scenarios.push({ ...normal, before, after: committed });
    const replay = await post('normal-replay', 'same-normal-intent'); assert.equal(replay.http, 200); assert.equal(replay.body.meta.Status, 'replayed');
    assert.equal(snapshot(), committed); report.scenarios.push({ ...replay, before: committed, after: snapshot() });
    reset();
    sql('ALTER TABLE wf_log_workflow CHANGE COLUMN ip_transacion unavailable_audit_column VARCHAR(64) NOT NULL;');
    const writeBefore = snapshot(); const writeFailure = await post('write-failure');
    assert.equal(writeFailure.http, 500);
    assert.equal(writeFailure.body.meta.Metadata.TechnicalCode, 'WORKFLOW_AUDIT_INSERT_FAILED');
    assert(writeFailure.body.meta.Metadata.TechnicalDetail.includes('esquema'));
    assert.equal(snapshot(), writeBefore); report.scenarios.push({ ...writeFailure, before: writeBefore, after: snapshot() });
    sql('ALTER TABLE wf_log_workflow CHANGE COLUMN unavailable_audit_column ip_transacion VARCHAR(64) NOT NULL;');
    reset(); sql('UPDATE actividades_disponibles_envio SET Id_Actividad_Siguiente=99,Estado_soicita_autorizacion=1;');
    const finalBefore = snapshot(); const finalMissing = await post('final-missing-reader');
    assert.equal(finalMissing.http, 409); assert.equal(finalMissing.body.meta.Metadata.TechnicalCode, 'WORKFLOW_DOCUMENT_READER_MISSING');
    assert.equal(snapshot(), finalBefore); report.scenarios.push({ ...finalMissing, before: finalBefore, after: snapshot() });
    sql('UPDATE actividades_disponibles_envio SET Estado_soicita_autorizacion=0;');
    const final = await post('final', 'same-final-intent'); assert.equal(final.http, 200); report.scenarios.push({ ...final, after: snapshot() });
    const finalSnapshot = snapshot(); const finalReplay = await post('final-replay', 'same-final-intent');
    assert.equal(finalReplay.http, 200); assert.equal(snapshot(), finalSnapshot); report.scenarios.push({ ...finalReplay, after: snapshot() });
    reset();
    sql(`CREATE TABLE system_plantilla_radicado(id_Plantilla INT PRIMARY KEY,Nombre_Plantilla_Radicado VARCHAR(60));
      INSERT INTO system_plantilla_radicado VALUES(1,'SCRUM428_TEMPLATE');
      CREATE TABLE ra_rad_estados_modulo_radicacion(id_estado_radicado BIGINT PRIMARY KEY,id_tarea_workflow BIGINT,estado INT,system_plantilla_radicado_id_Plantilla INT,consecutivo_radicado VARCHAR(60));
      INSERT INTO ra_rad_estados_modulo_radicacion VALUES(1001,501,0,1,'SCRUM428_OWNED');
      CREATE TABLE ra_respuesta_radicado(ID_RESPUESTA_RADICADO BIGINT PRIMARY KEY,RADICADO VARCHAR(60),ID_TAREA_WF BIGINT,ID_RUTA_WF INT,ID_REMIT_DEST_INT INT,FECHA_RESPUETA DATETIME NULL,RADICADO_RESPUESTA VARCHAR(60),ID_IMAGEN_RESPUESTA BIGINT,GABINETE_RESPUESTA VARCHAR(60),MEDIO_ENVIO VARCHAR(60),EMPRESA_ENVIO VARCHAR(60),GUIA_ENVIO VARCHAR(60),FECHA_ENVIO DATETIME NULL,ESTADO_RESPUESTA INT,ESTADO_APROBACION INT,FECHA_REGISTRO_APROBACION DATETIME NULL,ID_SOLICITUDES_APROBACION_RESP BIGINT,ID_TIPO_DOC_RESPUESTA INT);`);
    const tokenBinary = path.join(core, 'Tools/e2e-agent/helpers/Scrum428FixtureToken/bin/Debug/net10.0/Scrum428FixtureToken.dll');
    const fixtureToken = run('dotnet', [tokenBinary, path.join(owned, 'keys'), String(user), String(workflowUser)]).trim();
    const managedPayload = { tokenVersion: 901, policyVersion: 'scrum428-v1', managedDestinationPreviewToken: fixtureToken };
    const managedBefore = snapshot();
    const required = await post('response-required', 'managed-required', managedPayload);
    assert.equal(required.http, 409); assert.equal(required.body.errors[0].Code, 'WORKFLOW_RESPONSE_REQUIRED');
    assert.equal(snapshot(), managedBefore); report.scenarios.push({ ...required, before: managedBefore, after: snapshot() });
    sql(`INSERT INTO ra_respuesta_radicado VALUES(1,'SCRUM428_OWNED',501,1,${user},NULL,'',0,'','','','',NULL,0,0,NULL,0,0);`);
    const incomplete = await post('response-incomplete', 'managed-incomplete', managedPayload);
    assert.equal(incomplete.http, 409); assert.equal(incomplete.body.errors[0].Code, 'WORKFLOW_RESPONSE_INCOMPLETE');
    assert.equal(snapshot(), managedBefore); report.scenarios.push({ ...incomplete, before: managedBefore, after: snapshot() });
    sql("UPDATE ra_respuesta_radicado SET FECHA_RESPUETA=NOW(),ESTADO_RESPUESTA=2,RADICADO_RESPUESTA='SCRUM428_RESPONSE',ID_SOLICITUDES_APROBACION_RESP=1;");
    const pending = await post('response-approval-pending', 'managed-pending', managedPayload);
    assert.equal(pending.http, 409); assert.equal(pending.body.errors[0].Code, 'WORKFLOW_RESPONSE_APPROVAL_PENDING');
    assert.equal(snapshot(), managedBefore); report.scenarios.push({ ...pending, before: managedBefore, after: snapshot() });
    await delay(200);
    const logs = fs.readFileSync(api.log, 'utf8');
    for (const result of [missing, queryFailure, writeFailure, finalMissing, required, incomplete, pending]) assert(logs.includes(result.requestId), 'response/log correlation missing');
    assert(!logs.includes('same-normal-intent') && !logs.includes('same-final-intent'));
    const capturedOutput = JSON.stringify(report.scenarios) + logs;
    for (const forbidden of ['unavailable_relation', 'unavailable_audit_column', 'MySqlException', 'GetAllAsync '])
      assert(!capturedOutput.includes(forbidden), 'raw provider details leaked');
    report.sanitizationVerified = true;
    report.correlatedErrorRequests = [missing, queryFailure, writeFailure, finalMissing, required, incomplete, pending].map(x => x.requestId);
    report.status = 'passed'; report.environment = { account: 'LUZ.AGUILERA', api: 'Production', database: 'disposable-mysql-5.7', authentication: 'real-login', reader: 'absent-not-faked' };
  } catch (error) {
    report.status = 'failed'; report.failure = { type: error.name, code: error.code || 'LIVE_ASSERTION_FAILED' };
    throw error;
  } finally {
    for (const child of processes) if (child.exitCode === null) { child.kill(); await Promise.race([once(child, 'exit'), delay(3000)]); }
    if (started) {
      const inspect = JSON.parse(run('docker', ['inspect', marker]))[0];
      assert.equal(inspect.Config.Labels['scrum428.owner'], marker);
      run('docker', ['rm', '-f', marker]); report.ownedContainerRemoved = true;
    }
    save();
  }
});
