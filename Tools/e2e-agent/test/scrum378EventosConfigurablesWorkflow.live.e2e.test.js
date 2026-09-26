const assert = require('node:assert/strict');
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { AuthError, login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM378_EVENTOS_LIVE_E2E === '1';
const RUN_MUTATING = process.env.RUN_SCRUM378_MUTATING_E2E === '1';
const RUN_BALANCING = process.env.RUN_SCRUM378_BALANCING_E2E === '1';
const RUN_WORKFLOW_FLOW = process.env.RUN_SCRUM378_WORKFLOW_FLOW_E2E === '1';
const RUN_WORKFLOW_RESPONSIBLE = process.env.RUN_SCRUM378_WORKFLOW_RESPONSIBLE_E2E === '1';
const PREFLIGHT_ONLY = process.env.RUN_SCRUM378_PREFLIGHT_ONLY === '1';
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-378-eventos-configurables-workflow-live');

class BlockedError extends Error {
  constructor(message) {
    super(message);
    this.name = 'BlockedError';
  }
}

function required(name, value) {
  if (value === undefined || value === null || value === '') {
    throw new BlockedError(`Precondición faltante: ${name}`);
  }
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

function claim(claims, name) {
  return first(claims, [name]);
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
    '-NoProfile',
    '-ExecutionPolicy',
    'Bypass',
    '-File',
    path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: {
      ...process.env,
      SCRUM307_MYSQL_CONNECTION_STRING: required('conexión MySQL real', connection),
      SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM378_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
    },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function dbNumber(value) {
  if (typeof value === 'number') return value;
  const text = String(value ?? '').trim();
  if (/^\d+$/.test(text)) return Number(text);
  if (/^\d+(?:\s+\d+)+$/.test(text)) {
    const decoded = text.split(/\s+/).map((part) => String.fromCharCode(Number(part))).join('');
    if (/^\d+$/.test(decoded)) return Number(decoded);
  }
  return Number(text);
}

function sqlText(value) {
  return String(value).replace(/'/g, "''");
}

function resolveWorkflowUser(documentConnection, workflowConnection, usuarioId) {
  const relation = queryRows(documentConnection,
    `SELECT Relacion_Workflow FROM remit_dest_interno WHERE id_Remit_Dest_Int=${Number(usuarioId)} LIMIT 2`);
  assert.equal(relation.length, 1, 'identidad gestión ambigua o inexistente');
  const workflowUserId = Number(relation[0][0]);
  const user = queryRows(workflowConnection,
    `SELECT idU_suario FROM usuario_workflow WHERE idU_suario=${workflowUserId} AND ESTADO_USUARIO=1 LIMIT 2`);
  assert.equal(user.length, 1, 'identidad Workflow inactiva, ambigua o inexistente');
  return workflowUserId;
}

function discoverTerminationFixture(workflowConnection, workflowUserId, options = {}) {
  const strictRules = options.strictRules === true;
  const requestedTaskId = Number(process.env.E2E_WORKFLOW_TASK_ID || 0);
  const requestedClause = requestedTaskId > 0
    ? ` AND etw.Inicio_Tareas_Workflow_id_Tarea=${requestedTaskId}`
    : '';
  const flowMode = RUN_WORKFLOW_FLOW === true || RUN_WORKFLOW_RESPONSIBLE === true;
  if (flowMode) {
    return discoverFlowTerminationFixture(workflowConnection, workflowUserId, strictRules, requestedTaskId, requestedClause);
  }
  const rows = queryRows(workflowConnection, `
    SELECT
      etw.id_Estado,
      etw.Inicio_Tareas_Workflow_id_Tarea,
      etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,
      etw.Id_Actividad,
      ade.id_actividades_disponibles_envio,
      ade.Id_Actividad_Siguiente,
      gw.Id_Grupo,
      COALESCE(agw.Nombre_tipo_actividad, ''),
      COALESCE(etw.ID_FLUJO_TRABAJO, 0),
      COALESCE(etw.ID_ACTIVIDAD_FLUJO_TRABAJO, 0),
      COALESCE(etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, 0),
      COALESCE(ade.estado_valida_balanceo, 0)
    FROM estados_tarea_workflow etw
    INNER JOIN actividades_disponibles_envio ade
      ON ade.id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND ade.Listado_Actividades_Workflow_Id_Actividad=etw.Id_Actividad
    INNER JOIN listado_actividades_workflow law
      ON law.Id_Actividad=ade.Id_Actividad_Siguiente
    INNER JOIN actividades_generales_workflow agw
      ON agw.Id_Actividad_General=law.Actividades_Generales_Workflow_Id_Actividad_General
    INNER JOIN grupos_workflow gw
      ON gw.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND gw.id_Actividad=ade.Id_Actividad_Siguiente
     AND gw.Estado_Grupo=1
    WHERE etw.Id_Usuario=${Number(workflowUserId)}
      AND etw.FECHA_SELECCION IS NOT NULL
      AND etw.FECHA_FIN IS NULL
      AND etw.ESTADO_TAREA=0
      AND COALESCE(etw.ESTADO_ACTIVIDA_MODULO_RAD, 0)=0
      AND COALESCE(etw.ID_FLUJO_TRABAJO, 0)=0
      AND UPPER(TRIM(COALESCE(agw.Nombre_tipo_actividad, ''))) ${RUN_WORKFLOW_RESPONSIBLE ? "IN ('USUARIORESPONSABLE', 'USUARIORESPONSABLERADICADOR')" : "NOT IN ('USUARIORESPONSABLE', 'USUARIORESPONSABLERADICADOR')"}
      ${strictRules ? `
      AND COALESCE(ade.Estado_soicita_autorizacion, 0)=0
      AND COALESCE(ade.Estado_soicita_autorizacion_firma_digital, 0)=0
      AND COALESCE(ade.Estado_copia_estructura, 0)=0
      AND COALESCE(ade.Estado_asigna_expediente, 0)=0
      AND COALESCE(ade.estado_firma_digital, 0)=0
      AND COALESCE(ade.estado_valida_balanceo, 0)=${RUN_BALANCING ? '1' : '0'}` : ''}
      ${requestedClause}
    ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC
    LIMIT 20`);

  if (rows.length === 0) {
    if (requestedTaskId > 0) {
      const inspection = inspectRequestedTask(workflowConnection, requestedTaskId, workflowUserId);
      throw new BlockedError(
        `No hay fixture ${strictRules ? 'terminable estrictamente' : 'usable para contrato seguro'} para E2E_WORKFLOW_TASK_ID=${requestedTaskId}. Inspección=${JSON.stringify(inspection)}`);
    }
    throw new BlockedError(
      `No se encontró tarea seleccionada ${strictRules ? 'terminable estrictamente' : 'usable para contrato seguro'} para el usuario E2E`);
  }

  const [row] = rows;
  return {
    tokenVersion: Number(row[0]),
    taskId: Number(row[1]),
    routeId: Number(row[2]),
    activityId: Number(row[3]),
    connectorId: Number(row[4]),
    destinationActivityId: Number(row[5]),
    destinationGroupId: Number(row[6]),
    destinationActivityType: row[7],
    flowId: Number(row[8]),
    flowActivityId: Number(row[9]),
    flowWorkflowUserId: Number(row[10]),
    balancing: Number(row[11]),
    candidatesFound: rows.length,
    requestedTaskId: requestedTaskId || null
  };
}

function discoverFlowTerminationFixture(workflowConnection, workflowUserId, strictRules, requestedTaskId, requestedClause) {
  const rows = queryRows(workflowConnection, `
    SELECT
      etw.id_Estado,
      etw.Inicio_Tareas_Workflow_id_Tarea,
      etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,
      etw.Id_Actividad,
      fce.ID_REGISTRO_ACTIVIDAD_ENVIO,
      fce.ID_ACTIVIDAD_DESTINO,
      COALESCE(gw.Id_Grupo, 0),
      COALESCE(agw.Nombre_tipo_actividad, ''),
      COALESCE(etw.ID_FLUJO_TRABAJO, 0),
      COALESCE(etw.ID_ACTIVIDAD_FLUJO_TRABAJO, 0),
      COALESCE(etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, 0),
      COALESCE(fce.estado_valida_balanceo, 0),
      COALESCE(fce.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO, 0),
      COALESCE(fce.ID_USUARIO_WORKFLOW_DESTINO, 0)
    FROM estados_tarea_workflow etw
    INNER JOIN wf_registro_conectores_actividades_envio_flujo_trabajo fce
      ON fce.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=etw.ID_FLUJO_TRABAJO
     AND fce.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=etw.ID_ACTIVIDAD_FLUJO_TRABAJO
     AND fce.ID_ACTIVIDAD_FUENTE=etw.Id_Actividad
     AND (fce.ID_USUARIO_WORKFLOW_FUENTE IS NULL OR fce.ID_USUARIO_WORKFLOW_FUENTE=${Number(workflowUserId)})
    INNER JOIN listado_actividades_workflow law
      ON law.Id_Actividad=fce.ID_ACTIVIDAD_DESTINO
    INNER JOIN actividades_generales_workflow agw
      ON agw.Id_Actividad_General=law.Actividades_Generales_Workflow_Id_Actividad_General
    LEFT JOIN grupos_workflow gw
      ON gw.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND gw.id_Actividad=fce.ID_ACTIVIDAD_DESTINO
     AND gw.Estado_Grupo=1
    LEFT JOIN usuario_workflow duw
      ON duw.idU_suario=fce.ID_USUARIO_WORKFLOW_DESTINO
     AND duw.Grupos_Workflow_Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND duw.ESTADO_USUARIO=1
    WHERE ${RUN_WORKFLOW_RESPONSIBLE
    ? `(etw.Id_Usuario=${Number(workflowUserId)} OR etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO=${Number(workflowUserId)})`
    : `etw.Id_Usuario=${Number(workflowUserId)}`}
      AND etw.FECHA_SELECCION IS NOT NULL
      AND etw.FECHA_FIN IS NULL
      AND etw.ESTADO_TAREA=0
      ${RUN_WORKFLOW_RESPONSIBLE ? '' : 'AND COALESCE(etw.ESTADO_ACTIVIDA_MODULO_RAD, 0)=0'}
      AND COALESCE(etw.ID_FLUJO_TRABAJO, 0)>0
      AND COALESCE(etw.ID_ACTIVIDAD_FLUJO_TRABAJO, 0)>0
      AND (fce.ID_USUARIO_WORKFLOW_DESTINO IS NULL OR duw.idU_suario IS NOT NULL)
      ${RUN_WORKFLOW_RESPONSIBLE ? '' : 'AND (fce.ID_USUARIO_WORKFLOW_DESTINO IS NOT NULL OR gw.Id_Grupo IS NOT NULL)'}
      AND UPPER(TRIM(COALESCE(agw.Nombre_tipo_actividad, ''))) ${RUN_WORKFLOW_RESPONSIBLE ? "IN ('USUARIORESPONSABLE', 'USUARIORESPONSABLERADICADOR')" : "NOT IN ('USUARIORESPONSABLE', 'USUARIORESPONSABLERADICADOR')"}
      ${strictRules ? `
      AND COALESCE(fce.Estado_soicita_autorizacion, 0)=0
      AND COALESCE(fce.Estado_soicita_autorizacion_firma_digital, 0)=0
      AND COALESCE(fce.Estado_copia_estructura, 0)=0
      AND COALESCE(fce.Estado_asigna_expediente, 0)=0
      AND COALESCE(fce.estado_firma_digital, 0)=0
      AND COALESCE(fce.estado_valida_balanceo, 0)=0
      AND COALESCE(fce.Estado_copia_estructura_total, 0)=0` : ''}
      ${requestedClause}
    ORDER BY etw.Inicio_Tareas_Workflow_id_Tarea DESC
    LIMIT 20`);

  if (rows.length === 0) {
    if (requestedTaskId > 0) {
      const inspection = inspectRequestedTask(workflowConnection, requestedTaskId, workflowUserId);
      throw new BlockedError(
        `No hay fixture de flujo de trabajo ${strictRules ? 'terminable estrictamente' : 'usable para contrato seguro'} para E2E_WORKFLOW_TASK_ID=${requestedTaskId}. Inspección=${JSON.stringify(inspection)}`);
    }
    throw new BlockedError(
      `No se encontró tarea de flujo de trabajo seleccionada ${strictRules ? 'terminable estrictamente' : 'usable para contrato seguro'} para el usuario E2E`);
  }

  const [row] = rows;
  return {
    tokenVersion: Number(row[0]),
    taskId: Number(row[1]),
    routeId: Number(row[2]),
    activityId: Number(row[3]),
    connectorId: Number(row[4]),
    destinationActivityId: Number(row[5]),
    destinationGroupId: Number(row[6]),
    destinationActivityType: row[7],
    flowId: Number(row[8]),
    flowActivityId: Number(row[9]),
    flowWorkflowUserId: Number(row[10]),
    balancing: Number(row[11]),
    destinationFlowActivityId: Number(row[12]),
    destinationWorkflowUserId: Number(row[13]),
    connectorSource: 'Flujo',
    responsibleDestination: RUN_WORKFLOW_RESPONSIBLE,
    candidatesFound: rows.length,
    requestedTaskId: requestedTaskId || null
  };
}

function inspectRequestedTask(workflowConnection, taskId, workflowUserId) {
  const stateRows = queryRows(workflowConnection, `
    SELECT
      etw.id_Estado,
      etw.Inicio_Tareas_Workflow_id_Tarea,
      COALESCE(etw.Id_Usuario, ''),
      etw.Id_Actividad,
      etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta,
      COALESCE(DATE_FORMAT(etw.FECHA_SELECCION, '%Y-%m-%d %H:%i:%s'), ''),
      COALESCE(DATE_FORMAT(etw.FECHA_FIN, '%Y-%m-%d %H:%i:%s'), ''),
      etw.ESTADO_TAREA,
      COALESCE(etw.ESTADO_ACTIVIDA_MODULO_RAD, ''),
      COALESCE(etw.ID_FLUJO_TRABAJO, 0),
      COALESCE(etw.ID_ACTIVIDAD_FLUJO_TRABAJO, 0),
      COALESCE(etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, 0)
    FROM estados_tarea_workflow etw
    WHERE etw.Inicio_Tareas_Workflow_id_Tarea=${Number(taskId)}
    ORDER BY etw.id_Estado DESC
    LIMIT 20`);
  const connectorRows = stateRows.length === 0 ? [] : queryRows(workflowConnection, `
    SELECT
      ade.id_actividades_disponibles_envio,
      ade.Listado_Actividades_Workflow_Id_Actividad,
      ade.Id_Actividad_Siguiente,
      ade.id_Ruta,
      COALESCE(agw.Nombre_tipo_actividad, ''),
      COALESCE(gw.Id_Grupo, ''),
      COALESCE(ade.Estado_evia_correo, 0),
      COALESCE(ade.Estado_soicita_autorizacion, 0),
      COALESCE(ade.Estado_soicita_autorizacion_firma_digital, 0),
      COALESCE(ade.Estado_copia_estructura, 0),
      COALESCE(ade.Estado_asigna_expediente, 0),
      COALESCE(ade.estado_firma_digital, 0),
      COALESCE(ade.estado_valida_balanceo, 0)
    FROM estados_tarea_workflow etw
    LEFT JOIN actividades_disponibles_envio ade
      ON ade.id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND ade.Listado_Actividades_Workflow_Id_Actividad=etw.Id_Actividad
    LEFT JOIN listado_actividades_workflow law
      ON law.Id_Actividad=ade.Id_Actividad_Siguiente
    LEFT JOIN actividades_generales_workflow agw
      ON agw.Id_Actividad_General=law.Actividades_Generales_Workflow_Id_Actividad_General
    LEFT JOIN grupos_workflow gw
      ON gw.Rutas_Workflow_id_Ruta=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
     AND gw.id_Actividad=ade.Id_Actividad_Siguiente
     AND gw.Estado_Grupo=1
    WHERE etw.Inicio_Tareas_Workflow_id_Tarea=${Number(taskId)}
    ORDER BY ade.Prioridad_Actividad ASC, ade.id_actividades_disponibles_envio ASC
    LIMIT 20`);
  const flowConnectorRows = stateRows.length === 0 ? [] : queryRows(workflowConnection, `
    SELECT
      fce.ID_REGISTRO_ACTIVIDAD_ENVIO,
      fce.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO,
      fce.ID_ACTIVIDAD_FUENTE,
      fce.ID_ACTIVIDAD_DESTINO,
      fce.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE,
      fce.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO,
      COALESCE(fce.ID_USUARIO_WORKFLOW_FUENTE, ''),
      COALESCE(fce.ID_USUARIO_WORKFLOW_DESTINO, ''),
      COALESCE(fce.Estado_evia_correo, 0),
      COALESCE(fce.Estado_soicita_autorizacion, 0),
      COALESCE(fce.Estado_soicita_autorizacion_firma_digital, 0),
      COALESCE(fce.Estado_copia_estructura, 0),
      COALESCE(fce.Estado_asigna_expediente, 0),
      COALESCE(fce.estado_firma_digital, 0),
      COALESCE(fce.estado_valida_balanceo, 0),
      COALESCE(fce.Estado_copia_estructura_total, 0)
    FROM estados_tarea_workflow etw
    LEFT JOIN wf_registro_conectores_actividades_envio_flujo_trabajo fce
      ON fce.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=etw.ID_FLUJO_TRABAJO
     AND fce.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=etw.ID_ACTIVIDAD_FLUJO_TRABAJO
    WHERE etw.Inicio_Tareas_Workflow_id_Tarea=${Number(taskId)}
    ORDER BY fce.ID_REGISTRO_ACTIVIDAD_ENVIO ASC
    LIMIT 20`);
  return {
    expectedWorkflowUserId: Number(workflowUserId),
    stateRows: stateRows.map((row) => ({
      idEstado: Number(row[0]),
      taskId: Number(row[1]),
      assignedUserId: row[2] === '' ? null : Number(row[2]),
      activityId: Number(row[3]),
      routeId: Number(row[4]),
      fechaSeleccion: row[5] || null,
      fechaFin: row[6] || null,
      estadoTarea: Number(row[7]),
      estadoActividadModuloRad: row[8] === '' ? null : Number(row[8]),
      flowId: Number(row[9]),
      flowActivityId: Number(row[10]),
      flowWorkflowUserId: Number(row[11])
    })),
    connectorRows: connectorRows.map((row) => ({
      connectorId: row[0] === '' ? null : Number(row[0]),
      sourceActivityId: row[1] === '' ? null : Number(row[1]),
      destinationActivityId: row[2] === '' ? null : Number(row[2]),
      routeId: row[3] === '' ? null : Number(row[3]),
      destinationActivityType: row[4],
      destinationGroupId: row[5] === '' ? null : Number(row[5]),
      rules: {
        response: Number(row[6]),
        authorization: Number(row[7]),
        signatureAuthorization: Number(row[8]),
        copyStructure: Number(row[9]),
        assignCaseFile: Number(row[10]),
        signature: Number(row[11]),
        balancing: Number(row[12])
      }
    })),
    flowConnectorRows: flowConnectorRows.map((row) => ({
      connectorId: row[0] === '' ? null : Number(row[0]),
      flowId: row[1] === '' ? null : Number(row[1]),
      sourceActivityId: row[2] === '' ? null : Number(row[2]),
      destinationActivityId: row[3] === '' ? null : Number(row[3]),
      sourceFlowActivityId: row[4] === '' ? null : Number(row[4]),
      destinationFlowActivityId: row[5] === '' ? null : Number(row[5]),
      sourceWorkflowUserId: row[6] === '' ? null : Number(row[6]),
      destinationWorkflowUserId: row[7] === '' ? null : Number(row[7]),
      rules: {
        response: Number(row[8]),
        authorization: Number(row[9]),
        signatureAuthorization: Number(row[10]),
        copyStructure: Number(row[11]),
        assignCaseFile: Number(row[12]),
        signature: Number(row[13]),
        balancing: Number(row[14]),
        completeCopy: Number(row[15])
      }
    }))
  };
}

function taskSnapshot(workflowConnection, taskId) {
  const rows = queryRows(workflowConnection, `
    SELECT
      id_Estado,
      Inicio_Tareas_Workflow_id_Tarea,
      COALESCE(id_usuario, ''),
      COALESCE(DATE_FORMAT(FECHA_SELECCION, '%Y-%m-%d %H:%i:%s'), ''),
      COALESCE(DATE_FORMAT(FECHA_FIN, '%Y-%m-%d %H:%i:%s'), ''),
      ESTADO_TAREA,
      Id_Actividad,
      COALESCE(Duracion_Seleccion_Fin, ''),
      COALESCE(TOTAL_DURACION_ACTIVIDAD, ''),
      COALESCE(ID_FLUJO_TRABAJO, 0),
      COALESCE(ID_ACTIVIDAD_FLUJO_TRABAJO, 0),
      COALESCE(ID_USUARIO_WORKFLOW_FLUJO_TRABAJO, 0)
    FROM estados_tarea_workflow
    WHERE Inicio_Tareas_Workflow_id_Tarea=${Number(taskId)}
    ORDER BY id_Estado`);
  return rows;
}

function idempotencyRows(workflowConnection, fixture, workflowUserId, idempotencyKey) {
  return queryRows(workflowConnection, `
    SELECT estado, COALESCE(id_tarea_sucesora, ''), COALESCE(id_log_workflow, ''), COALESCE(codigo_resultado, '')
    FROM workflow_terminaciones_idempotencia
    WHERE inicio_tareas_workflow_id_tarea=${Number(fixture.taskId)}
      AND id_usuario_workflow=${Number(workflowUserId)}
      AND operacion=1
      AND client_request_id='${sqlText(idempotencyKey)}'
    ORDER BY id_terminacion_idempotencia`);
}

function outboxRows(workflowConnection, idempotencyKey) {
  const exists = queryRows(workflowConnection, `
    SELECT COUNT(*)
    FROM information_schema.tables
    WHERE table_schema=DATABASE()
      AND table_name='workflow_event_outbox'`);
  if (Number(exists?.[0]?.[0] || 0) === 0) {
    return { tableExists: false, rows: [] };
  }
  return {
    tableExists: true,
    rows: queryRows(workflowConnection, `
      SELECT state, handler_key, event_name, phase
      FROM workflow_event_outbox
      WHERE idempotency_key='${sqlText(idempotencyKey)}'
      ORDER BY outbox_id`)
  };
}

function loadLiveConfig() {
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.auth = {
    ...config.auth,
    body: {
      ...(config.auth?.body || {}),
      IdEmpresa: Number(process.env.E2E_ID_EMPRESA || config.auth?.body?.IdEmpresa || 2),
      IdModulo: Number(process.env.E2E_ID_MODULO || config.auth?.body?.IdModulo || 12)
    }
  };
  config.probe = { ...(config.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000) };
  return config;
}

async function postTermination(client, config, token, fixture, idempotencyKey, data) {
  return client.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, `/api/workflow/tareas/${fixture.taskId}/terminaciones`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json',
      'Idempotency-Key': idempotencyKey
    },
    data
  });
}

function requestBody(fixture) {
  return {
    tokenVersion: fixture.tokenVersion,
    idConector: fixture.connectorId
  };
}

function errorCodes(response) {
  const errors = first(response.data, ['errors', 'Errors']);
  return Array.isArray(errors)
    ? errors.map((error) => first(error, ['code', 'Code'])).filter(Boolean)
    : [];
}

function metaStatus(response) {
  return first(first(response.data, ['meta', 'Meta']), ['status', 'Status']);
}

function requestId(response) {
  return first(first(response.data, ['meta', 'Meta']), ['requestId', 'RequestId']);
}

function responseData(response) {
  return first(response.data, ['data', 'Data']);
}

async function loginWithDiagnostic(config, client) {
  try {
    return await login(config, client);
  } catch (error) {
    if (error instanceof AuthError || error?.name === 'AuthError') {
      const response = error.details?.response || {};
      const body = response.data || null;
      const errors = first(body, ['errors', 'Errors']);
      const safe = {
        httpStatus: response.statusCode,
        durationMs: response.durationMs,
        request: {
          loginUrl: config.auth?.loginUrl,
          IdEmpresa: config.auth?.body?.IdEmpresa,
          IdModulo: config.auth?.body?.IdModulo,
          userProvided: Boolean(config.auth?.body?.User)
        },
        response: {
          success: first(body, ['success', 'Success']),
          message: first(body, ['message', 'Message']),
          errors: Array.isArray(errors)
            ? errors.map((item) => ({
              type: first(item, ['type', 'Type']),
              field: first(item, ['field', 'Field']),
              message: first(item, ['message', 'Message'])
            }))
            : []
        }
      };
      throw new AuthError(`Login failed with HTTP ${response.statusCode}. Diagnóstico=${JSON.stringify(safe)}`, {
        response
      });
    }
    throw error;
  }
}

function writeEvidence(evidence) {
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(evidence, null, 2));
  const rows = evidence.scenarios.map((scenario) =>
    `<tr><td>${scenario.name}</td><td>${scenario.status}</td><td>${scenario.expected}</td><td>${scenario.actualHttp ?? ''}</td><td>${scenario.error ?? scenario.errorCodes?.join(',') ?? ''}</td></tr>`)
    .join('');
  fs.writeFileSync(path.join(reportDir, 'report.html'),
    `<!doctype html><html><head><meta charset="utf-8"><title>SCRUM-378 E2E</title></head><body><h1>SCRUM-378: ${evidence.status}</h1><table><tr><th>Escenario</th><th>Estado</th><th>Esperado</th><th>HTTP</th><th>Detalle</th></tr>${rows}</table></body></html>`);
}

test('SCRUM-378 E2E live: eventos configurables protegidos y transición Workflow', {
  skip: RUN_LIVE ? false : 'set RUN_SCRUM378_EVENTOS_LIVE_E2E=1 para ejecutar contra API y DB reales'
}, async () => {
  required('E2E_USER', process.env.E2E_USER);
  required('E2E_PASSWORD', process.env.E2E_PASSWORD);

  const config = loadLiveConfig();
  const client = createHttpClient(config);
  const auth = await loginWithDiagnostic(config, client);
  const claims = decodeClaims(auth.token);
  const documentAlias = required('claim defaulalias', claim(claims, 'defaulalias'));
  const workflowAlias = required('claim defaulaliaswf', claim(claims, 'defaulaliaswf'));
  const usuarioId = Number(required('claim usuarioid', claim(claims, 'usuarioid')));
  const documentConnection = connectionString(documentAlias);
  const workflowConnection = connectionString(workflowAlias);
  const workflowUserId = resolveWorkflowUser(documentConnection, workflowConnection, usuarioId);

  const evidence = {
    schemaVersion: 1,
    issueKey: 'SCRUM-378',
    executedAtUtc: new Date().toISOString(),
    baseUrl: config.baseUrl,
    status: 'failed',
    preflight: {
      authenticated: true,
      loginModule: {
        IdEmpresa: config.auth.body.IdEmpresa,
        IdModulo: config.auth.body.IdModulo,
        expected: 'GESTOR DOCUMENTAL'
      },
      workflowUserId,
      preflightOnly: PREFLIGHT_ONLY
    },
    scenarios: []
  };

  let fixture;
  try {
    fixture = discoverTerminationFixture(workflowConnection, workflowUserId, { strictRules: RUN_MUTATING });
    evidence.preflight.fixture = fixture;
  } catch (error) {
    if (error.name !== 'BlockedError') throw error;
    evidence.status = 'blocked';
    evidence.scenarios.push({
      name: 'descubrimiento-fixture-terminable',
      status: 'blocked',
      expected: RUN_MUTATING
        ? RUN_BALANCING
          ? 'tarea con conector de balanceo para validar operación diferida sin mutación'
          : RUN_WORKFLOW_RESPONSIBLE
            ? 'tarea de flujo con usuario responsable para validar bloqueo gestionado sin mutación'
          : RUN_WORKFLOW_FLOW
            ? 'tarea de flujo de trabajo terminable estricta antes de ejecutar POST mutante'
            : 'tarea terminable normal estricta antes de ejecutar POST mutante'
        : 'tarea activa usable para validar contrato HTTP seguro',
      error: error.message
    });
    writeEvidence(evidence);
    console.log('SCRUM-378 PREFLIGHT\n' + JSON.stringify(evidence, null, 2));
    if (PREFLIGHT_ONLY) return;
    throw error;
  }

  if (PREFLIGHT_ONLY) {
    evidence.status = 'preflight_passed';
    evidence.scenarios.push({
      name: 'descubrimiento-fixture-terminable',
      status: 'passed',
      expected: RUN_MUTATING
        ? RUN_BALANCING
          ? 'fixture con balanceo encontrado sin ejecutar POST'
          : RUN_WORKFLOW_RESPONSIBLE
            ? 'fixture de flujo con usuario responsable encontrado sin ejecutar POST'
          : RUN_WORKFLOW_FLOW
            ? 'fixture de flujo de trabajo terminable estricto encontrado sin ejecutar POST'
            : 'fixture terminable estricto encontrado sin ejecutar POST'
        : 'fixture activo para contrato seguro encontrado sin ejecutar POST',
      fixture: {
        taskId: fixture.taskId,
        tokenVersion: fixture.tokenVersion,
        connectorId: fixture.connectorId,
        activityId: fixture.activityId,
        destinationActivityId: fixture.destinationActivityId,
        flowId: fixture.flowId,
        flowActivityId: fixture.flowActivityId,
        destinationFlowActivityId: fixture.destinationFlowActivityId || 0,
        responsibleDestination: fixture.responsibleDestination === true
      }
    });
    writeEvidence(evidence);
    console.log('SCRUM-378 PREFLIGHT\n' + JSON.stringify(evidence, null, 2));
    return;
  }

  const forbiddenKey = `scrum378-forbidden-${Date.now()}`;
  const beforeForbidden = taskSnapshot(workflowConnection, fixture.taskId);
  try {
    const forbiddenPayload = {
      ...requestBody(fixture),
      handlerKey: 'qa.injection.blocked',
      phase: 'BeforeTransition',
      assembly: 'Unexpected.Plugin',
      payload: { arbitrary: true }
    };
    const response = await postTermination(client, config, auth.token, fixture, forbiddenKey, forbiddenPayload);
    const afterForbidden = taskSnapshot(workflowConnection, fixture.taskId);
    assert.equal(response.statusCode, 400, JSON.stringify(response.data));
    assert.deepEqual(afterForbidden, beforeForbidden, 'rechazo de campos no permitidos no debe mutar la tarea');
    assert.equal(idempotencyRows(workflowConnection, fixture, workflowUserId, forbiddenKey).length, 0,
      'payload inválido no debe reservar idempotencia');
    evidence.scenarios.push({
      name: 'payload-con-campos-evento-no-permitidos-400-sin-escrituras',
      status: 'passed',
      expected: 'HTTP 400 y cero mutación',
      actualHttp: response.statusCode,
      errorCodes: errorCodes(response),
      requestId: requestId(response),
      stateUnchanged: true
    });
  } catch (error) {
    evidence.scenarios.push({
      name: 'payload-con-campos-evento-no-permitidos-400-sin-escrituras',
      status: error.name === 'BlockedError' ? 'blocked' : 'failed',
      expected: 'HTTP 400 y cero mutación',
      error: error.message
    });
  }

  if (!RUN_MUTATING) {
    evidence.scenarios.push({
      name: 'terminacion-real-idempotencia-y-outbox',
      status: 'skipped',
      expected: 'habilitar RUN_SCRUM378_MUTATING_E2E=1 para cerrar una tarea real en BD de prueba'
    });
  } else {
    const mutationKey = `scrum378-transition-${Date.now()}`;
    const beforeMutation = taskSnapshot(workflowConnection, fixture.taskId);
    try {
      const firstResponse = await postTermination(client, config, auth.token, fixture, mutationKey, requestBody(fixture));
      if (RUN_BALANCING) {
        const afterDeferred = taskSnapshot(workflowConnection, fixture.taskId);
        assert.equal(firstResponse.statusCode, 422, JSON.stringify(firstResponse.data));
        assert.deepEqual(afterDeferred, beforeMutation, 'balanceo diferido no debe mutar la tarea');
        assert.ok(errorCodes(firstResponse).includes('WORKFLOW_TRANSITION_KIND_NOT_SUPPORTED'), JSON.stringify(firstResponse.data));
        assert.equal(idempotencyRows(workflowConnection, fixture, workflowUserId, mutationKey).length, 0,
          'balanceo diferido no debe reservar idempotencia');
        evidence.scenarios.push({
          name: 'terminacion-balanceo-diferida-sin-mutacion',
          status: 'passed',
          expected: 'HTTP 422 WORKFLOW_TRANSITION_KIND_NOT_SUPPORTED y cero mutación',
          actualHttp: firstResponse.statusCode,
          errorCodes: errorCodes(firstResponse),
          requestId: requestId(firstResponse),
          stateUnchanged: true,
          fixture: {
            connectorId: fixture.connectorId,
            balancing: fixture.balancing
          }
        });
        evidence.status = evidence.scenarios.some((scenario) => scenario.status === 'failed') ? 'failed'
          : evidence.scenarios.some((scenario) => scenario.status === 'blocked') ? 'blocked'
            : 'passed';
        writeEvidence(evidence);
        console.log('SCRUM-378 E2E LIVE\n' + JSON.stringify(evidence, null, 2));
        assert.equal(evidence.status, 'passed', 'E2E balanceo SCRUM-378 debe pasar como operación diferida sin mutación');
        return;
      }
      if (RUN_WORKFLOW_RESPONSIBLE) {
        const afterManagedDestination = taskSnapshot(workflowConnection, fixture.taskId);
        assert.equal(firstResponse.statusCode, 409, JSON.stringify(firstResponse.data));
        assert.deepEqual(afterManagedDestination, beforeMutation, 'flujo con usuario responsable no soportado no debe mutar la tarea');
        assert.ok(errorCodes(firstResponse).includes('WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE'), JSON.stringify(firstResponse.data));
        assert.equal(idempotencyRows(workflowConnection, fixture, workflowUserId, mutationKey).length, 0,
          'flujo responsable no soportado no debe reservar idempotencia');
        evidence.scenarios.push({
          name: 'terminacion-flujo-usuario-responsable-no-implementada-sin-mutacion',
          status: 'passed',
          expected: 'HTTP 409 WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE y cero mutación',
          actualHttp: firstResponse.statusCode,
          errorCodes: errorCodes(firstResponse),
          requestId: requestId(firstResponse),
          stateUnchanged: true,
          fixture: {
            connectorId: fixture.connectorId,
            destinationActivityId: fixture.destinationActivityId,
            destinationActivityType: fixture.destinationActivityType,
            flowId: fixture.flowId,
            flowActivityId: fixture.flowActivityId,
            destinationFlowActivityId: fixture.destinationFlowActivityId
          }
        });
        evidence.status = evidence.scenarios.some((scenario) => scenario.status === 'failed') ? 'failed'
          : evidence.scenarios.some((scenario) => scenario.status === 'blocked') ? 'blocked'
            : 'passed';
        writeEvidence(evidence);
        console.log('SCRUM-378 E2E LIVE\n' + JSON.stringify(evidence, null, 2));
        assert.equal(evidence.status, 'passed', 'E2E flujo usuario responsable SCRUM-378 debe pasar como bloqueo controlado sin mutación');
        return;
      }
      assert.equal(firstResponse.statusCode, 200, JSON.stringify(firstResponse.data));
      assert.equal(first(firstResponse.data, ['success', 'Success']), true, JSON.stringify(firstResponse.data));
      assert.equal(metaStatus(firstResponse), 'completed');
      const data = responseData(firstResponse);
      assert.equal(first(data, ['idTareaCerrada', 'IdTareaCerrada']), fixture.taskId);
      const successorStateId = Number(first(data, ['idTareaSucesora', 'IdTareaSucesora']));
      assert.ok(successorStateId > 0, 'debe crear estado sucesor');

      const afterMutation = taskSnapshot(workflowConnection, fixture.taskId);
      assert.notDeepEqual(afterMutation, beforeMutation, 'la terminación real debe mutar la tarea');
      assert.equal(afterMutation.length, beforeMutation.length + 1,
        'la transición normal debe agregar un estado sucesor bajo la misma tarea');
      assert.ok(afterMutation.some((row) => Number(row[0]) === fixture.tokenVersion && row[4] && row[7] !== '' && row[8] !== ''),
        'la fila cerrada debe registrar FECHA_FIN');
      assert.ok(afterMutation.some((row) => Number(row[0]) === successorStateId && Number(row[1]) === fixture.taskId && !row[4]),
        'el sucesor debe ser un nuevo estado activo bajo la misma Inicio_Tareas_Workflow_id_Tarea');
      if (RUN_WORKFLOW_FLOW) {
        assert.ok(afterMutation.some((row) =>
          Number(row[0]) === successorStateId
          && Number(row[9]) === fixture.flowId
          && Number(row[10]) === fixture.destinationFlowActivityId),
        'el sucesor de flujo debe conservar ID_FLUJO_TRABAJO y avanzar a la actividad de flujo destino');
      }

      const persisted = idempotencyRows(workflowConnection, fixture, workflowUserId, mutationKey);
      assert.equal(persisted.length, 1, 'debe persistir una única reserva idempotente completada');
      assert.equal(persisted[0][0], 'COMPLETED');
      assert.equal(dbNumber(persisted[0][1]), successorStateId, 'idempotencia debe guardar el estado sucesor');

      const replay = await postTermination(client, config, auth.token, fixture, mutationKey, requestBody(fixture));
      assert.equal(replay.statusCode, 200, JSON.stringify(replay.data));
      assert.equal(metaStatus(replay), 'replayed');
      assert.deepEqual(responseData(replay), responseData(firstResponse), 'replay debe devolver resultado canónico');

      const outbox = outboxRows(workflowConnection, mutationKey);
      evidence.scenarios.push({
        name: 'terminacion-real-idempotencia-y-outbox',
        status: 'passed',
        expected: 'HTTP 200 completed, replay 200, idempotencia COMPLETED',
        actualHttp: firstResponse.statusCode,
        replayHttp: replay.statusCode,
        requestId: requestId(firstResponse),
        replayRequestId: requestId(replay),
        idempotencyRows: persisted,
        outbox
      });
    } catch (error) {
      evidence.scenarios.push({
        name: 'terminacion-real-idempotencia-y-outbox',
        status: error.name === 'BlockedError' ? 'blocked' : 'failed',
        expected: 'HTTP 200 completed, replay 200, idempotencia COMPLETED',
        error: error.message,
        snapshotBefore: beforeMutation,
        snapshotAfter: taskSnapshot(workflowConnection, fixture.taskId),
        idempotencyRows: idempotencyRows(workflowConnection, fixture, workflowUserId, mutationKey),
        outbox: outboxRows(workflowConnection, mutationKey)
      });
    }
  }

  evidence.status = evidence.scenarios.some((scenario) => scenario.status === 'failed') ? 'failed'
    : evidence.scenarios.some((scenario) => scenario.status === 'blocked') ? 'blocked'
      : evidence.scenarios.some((scenario) => scenario.status === 'skipped') ? 'passed_without_mutation'
        : 'passed';
  writeEvidence(evidence);
  console.log('SCRUM-378 E2E LIVE\n' + JSON.stringify(evidence, null, 2));

  if (RUN_MUTATING) {
    assert.equal(evidence.status, 'passed', 'E2E mutante SCRUM-378 debe pasar completamente');
  } else {
    assert.ok(['passed_without_mutation', 'passed'].includes(evidence.status),
      'E2E seguro SCRUM-378 debe pasar o informar mutación omitida');
  }
});
