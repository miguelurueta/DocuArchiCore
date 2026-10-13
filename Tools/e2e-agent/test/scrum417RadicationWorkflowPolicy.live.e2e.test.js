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
const runLive = process.env.RUN_SCRUM417_LIVE_E2E === '1';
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
  const payload = required('payload JWT', String(token).split('.')[1]);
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
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: '60'
    },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function executeSql(connection, sql) {
  const output = execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlExecute.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim().split('\t');
  return { affected: Number(output[0]), lastInsertId: Number(output[1]) };
}

function cloneColumns(connection, table) {
  assert.match(table, /^[A-Za-z_][A-Za-z0-9_]*$/);
  return queryRows(connection, `SHOW COLUMNS FROM ${table}`)
    .filter((row) => !String(row[5] || '').toLowerCase().includes('auto_increment'))
    .map((row) => row[0]);
}

function cloneRow(connection, table, idColumn, idValue, overrides = new Map()) {
  const columns = cloneColumns(connection, table);
  const select = columns.map((name) => overrides.get(name.toLowerCase()) ?? `src.\`${name}\``);
  return executeSql(connection, `INSERT INTO ${table}
    (${columns.map((name) => `\`${name}\``).join(',')})
    SELECT ${select.join(',')} FROM ${table} src WHERE src.\`${idColumn}\`=${Number(idValue)} LIMIT 1`);
}

function createTechnicalFixture(
  daConnection,
  wfConnection,
  radicationSeedId,
  radicationUserId,
  workflowUserId,
  typeDocumentId = 0,
  templateId = 0) {
  const template = queryRows(wfConnection, `SELECT etw.id_Estado, etw.Inicio_Tareas_Workflow_id_Tarea
    FROM estados_tarea_workflow etw
    INNER JOIN rutas_workflow rw ON rw.ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
    INNER JOIN listado_actividades_workflow law
      ON law.ID_ACTIVIDAD=etw.Id_Actividad
     AND law.RUTAS_WORKFLOW_ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
    WHERE etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta>0 AND etw.Id_Actividad>0
    ORDER BY etw.id_Estado DESC LIMIT 1`);
  assert.equal(template.length, 1, 'no existe estado Workflow utilizable como plantilla técnica');
  let taskId = 0;
  let workflowStateId = 0;
  let stateId = 0;
  try {
    const header = cloneRow(wfConnection, 'inicio_tareas_workflow', 'id_Tarea', Number(template[0][1]),
      new Map([['fecha_ini_workflow', 'NOW()']]));
    assert.equal(header.affected, 1);
    taskId = header.lastInsertId;
    assert.ok(taskId > 0);

    const state = cloneRow(wfConnection, 'estados_tarea_workflow', 'id_Estado', Number(template[0][0]),
      new Map([
        ['inicio_tareas_workflow_id_tarea', String(taskId)],
        ['id_usuario', String(workflowUserId)],
        ['id_usuario_workflow_flujo_trabajo', '0'],
        ['id_flujo_trabajo', '0'],
        ['id_actividad_flujo_trabajo', '0'],
        ['fecha_inicio', 'NOW()'], ['fecha_seleccion', 'NOW()'], ['fecha_fin', 'NULL'],
        ['estado_tarea', '0'], ['estado_activida_modulo_rad', '0']
      ]));
    assert.equal(state.affected, 1);
    workflowStateId = state.lastInsertId;

    const radicationOverrides = new Map([
      ['id_tarea_workflow', String(taskId)],
      ['id_usuario_radicado', String(radicationUserId)],
      ['estado', '0']
    ]);
    if (typeDocumentId > 0 && templateId > 0) {
      radicationOverrides.set('tipo_doc_entrante_id_tipo_doc_entrante', String(typeDocumentId));
      radicationOverrides.set('system_plantilla_radicado_id_plantilla', String(templateId));
    }
    const radication = cloneRow(daConnection, 'ra_rad_estados_modulo_radicacion',
      'id_estado_radicado', radicationSeedId,
      radicationOverrides);
    assert.equal(radication.affected, 1);
    stateId = radication.lastInsertId;
    assert.ok(stateId > 0);
    return { stateId, taskId, workflowStateId, technicalClone: true };
  } catch (error) {
    if (stateId > 0) executeSql(daConnection,
      `DELETE FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${stateId}`);
    if (taskId > 0) {
      executeSql(wfConnection,
        `DELETE FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}`);
      executeSql(wfConnection, `DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${taskId}`);
    }
    throw error;
  }
}

function cleanupTechnicalFixture(daConnection, wfConnection, fixture) {
  if (!fixture?.technicalClone) return;
  executeSql(daConnection,
    `DELETE FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.stateId}`);
  executeSql(wfConnection,
    `DELETE FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`);
  executeSql(wfConnection, `DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${fixture.taskId}`);
}

function discoverFixture(daConnection, wfConnection, managementUserId) {
  const radicators = queryRows(daConnection, `SELECT Relacion_Id_Usuario_Radicacion
    FROM remit_dest_interno WHERE id_Remit_Dest_Int=${managementUserId} LIMIT 2`);
  assert.equal(radicators.length, 1, 'el usuario Gestión debe tener una relación Radicación única');
  const radicationUserId = Number(radicators[0][0]);

  const identities = queryRows(wfConnection, `SELECT idU_suario
    FROM usuario_workflow WHERE Relacion_Gestion=${managementUserId} LIMIT 2`);
  assert.equal(identities.length, 1, 'el usuario Gestión debe tener una identidad Workflow única');
  const workflowUserId = Number(identities[0][0]);

  const candidates = queryRows(daConnection, `SELECT r.id_estado_radicado, r.id_tarea_workflow
    FROM ra_rad_estados_modulo_radicacion r
    INNER JOIN tipo_doc_entrante t
      ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante
    WHERE r.id_usuario_radicado=${radicationUserId} AND r.estado=0
      AND r.id_tarea_workflow>0 AND t.util_tipo_modulo_envio=2
      AND COALESCE(t.requiere_respuesta, 0)<>1
      AND r.system_plantilla_radicado_id_Plantilla=t.system_plantilla_radicado_id_plantilla
    ORDER BY r.id_estado_radicado DESC LIMIT 100`);

  for (const row of candidates) {
    const stateId = Number(row[0]);
    const taskId = Number(row[1]);
    const tasks = queryRows(wfConnection, `SELECT COALESCE(Id_Usuario, 0),
        COALESCE(ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, 0), id_Estado,
        Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, Id_Actividad
      FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}
        AND FECHA_SELECCION IS NOT NULL AND FECHA_FIN IS NULL AND ESTADO_TAREA=0 LIMIT 2`);
    if (tasks.length !== 1) continue;
    const owner = Number(tasks[0][1]) > 0 ? Number(tasks[0][1]) : Number(tasks[0][0]);
    if (owner !== workflowUserId || Number(tasks[0][3]) <= 0 || Number(tasks[0][4]) <= 0) continue;
    const relations = queryRows(daConnection, `SELECT id_estado_radicado
      FROM ra_rad_estados_modulo_radicacion
      WHERE id_tarea_workflow=${taskId} AND estado=0 LIMIT 2`);
    if (relations.length === 1 && Number(relations[0][0]) === stateId) return { stateId, taskId };
  }
  let seedId;
  let typeDocumentId = 0;
  let templateId = 0;
  if (candidates.length > 0) {
    seedId = Number(candidates[0][0]);
  } else {
    const types = queryRows(daConnection, `SELECT id_Tipo_Doc_Entrante,
        system_plantilla_radicado_id_plantilla
      FROM tipo_doc_entrante
      WHERE util_tipo_modulo_envio=2 AND COALESCE(requiere_respuesta, 0)<>1
        AND system_plantilla_radicado_id_plantilla>0
      ORDER BY id_Tipo_Doc_Entrante DESC LIMIT 1`);
    assert.equal(types.length, 1, 'no existe tipo documental módulo 2 para el fixture técnico');
    const radicationSeeds = queryRows(daConnection, `SELECT id_estado_radicado
      FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado DESC LIMIT 1`);
    assert.equal(radicationSeeds.length, 1, 'no existe fila Radicación utilizable como plantilla técnica');
    seedId = Number(radicationSeeds[0][0]);
    typeDocumentId = Number(types[0][0]);
    templateId = Number(types[0][1]);
  }
  return createTechnicalFixture(
    daConnection,
    wfConnection,
    seedId,
    radicationUserId,
    workflowUserId,
    typeDocumentId,
    templateId);
}

function writeEvidence(value) {
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(value, null, 2));
}

async function requestWithRetry(client, options) {
  let response;
  for (let attempt = 1; attempt <= 3; attempt += 1) {
    response = await client.request(options);
    if (response.statusCode !== 0) return response;
    await new Promise((resolve) => setTimeout(resolve, 500 * attempt));
  }
  return response;
}

test('SCRUM-417 E2E real: política Workflow autorizada y read-only', {
  skip: runLive ? false : 'set RUN_SCRUM417_LIVE_E2E=1',
  timeout: 600000
}, async () => {
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe = { ...(config.probe || {}), timeoutMs: 60000 };
  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const managementUserId = Number(required('claim usuarioid', first(claims, ['usuarioid', 'uid'])));
  const daAlias = required('claim defaulalias', first(claims, ['defaulalias']));
  const wfAlias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const daConnection = connectionString(daAlias);
  const wfConnection = connectionString(wfAlias);
  const fixture = discoverFixture(daConnection, wfConnection, managementUserId);
  const radicationSnapshot = `SELECT id_estado_radicado, id_tarea_workflow, estado
    FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.stateId}`;
  const workflowSnapshot = `SELECT id_Estado, Inicio_Tareas_Workflow_id_Tarea,
      COALESCE(DATE_FORMAT(FECHA_FIN, '%Y-%m-%d %H:%i:%s'), ''), ESTADO_TAREA
    FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`;
  const before = {
    radicacion: queryRows(daConnection, radicationSnapshot),
    workflow: queryRows(wfConnection, workflowSnapshot)
  };
  const evidence = {
    schemaVersion: 1,
    issueKey: 'SCRUM-417',
    executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl,
    status: 'failed',
    database: 'mysql-real-disposable-technical-fixture',
    transport: 'http-kestrel-isolated',
    fixture,
    scenarios: []
  };
  try {
    const unauthorized = await requestWithRetry(client, {
      method: 'GET',
      url: joinUrl(config.baseUrl, `/api/radicacion/estados/${fixture.stateId}/politica-terminacion`)
    });
    assert.equal(unauthorized.statusCode, 401, unauthorized.error);
    evidence.scenarios.push({ name: 'sin-token', status: 'passed', http: 401 });

    const response = await requestWithRetry(client, {
      method: 'GET',
      url: joinUrl(config.baseUrl, `/api/radicacion/estados/${fixture.stateId}/politica-terminacion`),
      headers: { Authorization: `Bearer ${auth.token}` }
    });
    assert.equal(response.statusCode, 200, response.error || JSON.stringify(response.data));
    assert.equal(first(response.data, ['success']), true);
    const data = required('data', first(response.data, ['data']));
    assert.equal(first(data, ['mode']), 'WorkflowConnectorSelection');
    const workflow = required('workflow', first(data, ['workflow']));
    assert.equal(String(first(workflow, ['taskId'])), String(fixture.taskId));
    assert.equal(first(workflow, ['transitionsPreviewUri']),
      `/api/workflow/tareas/${fixture.taskId}/transiciones`);
    evidence.scenarios.push({ name: 'politica-workflow-autorizada', status: 'passed', http: 200 });

    const after = {
      radicacion: queryRows(daConnection, radicationSnapshot),
      workflow: queryRows(wfConnection, workflowSnapshot)
    };
    assert.deepEqual(after, before, 'el GET modificó estado Radicación o Workflow');
    evidence.databaseInvariant = { status: 'passed', unchanged: true };
    evidence.status = 'passed';
  } catch (error) {
    evidence.error = { type: error?.constructor?.name || 'Error' };
    throw error;
  } finally {
    cleanupTechnicalFixture(daConnection, wfConnection, fixture);
    if (fixture.technicalClone) {
      assert.equal(queryRows(daConnection, `SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion
        WHERE id_estado_radicado=${fixture.stateId}`).length, 0);
      assert.equal(queryRows(wfConnection, `SELECT id_Tarea FROM inicio_tareas_workflow
        WHERE id_Tarea=${fixture.taskId}`).length, 0);
      evidence.fixtureCleanup = { status: 'passed', exactRowsRemoved: true };
    }
    writeEvidence(evidence);
  }
});
