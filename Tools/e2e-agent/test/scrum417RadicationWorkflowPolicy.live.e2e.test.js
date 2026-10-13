const assert = require('node:assert/strict');
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM417_LIVE_E2E === '1';
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-417-radication-workflow-policy-live');

function required(name, value) {
  assert.notEqual(value, undefined, `Precondición faltante: ${name}`);
  assert.notEqual(value, null, `Precondición faltante: ${name}`);
  assert.notEqual(value, '', `Precondición faltante: ${name}`);
  return value;
}

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) =>
    names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function decodeClaims(token) {
  const payload = required('payload JWT real', String(token).split('.')[1]);
  return JSON.parse(Buffer.from(payload.replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function connectionString(alias) {
  const apiRoot = process.env.SCRUM417_API_REPO || path.join(repoRoot, '..', 'DocuArchi.Api');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8')
      .match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

function queryRows(connection, sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: {
      ...process.env,
      SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection),
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM417_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
    },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function liveConfig() {
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe = { ...(config.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000) };
  return config;
}

function discoverFixture(daConnection, wfConnection, managementUserId) {
  const radicatorRows = queryRows(daConnection, `SELECT Relacion_Id_Usuario_Radicacion
    FROM remit_dest_interno WHERE id_Remit_Dest_Int=${managementUserId} LIMIT 2`);
  assert.equal(radicatorRows.length, 1, 'el usuario Gestión debe resolver un usuario Radicación único');
  const radicationUserId = Number(radicatorRows[0][0]);
  assert.ok(radicationUserId > 0, 'el usuario Radicación debe ser positivo');

  const identityRows = queryRows(wfConnection, `SELECT idU_suario
    FROM usuario_workflow WHERE Relacion_Gestion=${managementUserId} LIMIT 2`);
  assert.equal(identityRows.length, 1, 'el usuario Gestión debe resolver una identidad Workflow única');
  const workflowUserId = Number(identityRows[0][0]);

  const candidates = queryRows(daConnection, `SELECT r.id_estado_radicado, r.id_tarea_workflow
    FROM ra_rad_estados_modulo_radicacion r
    INNER JOIN tipo_doc_entrante t
      ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante
    WHERE r.id_usuario_radicado=${radicationUserId}
      AND r.estado=0
      AND r.id_tarea_workflow>0
      AND t.util_tipo_modulo_envio=2
      AND COALESCE(t.requiere_respuesta, 0)<>1
      AND r.system_plantilla_radicado_id_Plantilla=t.system_plantilla_radicado_id_plantilla
    ORDER BY r.id_estado_radicado DESC LIMIT 100`);

  for (const row of candidates) {
    const stateId = Number(row[0]);
    const taskId = Number(row[1]);
    const taskRows = queryRows(wfConnection, `SELECT COALESCE(Id_Usuario, 0),
        COALESCE(ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, 0), id_Estado,
        Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, Id_Actividad
      FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}
        AND FECHA_SELECCION IS NOT NULL AND FECHA_FIN IS NULL AND ESTADO_TAREA=0
      LIMIT 2`);
    if (taskRows.length !== 1) continue;
    const directOwner = Number(taskRows[0][0]);
    const flowOwner = Number(taskRows[0][1]);
    const owner = flowOwner > 0 ? flowOwner : directOwner;
    if (owner !== workflowUserId || Number(taskRows[0][3]) <= 0 || Number(taskRows[0][4]) <= 0) continue;

    const relationRows = queryRows(daConnection, `SELECT id_estado_radicado, id_tarea_workflow, estado
      FROM ra_rad_estados_modulo_radicacion
      WHERE id_tarea_workflow=${taskId} AND estado=0 LIMIT 2`);
    if (relationRows.length !== 1 || Number(relationRows[0][0]) !== stateId) continue;
    return { stateId, taskId, radicationUserId, workflowUserId };
  }
  assert.fail('no existe un estado Radicación módulo 2 relacionado con una tarea activa del usuario autenticado');
}

async function requestPolicy(client, baseUrl, stateId, token) {
  return client.request({
    method: 'GET',
    url: joinUrl(baseUrl, `/api/radicacion/estados/${stateId}/politica-terminacion`),
    headers: token ? { Authorization: `Bearer ${token}` } : {}
  });
}

function writeEvidence(value) {
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(value, null, 2));
}

test('SCRUM-417 E2E live: política Workflow autorizada y estrictamente read-only', {
  skip: RUN_LIVE ? false : 'set RUN_SCRUM417_LIVE_E2E=1 para ejecutar contra API y DB reales',
  timeout: 300000
}, async () => {
  const config = liveConfig();
  const client = createHttpClient(config);
  const suppliedToken = process.env.SCRUM417_E2E_AUTH_TOKEN;
  const auth = suppliedToken ? { token: suppliedToken } : await login(config, client);
  const claims = decodeClaims(auth.token);
  const managementUserId = Number(required('claim usuarioid', first(claims, ['usuarioid', 'uid'])));
  const daAlias = required('claim defaulalias', first(claims, ['defaulalias']));
  const wfAlias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const daConnection = connectionString(daAlias);
  const wfConnection = connectionString(wfAlias);
  const fixture = discoverFixture(daConnection, wfConnection, managementUserId);
  const snapshotSql = `SELECT id_estado_radicado, id_tarea_workflow, estado
    FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.stateId}`;
  const taskSnapshotSql = `SELECT id_Estado, Inicio_Tareas_Workflow_id_Tarea,
      COALESCE(DATE_FORMAT(FECHA_FIN, '%Y-%m-%d %H:%i:%s'), ''), ESTADO_TAREA
    FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`;
  const before = {
    radicacion: queryRows(daConnection, snapshotSql),
    workflow: queryRows(wfConnection, taskSnapshotSql)
  };
  const evidence = {
    schemaVersion: 1,
    issueKey: 'SCRUM-417',
    executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl,
    status: 'failed',
    database: 'mysql-real-read-only',
    transport: 'http-kestrel-isolated',
    fixture: { stateId: fixture.stateId, taskId: fixture.taskId },
    scenarios: []
  };
  try {
    const unauthorized = await requestPolicy(client, config.baseUrl, fixture.stateId);
    assert.equal(unauthorized.statusCode, 401, JSON.stringify(unauthorized.data));
    evidence.scenarios.push({ name: 'sin-token', status: 'passed', http: 401 });

    const response = await requestPolicy(client, config.baseUrl, fixture.stateId, auth.token);
    assert.equal(response.statusCode, 200, response.error || JSON.stringify(response.data));
    assert.equal(first(response.data, ['success']), true);
    const data = required('data', first(response.data, ['data']));
    assert.equal(first(data, ['Mode', 'mode']), 'WorkflowConnectorSelection');
    const workflow = required('workflow', first(data, ['Workflow', 'workflow']));
    assert.equal(String(first(workflow, ['TaskId', 'taskId'])), String(fixture.taskId));
    assert.equal(first(workflow, ['TransitionsPreviewUri', 'transitionsPreviewUri']),
      `/api/workflow/tareas/${fixture.taskId}/transiciones`);
    evidence.scenarios.push({ name: 'conector-autorizado', status: 'passed', http: 200 });

    const after = {
      radicacion: queryRows(daConnection, snapshotSql),
      workflow: queryRows(wfConnection, taskSnapshotSql)
    };
    assert.deepEqual(after, before, 'la consulta de política modificó estado Radicación o Workflow');
    evidence.databaseInvariant = { status: 'passed', unchanged: true };
    evidence.status = 'passed';
    writeEvidence(evidence);
  } catch (error) {
    evidence.error = error.message;
    writeEvidence(evidence);
    throw error;
  }
});
