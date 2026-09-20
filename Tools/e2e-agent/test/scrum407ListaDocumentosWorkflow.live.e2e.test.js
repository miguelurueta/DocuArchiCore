const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const endpoint = '/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query';

class BlockedError extends Error { constructor(message) { super(message); this.name = 'BlockedError'; } }
function required(name, value) { if (value === undefined || value === null || value === '') throw new BlockedError(`Precondición faltante: ${name}`); return value; }
function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}
function decodeClaims(token) {
  const payload = required('payload JWT real', String(token).split('.')[1]);
  return JSON.parse(Buffer.from(payload.replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}
function claim(claims, name) { return first(claims, [name]); }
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
  const output = execFileSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')], {
    input: sql, encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}
function sqlIdentifier(value) { assert.match(String(value), /^[A-Za-z_][A-Za-z0-9_]*$/); return String(value); }
function sqlText(value) { return String(value).replace(/'/g, "''"); }

function resolveIdentity(documentConnection, workflowConnection, usuarioId) {
  const relation = queryRows(documentConnection,
    `SELECT Relacion_Workflow FROM remit_dest_interno WHERE id_Remit_Dest_Int=${Number(usuarioId)} LIMIT 2`);
  assert.equal(relation.length, 1, 'identidad gestión ambigua o inexistente');
  const workflowUserId = Number(relation[0][0]);
  const user = queryRows(workflowConnection,
    `SELECT idU_suario, Grupos_Workflow_Id_Grupo, Grupos_Workflow_Rutas_Workflow_id_Ruta FROM usuario_workflow WHERE idU_suario=${workflowUserId} LIMIT 2`);
  assert.equal(user.length, 1, 'identidad Workflow ambigua o inexistente');
  const groupId = Number(user[0][1]);
  const routeId = Number(user[0][2]);
  const group = queryRows(workflowConnection,
    `SELECT id_Actividad FROM grupos_workflow WHERE Id_Grupo=${groupId} LIMIT 2`);
  const route = queryRows(workflowConnection,
    `SELECT Nombre_Ruta FROM rutas_workflow WHERE id_Ruta=${routeId} LIMIT 2`);
  assert.equal(group.length, 1, 'grupo Workflow ambiguo o inexistente');
  assert.equal(route.length, 1, 'ruta Workflow ambigua o inexistente');
  return { workflowUserId, groupId, routeId, activityId: Number(group[0][0]), routeName: sqlIdentifier(route[0][0]) };
}

function cabinetName(workflowConnection, id) {
  const rows = queryRows(workflowConnection,
    `SELECT Nombre_Gabinete FROM configuracion_gabinete WHERE id_Gabinete=${Number(id)} LIMIT 2`);
  return rows.length === 1 ? rows[0][0] : null;
}
function hasEnlase(documentConnection, cabinet) {
  if (!cabinet) return false;
  const rows = queryRows(documentConnection,
    `SELECT CAMPO FROM detalle_gabienete WHERE GABINETE='${sqlText(cabinet)}' AND UPPER(TRIM(CAMPO))='ENLASE' LIMIT 2`);
  return rows.length === 1;
}
function discoverWorkflowFixtures(workflowConnection, documentConnection, identity) {
  const route = identity.routeName;
  const requestedTaskId = Number(process.env.E2E_WORKFLOW_TASK_ID || 0);
  const requestedClause = requestedTaskId > 0
    ? ` OR etw.Inicio_Tareas_Workflow_id_Tarea=${requestedTaskId}` : '';
  const rows = queryRows(workflowConnection, `
    SELECT etw.Inicio_Tareas_Workflow_id_Tarea, DAT.RADICADO, DAT.ID_GABINETE,
           etw.id_actividad, etw.id_usuario,
           CASE WHEN etw.Fecha_Seleccion IS NULL THEN 1 ELSE 0 END,
           CASE WHEN etw.Fecha_Fin IS NULL THEN 1 ELSE 0 END,
           etw.estado_tarea, DAT.estado_modulo_radicado, etw.ESTADO_ACTIVIDA_MODULO_RAD,
           agw.Tipo_Actividad
     FROM estados_tarea_workflow etw
      INNER JOIN DAT_ADIC_TAR${route} DAT
        ON DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea
      INNER JOIN listado_actividades_workflow law ON law.Id_Actividad=etw.Id_Actividad
      INNER JOIN actividades_generales_workflow agw
        ON agw.Id_Actividad_General=law.Actividades_Generales_Workflow_Id_Actividad_General
     WHERE COALESCE(TRIM(DAT.RADICADO),'') <> '' AND (
       (etw.Fecha_Seleccion IS NULL
        AND etw.Fecha_Fin IS NULL
        AND etw.estado_tarea=0
        AND etw.ESTADO_ACTIVIDA_MODULO_RAD=0)${requestedClause})
     ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC LIMIT 5000`);
  const isOperationalRow = (row) => Number(row[5]) === 1 && Number(row[6]) === 1 &&
    Number(row[7]) === 0 && Number(row[9]) === 0;
  const operationalRows = rows.filter(isOperationalRow);
  const cardinality = new Map();
  for (const row of operationalRows) cardinality.set(Number(row[0]), (cardinality.get(Number(row[0])) || 0) + 1);
  const uniqueRows = operationalRows.filter((row) => cardinality.get(Number(row[0])) === 1);
  const taskIds = uniqueRows.map((row) => Number(row[0])).filter(Number.isInteger);
  const historyByTask = new Map();
  if (taskIds.length) {
    const historyRows = queryRows(workflowConnection,
      `SELECT inicio_tareas_workflow_id_Tarea, COUNT(*) FROM wf_gestion_tarea_usuario WHERE usuario_workflow_idU_suario=${identity.workflowUserId} AND inicio_tareas_workflow_id_Tarea IN (${taskIds.join(',')}) GROUP BY inicio_tareas_workflow_id_Tarea`);
    for (const row of historyRows) historyByTask.set(Number(row[0]), Number(row[1]));
  }
  const cabinetIds = [...new Set(uniqueRows.map((row) => Number(row[2])).filter(Number.isInteger))];
  const cabinetCache = new Map();
  if (cabinetIds.length) {
    const cabinetRows = queryRows(workflowConnection,
      `SELECT id_Gabinete, Nombre_Gabinete FROM configuracion_gabinete WHERE id_Gabinete IN (${cabinetIds.join(',')})`);
    for (const row of cabinetRows) cabinetCache.set(Number(row[0]), row[1]);
  }
  const cabinetNames = [...new Set([...cabinetCache.values()].filter(Boolean))];
  const relationCabinets = new Set();
  if (cabinetNames.length) {
    const quoted = cabinetNames.map((name) => `'${sqlText(name)}'`).join(',');
    const relationRows = queryRows(documentConnection,
      `SELECT DISTINCT GABINETE FROM detalle_gabienete WHERE UPPER(TRIM(CAMPO))='ENLASE' AND GABINETE IN (${quoted})`);
    for (const row of relationRows) relationCabinets.add(row[0]);
  }
  const fixtures = [];
  for (const row of uniqueRows) {
    const cabinet = cabinetCache.get(Number(row[2]));
    if (!cabinet || !relationCabinets.has(cabinet)) continue;
    const taskId = Number(row[0]);
    fixtures.push({
      taskId, radicado: row[1], cabinet, activityId: Number(row[3]),
      assignedUserId: row[4] === '' ? null : Number(row[4]),
      selectionIsNull: Number(row[5]) === 1, finishIsNull: Number(row[6]) === 1,
      taskState: Number(row[7]), moduleState: Number(row[8]), activityModuleState: Number(row[9]),
      activityType: row[10],
      ownHistoryCount: historyByTask.get(taskId) || 0
    });
  }
  const active = (f) => f.selectionIsNull && f.finishIsNull && f.taskState === 0 && f.activityModuleState === 0;
  const gestion = (f) => active(f) && f.moduleState === 1;
  const inbox = (f) => active(f) && (String(f.activityType).toUpperCase() === 'ENLASE' || f.moduleState === 0);
  let gestionForeignWithOwnHistory = fixtures.find((f) => gestion(f) && f.assignedUserId !== null &&
    f.assignedUserId !== identity.workflowUserId && f.ownHistoryCount > 0);
  if (!gestionForeignWithOwnHistory) {
    const historical = queryRows(workflowConnection, `
      SELECT etw.Inicio_Tareas_Workflow_id_Tarea, DAT.RADICADO, DAT.ID_GABINETE,
             etw.id_actividad, etw.id_usuario, etw.estado_tarea,
             DAT.estado_modulo_radicado, etw.ESTADO_ACTIVIDA_MODULO_RAD, agw.Tipo_Actividad
        FROM wf_gestion_tarea_usuario h
        INNER JOIN estados_tarea_workflow etw
          ON etw.Inicio_Tareas_Workflow_id_Tarea=h.inicio_tareas_workflow_id_Tarea
        INNER JOIN DAT_ADIC_TAR${route} DAT
          ON DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea
        INNER JOIN listado_actividades_workflow law ON law.Id_Actividad=etw.Id_Actividad
        INNER JOIN actividades_generales_workflow agw
          ON agw.Id_Actividad_General=law.Actividades_Generales_Workflow_Id_Actividad_General
       WHERE h.usuario_workflow_idU_suario=${identity.workflowUserId}
         AND etw.id_usuario IS NOT NULL AND etw.id_usuario<>${identity.workflowUserId}
         AND COALESCE(TRIM(DAT.RADICADO),'')<>''
       ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC LIMIT 100`);
    for (const row of historical) {
      const cabinet = cabinetName(workflowConnection, Number(row[2]));
      if (!hasEnlase(documentConnection, cabinet)) continue;
      gestionForeignWithOwnHistory = { taskId: Number(row[0]), radicado: row[1], cabinet,
        activityId: Number(row[3]), assignedUserId: Number(row[4]), selectionIsNull: false,
        finishIsNull: false, taskState: Number(row[5]), moduleState: Number(row[6]),
        activityModuleState: Number(row[7]), activityType: row[8], ownHistoryCount: 1 };
      break;
    }
  }
  return {
    gestionDirect: fixtures.find((f) => gestion(f) && f.activityId === identity.activityId && f.assignedUserId === identity.workflowUserId),
    gestionDirectWithoutHistory: fixtures.find((f) => gestion(f) && f.activityId === identity.activityId && f.assignedUserId === identity.workflowUserId && f.ownHistoryCount === 0),
    gestionUnassigned: fixtures.find((f) => gestion(f) && f.activityId === identity.activityId && f.assignedUserId === null) ||
      fixtures.find((f) => gestion(f) && f.assignedUserId === null),
    gestionForeign: fixtures.find((f) => gestion(f) && f.assignedUserId !== null && f.assignedUserId !== identity.workflowUserId),
    gestionForeignWithOwnHistory,
    inboxDirect: fixtures.find((f) => inbox(f) && f.activityId === identity.activityId && f.assignedUserId === identity.workflowUserId),
    inboxUnassigned: fixtures.find((f) => inbox(f) && f.activityId === identity.activityId && f.assignedUserId === null),
    inboxForeign: fixtures.find((f) => inbox(f) && f.activityId === identity.activityId && f.assignedUserId !== null && f.assignedUserId !== identity.workflowUserId),
    inboxOtherActivity: fixtures.find((f) => inbox(f) && f.activityId !== identity.activityId),
    all: fixtures,
    requestedInspection: requestedTaskId > 0 ? rows.filter((row) => Number(row[0]) === requestedTaskId).map((row) => ({
      taskId: Number(row[0]), radicadoPresent: Boolean(row[1]), cabinetId: Number(row[2]),
      activityId: Number(row[3]), assignedUserId: row[4] === '' ? null : Number(row[4]),
      selectionIsNull: Number(row[5]) === 1, finishIsNull: Number(row[6]) === 1,
      taskState: Number(row[7]), moduleState: Number(row[8]), activityModuleState: Number(row[9]), activityType: row[10],
      operationalCardinality: cardinality.get(requestedTaskId) || 0, totalStateRows: rows.filter((candidate) => Number(candidate[0]) === requestedTaskId).length,
      cabinet: cabinetCache.get(Number(row[2])) || null,
      hasEnlase: relationCabinets.has(cabinetCache.get(Number(row[2])))
    })) : []
  };
}

function discoverGestionUserCandidates(workflowConnection, documentConnection) {
  const routes = queryRows(workflowConnection,
    `SELECT DISTINCT r.id_Ruta, r.Nombre_Ruta
       FROM rutas_workflow r
       INNER JOIN usuario_workflow u ON u.Grupos_Workflow_Rutas_Workflow_id_Ruta=r.id_Ruta
      WHERE COALESCE(TRIM(r.Nombre_Ruta),'') <> '' ORDER BY r.id_Ruta`);
  const rawCandidates = [];
  for (const [rawRouteId, rawRouteName] of routes) {
    let routeName;
    try { routeName = sqlIdentifier(rawRouteName); } catch { continue; }
    let rows;
    try {
      rows = queryRows(workflowConnection, `
        SELECT u.login_Usuario, u.idU_suario, u.Grupos_Workflow_Id_Grupo,
               gw.id_Actividad, etw.Inicio_Tareas_Workflow_id_Tarea,
               DAT.RADICADO, DAT.ID_GABINETE
          FROM usuario_workflow u
          INNER JOIN grupos_workflow gw ON gw.Id_Grupo=u.Grupos_Workflow_Id_Grupo
          INNER JOIN estados_tarea_workflow etw
            ON etw.id_usuario=u.idU_suario AND etw.id_actividad=gw.id_Actividad
          INNER JOIN DAT_ADIC_TAR${routeName} DAT
            ON DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea
         WHERE u.Grupos_Workflow_Rutas_Workflow_id_Ruta=${Number(rawRouteId)}
           AND etw.Fecha_Seleccion IS NULL AND etw.Fecha_Fin IS NULL
           AND etw.estado_tarea=0 AND etw.ESTADO_ACTIVIDA_MODULO_RAD=0
           AND DAT.estado_modulo_radicado=1
           AND COALESCE(TRIM(DAT.RADICADO),'') <> '' AND DAT.ID_GABINETE > 0
         ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC LIMIT 200`);
    } catch { continue; }
    for (const row of rows) rawCandidates.push({ login: row[0], workflowUserId: Number(row[1]), groupId: Number(row[2]),
      activityId: Number(row[3]), taskId: Number(row[4]), routeId: Number(rawRouteId), cabinetId: Number(row[6]) });
  }
  const cabinetIds = [...new Set(rawCandidates.map((candidate) => candidate.cabinetId).filter(Number.isInteger))];
  if (!cabinetIds.length) return [];
  const cabinetById = new Map(queryRows(workflowConnection,
    `SELECT id_Gabinete, Nombre_Gabinete FROM configuracion_gabinete WHERE id_Gabinete IN (${cabinetIds.join(',')})`)
    .map((row) => [Number(row[0]), row[1]]));
  const cabinetNames = [...new Set([...cabinetById.values()].filter(Boolean))];
  if (!cabinetNames.length) return [];
  const cabinetsWithEnlase = new Set(queryRows(documentConnection,
    `SELECT DISTINCT GABINETE FROM detalle_gabienete WHERE UPPER(TRIM(CAMPO))='ENLASE' AND GABINETE IN (${cabinetNames.map((name) => `'${sqlText(name)}'`).join(',')})`)
    .map((row) => row[0]));
  return rawCandidates.map((candidate) => ({ ...candidate, cabinet: cabinetById.get(candidate.cabinetId) }))
    .filter((candidate) => cabinetsWithEnlase.has(candidate.cabinet)).slice(0, 20);
}

function discoverHistoryDenialUserCandidates(workflowConnection, documentConnection) {
  const routes = queryRows(workflowConnection,
    `SELECT DISTINCT r.id_Ruta, r.Nombre_Ruta FROM rutas_workflow r
       INNER JOIN usuario_workflow u ON u.Grupos_Workflow_Rutas_Workflow_id_Ruta=r.id_Ruta
      WHERE COALESCE(TRIM(r.Nombre_Ruta),'')<>'' ORDER BY r.id_Ruta`);
  const raw = [];
  for (const [rawRouteId, rawRouteName] of routes) {
    let route;
    try { route = sqlIdentifier(rawRouteName); } catch { continue; }
    let rows;
    try {
      rows = queryRows(workflowConnection, `
        SELECT DISTINCT u.login_Usuario, u.idU_suario, gw.Id_Grupo, gw.id_Actividad,
               etw.Inicio_Tareas_Workflow_id_Tarea, etw.id_usuario, DAT.ID_GABINETE
          FROM wf_gestion_tarea_usuario h
          INNER JOIN usuario_workflow u ON u.idU_suario=h.usuario_workflow_idU_suario
          INNER JOIN grupos_workflow gw ON gw.Id_Grupo=u.Grupos_Workflow_Id_Grupo
          INNER JOIN estados_tarea_workflow etw
            ON etw.Inicio_Tareas_Workflow_id_Tarea=h.inicio_tareas_workflow_id_Tarea
           AND etw.id_actividad=gw.id_Actividad
          INNER JOIN DAT_ADIC_TAR${route} DAT
            ON DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA=etw.Inicio_Tareas_Workflow_id_Tarea
         WHERE u.Grupos_Workflow_Rutas_Workflow_id_Ruta=${Number(rawRouteId)}
           AND etw.id_usuario IS NOT NULL AND etw.id_usuario<>u.idU_suario
           AND etw.Fecha_Seleccion IS NULL AND etw.Fecha_Fin IS NULL
           AND etw.estado_tarea=0 AND etw.ESTADO_ACTIVIDA_MODULO_RAD=0
           AND DAT.estado_modulo_radicado=1 AND COALESCE(TRIM(DAT.RADICADO),'')<>''
         ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC LIMIT 100`);
    } catch { continue; }
    for (const row of rows) raw.push({ login: row[0], workflowUserId: Number(row[1]), groupId: Number(row[2]),
      activityId: Number(row[3]), taskId: Number(row[4]), assignedUserId: Number(row[5]),
      routeId: Number(rawRouteId), cabinetId: Number(row[6]) });
  }
  const cabinetIds = [...new Set(raw.map((item) => item.cabinetId).filter(Number.isInteger))];
  if (!cabinetIds.length) return [];
  const cabinetById = new Map(queryRows(workflowConnection,
    `SELECT id_Gabinete, Nombre_Gabinete FROM configuracion_gabinete WHERE id_Gabinete IN (${cabinetIds.join(',')})`)
    .map((row) => [Number(row[0]), row[1]]));
  const names = [...new Set([...cabinetById.values()].filter(Boolean))];
  const valid = new Set(names.length ? queryRows(documentConnection,
    `SELECT DISTINCT GABINETE FROM detalle_gabienete WHERE UPPER(TRIM(CAMPO))='ENLASE' AND GABINETE IN (${names.map((name) => `'${sqlText(name)}'`).join(',')})`)
    .map((row) => row[0]) : []);
  return raw.map((item) => ({ ...item, cabinet: cabinetById.get(item.cabinetId) }))
    .filter((item) => valid.has(item.cabinet)).slice(0, 20);
}

function discoverRadicacionFixture(connection, usuarioRadicadorId) {
  const rows = queryRows(connection, `
    SELECT r.consecutivo_radicado,
           CASE t.tipo_tramite_entrante_saliente WHEN 1 THEN 'entrante' WHEN 2 THEN 'saliente' END,
           TRIM(t.nombre_gabinete_workflow)
      FROM ra_rad_estados_modulo_radicacion r
      INNER JOIN tipo_doc_entrante t ON t.id_Tipo_Doc_Entrante=r.tipo_doc_entrante_id_Tipo_Doc_Entrante
     INNER JOIN detalle_gabienete d ON d.GABINETE=t.nombre_gabinete_workflow AND UPPER(TRIM(d.CAMPO))='ENLASE'
     WHERE r.id_usuario_radicado=${Number(usuarioRadicadorId)}
       AND COALESCE(TRIM(r.consecutivo_radicado),'') <> ''
     GROUP BY r.consecutivo_radicado, t.tipo_tramite_entrante_saliente, t.nombre_gabinete_workflow
     ORDER BY MAX(r.id_estado_radicado) DESC LIMIT 500`);
  for (const [radicado, tipo, rawCabinet] of rows) {
    let cabinet;
    try { cabinet = sqlIdentifier(rawCabinet); } catch { continue; }
    const matches = queryRows(connection, `
      SELECT ID
        FROM ${cabinet}
       WHERE ENLASE='${sqlText(radicado)}'
         AND NOT EXISTS (
           SELECT 1
             FROM ra_anexos_respuesta ar
            WHERE ar.nombre_gabinete='${sqlText(cabinet)}'
              AND ar.id_imagen_gabinete=${cabinet}.ID)
       ORDER BY ID ASC LIMIT 1`);
    if (matches.length === 1) {
      return { radicado, tipo, cabinet, documentId: Number(matches[0][0]) };
    }
  }
  return null;
}

function request(fixture, mode) {
  return {
    ViewMode: 'flatDocuments', Page: 1, PageSize: 25, SortDir: 'ASC', ColumnMode: 2,
    SearchType: 1, Search: '', SortField: 'ID', StructuredFilters: [], IncludeConfig: true,
    EnablePagination: false, EnableColumnFilters: false, DocumentRelationScope: 'documentsOnly',
    NombreGabinete: fixture.cabinet, SourceModule: 'WORKFLOW', Radicado: fixture.radicado,
    CampoRadicado: 'ENLASE', TableId: 'InboxListaDocumentosRadicado', AplicaTrd: 0,
    ResolutionSource: 'WORKFLOW', Tipo: null, IdRutaWorkflow: fixture.routeId,
    IdTareaWorkflow: fixture.taskId, WorkflowAccessMode: mode
  };
}
async function post(client, config, token, data) {
  const headers = { Accept: 'application/json', 'Content-Type': 'application/json' };
  if (token) headers.Authorization = `Bearer ${token}`;
  return client.request({ method: 'POST', url: joinUrl(config.baseUrl, endpoint), headers, data });
}
function errorCode(response) { return first(first(response.data, ['errors'])?.[0], ['code']); }
function requestId(response) { return first(first(response.data, ['meta']), ['requestId']); }
function snapshot(workflowConnection, fixture) {
  if (!fixture) return null;
  return queryRows(workflowConnection,
    `SELECT COALESCE(id_usuario,''), COALESCE(DATE_FORMAT(Fecha_Seleccion,'%Y-%m-%d %H:%i:%s'),''), COALESCE(DATE_FORMAT(Fecha_Fin,'%Y-%m-%d %H:%i:%s'),''), estado_tarea FROM estados_tarea_workflow WHERE Inicio_Tareas_Workflow_id_Tarea=${fixture.taskId} ORDER BY id_Estado`);
}
function writeEvidence(evidence) {
  const dir = path.resolve(__dirname, '..', 'reports', 'scrum-407-lista-documentos-workflow-live');
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, 'summary.json'), JSON.stringify(evidence, null, 2));
  const rows = evidence.scenarios.map((s) => `<tr><td>${s.name}</td><td>${s.status}</td><td>${s.expectedHttp}</td><td>${s.actualHttp ?? ''}</td><td>${s.errorCode ?? ''}</td><td>${s.durationMs ?? ''}</td></tr>`).join('');
  fs.writeFileSync(path.join(dir, 'report.html'), `<!doctype html><html><head><meta charset="utf-8"><title>SCRUM-407 E2E</title></head><body><h1>SCRUM-407: ${evidence.status}</h1><table><tr><th>Escenario</th><th>Estado</th><th>Esperado</th><th>Obtenido</th><th>Código</th><th>ms</th></tr>${rows}</table></body></html>`);
}

test('SCRUM-407 E2E live valida autorización canónica Workflow', async () => {
  required('E2E_USER', process.env.E2E_USER); required('E2E_PASSWORD', process.env.E2E_PASSWORD);
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe.timeoutMs = Number(process.env.E2E_TIMEOUT_MS || 60000);
  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const alias = required('claim defaulalias', claim(claims, 'defaulalias'));
  const workflowAlias = required('claim defaulaliaswf', claim(claims, 'defaulaliaswf'));
  const usuarioId = Number(required('claim usuarioid', claim(claims, 'usuarioid')));
  const radicadorId = Number(required('claim IdUsuarioRadicador', claim(claims, 'IdUsuarioRadicador')));
  const documentConnection = connectionString(alias);
  const workflowConnection = connectionString(workflowAlias);
  const identity = resolveIdentity(documentConnection, workflowConnection, usuarioId);
  const fixtures = discoverWorkflowFixtures(workflowConnection, documentConnection, identity);
  const gestionUserCandidates = discoverGestionUserCandidates(workflowConnection, documentConnection);
  const historyDenialUserCandidates = discoverHistoryDenialUserCandidates(workflowConnection, documentConnection);
  const requestedTaskId = Number(process.env.E2E_WORKFLOW_TASK_ID || 0);
  if (requestedTaskId > 0) {
    const requested = fixtures.all.find((fixture) => fixture.taskId === requestedTaskId);
    if (!requested) throw new BlockedError(
      `Precondición faltante: tarea Workflow solicitada ${requestedTaskId}; inspección=${JSON.stringify(fixtures.requestedInspection)}`);
    if (requested.assignedUserId === identity.workflowUserId && requested.moduleState === 1) fixtures.gestionDirect = requested;
    if (requested.assignedUserId === identity.workflowUserId && requested.moduleState === 1 && requested.ownHistoryCount === 0) fixtures.gestionDirectWithoutHistory = requested;
    if (requested.assignedUserId === null && requested.moduleState === 1) fixtures.gestionUnassigned = requested;
    if (requested.assignedUserId === identity.workflowUserId && (requested.moduleState === 0 || String(requested.activityType).toUpperCase() === 'ENLASE')) fixtures.inboxDirect = requested;
  }
  for (const [key, value] of Object.entries(fixtures))
    if (key !== 'requestedInspection' && value && !Array.isArray(value)) value.routeId = identity.routeId;
  const radicacion = discoverRadicacionFixture(documentConnection, radicadorId);
  const evidence = { schemaVersion: 1, issueKey: 'SCRUM-407', executedAtUtc: new Date().toISOString(), status: 'failed',
    preflight: { api: config.baseUrl, authenticated: true, claims: ['defaulalias', 'defaulaliaswf', 'usuarioid', 'IdUsuarioRadicador'],
      identity: { workflowUserId: identity.workflowUserId, groupId: identity.groupId, routeId: identity.routeId, activityId: identity.activityId },
      discoveredTasks: fixtures.all.length, gestionUserCandidates, historyDenialUserCandidates }, scenarios: [] };

  async function scenario(name, fixture, mode, expectedHttp, expectedCode, mutate) {
    const started = Date.now();
    try {
      required(`fixture ${name}`, fixture);
      const payload = mutate ? mutate(request(fixture, mode)) : request(fixture, mode);
      let response = await post(client, config, auth.token, payload);
      if (response.statusCode === 0) response = await post(client, config, auth.token, payload);
      assert.equal(response.statusCode, expectedHttp, JSON.stringify(response.data));
      if (expectedCode) assert.equal(errorCode(response), expectedCode);
      evidence.scenarios.push({ name, status: 'passed', mode, fixture: { taskId: fixture.taskId, routeId: identity.routeId,
        activityId: fixture.activityId, assignment: fixture.assignedUserId === null ? 'unassigned' : fixture.assignedUserId === identity.workflowUserId ? 'direct' : 'foreign', ownHistoryCount: fixture.ownHistoryCount },
        expectedHttp, actualHttp: response.statusCode, errorCode: errorCode(response) || null,
        requestId: requestId(response) || null, durationMs: response.durationMs, responseContract: response.data });
    } catch (error) {
      evidence.scenarios.push({ name, status: error.name === 'BlockedError' ? 'blocked' : 'failed', mode,
        expectedHttp, actualHttp: null, error: error.message, durationMs: Date.now() - started });
    }
  }

  const before = snapshot(workflowConnection, fixtures.gestionDirect || fixtures.inboxDirect);
  await scenario('gestion-directa-200', fixtures.gestionDirect, 'GESTION_RESPUESTA', 200);
  await scenario('gestion-propia-sin-historial-200', fixtures.gestionDirectWithoutHistory, 'GESTION_RESPUESTA', 200);
  await scenario('gestion-historial-no-concede-403', fixtures.gestionForeignWithOwnHistory, 'GESTION_RESPUESTA', 403, 'GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN');
  await scenario('gestion-ajena-403', fixtures.gestionForeign, 'GESTION_RESPUESTA', 403, 'GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN');
  await scenario('gestion-grupal-403', fixtures.gestionUnassigned, 'GESTION_RESPUESTA', 403, 'GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN');
  await scenario('inbox-directa-200', fixtures.inboxDirect, 'WORKFLOW_INBOX', 200);
  await scenario('inbox-grupal-403', fixtures.inboxUnassigned, 'WORKFLOW_INBOX', 403, 'GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN');
  await scenario('inbox-otra-actividad-403', fixtures.inboxOtherActivity, 'WORKFLOW_INBOX', 403, 'GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN');
  await scenario('inbox-ajena-403', fixtures.inboxForeign, 'WORKFLOW_INBOX', 403, 'GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN');
  await scenario('workflow-radicado-alterado-409', fixtures.inboxDirect, 'WORKFLOW_INBOX', 409,
    'GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT', (payload) => ({ ...payload, Radicado: `${payload.Radicado}-ALTERADO` }));

  try {
    const base = required('fixture sin JWT', fixtures.inboxDirect || fixtures.gestionDirect);
    const response = await post(client, config, '', request(base, 'WORKFLOW_INBOX'));
    assert.equal(response.statusCode, 401);
    evidence.scenarios.push({ name: 'sin-jwt-401', status: 'passed', expectedHttp: 401, actualHttp: 401, durationMs: response.durationMs });
  } catch (error) { evidence.scenarios.push({ name: 'sin-jwt-401', status: error.name === 'BlockedError' ? 'blocked' : 'failed', expectedHttp: 401, error: error.message }); }

  try {
    required('fixture RADICACION', radicacion);
    const payload = request({ ...radicacion, taskId: null, routeId: null }, null);
    Object.assign(payload, { ResolutionSource: 'RADICACION', SourceModule: 'RADICACION', Tipo: radicacion.tipo,
      IdRutaWorkflow: null, IdTareaWorkflow: null, WorkflowAccessMode: null });
    const response = await post(client, config, auth.token, payload);
    assert.equal(response.statusCode, 200, JSON.stringify(response.data));
    const rows = response.data?.data?.Rows ?? [];
    assert.ok(rows.length > 0, 'RADICACION debe retornar filas reales para validar capacidades');
    assert.ok(rows.every((row) => row?.Meta?.SourceModule === 'RADICACION'),
      'RADICACION debe publicarse como SourceModule en todas las filas');
    assert.ok(rows.every((row) => typeof row?.Meta?.CanDelete === 'boolean'),
      'RADICACION debe retornar CanDelete revalidado para todas las filas');
    evidence.scenarios.push({ name: 'radicacion-regresion-200', status: 'passed', expectedHttp: 200, actualHttp: 200,
      requestId: requestId(response), durationMs: response.durationMs, responseContract: response.data });
  } catch (error) { evidence.scenarios.push({ name: 'radicacion-regresion-200', status: error.name === 'BlockedError' ? 'blocked' : 'failed', expectedHttp: 200, error: error.message }); }

  const after = snapshot(workflowConnection, fixtures.gestionDirect || fixtures.inboxDirect);
  const unchanged = JSON.stringify(before) === JSON.stringify(after);
  evidence.zeroBusinessWrites = { verified: unchanged, before, after };
  evidence.status = evidence.scenarios.every((item) => item.status === 'passed') && unchanged ? 'passed' :
    evidence.scenarios.some((item) => item.status === 'failed') || !unchanged ? 'failed' : 'blocked';
  writeEvidence(evidence);
  console.log('SCRUM-407 CONTRATOS REALES\n' + JSON.stringify(evidence, null, 2));
  assert.equal(evidence.status, 'passed', `E2E SCRUM-407 ${evidence.status}; revisar evidencia acumulativa`);
});
