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
const RUN_LIVE = process.env.RUN_SCRUM379_LIVE_E2E === '1';
const PREFLIGHT_ONLY = process.env.RUN_SCRUM379_PREFLIGHT_ONLY === '1';
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-379-conectores-finales-live');

class BlockedError extends Error {
  constructor(message) { super(message); this.name = 'BlockedError'; }
}

function required(name, value) {
  if (value === undefined || value === null || value === '') throw new BlockedError(`Precondición faltante: ${name}`);
  return value;
}

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function decodeClaims(token) {
  const payload = required('payload JWT real', String(token).split('.')[1]);
  return JSON.parse(Buffer.from(payload.replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function connectionString(alias) {
  const apiRoot = path.join(repoRoot, '..', 'DocuArchi.Api');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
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
      SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL Workflow real', connection),
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM379_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL Workflow real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim().split('\t');
  return { affected: Number(output[0]), lastInsertId: Number(output[1]) };
}

function sqlText(value) { return String(value).replace(/'/g, "''"); }
function dbNumber(value) {
  if (value === '' || value === null || value === undefined) return null;
  if (typeof value === 'number') return value;
  const text = String(value).trim();
  if (/^\d+$/.test(text)) return Number(text);
  if (/^\d+(?:\s+\d+)+$/.test(text)) {
    const decoded = text.split(/\s+/).map((part) => String.fromCharCode(Number(part))).join('');
    if (/^\d+$/.test(decoded)) return Number(decoded);
  }
  return Number(text);
}

function discoverFinalFixture(connection, workflowUserId) {
  const requestedTaskId = Number(process.env.E2E_WORKFLOW_TASK_ID || 0);
  const requested = requestedTaskId > 0
    ? ` AND etw.Inicio_Tareas_Workflow_id_Tarea=${requestedTaskId}`
    : '';
  const common = `
      etw.FECHA_SELECCION IS NOT NULL
      AND etw.FECHA_FIN IS NULL
      AND etw.ESTADO_TAREA=0
      AND COALESCE(etw.ESTADO_ACTIVIDA_MODULO_RAD, 0)=0
      AND (SELECT COUNT(*) FROM listado_actividades_workflow f
           WHERE f.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
             AND f.actividad_final=1)=1
      ${requested}`;

  const routeRows = queryRows(connection, `
    SELECT etw.id_Estado, etw.Inicio_Tareas_Workflow_id_Tarea,
           etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, etw.Id_Actividad,
           ade.id_actividades_disponibles_envio, ade.Id_Actividad_Siguiente
    FROM estados_tarea_workflow etw
    INNER JOIN actividades_disponibles_envio ade
      ON ade.id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND ade.Listado_Actividades_Workflow_Id_Actividad=etw.Id_Actividad
    INNER JOIN listado_actividades_workflow final_law
      ON final_law.Id_Actividad=ade.Id_Actividad_Siguiente
     AND final_law.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND final_law.actividad_final=1
    WHERE ${common}
      AND etw.Id_Usuario=${Number(workflowUserId)}
      AND COALESCE(etw.ID_FLUJO_TRABAJO, 0)=0
      AND COALESCE(ade.Estado_soicita_autorizacion, 0)=0
      AND COALESCE(ade.Estado_soicita_autorizacion_firma_digital, 0)=0
      AND COALESCE(ade.Estado_copia_estructura, 0)=0
      AND COALESCE(ade.Estado_asigna_expediente, 0)=0
      AND COALESCE(ade.estado_firma_digital, 0)=0
      AND COALESCE(ade.estado_valida_balanceo, 0)=0
    ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC
    LIMIT 2`);
  if (routeRows.length) return mapFixture(routeRows[0], 'Ruta');

  const flowRows = queryRows(connection, `
    SELECT etw.id_Estado, etw.Inicio_Tareas_Workflow_id_Tarea,
           etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, etw.Id_Actividad,
           fce.ID_REGISTRO_ACTIVIDAD_ENVIO, fce.ID_ACTIVIDAD_DESTINO
    FROM estados_tarea_workflow etw
    INNER JOIN wf_registro_conectores_actividades_envio_flujo_trabajo fce
      ON fce.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=etw.ID_FLUJO_TRABAJO
     AND fce.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=etw.ID_ACTIVIDAD_FLUJO_TRABAJO
     AND fce.ID_ACTIVIDAD_FUENTE=etw.Id_Actividad
     AND (fce.ID_USUARIO_WORKFLOW_FUENTE IS NULL OR fce.ID_USUARIO_WORKFLOW_FUENTE=${Number(workflowUserId)})
    INNER JOIN listado_actividades_workflow final_law
      ON final_law.Id_Actividad=fce.ID_ACTIVIDAD_DESTINO
     AND final_law.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND final_law.actividad_final=1
    WHERE ${common}
      AND etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=${Number(workflowUserId)}
      AND (etw.Id_Usuario IS NULL OR etw.Id_Usuario=${Number(workflowUserId)})
      AND COALESCE(etw.ID_FLUJO_TRABAJO, 0)>0
      AND COALESCE(etw.ID_ACTIVIDAD_FLUJO_TRABAJO, 0)>0
      AND COALESCE(fce.Estado_soicita_autorizacion, 0)=0
      AND COALESCE(fce.Estado_soicita_autorizacion_firma_digital, 0)=0
      AND COALESCE(fce.Estado_copia_estructura, 0)=0
      AND COALESCE(fce.Estado_asigna_expediente, 0)=0
      AND COALESCE(fce.estado_firma_digital, 0)=0
      AND COALESCE(fce.estado_valida_balanceo, 0)=0
      AND COALESCE(fce.Estado_copia_estructura_total, 0)=0
    ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC
    LIMIT 2`);
  if (flowRows.length) return mapFixture(flowRows[0], 'Flujo');

  const templateRows = queryRows(connection, `
    SELECT etw.id_Estado, etw.Inicio_Tareas_Workflow_id_Tarea,
           etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, etw.Id_Actividad,
           ade.id_actividades_disponibles_envio, ade.Id_Actividad_Siguiente
    FROM estados_tarea_workflow etw
    INNER JOIN actividades_disponibles_envio ade
      ON ade.id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND ade.Listado_Actividades_Workflow_Id_Actividad=etw.Id_Actividad
    INNER JOIN listado_actividades_workflow final_law
      ON final_law.Id_Actividad=ade.Id_Actividad_Siguiente
     AND final_law.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND final_law.actividad_final=1
    WHERE etw.FECHA_FIN IS NULL AND etw.ESTADO_TAREA=0
      AND COALESCE(etw.ID_FLUJO_TRABAJO, 0)=0
      AND COALESCE(etw.ESTADO_ACTIVIDA_MODULO_RAD, 0)=0
      AND (SELECT COUNT(*) FROM listado_actividades_workflow f
           WHERE f.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
             AND f.actividad_final=1)=1
      AND COALESCE(ade.Estado_soicita_autorizacion, 0)=0
      AND COALESCE(ade.Estado_soicita_autorizacion_firma_digital, 0)=0
      AND COALESCE(ade.Estado_copia_estructura, 0)=0
      AND COALESCE(ade.Estado_asigna_expediente, 0)=0
      AND COALESCE(ade.estado_firma_digital, 0)=0
      AND COALESCE(ade.estado_valida_balanceo, 0)=0
    ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC LIMIT 1`);
  if (templateRows.length) {
    return { ...mapFixture(templateRows[0], 'Ruta'), requiresTechnicalClone: true,
      templateStateId: Number(templateRows[0][0]), templateTaskId: Number(templateRows[0][1]) };
  }

  throw new BlockedError(requestedTaskId > 0
    ? `La tarea ${requestedTaskId} no está seleccionada por el usuario o su conector no apunta a la actividad final canónica`
    : 'No existe una tarea seleccionada del usuario E2E cuyo conector apunte a la actividad final canónica');
}

function tableColumns(connection, table) {
  assert.match(table, /^[A-Za-z_][A-Za-z0-9_]*$/);
  return queryRows(connection, `SHOW COLUMNS FROM ${table}`).map((row) => row[0]);
}

function cloneTechnicalFixture(connection, template, workflowUserId) {
  const taskColumns = tableColumns(connection, 'inicio_tareas_workflow')
    .filter((name) => name.toLowerCase() !== 'id_tarea');
  const taskSelect = taskColumns.map((name) => name.toLowerCase() === 'fecha_ini_workflow'
    ? 'NOW()' : `src.\`${name}\``);
  const taskInsert = executeSql(connection, `INSERT INTO inicio_tareas_workflow
    (${taskColumns.map((name) => `\`${name}\``).join(',')})
    SELECT ${taskSelect.join(',')} FROM inicio_tareas_workflow src
    WHERE src.id_Tarea=${Number(template.templateTaskId)}`);
  assert.equal(taskInsert.affected, 1, 'debe clonar exactamente una cabecera técnica');
  assert.ok(taskInsert.lastInsertId > 0, 'debe obtener id de tarea técnica');

  const overrides = new Map([
    ['inicio_tareas_workflow_id_tarea', String(taskInsert.lastInsertId)],
    ['id_usuario', String(Number(workflowUserId))],
    ['fecha_inicio', 'NOW()'], ['fecha_seleccion', 'NOW()'], ['fecha_fin', 'NULL'],
    ['estado_tarea', '0'], ['estado_activida_modulo_rad', '0'],
    ['id_flujo_trabajo', '0'], ['id_actividad_flujo_trabajo', '0'],
    ['id_usuario_workflow_flujo_trabajo', '0'], ['duracion_seleccion_fin', '0'],
    ['total_duracion_actividad', '0'], ['duracion_inicio_seleccion', '0']
  ]);
  const stateColumns = tableColumns(connection, 'estados_tarea_workflow')
    .filter((name) => name.toLowerCase() !== 'id_estado');
  const stateSelect = stateColumns.map((name) => overrides.get(name.toLowerCase()) ?? `src.\`${name}\``);
  const stateInsert = executeSql(connection, `INSERT INTO estados_tarea_workflow
    (${stateColumns.map((name) => `\`${name}\``).join(',')})
    SELECT ${stateSelect.join(',')} FROM estados_tarea_workflow src
    WHERE src.id_Estado=${Number(template.templateStateId)}`);
  if (stateInsert.affected !== 1 || stateInsert.lastInsertId <= 0) {
    executeSql(connection, `DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${taskInsert.lastInsertId}`);
    throw new Error('No fue posible crear el estado técnico aislado');
  }
  return { ...template, taskId: taskInsert.lastInsertId, tokenVersion: stateInsert.lastInsertId,
    requiresTechnicalClone: false, technicalClone: true };
}

function cleanupTechnicalFixture(connection, fixture, key) {
  const outboxExists = Number(queryRows(connection, `SELECT COUNT(*) FROM information_schema.tables
    WHERE table_schema=DATABASE() AND table_name='workflow_event_outbox'`)[0][0]);
  if (outboxExists) executeSql(connection, `DELETE FROM workflow_event_outbox WHERE task_id=${fixture.taskId} OR idempotency_key='${sqlText(key)}'`);
  executeSql(connection, `DELETE FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}`);
  executeSql(connection, `DELETE FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}`);
  executeSql(connection, `DELETE FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`);
  executeSql(connection, `DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${fixture.taskId}`);
}

function mapFixture(row, source) {
  return {
    tokenVersion: Number(row[0]), taskId: Number(row[1]), routeId: Number(row[2]),
    sourceActivityId: Number(row[3]), connectorId: Number(row[4]), finalActivityId: Number(row[5]), source
  };
}

function diagnoseFinalFixtures(connection, workflowUserId) {
  const route = queryRows(connection, `
    SELECT
      SUM(CASE WHEN etw.Id_Usuario=${Number(workflowUserId)} AND etw.FECHA_SELECCION IS NOT NULL THEN 1 ELSE 0 END),
      SUM(CASE WHEN etw.Id_Usuario=${Number(workflowUserId)} AND etw.FECHA_SELECCION IS NULL THEN 1 ELSE 0 END),
      COUNT(*)
    FROM estados_tarea_workflow etw
    INNER JOIN actividades_disponibles_envio ade
      ON ade.id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND ade.Listado_Actividades_Workflow_Id_Actividad=etw.Id_Actividad
    INNER JOIN listado_actividades_workflow f
      ON f.Id_Actividad=ade.Id_Actividad_Siguiente
     AND f.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND f.actividad_final=1
    WHERE etw.FECHA_FIN IS NULL AND etw.ESTADO_TAREA=0
      AND COALESCE(etw.ID_FLUJO_TRABAJO, 0)=0
      AND (SELECT COUNT(*) FROM listado_actividades_workflow f2
           WHERE f2.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
             AND f2.actividad_final=1)=1`)[0] || [];
  const flow = queryRows(connection, `
    SELECT
      SUM(CASE WHEN etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=${Number(workflowUserId)} AND etw.FECHA_SELECCION IS NOT NULL THEN 1 ELSE 0 END),
      SUM(CASE WHEN etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=${Number(workflowUserId)} AND etw.FECHA_SELECCION IS NULL THEN 1 ELSE 0 END),
      COUNT(*)
    FROM estados_tarea_workflow etw
    INNER JOIN wf_registro_conectores_actividades_envio_flujo_trabajo fce
      ON fce.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=etw.ID_FLUJO_TRABAJO
     AND fce.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=etw.ID_ACTIVIDAD_FLUJO_TRABAJO
     AND fce.ID_ACTIVIDAD_FUENTE=etw.Id_Actividad
    INNER JOIN listado_actividades_workflow f
      ON f.Id_Actividad=fce.ID_ACTIVIDAD_DESTINO
     AND f.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND f.actividad_final=1
    WHERE etw.FECHA_FIN IS NULL AND etw.ESTADO_TAREA=0
      AND COALESCE(etw.ID_FLUJO_TRABAJO, 0)>0
      AND (SELECT COUNT(*) FROM listado_actividades_workflow f2
           WHERE f2.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
             AND f2.actividad_final=1)=1`)[0] || [];
  return {
    route: { selectedForUser: dbNumber(route[0]) || 0, unselectedForUser: dbNumber(route[1]) || 0, total: dbNumber(route[2]) || 0 },
    flow: { selectedForUser: dbNumber(flow[0]) || 0, unselectedForUser: dbNumber(flow[1]) || 0, total: dbNumber(flow[2]) || 0 }
  };
}

function stateSnapshot(connection, taskId) {
  return queryRows(connection, `
    SELECT id_Estado, Inicio_Tareas_Workflow_id_Tarea, COALESCE(Id_Usuario, ''), Id_Actividad,
           COALESCE(DATE_FORMAT(FECHA_FIN, '%Y-%m-%d %H:%i:%s'), ''), ESTADO_TAREA,
           COALESCE(ID_FLUJO_TRABAJO, 0), COALESCE(ID_ACTIVIDAD_FLUJO_TRABAJO, 0),
           COALESCE(ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, 0)
    FROM estados_tarea_workflow
    WHERE Inicio_Tareas_Workflow_id_Tarea=${Number(taskId)}
    ORDER BY id_Estado`);
}

function taskCount(connection, taskId) {
  return Number(queryRows(connection,
    `SELECT COUNT(*) FROM inicio_tareas_workflow WHERE id_Tarea=${Number(taskId)}`)[0][0]);
}

function idempotencyRows(connection, taskId, workflowUserId, key) {
  return queryRows(connection, `
    SELECT estado, COALESCE(id_tarea_sucesora, ''), COALESCE(id_log_workflow, ''), codigo_resultado
    FROM workflow_terminaciones_idempotencia
    WHERE inicio_tareas_workflow_id_tarea=${Number(taskId)}
      AND id_usuario_workflow=${Number(workflowUserId)}
      AND operacion=2 AND client_request_id='${sqlText(key)}'`);
}

function outboxRows(connection, key) {
  const exists = Number(queryRows(connection, `SELECT COUNT(*) FROM information_schema.tables
    WHERE table_schema=DATABASE() AND table_name='workflow_event_outbox'`)[0][0]);
  if (!exists) return [];
  return queryRows(connection, `SELECT event_name, phase, successor_task_id, state
    FROM workflow_event_outbox WHERE idempotency_key='${sqlText(key)}' ORDER BY outbox_id`);
}

function liveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.auth = { ...config.auth, body: { ...(config.auth?.body || {}),
    IdEmpresa: Number(process.env.E2E_ID_EMPRESA || 2), IdModulo: Number(process.env.E2E_ID_MODULO || 12) } };
  config.probe = { ...(config.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000) };
  return config;
}

function writeEvidence(evidence) {
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(evidence, null, 2));
}

test('SCRUM-379 E2E live: conector final cierra sobre la misma tarea sin crear sucesora', {
  skip: RUN_LIVE ? false : 'set RUN_SCRUM379_LIVE_E2E=1 para ejecutar contra API y DB reales'
}, async (t) => {
  required('E2E_USER', process.env.E2E_USER);
  required('E2E_PASSWORD', process.env.E2E_PASSWORD);
  const config = liveConfig();
  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const workflowAlias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const workflowUserId = Number(required('claim IdUsuarioWorkflow', first(claims, ['IdUsuarioWorkflow'])));
  const connection = connectionString(workflowAlias);
  const evidence = { schemaVersion: 1, issueKey: 'SCRUM-379', executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl, status: 'failed', workflowUserId, scenarios: [] };

  let fixture;
  try {
    fixture = discoverFinalFixture(connection, workflowUserId);
    evidence.fixture = fixture;
  } catch (error) {
    if (error.name !== 'BlockedError') throw error;
    const diagnostics = diagnoseFinalFixtures(connection, workflowUserId);
    evidence.status = 'blocked';
    evidence.scenarios.push({ name: 'fixture-final-canónico', status: 'blocked', error: error.message, diagnostics });
    writeEvidence(evidence);
    console.log(JSON.stringify(evidence, null, 2));
    if (PREFLIGHT_ONLY) return;
    throw error;
  }

  if (PREFLIGHT_ONLY) {
    evidence.status = 'preflight_passed';
    evidence.scenarios.push({ name: 'fixture-final-canónico', status: 'passed',
      mode: fixture.requiresTechnicalClone ? 'technical-clone-required' : 'existing-user-task' });
    writeEvidence(evidence);
    console.log(JSON.stringify(evidence, null, 2));
    return;
  }

  const key = `scrum379-final-${Date.now()}`;
  if (fixture.requiresTechnicalClone) {
    fixture = cloneTechnicalFixture(connection, fixture, workflowUserId);
    evidence.fixture = fixture;
    t.after(() => cleanupTechnicalFixture(connection, fixture, key));
  }
  const before = stateSnapshot(connection, fixture.taskId);
  const beforeTaskCount = taskCount(connection, fixture.taskId);
  const request = () => client.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, `/api/workflow/tareas/${fixture.taskId}/terminaciones`),
    headers: { Authorization: `Bearer ${auth.token}`, Accept: 'application/json',
      'Content-Type': 'application/json', 'Idempotency-Key': key },
    data: { tokenVersion: fixture.tokenVersion, idConector: fixture.connectorId }
  });

  const response = await request();
  assert.equal(response.statusCode, 200, JSON.stringify(response.data));
  assert.equal(first(response.data, ['success']), true, JSON.stringify(response.data));
  const data = first(response.data, ['data']);
  assert.equal(Number(first(data, ['idTareaCerrada'])), fixture.taskId);
  assert.equal(first(data, ['idTareaSucesora']), null, 'Final no debe exponer una tarea sucesora');
  assert.equal(String(first(data, ['tipo'])).toLowerCase(), 'final');
  const createdStateId = Number(first(data, ['idEstadoCreado']));
  assert.ok(createdStateId > 0, 'Final debe exponer el id del estado final creado');

  const after = stateSnapshot(connection, fixture.taskId);
  assert.equal(taskCount(connection, fixture.taskId), beforeTaskCount, 'Final no debe crear otra inicio_tareas_workflow');
  assert.equal(beforeTaskCount, 1, 'la tarea canónica debe existir exactamente una vez');
  assert.equal(after.length, before.length + 1, 'Final debe insertar un estado sobre la misma tarea');
  assert.ok(after.some((row) => Number(row[0]) === fixture.tokenVersion && row[4] !== ''), 'el estado anterior debe cerrarse');
  const finalState = after.find((row) => Number(row[0]) === createdStateId);
  assert.ok(finalState, 'debe persistirse el estado final creado');
  assert.equal(Number(finalState[1]), fixture.taskId);
  assert.equal(finalState[2], '', 'el estado final debe quedar sin usuario asignado');
  assert.equal(Number(finalState[3]), fixture.finalActivityId);
  assert.deepEqual(finalState.slice(6, 9).map(Number), [0, 0, 0], 'el estado final no conserva flujo sucesor');

  const persisted = idempotencyRows(connection, fixture.taskId, workflowUserId, key);
  assert.equal(persisted.length, 1);
  assert.equal(persisted[0][0], 'COMPLETED');
  assert.equal(dbNumber(persisted[0][1]), createdStateId,
    'la columna física histórica id_tarea_sucesora debe contener el id neutral del estado creado');

  const replay = await request();
  assert.equal(replay.statusCode, 200, JSON.stringify(replay.data));
  assert.equal(first(first(replay.data, ['meta']), ['status']), 'replayed');
  assert.deepEqual(first(replay.data, ['data']), data);
  assert.deepEqual(stateSnapshot(connection, fixture.taskId), after, 'el replay no debe escribir otro estado');

  const outbox = outboxRows(connection, key);
  assert.ok(outbox.every((row) => Number(row[1]) === 5), 'todo intent configurado debe usar AfterFinalization');
  assert.ok(outbox.every((row) => Number(row[2]) === createdStateId), 'outbox debe referenciar el estado final creado');

  evidence.status = 'passed';
  evidence.scenarios.push({ name: 'final-real-commit-replay', status: 'passed', http: response.statusCode,
    taskId: fixture.taskId, createdStateId, successorTaskId: null, taskRowsBefore: beforeTaskCount,
    taskRowsAfter: taskCount(connection, fixture.taskId), statesBefore: before.length, statesAfter: after.length,
    idempotencyRows: persisted.length, outboxRows: outbox.length });
  writeEvidence(evidence);
  console.log('SCRUM-379 E2E LIVE\n' + JSON.stringify(evidence, null, 2));
});
