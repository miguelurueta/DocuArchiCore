const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const { login } = require('./auth');
const { loadConfig } = require('./config');
const { createHttpClient } = require('./httpClient');

const agentRoot = path.resolve(__dirname, '..');
const repoRoot = path.resolve(agentRoot, '..', '..');

function required(name, value) {
  if (value === undefined || value === null || value === '') throw new Error(`Precondición faltante: ${name}`);
  return value;
}

function loadEnv(file) {
  if (!fs.existsSync(file)) return;
  for (const line of fs.readFileSync(file, 'utf8').split(/\r?\n/)) {
    const match = line.match(/^\s*([^#][^=]*)=(.*)$/);
    if (!match) continue;
    const name = match[1].trim();
    if (!process.env[name]) process.env[name] = match[2].trim().replace(/^['"]|['"]$/g, '');
  }
}

function first(value, names) {
  if (!value || typeof value !== 'object') return undefined;
  const key = Object.keys(value).find((candidate) => names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? value[key] : undefined;
}

function decodeClaims(token) {
  const payload = required('payload JWT', String(token).split('.')[1]);
  return JSON.parse(Buffer.from(payload.replace(/-/g, '+').replace(/_/g, '/'), 'base64').toString('utf8'));
}

function connectionString(alias) {
  const apiRoot = process.env.SCRUM419_API_REPO || path.join(repoRoot, '..', 'DocuArchi.Api');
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
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(__dirname, 'mysqlQuery.ps1')
  ], {
    input: sql,
    encoding: 'utf8',
    env: { ...process.env, SCRUM307_MYSQL_CONNECTION_STRING: required('conexión Workflow', connection) },
    stdio: ['pipe', 'pipe', 'pipe']
  }).trim();
  return output ? output.split(/\r?\n/).map((line) => line.split('\t')) : [];
}

function safeIdentifier(value) {
  if (!/^[A-Za-z_][A-Za-z0-9_]*$/.test(value)) throw new Error(`Identificador no permitido: ${value}`);
  return value;
}

async function main() {
  loadEnv(process.env.E2E_ENV_FILE || path.join(agentRoot, '.env'));
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const radicado = String(required('SCRUM419_RADICADO', process.env.SCRUM419_RADICADO));
  if (!/^\d{6,30}$/.test(radicado)) throw new Error('SCRUM419_RADICADO inválido');
  const config = loadConfig(process.env.E2E_CONFIG || path.join(agentRoot, 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  const client = createHttpClient(config);
  const auth = await login(config, client);
  const claims = decodeClaims(auth.token);
  const alias = required('claim defaulaliaswf', first(claims, ['defaulaliaswf']));
  const radicacionAlias = required('claim defaulalias', first(claims, ['defaulalias']));
  const managementUserId = Number(required('claim usuarioid', first(claims, ['usuarioid', 'uid'])));
  const connection = connectionString(alias);
  const radicacionConnection = connectionString(radicacionAlias);
  const identity = queryRows(connection, `SELECT idU_suario, Grupos_Workflow_Id_Grupo FROM usuario_workflow
    WHERE Relacion_Gestion=${managementUserId} LIMIT 2`);
  if (identity.length !== 1) throw new Error('El usuario autenticado no resuelve una identidad Workflow unívoca');
  const userId = Number(identity[0][0]);
  const workflowGroupId = Number(identity[0][1]);
  const availableTables = new Map(queryRows(connection, "SHOW TABLES LIKE 'DAT_ADIC_TAR%'")
    .map((row) => [String(row[0]).toLowerCase(), row[0]]));
  const tables = queryRows(connection, `SELECT DISTINCT rw.NOMBRE_RUTA
      FROM estados_tarea_workflow etw
      INNER JOIN rutas_workflow rw
        ON rw.ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
      WHERE etw.FECHA_FIN IS NULL AND etw.ESTADO_TAREA=0`)
    .map((row) => availableTables.get(`dat_adic_tar${String(row[0])}`.toLowerCase()))
    .filter(Boolean);
  const matches = [];
  for (const table of tables) {
    if (!/^DAT_ADIC_TAR[A-Za-z_][A-Za-z0-9_]*$/i.test(table)) continue;
    const safeTable = safeIdentifier(table);
    const rows = queryRows(connection, `SELECT dat.INICIO_TAREAS_WORKFLOW_ID_TAREA, etw.id_Estado,
        etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta, rw.NOMBRE_RUTA, etw.Id_Actividad,
        COALESCE(etw.Id_Usuario,0), COALESCE(etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,0),
        COALESCE(etw.ID_FLUJO_TRABAJO,0), COALESCE(etw.ID_ACTIVIDAD_FLUJO_TRABAJO,0),
        COALESCE(dat.FLUJO_TRABAJO_WF,0),
        CASE WHEN etw.FECHA_SELECCION IS NULL THEN 0 ELSE 1 END,
        CASE WHEN etw.FECHA_FIN IS NULL THEN 0 ELSE 1 END, etw.ESTADO_TAREA
      FROM ${safeTable} dat
      INNER JOIN estados_tarea_workflow etw
        ON etw.Inicio_Tareas_Workflow_id_Tarea=dat.INICIO_TAREAS_WORKFLOW_ID_TAREA
      INNER JOIN rutas_workflow rw
        ON rw.ID_RUTA=etw.Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta
      WHERE dat.RADICADO='${radicado}' ORDER BY etw.id_Estado DESC`);
    for (const row of rows) matches.push({ table: safeTable, taskId: Number(row[0]), stateId: Number(row[1]),
      routeId: Number(row[2]), routeName: row[3], activityId: Number(row[4]), directOwner: Number(row[5]),
      flowOwner: Number(row[6]), flowId: Number(row[7]), flowActivityId: Number(row[8]),
      dataFlowId: Number(row[9]), selected: Number(row[10]) === 1,
      closed: Number(row[11]) === 1, taskStatus: Number(row[12]) });
  }
  for (const match of matches) {
    const routeConnectorSql = `SELECT conector.id_actividades_disponibles_envio, destino.ID_ACTIVIDAD,
        destino.NOMBRE_ACTIVIDAD, conector.Estado_evia_correo,
        conector.Estado_soicita_autorizacion, conector.Estado_soicita_autorizacion_firma_digital,
        conector.Estado_copia_estructura, conector.Estado_asigna_expediente,
        conector.estado_firma_digital, conector.estado_valida_balanceo, 0
      FROM grupos_workflow origen
      INNER JOIN actividades_disponibles_envio conector
        ON conector.Listado_Actividades_Workflow_Id_Actividad=origen.ID_ACTIVIDAD
      INNER JOIN listado_actividades_workflow destino
        ON destino.ID_ACTIVIDAD=conector.Id_Actividad_Siguiente
      WHERE origen.ID_GRUPO=${workflowGroupId} AND origen.ID_ACTIVIDAD=${match.activityId}
        AND conector.id_Ruta=${match.routeId} AND destino.RUTAS_WORKFLOW_ID_RUTA=${match.routeId}`;
    const connectorSql = match.dataFlowId > 0
      ? `SELECT conector.ID_REGISTRO_ACTIVIDAD_ENVIO, destino.listado_actividades_workflow_id_Actividad,
          actividad.NOMBRE_ACTIVIDAD, conector.Estado_evia_correo,
          conector.Estado_soicita_autorizacion, conector.Estado_soicita_autorizacion_firma_digital,
          conector.Estado_copia_estructura, conector.Estado_asigna_expediente,
          conector.estado_firma_digital, conector.estado_valida_balanceo,
          conector.Estado_copia_estructura_total
        FROM wf_registro_conectores_actividades_envio_flujo_trabajo conector
        INNER JOIN wf_registro_actividaes_flujos_trabajo destino
          ON destino.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=conector.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO
         AND destino.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=conector.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO
        INNER JOIN listado_actividades_workflow actividad
          ON actividad.ID_ACTIVIDAD=destino.listado_actividades_workflow_id_Actividad
        WHERE conector.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=${match.dataFlowId}
          AND conector.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=${match.flowActivityId}
          AND (conector.ID_USUARIO_WORKFLOW_FUENTE IS NULL OR conector.ID_USUARIO_WORKFLOW_FUENTE=0
            OR conector.ID_USUARIO_WORKFLOW_FUENTE=${userId})`
      : routeConnectorSql;
    match.connectors = queryRows(connection, connectorSql).map((row) => ({
      connectorId: Number(row[0]), destinationActivityId: Number(row[1]), destinationName: row[2],
      sendsEmail: Number(row[3]), requiresAuthorization: Number(row[4]),
      requiresDigitalSignatureAuthorization: Number(row[5]), copiesStructure: Number(row[6]),
      assignsCaseFile: Number(row[7]), requiresDigitalSignature: Number(row[8]),
      validatesBalancing: Number(row[9]), copiesCompleteStructure: Number(row[10])
    }));
    match.routeConnectorsIfFlowDisabled = queryRows(connection, routeConnectorSql).map((row) => ({
      connectorId: Number(row[0]), destinationActivityId: Number(row[1]), destinationName: row[2],
      sendsEmail: Number(row[3]), requiresAuthorization: Number(row[4]),
      requiresDigitalSignatureAuthorization: Number(row[5]), copiesStructure: Number(row[6]),
      assignsCaseFile: Number(row[7]), requiresDigitalSignature: Number(row[8]),
      validatesBalancing: Number(row[9]), copiesCompleteStructure: Number(row[10])
    }));
    const destinationActivityId = match.connectors[0]?.destinationActivityId || 0;
    const metadata = destinationActivityId > 0 ? queryRows(connection, `SELECT agw.Nombre_tipo_actividad
      FROM listado_actividades_workflow law
      INNER JOIN actividades_generales_workflow agw
        ON agw.Id_Actividad_General=law.Actividades_Generales_Workflow_Id_Actividad_General
      WHERE law.Id_Actividad=${destinationActivityId}`) : [];
    const routeConfig = queryRows(connection, `SELECT clr.Nombre_Campo
      FROM rutas_workflow rw INNER JOIN configuracion_listado_ruta clr
        ON clr.Rutas_Workflow_id_Ruta=rw.ID_RUTA AND clr.campo_radicado=1
      WHERE rw.ID_RUTA=${match.routeId}`);
    const registry = queryRows(radicacionConnection, `SELECT Nombre_plantilla_radicado
      FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='${radicado}'`);
    const virtual = { destinationActivityType: metadata.map((row) => row[0]),
      routeRadicadoFields: routeConfig.map((row) => row[0]),
      registryTemplates: registry.map((row) => row[0]) };
    if (registry.length === 1 && /^[A-Za-z_][A-Za-z0-9_]*$/.test(registry[0][0])) {
      const template = registry[0][0];
      const responsible = queryRows(radicacionConnection,
        `SELECT Destinatario_Externo_id_Dest_Ext FROM ${template} WHERE Consecutivo_Rad='${radicado}'`);
      virtual.internalResponsibleIds = responsible.map((row) => Number(row[0]));
      if (responsible.length === 1 && Number(responsible[0][0]) > 0) {
        const relation = queryRows(radicacionConnection, `SELECT Relacion_Workflow FROM remit_dest_interno
          WHERE id_Remit_Dest_Int=${Number(responsible[0][0])}`);
        virtual.workflowRelations = relation.map((row) => Number(row[0]));
        if (relation.length === 1 && Number(relation[0][0]) > 0) {
          const destination = queryRows(connection, `SELECT Grupos_Workflow_Id_Grupo, ESTADO_USUARIO
            FROM usuario_workflow WHERE idU_suario=${Number(relation[0][0])}`);
          virtual.destinationUsers = destination.map((row) => ({ groupId: Number(row[0]), active: Number(row[1]) }));
          if (destination.length === 1 && Number(destination[0][0]) > 0) {
            virtual.destinationGroupActivities = queryRows(connection, `SELECT ID_ACTIVIDAD
              FROM grupos_workflow WHERE ID_GRUPO=${Number(destination[0][0])}
                AND Rutas_Workflow_id_Ruta=${match.routeId}`).map((row) => Number(row[0]));
          }
        }
      }
    }
    match.virtualDestinationDiagnostic = virtual;
  }
  const active = matches.filter((row) => row.selected && !row.closed && row.taskStatus === 0);
  process.stdout.write(`${JSON.stringify({ radicado, authenticatedManagementUserId: managementUserId,
    authenticatedWorkflowUserId: userId, workflowAlias: alias, radicacionAlias,
    matchCount: matches.length, activeCount: active.length, matches, active }, null, 2)}\n`);
}

main().catch((error) => {
  process.stderr.write(`${error.stack || error.message}\n`);
  process.exitCode = 1;
});
