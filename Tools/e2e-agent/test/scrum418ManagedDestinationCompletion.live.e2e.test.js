const assert = require('node:assert/strict');
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

// Reuses the live HTTP/MySQL fixture pattern established by SCRUM-417 and the
// commit/replay assertions established by SCRUM-379.
const repoRoot = path.resolve(__dirname, '..', '..', '..');
const runLive = process.env.RUN_SCRUM418_LIVE_E2E === '1';
const runRealRadicado = process.env.RUN_SCRUM418_REAL_RADICADO_E2E === '1';
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-418-managed-destination-live');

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
  const apiRoot = process.env.SCRUM418_API_REPO
    || path.join(repoRoot, '.tmp', 'opsxj', 'scrum-418', 'DocuArchi.Api');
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
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function assertLegacyClosedSource(sourceAfter) {
  assert.equal(Number(sourceAfter?.[0]?.[0]), 1,
    'debe existir exactamente un estado origen cerrado');
  assert.equal(Number(sourceAfter?.[0]?.[1]), 0,
    'el estado cerrado debe normalizar ESTADO_ACTIVIDA_MODULO_RAD según el histórico legacy');
}

function replaceEvidenceScenario(scenarios, scenario) {
  return [
    ...(Array.isArray(scenarios) ? scenarios : [])
      .filter((current) => current?.name !== scenario.name),
    scenario
  ];
}

test('SCRUM-418 contrato E2E exige marcador legacy normalizado en el estado cerrado', () => {
  assert.doesNotThrow(() => assertLegacyClosedSource([['1', '0']]));
  assert.throws(() => assertLegacyClosedSource([['1', '1']]),
    /ESTADO_ACTIVIDA_MODULO_RAD/);
});

test('SCRUM-418 contrato E2E real no prepara estado ni respuesta mediante DML', () => {
  const source = fs.readFileSync(__filename, 'utf8');
  const marker = "\ntest('SCRUM-418 E2E real destructiva:";
  const markerIndex = source.lastIndexOf(marker);
  assert.ok(markerIndex > 0, 'debe existir la sección E2E de radicado real');
  const realSection = source.slice(markerIndex);
  assert.doesNotMatch(realSection, /executeSql\s*\(/,
    'la prueba de radicado real no puede fabricar precondiciones mediante SQL');
});

test('SCRUM-418 evidencia de recuperación es determinista', () => {
  const scenario = { name: 'real-managed-completion-commit-recovered', status: 'passed' };
  const result = replaceEvidenceScenario([scenario, { name: 'preview', status: 'passed' }], scenario);
  assert.equal(result.filter((current) => current.name === scenario.name).length, 1);
});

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

function tableColumns(connection, table) {
  assert.match(table, /^[A-Za-z_][A-Za-z0-9_]*$/);
  return queryRows(connection, `SHOW COLUMNS FROM \`${table}\``)
    .filter((row) => !String(row[5] || '').toLowerCase().includes('auto_increment'))
    .map((row) => row[0]);
}

function cloneRow(connection, table, idColumn, idValue, overrides = new Map()) {
  assert.match(table, /^[A-Za-z_][A-Za-z0-9_]*$/);
  assert.match(idColumn, /^[A-Za-z_][A-Za-z0-9_]*$/);
  const columns = tableColumns(connection, table);
  const select = columns.map((name) => overrides.get(name.toLowerCase()) ?? `src.\`${name}\``);
  return executeSql(connection, `INSERT INTO \`${table}\`
    (${columns.map((name) => `\`${name}\``).join(',')})
    SELECT ${select.join(',')} FROM \`${table}\` src
    WHERE src.\`${idColumn}\`=${Number(idValue)} LIMIT 1`);
}

function cloneRowByText(connection, table, lookupColumn, lookupValue, overrides = new Map()) {
  assert.match(table, /^[A-Za-z_][A-Za-z0-9_]*$/);
  assert.match(lookupColumn, /^[A-Za-z_][A-Za-z0-9_]*$/);
  const columns = tableColumns(connection, table);
  const select = columns.map((name) => overrides.get(name.toLowerCase()) ?? `src.\`${name}\``);
  const escaped = String(lookupValue).replaceAll("'", "''");
  return executeSql(connection, `INSERT INTO \`${table}\`
    (${columns.map((name) => `\`${name}\``).join(',')})
    SELECT ${select.join(',')} FROM \`${table}\` src
    WHERE src.\`${lookupColumn}\`='${escaped}' LIMIT 1`);
}

function isIdentifier(value) {
  return /^[A-Za-z_][A-Za-z0-9_]*$/.test(String(value || ''));
}

function resolveRealBusinessDestination(daConnection, wfConnection, radicado) {
  const responsible = queryRows(daConnection, `SELECT rr.ID_RESPUESTA_RADICADO,
      rr.ID_REMIT_DEST_INT, rdi.Login_Usuario, rdi.Relacion_Workflow,
      COALESCE(rr.AREA_RESPONSABLE,''), COALESCE(rr.USUARIO_RESPONSABLE,'')
    FROM ra_respuesta_radicado rr
    INNER JOIN remit_dest_interno rdi ON rdi.id_Remit_Dest_Int=rr.ID_REMIT_DEST_INT
    WHERE rr.RADICADO='${radicado}' LIMIT 2`);
  assert.equal(responsible.length, 1, 'la respuesta debe identificar un responsable interno único');
  const [responseId, internalResponsibleId, managementLogin, workflowUserId,
    responseArea, responseUser] = responsible[0];
  assert.equal(Number(internalResponsibleId), 136, 'el responsable de negocio esperado es Carolina');
  assert.equal(String(managementLogin).toLowerCase(), 'carolina.cruz');
  assert.equal(Number(workflowUserId), 139);
  assert.equal(String(responseArea).trim().toUpperCase(), 'SECRETARIA GENERAL');
  assert.match(String(responseUser), /carolina/i);

  const workflow = queryRows(wfConnection, `SELECT u.idU_suario, u.Nombre_Usuario,
      u.Grupos_Workflow_Id_Grupo, g.NOMBRE_GRUPO, g.Rutas_Workflow_id_Ruta,
      g.ID_ACTIVIDAD, a.NOMBRE_ACTIVIDAD
    FROM usuario_workflow u
    INNER JOIN grupos_workflow g ON g.ID_GRUPO=u.Grupos_Workflow_Id_Grupo
    INNER JOIN listado_actividades_workflow a ON a.ID_ACTIVIDAD=g.ID_ACTIVIDAD
    WHERE u.idU_suario=${Number(workflowUserId)} AND u.ESTADO_USUARIO=1 LIMIT 2`);
  assert.equal(workflow.length, 1, 'Carolina debe ser un usuario Workflow activo y único');
  assert.deepEqual(workflow[0].slice(0, 1).map(Number), [139]);
  assert.match(String(workflow[0][1]), /carolina/i);
  assert.equal(Number(workflow[0][2]), 63);
  assert.equal(String(workflow[0][3]).trim().toUpperCase(), 'SECRETARIA GENERAL');
  assert.equal(Number(workflow[0][4]), 9);
  assert.equal(Number(workflow[0][5]), 116);
  assert.equal(String(workflow[0][6]).trim().toUpperCase(), 'SECRETARIA GENERAL');
  return { responseId: Number(responseId), internalResponsibleId: Number(internalResponsibleId),
    managementLogin: String(managementLogin), workflowUserId: Number(workflowUserId),
    groupId: Number(workflow[0][2]), routeId: Number(workflow[0][4]),
    activityId: Number(workflow[0][5]) };
}

async function loginAsDestination(config, client, user) {
  const password = process.env.E2E_SCRUM418_DESTINATION_PASSWORD;
  return login({ ...config, auth: { ...config.auth,
    body: { ...config.auth.body, User: user, Password: required('credencial destino', password) }
  } }, client);
}

async function verifyDestinationInboxWhenCredentialIsAvailable(config, client, expectedDestination, taskId) {
  if (!process.env.E2E_SCRUM418_DESTINATION_PASSWORD) {
    return { status: 'not-executed', rows: null,
      reason: 'E2E_SCRUM418_DESTINATION_PASSWORD no fue suministrada; la asignación operativa se valida en MySQL.' };
  }
  const destinationAuth = await loginAsDestination(config, client, expectedDestination.managementLogin);
  const destinationClaims = decodeClaims(destinationAuth.token);
  assert.equal(Number(first(destinationClaims, ['IdUsuarioWorkflow'])), expectedDestination.workflowUserId);
  const destinationInbox = await queryOperationalInbox(client, config.baseUrl, destinationAuth.token, taskId);
  assert.equal(destinationInbox.response.statusCode, 200, JSON.stringify(destinationInbox.response.data));
  assert.equal(destinationInbox.rows.length, 1,
    'la tarea terminada debe estar visible en la bandeja autenticada de Carolina');
  return { status: 'passed', rows: destinationInbox.rows.length,
    login: expectedDestination.managementLogin };
}

function discoverSeed(daConnection, wfConnection, requestedRadicado, managementUserId, workflowUserId) {
  assert.match(requestedRadicado, /^\d{6,30}$/, 'radicado E2E inválido');
  const responseSeeds = queryRows(daConnection, `SELECT ID_RESPUESTA_RADICADO
    FROM ra_respuesta_radicado ORDER BY ID_RESPUESTA_RADICADO DESC LIMIT 1`);
  assert.equal(responseSeeds.length, 1, 'no existe respuesta utilizable como plantilla técnica');
  const responseSeedId = Number(responseSeeds[0][0]);
  const candidates = queryRows(daConnection, `
    SELECT r.id_estado_radicado, r.consecutivo_radicado, r.system_plantilla_radicado_id_Plantilla,
           p.Nombre_Plantilla_Radicado
    FROM ra_rad_estados_modulo_radicacion r
    INNER JOIN tipo_doc_entrante t
      ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante
     AND t.system_plantilla_radicado_id_plantilla=r.system_plantilla_radicado_id_Plantilla
    INNER JOIN system_plantilla_radicado p
      ON p.id_Plantilla=r.system_plantilla_radicado_id_Plantilla
    WHERE r.consecutivo_radicado='${requestedRadicado}'
      AND t.util_tipo_modulo_envio=2 AND t.requiere_respuesta=1
    ORDER BY r.id_estado_radicado DESC LIMIT 1`);

  for (const row of candidates) {
    const [radicationSeedId, radicado, templateId, templateName] = row;
    if (!isIdentifier(templateName)) continue;
    const relation = queryRows(daConnection, `SELECT Relacion_Workflow FROM remit_dest_interno
      WHERE id_Remit_Dest_Int=${managementUserId} LIMIT 2`);
    if (relation.length !== 1 || Number(relation[0][0]) <= 0) continue;
    const destinationWorkflowUserId = Number(relation[0][0]);
    assert.equal(destinationWorkflowUserId, workflowUserId,
      'la relación Gestión-Workflow del actor debe coincidir con el claim autenticado');
    const destination = queryRows(wfConnection, `SELECT u.idU_suario, u.Grupos_Workflow_Id_Grupo,
        g.Rutas_Workflow_id_Ruta, g.ID_ACTIVIDAD, r.Nombre_Ruta
      FROM usuario_workflow u
      INNER JOIN grupos_workflow g ON g.ID_GRUPO=u.Grupos_Workflow_Id_Grupo
      INNER JOIN rutas_workflow r ON r.id_Ruta=g.Rutas_Workflow_id_Ruta
      INNER JOIN listado_actividades_workflow a ON a.ID_ACTIVIDAD=g.ID_ACTIVIDAD
      WHERE u.idU_suario=${destinationWorkflowUserId} AND u.ESTADO_USUARIO=1 LIMIT 2`);
    if (destination.length !== 1 || Number(destination[0][1]) <= 0 || !isIdentifier(destination[0][4])) continue;
    const destinationGroupId = Number(destination[0][1]);
    const routeId = Number(destination[0][2]);
    const destinationActivityId = Number(destination[0][3]);
    const routeName = String(destination[0][4]);
    const operationalTable = `dat_adic_tar${routeName}`;
    if (!tableExists(wfConnection, operationalTable)) continue;
    const states = queryRows(wfConnection, `SELECT etw.id_Estado, etw.Inicio_Tareas_Workflow_id_Tarea,
          etw.Id_Actividad
        FROM estados_tarea_workflow etw
        INNER JOIN inicio_tareas_workflow itw
          ON itw.id_Tarea=etw.Inicio_Tareas_Workflow_id_Tarea
         AND itw.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
        INNER JOIN \`${operationalTable}\` DAT
          ON DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea
        WHERE etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta=${routeId}
          AND etw.Id_Actividad>0 AND etw.Id_Actividad<>${destinationActivityId}
        ORDER BY etw.id_Estado DESC LIMIT 1`);
    if (states.length !== 1) continue;
    return {
      radicationSeedId: Number(radicationSeedId), radicado: String(radicado),
      templateId: Number(templateId), templateName: String(templateName),
      responseSeedId, workflowStateSeedId: Number(states[0][0]),
      workflowTaskSeedId: Number(states[0][1]), sourceActivityId: Number(states[0][2]),
      routeId, routeName, operationalTable, destinationActivityId,
      internalResponsibleId: managementUserId, destinationWorkflowUserId, destinationGroupId
    };
  }
  throw new Error(`El radicado ${requestedRadicado} no tiene una asignación compatible con destino gestionado`);
}

function createFixture(daConnection, wfConnection, seed, radicationUserId, workflowUserId) {
  const technicalRadicado = `${seed.radicado}${Date.now().toString().slice(-6)}`;
  const fixture = { ...seed, technicalRadicado, taskId: 0, workflowStateId: 0,
    radicationStateId: 0, responseId: 0, templateRowCreated: false, operationalRowCreated: false };
  try {
    const header = cloneRow(wfConnection, 'inicio_tareas_workflow', 'id_Tarea', seed.workflowTaskSeedId,
      new Map([['fecha_ini_workflow', 'NOW()']]));
    assert.equal(header.affected, 1);
    fixture.taskId = header.lastInsertId;

    const operational = cloneRowByText(wfConnection, seed.operationalTable,
      'INICIO_TAREAS_WORKFLOW_ID_TAREA', seed.workflowTaskSeedId,
      new Map([
        ['inicio_tareas_workflow_id_tarea', String(fixture.taskId)],
        ['radicado', `'${technicalRadicado}'`], ['estado_modulo_radicado', '1']
      ]));
    assert.equal(operational.affected, 1, 'debe existir la fila operativa de la bandeja Workflow');
    fixture.operationalRowCreated = true;

    const state = cloneRow(wfConnection, 'estados_tarea_workflow', 'id_Estado', seed.workflowStateSeedId,
      new Map([
        ['inicio_tareas_workflow_id_tarea', String(fixture.taskId)],
        ['id_usuario', String(workflowUserId)], ['id_usuario_workflow_flujo_trabajo', '0'],
        ['id_flujo_trabajo', '0'], ['id_actividad_flujo_trabajo', '0'],
        ['fecha_inicio', 'NOW()'], ['fecha_seleccion', 'NOW()'], ['fecha_fin', 'NULL'],
        ['estado_tarea', '0'], ['estado_activida_modulo_rad', '0'],
        ['estado_recuperacion_flujo_trabajo', '0']
      ]));
    assert.equal(state.affected, 1);
    fixture.workflowStateId = state.lastInsertId;

    const radication = cloneRow(daConnection, 'ra_rad_estados_modulo_radicacion',
      'id_estado_radicado', seed.radicationSeedId,
      new Map([
        ['id_tarea_workflow', String(fixture.taskId)],
        ['id_usuario_radicado', String(radicationUserId)], ['estado', '0'],
        ['consecutivo_radicado', `'${technicalRadicado}'`]
      ]));
    assert.equal(radication.affected, 1);
    fixture.radicationStateId = radication.lastInsertId;

    const templateRow = cloneRowByText(daConnection, seed.templateName, 'Consecutivo_Rad', seed.radicado,
      new Map([
        ['consecutivo_rad', `'${technicalRadicado}'`],
        ['destinatario_externo_id_dest_ext', String(seed.internalResponsibleId)]
      ]));
    assert.equal(templateRow.affected, 1, 'debe existir la fila técnica de plantilla del radicado');
    fixture.templateRowCreated = true;

    const response = cloneRow(daConnection, 'ra_respuesta_radicado',
      'ID_RESPUESTA_RADICADO', seed.responseSeedId,
      new Map([
        ['id_tarea_wf', String(fixture.taskId)],
        ['radicado', `'${technicalRadicado}'`],
        ['id_remit_dest_int', String(seed.internalResponsibleId)],
        ['fecha_respueta', 'NOW()'],
        ['radicado_respuesta', `'E2E-SCRUM418-${fixture.taskId}'`],
        ['estado_respuesta', '2'],
        ['id_tipo_doc_respuesta', '0'],
        ['id_solicitudes_aprobacion_resp', '0'],
        ['fecha_registro_aprobacion', 'NOW()'],
        ['medio_envio', "'ELECTRONICO'"]
      ]));
    assert.equal(response.affected, 1);
    fixture.responseId = response.lastInsertId;
    return fixture;
  } catch (error) {
    cleanupFixture(daConnection, wfConnection, fixture, '');
    throw error;
  }
}

function tableExists(connection, table) {
  return Number(queryRows(connection, `SELECT COUNT(*) FROM information_schema.tables
    WHERE table_schema=DATABASE() AND table_name='${table}'`)[0][0]) === 1;
}

function cleanupFixture(daConnection, wfConnection, fixture, idempotencyKey) {
  if (fixture.taskId > 0) {
    if (tableExists(wfConnection, 'workflow_event_outbox')) {
      executeSql(wfConnection, `DELETE FROM workflow_event_outbox WHERE task_id=${fixture.taskId}`);
    }
    executeSql(wfConnection, `DELETE FROM workflow_terminaciones_idempotencia
      WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}`);
    executeSql(wfConnection, `DELETE FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${fixture.taskId}`);
  }
  if (fixture.responseId > 0) executeSql(daConnection,
    `DELETE FROM ra_respuesta_radicado WHERE ID_RESPUESTA_RADICADO=${fixture.responseId}`);
  if (fixture.templateRowCreated && isIdentifier(fixture.templateName)) executeSql(daConnection,
    `DELETE FROM \`${fixture.templateName}\` WHERE Consecutivo_Rad='${fixture.technicalRadicado}'`);
  if (fixture.radicationStateId > 0) executeSql(daConnection,
    `DELETE FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${fixture.radicationStateId}`);
  if (fixture.taskId > 0) {
    if (fixture.operationalRowCreated && isIdentifier(fixture.operationalTable)) executeSql(wfConnection,
      `DELETE FROM \`${fixture.operationalTable}\` WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.taskId}`);
    executeSql(wfConnection, `DELETE FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`);
    executeSql(wfConnection, `DELETE FROM inicio_tareas_workflow WHERE id_Tarea=${fixture.taskId}`);
  }
}

function gitSha(directory) {
  try {
    return execFileSync('git', ['-C', directory, 'rev-parse', 'HEAD'], { encoding: 'utf8' }).trim();
  } catch { return 'unavailable'; }
}

function implementationShas() {
  const base = path.join(repoRoot, '.tmp', 'opsxj', 'scrum-418');
  return {
    DocuArchiCore: gitSha(repoRoot),
    'MiApp.Models': gitSha(path.join(base, 'MiApp.Models')),
    'MiApp.DTOs': gitSha(path.join(base, 'MiApp.DTOs')),
    'MiApp.Repository': gitSha(path.join(base, 'MiApp.Repository')),
    'MiApp.Services': gitSha(path.join(base, 'MiApp.Services')),
    'DocuArchi.Api': gitSha(path.join(base, 'DocuArchi.Api'))
  };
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

async function queryOperationalInbox(client, baseUrl, token, taskId) {
  const response = await requestWithRetry(client, {
    method: 'POST',
    url: joinUrl(baseUrl, '/api/workflowInboxgestion/inboxgestion'),
    headers: { Authorization: `Bearer ${token}`, Accept: 'application/json',
      'Content-Type': 'application/json' },
    data: {
      columnMode: 2, estadoTramite: '', searchType: 1, search: '',
      sortField: 'id_tarea', sortDir: 'ASC', page: 1, pageSize: 10,
      structuredFilters: [{ field: 'id_tarea', operator: 'eq', value: taskId }]
    }
  });
  const data = first(response.data, ['data']);
  const rows = first(data, ['rows']);
  return { response, rows: Array.isArray(rows) ? rows : [] };
}

test('SCRUM-418 E2E real: preview y terminación gestionada atómica con replay', {
  skip: runLive ? false : 'set RUN_SCRUM418_LIVE_E2E=1',
  timeout: 900000
}, async () => {
  // config.local.json contains optional auth profiles. Reuse the primary live
  // identity for those placeholders, as SCRUM-417 does, before loading it.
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
  const workflowUserId = Number(required('claim IdUsuarioWorkflow', first(claims, ['IdUsuarioWorkflow'])));
  const daAlias = required('claim defaulalias', first(claims, ['defaulalias']));
  const wfAlias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const daConnection = connectionString(daAlias);
  const wfConnection = connectionString(wfAlias);
  const requestedRadicado = required('E2E_SCRUM418_RADICADO', process.env.E2E_SCRUM418_RADICADO);
  const radicators = queryRows(daConnection, `SELECT Relacion_Id_Usuario_Radicacion
    FROM remit_dest_interno WHERE id_Remit_Dest_Int=${managementUserId} LIMIT 2`);
  assert.equal(radicators.length, 1, 'la identidad Gestión-Radicación debe ser única');
  const seed = discoverSeed(daConnection, wfConnection, requestedRadicado, managementUserId, workflowUserId);
  const fixture = createFixture(daConnection, wfConnection, seed, Number(radicators[0][0]), workflowUserId);
  const idempotencyKey = `scrum418-managed-${Date.now()}`;
  const evidence = {
    schemaVersion: 1,
    issueKey: 'SCRUM-418',
    runId: idempotencyKey,
    executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl,
    status: 'failed',
    environment: { transport: 'http-kestrel', database: 'mysql-real-technical-fixture' },
    implementationShas: implementationShas(),
    fixture: {
      sourceRadicado: requestedRadicado,
      technicalRadicado: fixture.technicalRadicado,
      radicationStateId: fixture.radicationStateId, taskId: fixture.taskId,
      workflowStateId: fixture.workflowStateId, responseId: fixture.responseId,
      routeId: fixture.routeId, routeName: fixture.routeName,
      operationalTable: fixture.operationalTable,
      sourceActivityId: fixture.sourceActivityId,
      expectedDestinationWorkflowUserId: fixture.destinationWorkflowUserId,
      expectedDestinationGroupId: fixture.destinationGroupId,
      expectedDestinationActivityId: fixture.destinationActivityId
    },
    scenarios: []
  };

  try {
    const unauthorized = await requestWithRetry(client, { method: 'GET',
      url: joinUrl(config.baseUrl, `/api/radicacion/estados/${fixture.radicationStateId}/politica-terminacion`) });
    assert.equal(unauthorized.statusCode, 401, unauthorized.error);
    evidence.scenarios.push({ name: 'policy-without-token', status: 'passed', http: 401 });

    const policyResponse = await requestWithRetry(client, { method: 'GET',
      url: joinUrl(config.baseUrl, `/api/radicacion/estados/${fixture.radicationStateId}/politica-terminacion`),
      headers: { Authorization: `Bearer ${auth.token}` } });
    assert.equal(policyResponse.statusCode, 200, JSON.stringify(policyResponse.data));
    assert.equal(first(policyResponse.data, ['success']), true);
    const policy = required('policy data', first(policyResponse.data, ['data']));
    assert.equal(first(policy, ['mode']), 'WorkflowManagedDestination');
    const workflow = required('workflow', first(policy, ['workflow']));
    const preview = required('managedDestinationPreview', first(workflow, ['managedDestinationPreview']));
    const nextAction = required('nextAction', first(policy, ['nextAction']));
    const tokenVersion = Number(required('tokenVersion', first(workflow, ['tokenVersion'])));
    const policyVersion = required('policyVersion', first(policy, ['policyVersion']));
    const previewToken = required('previewToken', first(preview, ['previewToken']));
    assert.equal(tokenVersion, fixture.workflowStateId);
    assert.equal(first(nextAction, ['operation']), 'CompleteWorkflowTask');
    assert.equal(first(nextAction, ['commandUri']), `/api/workflow/tareas/${fixture.taskId}/terminaciones`);
    evidence.scenarios.push({ name: 'managed-preview-real', status: 'passed', http: 200,
      mode: first(policy, ['mode']), taskId: fixture.taskId, tokenVersion,
      destinationLabelPresent: Boolean(first(preview, ['destinationLabel'])),
      opaqueTokenPresent: true, policyRequestId: first(first(policyResponse.data, ['meta']), ['requestId']) });

    const inboxBefore = await queryOperationalInbox(client, config.baseUrl, auth.token, fixture.taskId);
    assert.equal(inboxBefore.response.statusCode, 200, JSON.stringify(inboxBefore.response.data));
    assert.equal(first(inboxBefore.response.data, ['success']), true);
    assert.equal(inboxBefore.rows.length, 0,
      'la tarea no debe estar en la bandeja destino antes de crear la asignación sucesora');

    const before = {
      radicationState: Number(queryRows(daConnection, `SELECT estado FROM ra_rad_estados_modulo_radicacion
        WHERE id_estado_radicado=${fixture.radicationStateId}`)[0][0]),
      workflowStates: queryRows(wfConnection, `SELECT id_Estado, COALESCE(FECHA_FIN, ''), ESTADO_TAREA
        FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`).length
    };
    const request = () => requestWithRetry(client, { method: 'POST',
      url: joinUrl(config.baseUrl, `/api/workflow/tareas/${fixture.taskId}/terminaciones`),
      headers: { Authorization: `Bearer ${auth.token}`, Accept: 'application/json',
        'Content-Type': 'application/json', 'Idempotency-Key': idempotencyKey },
      data: { tokenVersion, policyVersion, managedDestinationPreviewToken: previewToken } });

    const completed = await request();
    assert.equal(completed.statusCode, 200, JSON.stringify(completed.data));
    assert.equal(first(completed.data, ['success']), true);
    const result = required('completion data', first(completed.data, ['data']));
    const createdStateId = Number(required('idEstadoCreado', first(result, ['idEstadoCreado'])));
    const auditId = Number(required('idAuditoria', first(result, ['idAuditoria'])));
    assert.equal(Number(first(result, ['idTareaCerrada'])), fixture.taskId);
    assert.equal(Number(first(result, ['idTareaSucesora'])), createdStateId);
    assert.equal(first(result, ['radicacionActualizada']), true);
    assert.equal(String(first(result, ['tipo'])).toLowerCase(), 'normal');

    const closed = queryRows(wfConnection, `SELECT COUNT(*) FROM estados_tarea_workflow
      WHERE id_Estado=${fixture.workflowStateId} AND FECHA_FIN IS NOT NULL AND ESTADO_TAREA=0`);
    const successor = queryRows(wfConnection, `SELECT Id_Usuario, Id_Actividad,
        Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, ESTADO_TAREA, COALESCE(FECHA_FIN, '')
      FROM estados_tarea_workflow WHERE id_Estado=${createdStateId}`);
    const radicationState = Number(queryRows(daConnection, `SELECT estado FROM ra_rad_estados_modulo_radicacion
      WHERE id_estado_radicado=${fixture.radicationStateId}`)[0][0]);
    const audit = queryRows(wfConnection, `SELECT datos_operacion, descripcion_opcion FROM wf_log_workflow
      WHERE id_log_workflow=${auditId} AND ID_TAREA_WORKFLOW=${fixture.taskId}`);
    const idempotency = queryRows(wfConnection, `SELECT estado, id_tarea_sucesora, id_log_workflow
      FROM workflow_terminaciones_idempotencia
      WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}
        AND client_request_id='${idempotencyKey}'`);
    assert.equal(Number(closed[0][0]), 1);
    assert.equal(successor.length, 1);
    assert.deepEqual(successor[0].slice(0, 3).map(Number), [fixture.destinationWorkflowUserId,
      fixture.destinationActivityId, fixture.routeId]);
    assert.equal(Number(successor[0][3]), 0);
    assert.equal(successor[0][4] ?? '', '');
    assert.equal(radicationState, 2);
    assert.equal(audit.length, 1);
    assert.match(audit[0][0], /origen=managed_destination/);
    assert.match(audit[0][0], /conector=null/);
    assert.equal(audit[0][1], 'TERMINACION DESTINO GESTIONADO');
    assert.equal(idempotency.length, 1);
    assert.equal(idempotency[0][0], 'COMPLETED');
    assert.equal(Number(idempotency[0][1]), createdStateId);
    assert.equal(Number(idempotency[0][2]), auditId);

    const inboxAfter = await queryOperationalInbox(client, config.baseUrl, auth.token, fixture.taskId);
    assert.equal(inboxAfter.response.statusCode, 200, JSON.stringify(inboxAfter.response.data));
    assert.equal(first(inboxAfter.response.data, ['success']), true);
    assert.equal(inboxAfter.rows.length, 1,
      'la asignación sucesora debe aparecer una sola vez en la bandeja operativa del destinatario');
    const inboxValues = required('inbox row values', first(inboxAfter.rows[0], ['values', 'cells']));
    assert.equal(Number(first(inboxValues, ['id_tarea'])), fixture.taskId);

    const replay = await request();
    assert.equal(replay.statusCode, 200, JSON.stringify(replay.data));
    assert.equal(first(first(replay.data, ['meta']), ['status']), 'replayed');
    assert.deepEqual(first(replay.data, ['data']), result);
    assert.equal(queryRows(wfConnection, `SELECT id_Estado FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`).length, before.workflowStates + 1);

    evidence.status = 'passed';
    evidence.scenarios.push({ name: 'managed-completion-real-atomic', status: 'passed', http: 200,
      completionRequestId: first(first(completed.data, ['meta']), ['requestId']),
      sourceStateClosed: true, createdStateId, radicationStateBefore: before.radicationState,
      radicationStateAfter: radicationState, destinationMatchesTrustedPersistence: true,
      auditId, auditSource: 'managed_destination', connectorId: null,
      idempotencyRows: idempotency.length });
    evidence.scenarios.push({ name: 'managed-assignment-operational-inbox', status: 'passed', http: 200,
      endpoint: '/api/workflowInboxgestion/inboxgestion', authenticatedWorkflowUserId: workflowUserId,
      taskId: fixture.taskId, successorStateId: createdStateId,
      rowsBeforeCompletion: inboxBefore.rows.length, rowsAfterCompletion: inboxAfter.rows.length,
      destinationUserId: Number(successor[0][0]), destinationActivityId: Number(successor[0][1]),
      destinationRouteId: Number(successor[0][2]), inboxRequestId:
        first(first(inboxAfter.response.data, ['meta']), ['requestId']) });
    evidence.scenarios.push({ name: 'committed-replay', status: 'passed', http: 200,
      metaStatus: 'replayed', additionalWorkflowStates: 0 });
  } catch (error) {
    evidence.error = { type: error?.constructor?.name || 'Error', message: String(error?.message || error).slice(0, 500) };
    throw error;
  } finally {
    cleanupFixture(daConnection, wfConnection, fixture, idempotencyKey);
    const residue = {
      radication: queryRows(daConnection, `SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion
        WHERE id_estado_radicado=${fixture.radicationStateId}`).length,
      response: queryRows(daConnection, `SELECT ID_RESPUESTA_RADICADO FROM ra_respuesta_radicado
        WHERE ID_RESPUESTA_RADICADO=${fixture.responseId}`).length,
      templateRow: queryRows(daConnection, `SELECT Consecutivo_Rad FROM \`${fixture.templateName}\`
        WHERE Consecutivo_Rad='${fixture.technicalRadicado}'`).length,
      operationalRow: queryRows(wfConnection, `SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA
        FROM \`${fixture.operationalTable}\` WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${fixture.taskId}`).length,
      workflowStates: queryRows(wfConnection, `SELECT id_Estado FROM estados_tarea_workflow
        WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId}`).length,
      workflowTask: queryRows(wfConnection, `SELECT id_Tarea FROM inicio_tareas_workflow
        WHERE id_Tarea=${fixture.taskId}`).length,
      audit: queryRows(wfConnection, `SELECT id_log_workflow FROM wf_log_workflow
        WHERE ID_TAREA_WORKFLOW=${fixture.taskId}`).length,
      idempotency: queryRows(wfConnection, `SELECT id_terminacion_idempotencia
        FROM workflow_terminaciones_idempotencia
        WHERE inicio_tareas_workflow_id_tarea=${fixture.taskId}`).length
    };
    assert.deepEqual(residue, { radication: 0, response: 0, templateRow: 0, operationalRow: 0, workflowStates: 0,
      workflowTask: 0, audit: 0, idempotency: 0 });
    evidence.fixtureCleanup = { status: 'passed', residue };
    writeEvidence(evidence);
  }
});

test('SCRUM-418 E2E real destructiva: asigna y termina el radicado de prueba indicado', {
  skip: runRealRadicado ? false : 'set RUN_SCRUM418_REAL_RADICADO_E2E=1',
  timeout: 900000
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
  const workflowUserId = Number(required('claim IdUsuarioWorkflow', first(claims, ['IdUsuarioWorkflow'])));
  const daAlias = required('claim defaulalias', first(claims, ['defaulalias']));
  const wfAlias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const daConnection = connectionString(daAlias);
  const wfConnection = connectionString(wfAlias);
  const radicado = String(required('E2E_SCRUM418_RADICADO', process.env.E2E_SCRUM418_RADICADO));
  assert.match(radicado, /^\d{6,30}$/);
  const expectedDestination = resolveRealBusinessDestination(daConnection, wfConnection, radicado);

  const radicationRows = queryRows(daConnection, `SELECT r.id_estado_radicado, r.id_tarea_workflow,
      r.estado, r.id_usuario_radicado, r.system_plantilla_radicado_id_Plantilla,
      p.Nombre_Plantilla_Radicado
    FROM ra_rad_estados_modulo_radicacion r
    INNER JOIN system_plantilla_radicado p
      ON p.id_Plantilla=r.system_plantilla_radicado_id_Plantilla
    WHERE r.consecutivo_radicado='${radicado}' LIMIT 2`);
  assert.equal(radicationRows.length, 1, 'el radicado real debe tener un único estado de Radicación');
  const radicationStateId = Number(radicationRows[0][0]);
  const taskId = Number(radicationRows[0][1]);
  const currentRadicationState = Number(radicationRows[0][2]);
  assert.ok(taskId > 0);
  const templateName = String(radicationRows[0][5]);
  assert.ok(isIdentifier(templateName));

  if (currentRadicationState === 2) {
    const previousEvidencePath = path.join(reportDir, 'summary.json');
    const previousEvidence = fs.existsSync(previousEvidencePath)
      ? JSON.parse(fs.readFileSync(previousEvidencePath, 'utf8'))
      : null;
    const idempotencyKey = `scrum418-real-${radicado}-v1`;
    const idempotency = queryRows(wfConnection, `SELECT estado, id_tarea_sucesora, id_log_workflow
      FROM workflow_terminaciones_idempotencia
      WHERE inicio_tareas_workflow_id_tarea=${taskId}
        AND client_request_id='${idempotencyKey}' LIMIT 2`);
    assert.equal(idempotency.length, 1, 'debe existir una única terminación idempotente comprometida');
    assert.equal(idempotency[0][0], 'COMPLETED');
    const successorStateId = Number(idempotency[0][1]);
    const auditId = Number(idempotency[0][2]);
    const successor = queryRows(wfConnection, `SELECT Id_Usuario, Id_Actividad,
        Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, ESTADO_ACTIVIDA_MODULO_RAD,
        COALESCE(DATE_FORMAT(Fecha_Seleccion,'%Y-%m-%d %H:%i:%s'),''),
        COALESCE(DATE_FORMAT(Fecha_Fin,'%Y-%m-%d %H:%i:%s'),'')
      FROM estados_tarea_workflow WHERE id_Estado=${successorStateId}`);
    assert.equal(successor.length, 1);
    const destinationWorkflowUserId = Number(successor[0][0]);
    const destinationActivityId = Number(successor[0][1]);
    const routeId = Number(successor[0][2]);
    assert.equal(destinationWorkflowUserId, expectedDestination.workflowUserId);
    assert.equal(destinationActivityId, expectedDestination.activityId);
    assert.equal(routeId, expectedDestination.routeId);
    assert.equal(Number(successor[0][3]), 0);
    assert.equal(successor[0][4] ?? '', '');
    assert.equal(successor[0][5] ?? '', '');
    const source = queryRows(wfConnection, `SELECT id_Estado, Id_Usuario, Id_Actividad,
        ESTADO_ACTIVIDA_MODULO_RAD, COALESCE(DATE_FORMAT(Fecha_Seleccion,'%Y-%m-%d %H:%i:%s'),''),
        COALESCE(DATE_FORMAT(Fecha_Fin,'%Y-%m-%d %H:%i:%s'),'')
      FROM estados_tarea_workflow
      WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId} AND id_Estado<>${successorStateId}
      ORDER BY id_Estado DESC LIMIT 2`);
    assert.equal(source.length, 1, 'debe existir un único estado origen cerrado');
    assert.ok(source[0][5], 'el estado origen debe estar cerrado');
    assertLegacyClosedSource([[source.length, source[0][3]]]);
    const route = queryRows(wfConnection, `SELECT Nombre_Ruta FROM rutas_workflow
      WHERE id_Ruta=${routeId} LIMIT 2`);
    assert.equal(route.length, 1);
    const routeName = String(route[0][0]);
    assert.ok(isIdentifier(routeName));
    const operationalTable = `dat_adic_tar${routeName}`;
    const operational = queryRows(wfConnection, `SELECT COUNT(*)
      FROM \`${operationalTable}\` DAT
      INNER JOIN estados_tarea_workflow etw
        ON etw.Inicio_Tareas_Workflow_id_Tarea=DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA
      WHERE DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}
        AND DAT.RADICADO='${radicado}' AND DAT.estado_modulo_radicado=1
        AND etw.id_Estado=${successorStateId}
        AND etw.Id_Usuario=${destinationWorkflowUserId}
        AND etw.Id_Actividad=${destinationActivityId}
        AND etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta=${routeId}
        AND etw.ESTADO_ACTIVIDA_MODULO_RAD=0
        AND etw.Fecha_Seleccion IS NULL AND etw.Fecha_Fin IS NULL
        AND etw.Estado_Tarea=0`);
    assert.equal(Number(operational[0][0]), 1,
      'la terminación comprometida debe conservar una asignación sucesora operativa');
    const destinationInbox = await verifyDestinationInboxWhenCredentialIsAvailable(
      config, client, expectedDestination, taskId);
    const response = queryRows(daConnection, `SELECT ID_RESPUESTA_RADICADO, id_ruta_wf, id_tarea_wf,
        COALESCE(DATE_FORMAT(FECHA_RESPUETA,'%Y-%m-%d %H:%i:%s'),''),
        COALESCE(radicado_respuesta,''), estado_respuesta
      FROM ra_respuesta_radicado WHERE radicado='${radicado}' LIMIT 2`);
    assert.equal(response.length, 1);
    assert.equal(Number(response[0][1]), routeId);
    assert.equal(Number(response[0][2]), taskId);
    assert.equal(response[0][3], '', 'la terminación no debe fabricar fecha de respuesta');
    assert.equal(response[0][4], '', 'la terminación no debe fabricar radicado de respuesta');
    assert.equal(Number(response[0][5]), 0, 'la solicitud debe permanecer sin respuesta elaborada');
    const audit = queryRows(wfConnection, `SELECT datos_operacion, descripcion_opcion
      FROM wf_log_workflow WHERE id_log_workflow=${auditId} AND ID_TAREA_WORKFLOW=${taskId}`);
    assert.equal(audit.length, 1);
    assert.match(audit[0][0], /origen=managed_destination/);
    assert.match(audit[0][0], /conector=null/);

    writeEvidence({
      schemaVersion: 2,
      issueKey: 'SCRUM-418',
      runId: previousEvidence?.runId || `scrum418-real-${radicado}-committed`,
      executedAtUtc: previousEvidence?.executedAtUtc || new Date().toISOString(),
      verifiedAtUtc: new Date().toISOString(),
      baseUrl: config.baseUrl,
      status: 'passed',
      environment: { transport: 'http-kestrel', database: 'mysql-real-radicado',
        cleanup: 'not-applicable-result-retained' },
      implementationShas: implementationShas(),
      target: { ...(previousEvidence?.target || {}), radicado, radicationStateId, taskId,
        sourceStateId: Number(source[0][0]),
        responseId: Number(response[0][0]), routeId, routeName, operationalTable,
        managementUserId, workflowUserId,
        destinationInternalResponsibleId: expectedDestination.internalResponsibleId,
        destinationWorkflowUserId, destinationGroupId: expectedDestination.groupId,
        destinationActivityId },
      before: previousEvidence?.before || null,
      scenarios: replaceEvidenceScenario(previousEvidence?.scenarios,
        { name: 'real-managed-completion-commit-recovered', status: 'passed',
          evidenceSource: 'idempotencia+auditoria+estado-persistido', idempotencyKey,
          sourceStateClosed: true, sourceRadicacionActivityState: Number(source[0][3]),
          successorStateId, radicationStateAfter: 2,
          destinationWorkflowUserId, destinationActivityId, successorRadicacionActivityState: 0,
          operationalAssignmentRows: 1, responseWorkflowBindingComplete: true,
          responseBusinessFieldsUntouched: true, auditId }),
      after: { radicationState: 2, sourceStateClosed: true,
        sourceRadicacionActivityState: Number(source[0][3]), successorStateId,
        successorWorkflowUserId: destinationWorkflowUserId,
        successorActivityId: destinationActivityId, successorRouteId: routeId,
        successorRadicacionActivityState: 0, operationalAssignmentRows: 1,
        auditId, idempotencyKey, idempotencyState: 'COMPLETED', resultRetained: true,
        responseWorkflowBindingComplete: true, responseBusinessFieldsUntouched: true,
        destinationInbox },
      recovery: { priorPostCommitAssertionFailure: previousEvidence?.error || null,
        verification: 'La transición no se repitió; se validó el commit existente por clave idempotente.' },
      retention: { cleanupPerformed: false,
        reason: 'El usuario autorizó conservar el radicado de prueba asignado y terminado.' }
    });
    return;
  }

  assert.equal(currentRadicationState, 0, 'el radicado real debe estar activo antes de terminar');

  const actorRows = queryRows(wfConnection, `SELECT u.idU_suario, u.Grupos_Workflow_Id_Grupo,
      g.Rutas_Workflow_id_Ruta, g.ID_ACTIVIDAD, r.Nombre_Ruta
    FROM usuario_workflow u
    INNER JOIN grupos_workflow g ON g.ID_GRUPO=u.Grupos_Workflow_Id_Grupo
    INNER JOIN rutas_workflow r ON r.id_Ruta=g.Rutas_Workflow_id_Ruta
    WHERE u.idU_suario=${workflowUserId} AND u.ESTADO_USUARIO=1 LIMIT 2`);
  assert.equal(actorRows.length, 1, 'el actor autenticado debe tener contexto Workflow único');
  const actorActivityId = Number(actorRows[0][3]);
  const routeName = String(actorRows[0][4]);
  assert.ok(isIdentifier(routeName));
  const operationalTable = `dat_adic_tar${routeName}`;

  const sourceRows = queryRows(wfConnection, `SELECT id_Estado,
      Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, Id_Actividad,
      COALESCE(CAST(Id_Usuario AS CHAR),''),
      COALESCE(DATE_FORMAT(Fecha_Seleccion,'%Y-%m-%d %H:%i:%s'),''),
      ESTADO_ACTIVIDA_MODULO_RAD, COALESCE(Duracion_Inicio_Seleccion,0)
    FROM estados_tarea_workflow
    WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId} AND Fecha_Fin IS NULL AND Estado_Tarea=0 LIMIT 2`);
  assert.equal(sourceRows.length, 1, 'la tarea real debe tener un único estado activo');
  const sourceStateId = Number(sourceRows[0][0]);
  const routeId = Number(sourceRows[0][1]);
  assert.equal(Number(sourceRows[0][2]), actorActivityId,
    'la actividad origen debe corresponder al actor que toma la tarea');
  assert.equal(Number(sourceRows[0][6]), 0,
    'la selección inicial directa debe conservar duración inicio-selección legacy en cero');

  const internalResponsibleId = expectedDestination.internalResponsibleId;
  const destinationRelation = queryRows(daConnection, `SELECT Relacion_Workflow
    FROM remit_dest_interno WHERE id_Remit_Dest_Int=${internalResponsibleId} LIMIT 2`);
  assert.equal(destinationRelation.length, 1);
  const destinationWorkflowUserId = Number(destinationRelation[0][0]);
  assert.equal(destinationWorkflowUserId, expectedDestination.workflowUserId);
  const destinationRows = queryRows(wfConnection, `SELECT u.Grupos_Workflow_Id_Grupo,
      g.Rutas_Workflow_id_Ruta, g.ID_ACTIVIDAD
    FROM usuario_workflow u INNER JOIN grupos_workflow g ON g.ID_GRUPO=u.Grupos_Workflow_Id_Grupo
    WHERE u.idU_suario=${destinationWorkflowUserId} AND u.ESTADO_USUARIO=1 LIMIT 2`);
  assert.equal(destinationRows.length, 1, 'el destinatario Workflow debe estar activo y ser único');
  const destinationGroupId = Number(destinationRows[0][0]);
  const destinationActivityId = Number(destinationRows[0][2]);
  assert.equal(destinationGroupId, expectedDestination.groupId);
  assert.equal(destinationActivityId, expectedDestination.activityId);
  assert.equal(Number(destinationRows[0][1]), routeId, 'el destino debe pertenecer a la ruta efectiva');

  const responseRows = queryRows(daConnection, `SELECT ID_RESPUESTA_RADICADO,
      COALESCE(CAST(id_ruta_wf AS CHAR),''), COALESCE(CAST(id_tarea_wf AS CHAR),''), COALESCE(DATE_FORMAT(FECHA_RESPUETA,'%Y-%m-%d %H:%i:%s'),''),
      COALESCE(radicado_respuesta,''), COALESCE(CAST(estado_respuesta AS CHAR),''),
      COALESCE(CAST(id_tipo_doc_respuesta AS CHAR),''),
      COALESCE(CAST(id_solicitudes_aprobacion_resp AS CHAR),''),
      COALESCE(DATE_FORMAT(fecha_registro_aprobacion,'%Y-%m-%d %H:%i:%s'),''),
      COALESCE(medio_envio,'')
    FROM ra_respuesta_radicado WHERE radicado='${radicado}' LIMIT 2`);
  assert.equal(responseRows.length, 1, 'el radicado real debe tener una única respuesta');
  const responseId = Number(responseRows[0][0]);
  const before = {
    radicationState: 0,
    sourceStateId,
    sourceAssignedUserRaw: String(sourceRows[0][3]),
    sourceSelectedAt: String(sourceRows[0][4]),
    sourceRadicacionActivityState: Number(sourceRows[0][5]),
    response: {
      responseId,
      routeId: String(responseRows[0][1]),
      taskId: String(responseRows[0][2]),
      responseAt: String(responseRows[0][3]),
      responseRadicado: String(responseRows[0][4]),
      state: String(responseRows[0][5]),
      documentTypeId: String(responseRows[0][6]),
      approvalRequestId: String(responseRows[0][7] ?? ''),
      approvalAt: String(responseRows[0][8] ?? ''),
      deliveryMethod: String(responseRows[0][9] ?? '')
    }
  };

  assert.equal(Number(sourceRows[0][3]), workflowUserId,
    'la tarea debe llegar asignada naturalmente al actor autenticado');
  assert.ok(responseRows[0][1] === '' || Number(responseRows[0][1]) === routeId,
    'la ruta legacy sólo puede estar ausente o coincidir con la ruta confiable');
  assert.ok(responseRows[0][2] === '' || Number(responseRows[0][2]) === taskId,
    'la tarea legacy sólo puede estar ausente o coincidir con la tarea confiable');
  const legacyCompatibilityRequired = !sourceRows[0][4]
    || !responseRows[0][1] || !responseRows[0][2];
  assert.equal(responseRows[0][3], '', 'la solicitud no debe tener fecha de respuesta fabricada');
  assert.equal(responseRows[0][4], '', 'la solicitud no debe tener radicado de respuesta fabricado');
  assert.equal(Number(responseRows[0][5]), 0, 'la solicitud debe estar inicialmente sin responder');
  assert.equal(responseRows[0][7] ?? '', '', 'la solicitud no debe tener aprobación fabricada');
  assert.equal(responseRows[0][8] ?? '', '', 'la solicitud no debe tener fecha de aprobación fabricada');
  assert.equal(responseRows[0][9] ?? '', '', 'la solicitud no debe tener medio de envío fabricado');
  const operationalBefore = queryRows(wfConnection, `SELECT COALESCE(estado_tramite,'')
    FROM \`${operationalTable}\` WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId} LIMIT 2`);
  assert.equal(operationalBefore.length, 1, 'debe existir una única fila operacional antes de terminar');

  const evidence = {
    schemaVersion: 2,
    issueKey: 'SCRUM-418',
    runId: `scrum418-real-${radicado}-${Date.now()}`,
    executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl,
    status: 'failed',
    environment: { transport: 'http-kestrel', database: 'mysql-real-radicado', cleanup: 'not-applicable-result-retained' },
    implementationShas: implementationShas(),
    target: { radicado, radicationStateId, taskId, sourceStateId, responseId, routeId,
      routeName, operationalTable, managementUserId, workflowUserId,
      destinationInternalResponsibleId: internalResponsibleId,
      destinationWorkflowUserId, destinationGroupId, destinationActivityId },
    before,
    scenarios: []
  };

  try {
    evidence.scenarios.push({ name: 'real-natural-radication-prerequisites', status: 'passed',
      sourceStateId, assignedWorkflowUserId: workflowUserId, activityId: actorActivityId,
      selectedAtPresent: Boolean(sourceRows[0][4]),
      responseNaturallyBoundToTask: Boolean(responseRows[0][1] && responseRows[0][2]),
      legacyCompatibilityRequired,
      responseBusinessFieldsUntouched: true });

    const policyResponse = await requestWithRetry(client, { method: 'GET',
      url: joinUrl(config.baseUrl, `/api/radicacion/estados/${radicationStateId}/politica-terminacion`),
      headers: { Authorization: `Bearer ${auth.token}` } });
    assert.equal(policyResponse.statusCode, 200, JSON.stringify(policyResponse.data));
    assert.equal(first(policyResponse.data, ['success']), true);
    const policy = required('policy data', first(policyResponse.data, ['data']));
    assert.equal(first(policy, ['mode']), 'WorkflowManagedDestination');
    const workflow = required('workflow', first(policy, ['workflow']));
    const preview = required('managedDestinationPreview', first(workflow, ['managedDestinationPreview']));
    const tokenVersion = Number(required('tokenVersion', first(workflow, ['tokenVersion'])));
    const policyVersion = required('policyVersion', first(policy, ['policyVersion']));
    const previewToken = required('previewToken', first(preview, ['previewToken']));
    assert.equal(tokenVersion, sourceStateId);
    assert.match(String(first(preview, ['destinationLabel'])), /carolina/i);
    assert.match(String(first(preview, ['destinationLabel'])), /secretaria general/i);
    evidence.scenarios.push({ name: 'real-managed-preview', status: 'passed', http: 200,
      tokenVersion, destinationLabelPresent: Boolean(first(preview, ['destinationLabel'])),
      requestId: first(first(policyResponse.data, ['meta']), ['requestId']) });

    const idempotencyKey = `scrum418-real-${radicado}-v1`;
    const completionRequest = () => requestWithRetry(client, { method: 'POST',
      url: joinUrl(config.baseUrl, `/api/workflow/tareas/${taskId}/terminaciones`),
      headers: { Authorization: `Bearer ${auth.token}`, Accept: 'application/json',
        'Content-Type': 'application/json', 'Idempotency-Key': idempotencyKey },
      data: { tokenVersion, policyVersion, managedDestinationPreviewToken: previewToken } });
    const completed = await completionRequest();
    assert.equal(completed.statusCode, 200, JSON.stringify(completed.data));
    assert.equal(first(completed.data, ['success']), true);
    const result = required('completion data', first(completed.data, ['data']));
    const successorStateId = Number(required('idEstadoCreado', first(result, ['idEstadoCreado'])));
    const auditId = Number(required('idAuditoria', first(result, ['idAuditoria'])));

    const sourceAfter = queryRows(wfConnection, `SELECT COUNT(*),
        MIN(ESTADO_ACTIVIDA_MODULO_RAD) FROM estados_tarea_workflow
      WHERE id_Estado=${sourceStateId} AND Fecha_Fin IS NOT NULL`);
    const successor = queryRows(wfConnection, `SELECT Id_Usuario, Id_Actividad,
        Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, ESTADO_ACTIVIDA_MODULO_RAD,
        COALESCE(DATE_FORMAT(Fecha_Seleccion,'%Y-%m-%d %H:%i:%s'),''),
        COALESCE(DATE_FORMAT(Fecha_Fin,'%Y-%m-%d %H:%i:%s'),''),
        ID_FLUJO_TRABAJO, ID_ACTIVIDAD_FLUJO_TRABAJO, ID_USUARIO_WORKFLOW_FLUJO_TRABAJO
      FROM estados_tarea_workflow WHERE id_Estado=${successorStateId}`);
    const radicationAfter = Number(queryRows(daConnection, `SELECT estado
      FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=${radicationStateId}`)[0][0]);
    const operationalAssignment = queryRows(wfConnection, `SELECT COUNT(*)
      FROM \`${operationalTable}\` DAT
      INNER JOIN estados_tarea_workflow etw
        ON etw.Inicio_Tareas_Workflow_id_Tarea=DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA
      WHERE DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId}
        AND DAT.RADICADO='${radicado}' AND DAT.estado_modulo_radicado=1
        AND etw.id_Estado=${successorStateId}
        AND etw.Id_Usuario=${destinationWorkflowUserId}
        AND etw.Id_Actividad=${destinationActivityId}
        AND etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta=${routeId}
        AND etw.ESTADO_ACTIVIDA_MODULO_RAD=0
        AND etw.Fecha_Seleccion IS NULL AND etw.Fecha_Fin IS NULL
        AND etw.Estado_Tarea=0`);
    assertLegacyClosedSource(sourceAfter);
    assert.equal(successor.length, 1);
    assert.deepEqual(successor[0].slice(0, 4).map(Number),
      [destinationWorkflowUserId, destinationActivityId, routeId, 0]);
    assert.equal(successor[0][4] ?? '', '');
    assert.equal(successor[0][5] ?? '', '');
    assert.deepEqual(successor[0].slice(6, 9).map(Number), [0, 0, 0],
      'una sucesora sin flujo no debe conservar usuario ni actividad de flujo');
    assert.equal(radicationAfter, 2);
    assert.equal(Number(operationalAssignment[0][0]), 1,
      'la sucesora debe ser una asignación operativa completa para el destinatario');

    const responseAfterRows = queryRows(daConnection, `SELECT ID_RESPUESTA_RADICADO,
      COALESCE(CAST(id_ruta_wf AS CHAR),''), COALESCE(CAST(id_tarea_wf AS CHAR),''), COALESCE(DATE_FORMAT(FECHA_RESPUETA,'%Y-%m-%d %H:%i:%s'),''),
      COALESCE(radicado_respuesta,''), COALESCE(CAST(estado_respuesta AS CHAR),''),
      COALESCE(CAST(id_tipo_doc_respuesta AS CHAR),''),
      COALESCE(CAST(id_solicitudes_aprobacion_resp AS CHAR),''),
      COALESCE(DATE_FORMAT(fecha_registro_aprobacion,'%Y-%m-%d %H:%i:%s'),''),
      COALESCE(medio_envio,'')
      FROM ra_respuesta_radicado WHERE radicado='${radicado}' LIMIT 2`);
    assert.equal(Number(responseAfterRows[0][1]), routeId,
      'el commit debe conservar o completar el vínculo técnico de ruta');
    assert.equal(Number(responseAfterRows[0][2]), taskId,
      'el commit debe conservar o completar el vínculo técnico de tarea');
    const responseBusinessSnapshot = (rows) => rows.map((row) => [row[0], ...row.slice(3)]);
    assert.deepEqual(responseBusinessSnapshot(responseAfterRows), responseBusinessSnapshot(responseRows),
      'la terminación gestionada no debe alterar campos de negocio de la solicitud de respuesta');
    const operationalAfter = queryRows(wfConnection, `SELECT COALESCE(estado_tramite,'')
      FROM \`${operationalTable}\` WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=${taskId} LIMIT 2`);
    assert.deepEqual(operationalAfter, operationalBefore,
      'la terminación no debe fabricar un cambio de estado_tramite operacional');

    const sourceTiming = queryRows(wfConnection, `SELECT Duracion_Inicio_Seleccion,
        Duracion_Seleccion_Fin, TOTAL_DURACION_ACTIVIDAD,
        TIMESTAMPDIFF(MINUTE, Fecha_Seleccion, Fecha_Fin),
        TIMESTAMPDIFF(MINUTE, Fecha_Inicio, Fecha_Fin),
        TIMESTAMPDIFF(MINUTE, Fecha_Fin, NOW())
      FROM estados_tarea_workflow WHERE id_Estado=${sourceStateId}`);
    assert.equal(sourceTiming.length, 1);
    assert.equal(Number(sourceTiming[0][0]), 0);
    assert.ok(Math.abs(Number(sourceTiming[0][1]) - Number(sourceTiming[0][3])) <= 1,
      'duración selección-fin debe corresponder a timestamps locales');
    assert.ok(Math.abs(Number(sourceTiming[0][2]) - Number(sourceTiming[0][4])) <= 1,
      'duración total debe corresponder a timestamps locales');
    assert.ok(Math.abs(Number(sourceTiming[0][5])) <= 2,
      'FECHA_FIN debe usar la misma convención horaria local de MySQL');

    const destinationInbox = await verifyDestinationInboxWhenCredentialIsAvailable(
      config, client, expectedDestination, taskId);

    const replay = await completionRequest();
    assert.equal(replay.statusCode, 200, JSON.stringify(replay.data));
    assert.equal(first(first(replay.data, ['meta']), ['status']), 'replayed');
    assert.deepEqual(first(replay.data, ['data']), result);

    evidence.status = 'passed';
    evidence.after = { radicationState: radicationAfter, sourceStateClosed: true,
      sourceRadicacionActivityState: Number(sourceAfter[0][1]),
      successorStateId, successorWorkflowUserId: Number(successor[0][0]),
      successorActivityId: Number(successor[0][1]), successorRouteId: Number(successor[0][2]),
      successorRadicacionActivityState: Number(successor[0][3]),
      operationalAssignmentRows: Number(operationalAssignment[0][0]), destinationInbox, auditId,
      idempotencyKey, responseBusinessFieldsUntouched: true,
      legacyCompatibilityApplied: legacyCompatibilityRequired,
      responseWorkflowBindingComplete: true,
      operationalStateUntouched: true, sourceTimingParity: true, resultRetained: true };
    evidence.scenarios.push({ name: 'real-managed-completion-and-operational-assignment',
      status: 'passed', http: 200, taskId, sourceStateId, successorStateId,
      sourceRadicacionActivityState: Number(sourceAfter[0][1]),
      radicationStateBefore: 0, radicationStateAfter: radicationAfter,
      destinationWorkflowUserId, destinationGroupId, destinationActivityId,
      operationalAssignmentRows: 1,
      requestId: first(first(completed.data, ['meta']), ['requestId']) });
    evidence.scenarios.push({ name: 'real-committed-replay', status: 'passed', http: 200,
      metaStatus: 'replayed', additionalWorkflowStates: 0 });
  } catch (error) {
    evidence.error = { type: error?.constructor?.name || 'Error', message: String(error?.message || error).slice(0, 1000) };
    throw error;
  } finally {
    evidence.retention = { cleanupPerformed: false,
      reason: 'El usuario autorizó conservar el radicado de prueba asignado y terminado.' };
    writeEvidence(evidence);
  }
});
