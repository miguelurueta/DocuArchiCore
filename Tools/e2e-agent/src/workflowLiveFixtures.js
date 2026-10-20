// Shared real-HTTP/MySQL fixture helpers extracted from SCRUM-419 for SCRUM-421.
const assert = require('node:assert/strict');
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const repoRoot = path.resolve(__dirname, '..', '..', '..');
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

function connectionString(alias, role = 'workflow') {
  const override = role === 'radicacion'
    ? process.env.SCRUM421_RADICACION_CONNECTION_STRING
    : process.env.SCRUM421_WORKFLOW_CONNECTION_STRING || process.env.SCRUM419_WORKFLOW_CONNECTION_STRING;
  if (override) return override;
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
    ? 'NOW()' : name.toLowerCase() === 'rutas_workflow_id_ruta' ? String(seed.routeId) : `src.\`${name}\``).join(',')}
    FROM inicio_tareas_workflow src WHERE src.id_Tarea=${seed.taskId} LIMIT 1`);
  assert.equal(taskInsert.affected, 1, 'debe clonar una cabecera técnica');
  assert.ok(taskInsert.lastInsertId > 0, 'debe obtener id de tarea técnica');
  const fixture = { ...seed, sourceTaskId: seed.taskId, sourceStateId: seed.stateId,
    taskId: taskInsert.lastInsertId, technicalClone: true };
  try {
    const stateOverrides = new Map([
      ['inicio_tareas_workflow_id_tarea', String(fixture.taskId)],
      ['inicio_tareas_workflow_rutas_workflow_id_ruta', String(seed.routeId)],
      ['id_actividad', String(seed.activityId)],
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
  if(fixture.negativeFlowId!==undefined) {
    assert.equal(fixture.negativeFlowId,-fixture.taskId);
    executeSql(connection,`DELETE FROM wf_flujos_trabajo WHERE ID_WF_FLUJOS_TRABAJO=${fixture.negativeFlowId} AND NOMBRE_FLUJO_TRABAJO='E2E_NEG_${fixture.taskId}'`);
  }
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
  if(fixture.negativeFlowId!==undefined) checks.push(...queryRows(connection,
    `SELECT 'disposable_negative_flow',COUNT(*) FROM wf_flujos_trabajo WHERE ID_WF_FLUJOS_TRABAJO=${Number(fixture.negativeFlowId)}`));
  return checks;
}

function snapshot(connection, taskId) {
  return queryRows(connection, `SELECT *
    FROM estados_tarea_workflow
    WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId}
    ORDER BY id_Estado`);
}

async function request(client, options) {
  const response = await client.request(options);
  assert.notEqual(response.statusCode, 0, response.error || 'fallo de transporte');
  return response;
}


module.exports = { required, first, decodeClaims, connectionString, mysql, queryRows, executeSql,
  safeIdentifier, cloneColumns, discoverRadicadoSeed, cloneRadicadoFixture, tableExists,
  cleanupFixture, residueChecks, snapshot, request };
