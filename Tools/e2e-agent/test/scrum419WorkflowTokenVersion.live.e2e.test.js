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
const runLive = process.env.RUN_SCRUM419_LIVE_E2E === '1';
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-419-workflow-token-version-live');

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
  if (process.env.SCRUM419_WORKFLOW_CONNECTION_STRING) return process.env.SCRUM419_WORKFLOW_CONNECTION_STRING;
  const apiRoot = process.env.SCRUM419_API_REPO || path.join(repoRoot, '..', 'DocuArchi.Api');
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const file = path.join(apiRoot, fileName);
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8')
      .match(new RegExp(`"MySqlConnection_${alias}"\\s*:\\s*"([^"]+)"`));
    if (match?.[1]) return match[1];
  }
  return '';
}

function mysql(connection, script, execute = false) {
  const tool = execute ? 'mysqlExecute.ps1' : 'mysqlQuery.ps1';
  return execFileSync('powershell.exe', [
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(repoRoot, 'Tools/e2e-agent/src', tool)
  ], {
    input: script,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL Workflow real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
}

function queryRows(connection, sql) {
  const output = mysql(connection, sql);
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function executeSql(connection, sql) {
  const output = mysql(connection, sql, true).split('\t');
  return { affected: Number(output[0]), lastInsertId: Number(output[1]) };
}

function safeIdentifier(value) {
  assert.match(value, /^[A-Za-z_][A-Za-z0-9_]*$/, 'identificador dinámico no permitido');
  return value;
}

function cloneColumns(connection, table) {
  return queryRows(connection, `SHOW COLUMNS FROM ${safeIdentifier(table)}`)
    .filter((row) => !String(row[5] || '').toLowerCase().includes('auto_increment'))
    .map((row) => row[0]);
}

function discoverRadicadoSeed(connection, radicado) {
  assert.match(radicado, /^\d{6,30}$/, 'SCRUM419_RADICADO inválido');
  const tables = queryRows(connection, "SHOW TABLES LIKE 'DAT_ADIC_TAR%'")
    .map((row) => row[0])
    .filter((table) => /^DAT_ADIC_TAR[A-Za-z_][A-Za-z0-9_]*$/i.test(table));
  const matches = [];
  for (const table of tables) {
    const rows = queryRows(connection, `SELECT etw.id_Estado,
        etw.Inicio_Tareas_Workflow_id_Tarea, etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,
        rw.NOMBRE_RUTA, etw.Id_Actividad, COALESCE(etw.ID_FLUJO_TRABAJO,0),
        COALESCE(etw.ID_ACTIVIDAD_FLUJO_TRABAJO,0), COALESCE(dat.FLUJO_TRABAJO_WF,0)
      FROM ${safeIdentifier(table)} dat
      INNER JOIN estados_tarea_workflow etw
        ON etw.Inicio_Tareas_Workflow_id_Tarea=dat.INICIO_TAREAS_WORKFLOW_ID_TAREA
      INNER JOIN rutas_workflow rw
        ON rw.ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
      WHERE dat.RADICADO='${radicado}' AND etw.FECHA_FIN IS NULL AND etw.ESTADO_TAREA=0
      ORDER BY etw.id_Estado DESC`);
    for (const row of rows) matches.push({ stateId: Number(row[0]), taskId: Number(row[1]),
      routeId: Number(row[2]), routeName: safeIdentifier(row[3]), activityId: Number(row[4]),
      persistedFlowId: Number(row[5]), flowActivityId: Number(row[6]), sourceFlowId: Number(row[7]),
      dataTable: safeIdentifier(table) });
  }
  assert.equal(matches.length, 1,
    `el radicado debe resolver exactamente una asignación activa; encontradas=${matches.length}`);
  return matches[0];
}

function cloneRadicadoFixture(connection, seed, workflowUserId) {
  const taskColumns = cloneColumns(connection, 'inicio_tareas_workflow');
  const taskInsert = executeSql(connection, `INSERT INTO inicio_tareas_workflow
    (${taskColumns.map((name) => `\`${name}\``).join(',')})
    SELECT ${taskColumns.map((name) => name.toLowerCase() === 'fecha_ini_workflow'
    ? 'NOW()' : `src.\`${name}\``).join(',')}
    FROM inicio_tareas_workflow src WHERE src.id_Tarea=${seed.taskId} LIMIT 1`);
  assert.equal(taskInsert.affected, 1, 'debe clonar una cabecera técnica');
  assert.ok(taskInsert.lastInsertId > 0, 'debe obtener id de tarea técnica');
  const fixture = { ...seed, sourceTaskId: seed.taskId, sourceStateId: seed.stateId,
    taskId: taskInsert.lastInsertId, technicalClone: true };
  try {
    const stateOverrides = new Map([
      ['inicio_tareas_workflow_id_tarea', String(fixture.taskId)],
      ['id_usuario', String(workflowUserId)],
      ['id_usuario_workflow_flujo_trabajo', seed.sourceFlowId > 0 ? String(workflowUserId) : '0'],
      ['fecha_inicio', 'NOW()'], ['fecha_seleccion', 'NOW()'], ['fecha_fin', 'NULL'],
      ['estado_tarea', '0'], ['estado_activida_modulo_rad', '0'],
      ['duracion_seleccion_fin', '0'], ['total_duracion_actividad', '0'],
      ['duracion_inicio_seleccion', '0']
    ]);
    const stateColumns = cloneColumns(connection, 'estados_tarea_workflow');
    const stateInsert = executeSql(connection, `INSERT INTO estados_tarea_workflow
      (${stateColumns.map((name) => `\`${name}\``).join(',')})
      SELECT ${stateColumns.map((name) => stateOverrides.get(name.toLowerCase())
      ?? `src.\`${name}\``).join(',')}
      FROM estados_tarea_workflow src WHERE src.id_Estado=${seed.stateId} LIMIT 1`);
    assert.equal(stateInsert.affected, 1, 'debe clonar un estado técnico');
    fixture.stateId = stateInsert.lastInsertId;

    const dataColumns = cloneColumns(connection, seed.dataTable);
    const dataInsert = executeSql(connection, `INSERT INTO ${seed.dataTable}
      (${dataColumns.map((name) => `\`${name}\``).join(',')})
      SELECT ${dataColumns.map((name) => name.toLowerCase() === 'inicio_tareas_workflow_id_tarea'
      ? String(fixture.taskId) : `src.\`${name}\``).join(',')}
      FROM ${seed.dataTable} src
      WHERE src.INICIO_TAREAS_WORKFLOW_ID_TAREA=${seed.taskId} LIMIT 1`);
    assert.equal(dataInsert.affected, 1, 'debe clonar la fila dinámica del radicado');
    return fixture;
  } catch (error) {
    cleanupFixture(connection, fixture);
    throw error;
  }
}

function tableExists(connection, table) {
  return Number(queryRows(connection, `SELECT COUNT(*) FROM information_schema.tables
    WHERE table_schema=DATABASE() AND table_name='${safeIdentifier(table)}'`)[0][0]) === 1;
}

function cleanupFixture(connection, fixture) {
  if (!fixture?.technicalClone) return;
  if (tableExists(connection, 'workflow_event_outbox')) executeSql(connection,
    `DELETE FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`);
  executeSql(connection, `DELETE FROM workflow_terminaciones_idempotencia
    WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId};
    DELETE FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId};
    DELETE FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId};
    DELETE FROM ${fixture.dataTable} WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.taskId};
    DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${fixture.taskId};`);
}

function residueChecks(connection, fixture) {
  const checks = queryRows(connection, `SELECT 'inicio_tareas_workflow', COUNT(*)
      FROM inicio_tareas_workflow WHERE id_Tarea=${fixture.taskId}
    UNION ALL SELECT 'estados_tarea_workflow', COUNT(*) FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}
    UNION ALL SELECT 'wf_log_workflow', COUNT(*) FROM wf_log_workflow
      WHERE ID_TAREA_WORKFLOW=${fixture.taskId}
    UNION ALL SELECT 'workflow_terminaciones_idempotencia', COUNT(*)
      FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}
    UNION ALL SELECT '${fixture.dataTable}', COUNT(*) FROM ${fixture.dataTable}
      WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.taskId}`);
  if (tableExists(connection, 'workflow_event_outbox')) checks.push(...queryRows(connection,
    `SELECT 'workflow_event_outbox', COUNT(*) FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`));
  return checks;
}

function snapshot(connection, taskId) {
  return queryRows(connection, `SELECT id_Estado, Inicio_Tareas_Workflow_id_Tarea,
      COALESCE(DATE_FORMAT(FECHA_FIN, '%Y-%m-%d %H:%i:%s.%f'), ''), ESTADO_TAREA, Id_Actividad
    FROM estados_tarea_workflow
    WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}
    ORDER BY id_Estado`);
}

function writeEvidence(value) {
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(value, null, 2));
}

async function request(client, options) {
  const response = await client.request(options);
  assert.notEqual(response.statusCode, 0, response.error || 'fallo de transporte');
  return response;
}

test('SCRUM-419 E2E real: GET entrega StateId numérico y POST valida versión vigente/obsoleta', {
  skip: runLive ? false : 'set RUN_SCRUM419_LIVE_E2E=1',
  timeout: 900000
}, async (t) => {
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe = { ...(config.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000) };

  const radicado = String(required('SCRUM419_RADICADO', process.env.SCRUM419_RADICADO));
  assert.equal(process.env.SCRUM419_EMAIL_DISPATCH_DISABLED, '1',
    'la prueba exige confirmar que el despachador de correo está deshabilitado');

  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const workflowAlias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const radicacionAlias = required('claim defaulalias', first(claims, ['defaulalias']));
  const connection = connectionString(workflowAlias);
  const radicacionConnection = connectionString(radicacionAlias);
  const managementUserId = Number(required('claim usuarioid', first(claims, ['usuarioid', 'uid'])));
  const identity = queryRows(connection, `SELECT idU_suario FROM usuario_workflow
    WHERE Relacion_Gestion=${managementUserId} LIMIT 2`);
  assert.equal(identity.length, 1, 'el usuario autenticado debe tener identidad Workflow unívoca');
  const workflowUserId = Number(identity[0][0]);
  const seed = discoverRadicadoSeed(connection, radicado);
  const registry = queryRows(radicacionConnection, `SELECT Nombre_plantilla_radicado
    FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='${radicado}'`);
  assert.equal(registry.length, 1, 'el radicado debe resolver una plantilla única');
  const template = safeIdentifier(registry[0][0]);
  const responsible = queryRows(radicacionConnection,
    `SELECT Destinatario_Externo_id_Dest_Ext FROM ${template} WHERE Consecutivo_Rad='${radicado}'`);
  assert.equal(responsible.length, 1, 'el radicado debe resolver un responsable interno único');
  const internalResponsibleId = Number(responsible[0][0]);
  assert.ok(internalResponsibleId > 0, 'responsable interno inválido');
  const responsibleRelation = queryRows(radicacionConnection, `SELECT Relacion_Workflow
    FROM remit_dest_interno WHERE id_Remit_Dest_Int=${internalResponsibleId}`);
  assert.equal(responsibleRelation.length, 1, 'el responsable debe tener relación Workflow única');
  const destinationWorkflowUserId = Number(responsibleRelation[0][0]);
  assert.ok(destinationWorkflowUserId > 0, 'usuario Workflow destino inválido');
  const destinationIdentity = queryRows(connection, `SELECT Grupos_Workflow_Id_Grupo, ESTADO_USUARIO
    FROM usuario_workflow WHERE idU_suario=${destinationWorkflowUserId}`);
  assert.equal(destinationIdentity.length, 1, 'el usuario Workflow destino debe ser único');
  assert.equal(Number(destinationIdentity[0][1]), 1, 'el usuario Workflow destino debe estar activo');
  const fixture = cloneRadicadoFixture(connection, seed, workflowUserId);
  // The real DA/WF preflight can exceed the server's idle keep-alive window.
  // Renew authentication and transport before exercising the HTTP contract.
  const executionClient = createHttpClient(config);
  const executionAuth = await login(config, executionClient);
  const taskId = fixture.taskId;
  const idempotencyKey = `scrum419-${Date.now()}`;
  let createdStateId = 0;
  const evidence = {
    schemaVersion: 1, issueKey: 'SCRUM-419', executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl, status: 'failed', radicado,
    target: { sourceTaskId: seed.taskId, sourceStateId: seed.stateId,
      technicalTaskId: taskId, technicalStateId: fixture.stateId,
      routeId: seed.routeId, routeName: seed.routeName, activityId: seed.activityId,
      sourceFlowId: seed.sourceFlowId, internalResponsibleId, destinationWorkflowUserId },
    environment: { transport: 'http-kestrel', database: 'mysql-real-controlled-fixture',
      emailDispatch: 'disabled-for-e2e' },
    scenarios: []
  };

  t.after(() => {
    cleanupFixture(connection, fixture);
    const residue = residueChecks(connection, fixture);
    for (const row of residue) assert.equal(Number(row.at(-1)), 0,
      `residuo detectado: ${row.join('=')}`);
    evidence.cleanup = { status: 'passed', checks: residue };
    writeEvidence(evidence);
  });

  try {
    const persisted = queryRows(connection, `SELECT id_Estado FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}
        AND FECHA_SELECCION IS NOT NULL AND FECHA_FIN IS NULL AND ESTADO_TAREA=0`);
    assert.equal(persisted.length, 1, 'el fixture debe tener exactamente un estado activo seleccionado');
    const stateId = Number(persisted[0][0]);
    assert.ok(Number.isSafeInteger(stateId) && stateId > 0, 'StateId real inválido');

    const preview = await request(executionClient, {
      method: 'GET', url: joinUrl(config.baseUrl, `/api/workflow/tareas/${taskId}/transiciones`),
      headers: { Authorization: `Bearer ${executionAuth.token}`, Accept: 'application/json' }
    });
    assert.equal(preview.statusCode, 200, JSON.stringify(preview.data));
    assert.equal(first(preview.data, ['success']), true);
    const previewData = required('preview.data', first(preview.data, ['data']));
    const tokenVersion = required('preview.tokenVersion', first(previewData, ['tokenVersion']));
    assert.equal(typeof tokenVersion, 'number', 'tokenVersion debe ser JSON number');
    assert.equal(tokenVersion, stateId, 'tokenVersion debe coincidir exactamente con id_Estado');
    const transitions = required('preview.transiciones', first(previewData, ['transiciones']));
    const permitted = transitions.filter((item) => first(item, ['permitida']) === true);
    assert.equal(permitted.length, 1,
      `el fixture debe exponer exactamente una transición permitida; encontradas=${permitted.length}`);
    const connectorId = Number(required('preview.transiciones[0].idConector',
      first(permitted[0], ['idConector'])));
    const connectorTarget = seed.sourceFlowId > 0
      ? queryRows(connection, `SELECT destino.listado_actividades_workflow_id_Actividad,
          destino.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO
        FROM wf_registro_conectores_actividades_envio_flujo_trabajo conector
        INNER JOIN wf_registro_actividaes_flujos_trabajo destino
          ON destino.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=conector.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO
         AND destino.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=conector.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO
        WHERE conector.ID_REGISTRO_ACTIVIDAD_ENVIO=${connectorId}`)
      : queryRows(connection, `SELECT Id_Actividad_Siguiente, 0
        FROM actividades_disponibles_envio WHERE id_actividades_disponibles_envio=${connectorId}`);
    assert.equal(connectorTarget.length, 1, 'el conector debe tener un destino persistido único');
    const destinationActivityId = Number(connectorTarget[0][0]);
    const destinationFlowActivityId = Number(connectorTarget[0][1]);
    evidence.target.connectorId = connectorId;
    evidence.target.destinationActivityId = destinationActivityId;
    evidence.target.destinationFlowActivityId = destinationFlowActivityId;
    evidence.scenarios.push({ name: 'preview-contract', http: 200, status: 'passed',
      requestId: first(first(preview.data, ['meta']), ['requestId']), tokenVersion, persistedStateId: stateId,
      response: preview.data });

    const beforeStale = snapshot(connection, taskId);
    const stale = await request(executionClient, {
      method: 'POST', url: joinUrl(config.baseUrl, `/api/workflow/tareas/${taskId}/terminaciones`),
      headers: { Authorization: `Bearer ${executionAuth.token}`, Accept: 'application/json',
        'Content-Type': 'application/json', 'Idempotency-Key': `${idempotencyKey}-stale` },
      data: { tokenVersion: tokenVersion + 1, idConector: connectorId }
    });
    assert.equal(stale.statusCode, 404, JSON.stringify(stale.data));
    assert.equal(first(stale.data, ['success']), false);
    assert.deepEqual(snapshot(connection, taskId), beforeStale, 'la versión obsoleta produjo escritura parcial');
    evidence.scenarios.push({ name: 'obsolete-version', http: stale.statusCode, status: 'passed',
      request: { tokenVersion: tokenVersion + 1, idConector: connectorId }, response: stale.data,
      persistenceUnchanged: true });

    const completed = await request(executionClient, {
      method: 'POST', url: joinUrl(config.baseUrl, `/api/workflow/tareas/${taskId}/terminaciones`),
      headers: { Authorization: `Bearer ${executionAuth.token}`, Accept: 'application/json',
        'Content-Type': 'application/json', 'Idempotency-Key': idempotencyKey },
      data: { tokenVersion, idConector: connectorId }
    });
    assert.equal(completed.statusCode, 200, JSON.stringify(completed.data));
    assert.equal(first(completed.data, ['success']), true);
    const completedData = required('completion.data', first(completed.data, ['data']));
    assert.equal(Number(first(completedData, ['idTareaCerrada'])), taskId);
    createdStateId = Number(first(completedData, ['idEstadoCreado']) || 0);
    assert.ok(createdStateId > 0, 'la terminación debe retornar el estado sucesor');
    const successor = queryRows(connection, `SELECT COALESCE(Id_Usuario,0),
        COALESCE(ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,0), Id_Actividad,
        COALESCE(ID_ACTIVIDAD_FLUJO_TRABAJO,0)
      FROM estados_tarea_workflow WHERE id_Estado=${createdStateId}`);
    assert.equal(successor.length, 1, 'debe existir exactamente un estado sucesor');
    assert.equal(Number(successor[0][0]), destinationWorkflowUserId,
      'el sucesor debe asignarse al responsable interno real');
    assert.equal(Number(successor[0][2]), destinationActivityId,
      'el sucesor debe conservar la actividad destino del conector');
    if (seed.sourceFlowId > 0) {
      assert.equal(Number(successor[0][1]), destinationWorkflowUserId,
        'el flujo debe persistir el responsable interno real');
      assert.equal(Number(successor[0][3]), destinationFlowActivityId,
        'el flujo debe avanzar a la actividad de flujo destino');
    }
    evidence.scenarios.push({ name: 'get-to-post-literal-token', http: 200, status: 'passed',
      request: { tokenVersion, idConector: connectorId }, response: completed.data,
      sameValueWithoutConversion: true,
      persistence: { createdStateId, internalResponsibleId, destinationWorkflowUserId,
        destinationActivityId, destinationFlowActivityId,
        successorWorkflowUserId: Number(successor[0][0]),
        successorFlowWorkflowUserId: Number(successor[0][1]) } });
    evidence.status = 'passed';
  } catch (error) {
    evidence.error = error.message;
    throw error;
  } finally {
    writeEvidence(evidence);
  }
});
