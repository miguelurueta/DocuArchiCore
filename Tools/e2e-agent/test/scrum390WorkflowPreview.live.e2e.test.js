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
const RUN_LIVE = process.env.RUN_SCRUM390_LIVE_E2E === '1';
const USERS = Number(process.env.SCRUM390_LOAD_USERS || 20);
const ITERATIONS = Number(process.env.SCRUM390_LOAD_ITERATIONS || 5);
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-390-workflow-preview-live');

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
  const apiRoot = process.env.SCRUM390_API_REPO
    || path.join(repoRoot, '..', 'DocuArchi.Api');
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
      SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL Workflow real', connection),
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM390_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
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

function safeIdentifier(value) {
  assert.match(value, /^[A-Za-z_][A-Za-z0-9_]*$/, 'nombre de ruta no permitido para metadato dinámico');
  return value;
}

function discoverFixtures(connection, workflowUserId, workflowGroupId) {
  const routeConnectorSeeds = queryRows(connection, `SELECT origen.ID_ACTIVIDAD, conector.id_Ruta,
      COUNT(*) AS ConnectorCount
    FROM grupos_workflow origen
    INNER JOIN actividades_disponibles_envio conector
      ON conector.Listado_Actividades_Workflow_Id_Actividad=origen.ID_ACTIVIDAD
    INNER JOIN listado_actividades_workflow destino
      ON destino.ID_ACTIVIDAD=conector.Id_Actividad_Siguiente
     AND destino.RUTAS_WORKFLOW_ID_RUTA=conector.id_Ruta
    WHERE origen.ID_GRUPO=${workflowGroupId}
    GROUP BY origen.ID_ACTIVIDAD, conector.id_Ruta
    ORDER BY ConnectorCount DESC`);
  const availableTables = queryRows(connection, "SHOW TABLES LIKE 'DAT_ADIC_TAR%'")
    .map((row) => row[0])
    .filter((table) => /^DAT_ADIC_TAR[A-Za-z_][A-Za-z0-9_]*$/i.test(table));
  const byLowerName = new Map(availableTables.map((table) => [table.toLowerCase(), table]));
  const activeRoutes = queryRows(connection, `SELECT DISTINCT rw.NOMBRE_RUTA
    FROM estados_tarea_workflow etw
    INNER JOIN rutas_workflow rw
      ON rw.ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
    WHERE etw.FECHA_SELECCION IS NOT NULL AND etw.FECHA_FIN IS NULL AND etw.ESTADO_TAREA=0`)
    .map((row) => safeIdentifier(row[0]));
  const routeTables = activeRoutes
    .map((route) => byLowerName.get(`dat_adic_tar${route}`.toLowerCase()))
    .filter(Boolean);
  assert.ok(routeTables.length > 0, 'no existen tablas DAT_ADIC_TAR de Workflow');
  const selects = routeTables.map((table) => {
    const routeName = safeIdentifier(table.substring('DAT_ADIC_TAR'.length));
    return `SELECT etw.id_Estado AS StateId,
      etw.Inicio_Tareas_Workflow_id_Tarea AS TaskId,
      etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta AS RouteId,
      rw.NOMBRE_RUTA AS RouteName,
      etw.Id_Actividad AS ActivityId,
      COALESCE(etw.Id_Usuario, 0) AS DirectOwner,
      COALESCE(etw.ID_FLUJO_TRABAJO, 0) AS PersistedFlowId,
      COALESCE(etw.ID_ACTIVIDAD_FLUJO_TRABAJO, 0) AS FlowActivityId,
      COALESCE(etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, 0) AS FlowOwner,
      dat.FLUJO_TRABAJO_WF AS SourceFlowId
    FROM estados_tarea_workflow etw
    INNER JOIN rutas_workflow rw
      ON rw.ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND rw.NOMBRE_RUTA='${routeName}'
    INNER JOIN listado_actividades_workflow law
      ON law.ID_ACTIVIDAD=etw.Id_Actividad
     AND law.RUTAS_WORKFLOW_ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
    INNER JOIN ${table} dat
      ON dat.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea
    WHERE etw.FECHA_SELECCION IS NOT NULL AND etw.FECHA_FIN IS NULL AND etw.ESTADO_TAREA=0`;
  });
  const candidates = queryRows(connection, `SELECT preview_candidates.*,
      CASE WHEN preview_candidates.SourceFlowId > 0 THEN
        (SELECT COUNT(*)
         FROM wf_registro_conectores_actividades_envio_flujo_trabajo conector
         INNER JOIN wf_registro_actividaes_flujos_trabajo destino
           ON destino.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=conector.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO
          AND destino.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=conector.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO
         INNER JOIN listado_actividades_workflow actividad
           ON actividad.ID_ACTIVIDAD=destino.listado_actividades_workflow_id_Actividad
         WHERE conector.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=preview_candidates.SourceFlowId
           AND conector.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=preview_candidates.FlowActivityId
           AND (conector.ID_USUARIO_WORKFLOW_FUENTE IS NULL
             OR conector.ID_USUARIO_WORKFLOW_FUENTE=0
             OR conector.ID_USUARIO_WORKFLOW_FUENTE=${workflowUserId}))
      ELSE
        (SELECT COUNT(*)
         FROM grupos_workflow origen
         INNER JOIN actividades_disponibles_envio conector
           ON conector.Listado_Actividades_Workflow_Id_Actividad=origen.ID_ACTIVIDAD
         INNER JOIN listado_actividades_workflow destino
           ON destino.ID_ACTIVIDAD=conector.Id_Actividad_Siguiente
         WHERE origen.ID_GRUPO=${workflowGroupId}
           AND origen.ID_ACTIVIDAD=preview_candidates.ActivityId
           AND conector.id_Ruta=preview_candidates.RouteId
           AND destino.RUTAS_WORKFLOW_ID_RUTA=preview_candidates.RouteId)
      END AS ConnectorCount
    FROM (${selects.join(' UNION ALL ')}) preview_candidates
    ORDER BY StateId DESC`);

  const routeSeed = routeConnectorSeeds[0] && {
    activityId: Number(routeConnectorSeeds[0][0]), routeId: Number(routeConnectorSeeds[0][1]),
    connectorCount: Number(routeConnectorSeeds[0][2])
  };
  const fixtures = {
    Ruta: null, Flujo: null, denied: null, templates: { Ruta: null, Flujo: null },
    technicalSeeds: { Ruta: null, Flujo: null },
    diagnostics: {
      candidates: candidates.length, routeConnectorSeeds: routeConnectorSeeds.length,
      Ruta: { active: 0, owned: 0, withConnectors: 0, ownedWithConnectors: 0 },
      Flujo: { active: 0, owned: 0, withConnectors: 0, ownedWithConnectors: 0 }
    }
  };
  for (const row of candidates) {
    const fixture = {
      stateId: Number(row[0]), taskId: Number(row[1]), routeId: Number(row[2]),
      routeName: safeIdentifier(row[3]), activityId: Number(row[4]),
      directOwner: Number(row[5]), persistedFlowId: Number(row[6]),
      flowActivityId: Number(row[7]), flowOwner: Number(row[8]), connectorCount: Number(row[10])
    };
    const effectiveOwner = fixture.flowOwner > 0 ? fixture.flowOwner : fixture.directOwner;
    if (!fixtures.denied && effectiveOwner > 0 && effectiveOwner !== workflowUserId) fixtures.denied = fixture;

    fixture.sourceFlowId = Number(row[9] || 0);
    const source = fixture.sourceFlowId > 0 ? 'Flujo' : 'Ruta';
    fixtures.diagnostics[source].active += 1;
    if (effectiveOwner === workflowUserId) fixtures.diagnostics[source].owned += 1;
    if (fixture.connectorCount > 0) fixtures.diagnostics[source].withConnectors += 1;
    if (effectiveOwner === workflowUserId && fixture.connectorCount > 0)
      fixtures.diagnostics[source].ownedWithConnectors += 1;
    if (!fixtures.templates[source]) fixtures.templates[source] = fixture;
    if (!fixtures.technicalSeeds.Flujo && source === 'Flujo' && fixture.connectorCount > 0)
      fixtures.technicalSeeds.Flujo = fixture;
    if (!fixtures.technicalSeeds.Ruta && routeSeed && fixture.routeId === routeSeed.routeId)
      fixtures.technicalSeeds.Ruta = { ...fixture, ...routeSeed, sourceFlowId: 0 };
    if (effectiveOwner === workflowUserId && fixture.connectorCount > 0 && !fixtures[source]) fixtures[source] = fixture;
    if (fixtures.templates.Ruta && fixtures.templates.Flujo && fixtures.denied
      && fixtures.Ruta && fixtures.Flujo) break;
  }
  return fixtures;
}

function cloneColumns(connection, table) {
  return queryRows(connection, `SHOW COLUMNS FROM ${table}`)
    .filter((row) => !String(row[5] || '').toLowerCase().includes('auto_increment'))
    .map((row) => row[0]);
}

function cloneTechnicalFixture(connection, seed, workflowUserId, source) {
  assert.ok(seed, `no existe una plantilla técnica para ${source}`);
  const taskColumns = cloneColumns(connection, 'inicio_tareas_workflow');
  const taskInsert = executeSql(connection, `INSERT INTO inicio_tareas_workflow
    (${taskColumns.map((name) => `\`${name}\``).join(',')})
    SELECT ${taskColumns.map((name) => name.toLowerCase() === 'fecha_ini_workflow' ? 'NOW()' : `src.\`${name}\``).join(',')}
    FROM inicio_tareas_workflow src WHERE src.id_Tarea=${seed.taskId} LIMIT 1`);
  assert.equal(taskInsert.affected, 1, `debe clonar una cabecera técnica ${source}`);
  assert.ok(taskInsert.lastInsertId > 0, `debe obtener id técnico ${source}`);
  let dataTable;
  try {

  const stateOverrides = new Map([
    ['inicio_tareas_workflow_id_tarea', String(taskInsert.lastInsertId)],
    ['id_actividad', String(seed.activityId)], ['id_usuario', String(workflowUserId)],
    ['id_usuario_workflow_flujo_trabajo', source === 'Flujo' ? String(workflowUserId) : '0'],
    ['id_flujo_trabajo', source === 'Flujo' ? String(seed.persistedFlowId) : '0'],
    ['id_actividad_flujo_trabajo', source === 'Flujo' ? String(seed.flowActivityId) : '0'],
    ['fecha_inicio', 'NOW()'], ['fecha_seleccion', 'NOW()'], ['fecha_fin', 'NULL'],
    ['estado_tarea', '0'], ['estado_activida_modulo_rad', '0']
  ]);
  const stateColumns = cloneColumns(connection, 'estados_tarea_workflow');
  const stateInsert = executeSql(connection, `INSERT INTO estados_tarea_workflow
    (${stateColumns.map((name) => `\`${name}\``).join(',')})
    SELECT ${stateColumns.map((name) => stateOverrides.get(name.toLowerCase()) ?? `src.\`${name}\``).join(',')}
    FROM estados_tarea_workflow src WHERE src.id_Estado=${seed.stateId} LIMIT 1`);
  assert.equal(stateInsert.affected, 1, `debe clonar un estado técnico ${source}`);

  dataTable = safeIdentifier(`DAT_ADIC_TAR${seed.routeName}`);
  const dataColumns = cloneColumns(connection, dataTable);
  const dataOverrides = new Map([
    ['inicio_tareas_workflow_id_tarea', String(taskInsert.lastInsertId)],
    ['flujo_trabajo_wf', source === 'Flujo' ? String(seed.sourceFlowId) : '0']
  ]);
  const dataInsert = executeSql(connection, `INSERT INTO ${dataTable}
    (${dataColumns.map((name) => `\`${name}\``).join(',')})
    SELECT ${dataColumns.map((name) => dataOverrides.get(name.toLowerCase()) ?? `src.\`${name}\``).join(',')}
    FROM ${dataTable} src WHERE src.INICIO_TAREAS_WORKFLOW_ID_TAREA=${seed.taskId} LIMIT 1`);
  assert.equal(dataInsert.affected, 1, `debe clonar una fila dinámica ${source}`);
  return { ...seed, taskId: taskInsert.lastInsertId, stateId: stateInsert.lastInsertId,
    directOwner: workflowUserId, flowOwner: source === 'Flujo' ? workflowUserId : 0,
    sourceFlowId: source === 'Flujo' ? seed.sourceFlowId : 0, technicalClone: true, dataTable };
  } catch (error) {
    if (dataTable) executeSql(connection, `DELETE FROM ${dataTable}
      WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskInsert.lastInsertId}`);
    executeSql(connection, `DELETE FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${taskInsert.lastInsertId}`);
    executeSql(connection, `DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${taskInsert.lastInsertId}`);
    throw error;
  }
}

function cleanupTechnicalFixture(connection, fixture) {
  if (!fixture?.technicalClone) return;
  executeSql(connection, `DELETE FROM ${safeIdentifier(fixture.dataTable)}
    WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${Number(fixture.taskId)};
    DELETE FROM estados_tarea_workflow
    WHERE Inicio_Tareas_Workflow_id_Tarea=${Number(fixture.taskId)};
    DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${Number(fixture.taskId)};`);
}

function databaseSnapshot(connection, taskIds) {
  const ids = taskIds.map(Number).filter((value) => value > 0).join(',') || '0';
  const tables = [
    'inicio_tareas_workflow', 'estados_tarea_workflow', 'actividades_disponibles_envio',
    'wf_registro_conectores_actividades_envio_flujo_trabajo'
  ];
  const counts = Object.fromEntries(queryRows(connection, tables
    .map((table) => `SELECT '${table}', COUNT(*) FROM ${table}`).join(' UNION ALL '))
    .map((row) => [row[0], Number(row[1])]));
  const states = ids === '0' ? [] : queryRows(connection, `SELECT id_Estado, Inicio_Tareas_Workflow_id_Tarea,
      COALESCE(DATE_FORMAT(FECHA_FIN, '%Y-%m-%d %H:%i:%s.%f'), ''), ESTADO_TAREA,
      Id_Actividad, COALESCE(ID_FLUJO_TRABAJO, 0), COALESCE(ID_ACTIVIDAD_FLUJO_TRABAJO, 0)
    FROM estados_tarea_workflow
    WHERE Inicio_Tareas_Workflow_id_Tarea IN (${ids})
    ORDER BY id_Estado`);
  return { counts, states };
}

async function requestPreview(client, baseUrl, taskId, token) {
  let response;
  let totalDurationMs = 0;
  for (let attempt = 1; attempt <= 3; attempt += 1) {
    response = await client.request({
      method: 'GET',
      url: joinUrl(baseUrl, `/api/workflow/tareas/${taskId}/transiciones`),
      headers: token ? { Authorization: `Bearer ${token}` } : {}
    });
    totalDurationMs += response.durationMs;
    if (response.statusCode !== 0) return { ...response, durationMs: totalDurationMs, attempts: attempt };
    if (attempt < 3) await new Promise((resolve) => setTimeout(resolve, 250));
  }
  return { ...response, durationMs: totalDurationMs, attempts: 3 };
}

function assertError(response, statusCode, code) {
  assert.equal(response.statusCode, statusCode, JSON.stringify(response.data));
  const errors = first(response.data, ['errors']) || [];
  const actual = errors.map((item) => first(item, ['Code', 'code']));
  assert.ok(actual.includes(code), `se esperaba ${code}; recibidos: ${actual.join(', ')}`);
}

function assertSuccess(response, fixture, source) {
  assert.equal(response.statusCode, 200, JSON.stringify(response.data));
  assert.equal(first(response.data, ['success']), true);
  const data = required('data', first(response.data, ['data']));
  assert.equal(Number(first(data, ['IdTarea', 'idTarea'])), fixture.taskId);
  const tokenVersion = first(data, ['TokenVersion', 'tokenVersion']);
  assert.equal(typeof tokenVersion, 'number', 'tokenVersion debe ser JSON number');
  assert.equal(tokenVersion, fixture.stateId, 'tokenVersion debe ser exactamente el StateId persistido');
  const transitions = required('transiciones', first(data, ['Transiciones', 'transiciones']));
  assert.ok(Array.isArray(transitions));
  for (const transition of transitions) {
    assert.equal(first(transition, ['ConnectorSource', 'connectorSource']), source);
    assert.equal(first(transition, ['Permitida', 'permitida']), true);
    assert.equal('TransitionKind' in transition || 'transitionKind' in transition, false);
    assert.equal('Prioridad' in transition || 'prioridad' in transition, false);
    assert.equal('AnexoObligatorio' in transition || 'anexoObligatorio' in transition, false);
  }
  return { transitions: transitions.length, tokenVersion, stateId: fixture.stateId };
}

function percentile(values, value) {
  const sorted = [...values].sort((a, b) => a - b);
  return sorted[Math.max(0, Math.ceil((value / 100) * sorted.length) - 1)];
}

function writeEvidence(value) {
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(value, null, 2));
}

test('SCRUM-390 E2E live: JWT, API, MySQL, errores, Ruta/Flujo y concurrencia read-only', {
  skip: RUN_LIVE ? false : 'set RUN_SCRUM390_LIVE_E2E=1 para ejecutar contra API y DB reales',
  timeout: 600000
}, async (t) => {
  assert.ok(Number.isInteger(USERS) && USERS > 0 && USERS <= 20, 'usuarios debe estar entre 1 y 20');
  assert.ok(Number.isInteger(ITERATIONS) && ITERATIONS > 0 && ITERATIONS <= 100, 'iteraciones debe estar entre 1 y 100');
  const config = liveConfig();
  let client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const managementUserId = Number(required('claim usuarioid', first(claims, ['usuarioid', 'uid'])));
  const workflowAlias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const connection = connectionString(workflowAlias);
  const identity = queryRows(connection, `SELECT idU_suario, Grupos_Workflow_Id_Grupo,
      Grupos_Workflow_Rutas_Workflow_id_Ruta FROM usuario_workflow
    WHERE Relacion_Gestion=${managementUserId} LIMIT 2`);
  assert.equal(identity.length, 1, 'el usuario autenticado debe resolver una identidad Workflow unívoca');
  const workflowUserId = Number(identity[0][0]);
  const workflowGroupId = Number(identity[0][1]);
  const baselineCounts = databaseSnapshot(connection, []).counts;
  const fixtures = discoverFixtures(connection, workflowUserId, workflowGroupId);
  const technicalFixtures = [];
  t.after(() => {
    for (const fixture of technicalFixtures.splice(0).reverse()) cleanupTechnicalFixture(connection, fixture);
  });
  if (!fixtures.Ruta) {
    fixtures.Ruta = cloneTechnicalFixture(connection, fixtures.technicalSeeds.Ruta, workflowUserId, 'Ruta');
    technicalFixtures.push(fixtures.Ruta);
  }
  if (!fixtures.Flujo) {
    fixtures.Flujo = cloneTechnicalFixture(connection, fixtures.technicalSeeds.Flujo, workflowUserId, 'Flujo');
    technicalFixtures.push(fixtures.Flujo);
  }
  assert.ok(fixtures.Ruta,
    `no existe una tarea Ruta real, activa y con conectores para el usuario autenticado: ${JSON.stringify(fixtures.diagnostics)}`);
  assert.ok(fixtures.Flujo,
    `no existe una tarea Flujo real, activa y con conectores para el usuario autenticado: ${JSON.stringify(fixtures.diagnostics)}`);
  assert.ok(fixtures.denied, 'no se encontró fixture real activo perteneciente a otro usuario');

  const taskIds = [fixtures.Ruta.taskId, fixtures.Flujo.taskId, fixtures.denied.taskId];
  const before = databaseSnapshot(connection, taskIds);
  client = createHttpClient(config);
  const evidence = {
    schemaVersion: 1, issueKey: 'SCRUM-390', executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl, status: 'failed', database: 'mysql-real', transport: 'http-kestrel',
    authenticatedManagementUserId: managementUserId, workflowUserId,
    fixtures: {
      Ruta: { taskId: fixtures.Ruta.taskId, technicalClone: fixtures.Ruta.technicalClone === true },
      Flujo: { taskId: fixtures.Flujo.taskId, technicalClone: fixtures.Flujo.technicalClone === true },
      Denied: { taskId: fixtures.denied.taskId, technicalClone: false }
    },
    scenarios: [], load: { users: USERS, iterationsPerUser: ITERATIONS, requests: USERS * ITERATIONS }
  };
  try {
    const unauthorized = await requestPreview(client, config.baseUrl, fixtures.Ruta.taskId);
    assert.equal(unauthorized.statusCode, 401, unauthorized.error || JSON.stringify(unauthorized.data));
    evidence.scenarios.push({ name: 'sin-token', status: 'passed', http: 401 });

    assertError(await requestPreview(client, config.baseUrl, 0, auth.token), 400, 'WORKFLOW_TASK_ID_INVALID');
    evidence.scenarios.push({ name: 'id-invalido', status: 'passed', http: 400 });

    assertError(await requestPreview(client, config.baseUrl, 9223372036854770000n, auth.token), 404,
      'WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE');
    evidence.scenarios.push({ name: 'inexistente', status: 'passed', http: 404 });

    assertError(await requestPreview(client, config.baseUrl, fixtures.denied.taskId, auth.token), 403,
      'WORKFLOW_TASK_ACCESS_DENIED');
    evidence.scenarios.push({ name: 'otro-propietario', status: 'passed', http: 403 });

    const routeResult = assertSuccess(
      await requestPreview(client, config.baseUrl, fixtures.Ruta.taskId, auth.token), fixtures.Ruta, 'Ruta');
    assert.ok(routeResult.transitions > 0, 'Ruta debe listar al menos una actividad disponible real');
    evidence.scenarios.push({ name: 'preview-ruta', status: 'passed', http: 200, ...routeResult });

    const flowResult = assertSuccess(
      await requestPreview(client, config.baseUrl, fixtures.Flujo.taskId, auth.token), fixtures.Flujo, 'Flujo');
    assert.ok(flowResult.transitions > 0, 'Flujo debe listar al menos una actividad disponible real');
    evidence.scenarios.push({ name: 'preview-flujo', status: 'passed', http: 200, ...flowResult });

    const durations = [];
    const statusCodes = {};
    const workers = Array.from({ length: USERS }, async () => {
      for (let iteration = 0; iteration < ITERATIONS; iteration += 1) {
        const response = await requestPreview(client, config.baseUrl, fixtures.Ruta.taskId, auth.token);
        durations.push(response.durationMs);
        statusCodes[response.statusCode] = (statusCodes[response.statusCode] || 0) + 1;
        assertSuccess(response, fixtures.Ruta, 'Ruta');
      }
    });
    await Promise.all(workers);
    evidence.load = {
      ...evidence.load, successful: statusCodes[200] || 0, failed: USERS * ITERATIONS - (statusCodes[200] || 0),
      statusCodes, minMs: Math.min(...durations), maxMs: Math.max(...durations),
      averageMs: Math.round(durations.reduce((sum, value) => sum + value, 0) / durations.length),
      p50Ms: percentile(durations, 50), p95Ms: percentile(durations, 95), p99Ms: percentile(durations, 99)
    };

    const after = databaseSnapshot(connection, taskIds);
    assert.deepEqual(after, before, 'el preview o su carga concurrente modificaron la base de datos');
    evidence.databaseInvariant = { status: 'passed', comparedTables: Object.keys(before.counts), selectedTasksUnchanged: true };
    for (const fixture of technicalFixtures.splice(0).reverse()) cleanupTechnicalFixture(connection, fixture);
    assert.deepEqual(databaseSnapshot(connection, []).counts, baselineCounts,
      'el cleanup no restauró los conteos originales de la base de datos');
    evidence.fixtureCleanup = { status: 'passed', restoredBaselineCounts: true };
    evidence.status = 'passed';
    writeEvidence(evidence);
  } catch (error) {
    evidence.error = error.message;
    writeEvidence(evidence);
    throw error;
  }
});
