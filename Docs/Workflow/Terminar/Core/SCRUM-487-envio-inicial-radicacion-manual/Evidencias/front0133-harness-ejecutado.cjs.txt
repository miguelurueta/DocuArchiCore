'use strict';
// Una terminación autorizada del radicado del usuario; nunca repite un POST incierto.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const { readBatch, configString, startApi, detenerApisPropias, owned } = require('./run-scrum485-real.cjs');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const raiz = path.resolve(__dirname, '../..'), api = path.resolve(raiz, '../DocuArchi.Api');
const carpeta = path.join(raiz, 'Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/Evidencias');
const informe = path.join(carpeta, 'e2e-front0133-terminacion-asignacion.json');
const intencion = path.join(raiz, '.tmp/terminacion-0133-1119-managed-intencion.json');
const objetivo = Object.freeze({ radicado: '2600456700133', documento: 1026, estadoDA: 305,
  tarea: 1119, estadoWF: 2806, tramite: 3, flujo: 0, nodoOrigen: 0,
  nodoDestino: 0, actividadDestino: 115, grupoDestino: 62, usuarioDestino: 135,
  responsableGestion: 144, respuesta: 753 });
const campo = (objeto, nombre) => objeto?.[Object.keys(objeto || {}).find(k => k.toLowerCase() === nombre.toLowerCase())];
const hash = valor => crypto.createHash('sha256').update(Buffer.isBuffer(valor) ? valor : JSON.stringify(valor)).digest('hex');
const exigir = (condicion, codigo) => { if (!condicion) throw Error(codigo); };
const evidencia = { issueKey: 'SCRUM-487', requirement: 'RQ-01/RQ-03/RQ-05', status: 'pending',
  startedAtUtc: new Date().toISOString(), environment: 'Production', objetivo, postAttempts: 0,
  authorization: 'Usuario solicita crear y ejecutar E2E para terminar2600456700133 y comprobar su asignación.',
  scope: 'Una política con preview gestionado y como máximo un POST de terminación; sin conector manual, alta, carga, selección SQL, reparación ni continuación.',
  http: [], checks: [], limitations: ['Sin navegador ni aceptación visual del legado.',
    'Correo externo desactivado solo para el proceso propio.', 'No certifica toda la matriz E2E487 ni corrige SCRUM-490.'] };
function guardar() {
  fs.mkdirSync(carpeta, { recursive: true });
  fs.writeFileSync(informe, JSON.stringify(evidencia, null, 2) + '\n');
}
function comprobar(codigo, condicion) {
  evidencia.checks.push({ code: codigo, passed: !!condicion }); guardar(); exigir(condicion, codigo);
}
function resumirHttp(operacion, respuesta) {
  const meta = campo(respuesta.data, 'meta');
  return { operation: operacion, status: respuesta.statusCode, success: campo(respuesta.data, 'success'),
    durationMs: respuesta.durationMs, requestId: campo(meta, 'RequestId'),
    errors: (campo(respuesta.data, 'errors') || []).map(e => ({ code: campo(e, 'Code'),
      field: campo(e, 'Field'), userMessage: campo(e, 'UserMessage') })) };
}
function resumirEstado(estado) {
  return Object.fromEntries(['id_Estado', 'Inicio_Tareas_Workflow_id_Tarea', 'Id_Actividad', 'Id_Usuario',
    'Fecha_Inicio', 'Fecha_Seleccion', 'Fecha_Fin', 'Estado_Tarea', 'ID_FLUJO_TRABAJO',
    'ID_ACTIVIDAD_FLUJO_TRABAJO', 'ID_USUARIO_WORKFLOW_FLUJO_TRABAJO', 'ESTADO_ACTIVIDA_MODULO_RAD']
    .map(k => [k, campo(estado, k)]));
}
async function ejecutar() {
  exigir(process.argv.includes('--current-test-db'), 'CURRENT_TEST_DB_REQUIRED');
  exigir(!fs.existsSync(intencion), 'INTENT_EXISTS_RECONCILE_DO_NOT_REPEAT');
  require('dotenv').config({ path: path.join(__dirname, '.env'), quiet: true });
  for (const prefijo of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA'])
    for (const clave of ['USER', 'PASSWORD']) process.env[prefijo + '_' + clave] ||= process.env['E2E_' + clave];
  process.env.SCRUM307_MYSQL_DATA_DLL ||= path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  const conexiones = {}, jwt = {};
  for (const archivo of ['appsettings.json', 'appsettings.Development.json']) {
    const texto = fs.readFileSync(path.join(api, archivo), 'utf8');
    for (const alias of ['DA', 'WF']) conexiones[alias] = configString(texto, 'MySqlConnection_' + alias) || conexiones[alias];
    const seccion = texto.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (seccion) for (const clave of ['Key', 'Issuer', 'Audience']) jwt[clave] = configString(seccion[1], clave) || jwt[clave];
  }
  fs.mkdirSync(owned, { recursive: true });
  const consultasDA = [
    "SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='2600456700133'",
    "SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='2600456700133' ORDER BY id_estado_radicado",
    "SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='2600456700133'",
    "SELECT * FROM ra_respuesta_radicado WHERE RADICADO='2600456700133'",
    "SELECT ID,ID_TIPODOCUMENTO FROM CORRESPO WHERE NUMERORADICA='2600456700133'"
  ];
  const consultasWF = [
    'SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=1119',
    'SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=1119 ORDER BY id_Estado',
    'SELECT * FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=1119 ORDER BY id_terminacion_idempotencia',
    'SELECT * FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=1119 ORDER BY id_log_workflow',
    'SELECT * FROM DAT_ADIC_TARCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=1119'
  ];
  const antesDA = readBatch(conexiones.DA, consultasDA), antesWF = readBatch(conexiones.WF, consultasWF);
  const origen = antesWF[1].filter(e => campo(e, 'Fecha_Fin') == null);
  comprobar('TARGET_STILL_ACTIVE_AND_UNIQUE', antesDA[0].length === 1 && antesDA[1].length === 1
    && Number(campo(antesDA[0][0], 'id_Radicado')) === objetivo.documento
    && Number(campo(antesDA[1][0], 'id_estado_radicado')) === objetivo.estadoDA
    && Number(campo(antesDA[0][0], 'tipo_doc_entrante_id_tipo_doc_entrante')) === objetivo.tramite
    && Number(campo(antesDA[1][0], 'estado')) === 0 && Number(campo(antesDA[1][0], 'id_tarea_workflow')) === objetivo.tarea);
  comprobar('SOURCE_VERSION_OWNER_FLOW_AND_SELECTION', antesWF[1].length === 1 && origen.length === 1
    && Number(campo(origen[0], 'id_Estado')) === objetivo.estadoWF && Number(campo(origen[0], 'Id_Usuario')) === 137
    && campo(origen[0], 'Fecha_Seleccion') != null && Number(campo(origen[0], 'Estado_Tarea')) === 0
    && Number(campo(origen[0], 'Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta')) === 9
    && Number(campo(origen[0], 'ID_FLUJO_TRABAJO')) === objetivo.flujo
    && Number(campo(origen[0], 'ID_ACTIVIDAD_FLUJO_TRABAJO')) === objetivo.nodoOrigen
    && Number(campo(origen[0], 'ESTADO_ACTIVIDA_MODULO_RAD')) === 1 && antesWF[2].length === 0);
  const [usuarios, grupos] = readBatch(conexiones.WF, [
    'SELECT idU_suario,login_Usuario,Relacion_Gestion,Grupos_Workflow_Id_Grupo,Grupos_Workflow_Rutas_Workflow_id_Ruta,ESTADO_USUARIO FROM usuario_workflow WHERE idU_suario=135',
    'SELECT Id_Grupo,Rutas_Workflow_id_Ruta,id_Actividad,Estado_Grupo FROM grupos_workflow WHERE Id_Grupo=62'
  ]);
  comprobar('RESPONSE_AND_MANAGED_DESTINATION_CONFIGURED', antesDA[3].length === 1
    && Number(campo(antesDA[3][0], 'ID_RESPUESTA_RADICADO')) === objetivo.respuesta
    && Number(campo(antesDA[3][0], 'ID_REMIT_DEST_INT')) === objetivo.responsableGestion
    && Number(campo(antesDA[3][0], 'ID_TAREA_WF')) === objetivo.tarea
    && Number(campo(antesDA[3][0], 'ID_RUTA_WF')) === 9
    && usuarios.length === 1 && Number(campo(usuarios[0], 'idU_suario')) === objetivo.usuarioDestino
    && Number(campo(usuarios[0], 'Relacion_Gestion')) === objetivo.responsableGestion
    && Number(campo(usuarios[0], 'Grupos_Workflow_Id_Grupo')) === objetivo.grupoDestino
    && Number(campo(usuarios[0], 'Grupos_Workflow_Rutas_Workflow_id_Ruta')) === 9
    && Number(campo(usuarios[0], 'ESTADO_USUARIO')) === 1 && grupos.length === 1
    && Number(campo(grupos[0], 'id_Actividad')) === objetivo.actividadDestino
    && Number(campo(grupos[0], 'Rutas_Workflow_id_Ruta')) === 9
    && Number(campo(grupos[0], 'Estado_Grupo')) === 1);
  evidencia.before = { workflow: resumirEstado(origen[0]), documentCount: antesDA[4].length,
    destinationGroupId: objetivo.grupoDestino, destinationIdentity: usuarios };
  evidencia.snapshots = { beforeDA: hash(antesDA), beforeWF: hash(antesWF) };
  evidencia.binaryProvenance = ['DocuArchi.Api', 'MiApp.Services', 'MiApp.Repository', 'MiApp.Models']
    .map(nombre => ({ name: nombre, sha256: hash(fs.readFileSync(path.join(api, 'bin/Debug/net10.0', nombre + '.dll'))) }));
  for (const nombre of ['MiApp.Services', 'MiApp.Repository']) comprobar('RUNTIME_MATCHES_' + nombre.replaceAll('.', '_'),
    hash(fs.readFileSync(path.join(api, 'bin/Debug/net10.0', nombre + '.dll')))
      === hash(fs.readFileSync(path.join(raiz, '..', nombre, 'bin/Debug/net10.0', nombre + '.dll'))));
  evidencia.sourceEvidence = ['../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs',
    '../MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs',
    '../MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs',
    '../MiApp.Services/Service/Workflow/Terminar/WorkflowManagedDestinationResolver.cs',
    '../MiApp.Services/Service/Workflow/Terminar/WorkflowManagedResponseEvaluator.cs']
    .map(archivo => ({ path: archivo, sha256: hash(fs.readFileSync(path.join(raiz, archivo))) }));
  evidencia.harnessSha256 = hash(fs.readFileSync(__filename)); guardar();
  const overrides = { ConnectionStrings__MySqlConnection_DA: conexiones.DA, ConnectionStrings__MySqlConnection_WF: conexiones.WF,
    DefaultDbAlias: 'DA', DbEngine: 'mysql', Logging__EventLog__LogLevel__Default: 'None',
    FeatureFlags__RADICACION_TERMINATION_POLICY: 'true', EmailDispatch__EnableDispatchService: 'false' };
  for (const [clave, valor] of Object.entries(jwt)) overrides['Jwt__' + clave] = valor;
  const servidor = await startApi('front0133-termination', 'Production', overrides);
  const configuracion = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager');
  configuracion.baseUrl = servidor.baseUrl; configuracion.probe = { ...configuracion.probe, timeoutMs: 60000, disableKeepAlive: true };
  const cliente = createHttpClient(configuracion);
  let autenticacion; try { autenticacion = await login(configuracion, cliente); } catch { throw Error('REAL_LOGIN_FAILED'); }
  const claims = JSON.parse(Buffer.from(autenticacion.token.split('.')[1], 'base64url').toString('utf8'));
  comprobar('REAL_AUTHENTICATED_ACTOR', Number(campo(claims, 'usuarioid')) === 141
    && Number(campo(claims, 'IdUsuarioWorkflow')) === 137 && campo(claims, 'defaulalias') === 'DA' && campo(claims, 'defaulaliaswf') === 'WF');
  const headers = { Authorization: 'Bearer ' + autenticacion.token };
  const politica = await cliente.request({ method: 'GET', url: servidor.baseUrl + '/api/radicacion/estados/305/politica-terminacion', headers });
  evidencia.http.push(resumirHttp('managed-policy-and-preview', politica)); guardar();
  const policy = politica.data?.data, workflow = campo(policy, 'Workflow');
  comprobar('POLICY_MANAGED_DESTINATION_FRESH', politica.statusCode === 200 && politica.data?.success === true
    && campo(policy, 'Mode') === 'WorkflowManagedDestination' && Number(campo(workflow, 'TaskId')) === objetivo.tarea
    && Number(campo(workflow, 'TokenVersion')) === objetivo.estadoWF);
  const preview = campo(workflow, 'ManagedDestinationPreview'), next = campo(policy, 'NextAction');
  const previewToken = campo(preview, 'PreviewToken'), policyVersion = campo(policy, 'PolicyVersion');
  comprobar('MANAGED_PREVIEW_AND_COMMAND_COMPLETE', typeof previewToken === 'string' && previewToken.length > 0
    && typeof policyVersion === 'string' && policyVersion.length > 0
    && typeof campo(preview, 'DestinationLabel') === 'string' && campo(preview, 'DestinationLabel').length > 0
    && campo(next, 'CommandUri') === '/api/workflow/tareas/1119/terminaciones'
    && campo(next, 'Operation') === 'CompleteWorkflowTask');
  evidencia.preview = { tokenVersion: objetivo.estadoWF, policyVersion,
    destinationLabel: campo(preview, 'DestinationLabel'), hasOpaquePreviewToken: true };
  if (!process.argv.includes('--execute-authorized')) { evidencia.status = 'preflight_passed_no_mutations'; guardar(); return; }
  comprobar('TARGET_UNCHANGED_BEFORE_POST', hash(readBatch(conexiones.DA, consultasDA)) === hash(antesDA)
    && hash(readBatch(conexiones.WF, consultasWF)) === hash(antesWF));
  const idempotencyKey = crypto.randomUUID(), correlationId = crypto.randomUUID();
  const body = { tokenVersion: objetivo.estadoWF, policyVersion, managedDestinationPreviewToken: previewToken };
  fs.writeFileSync(intencion, JSON.stringify({ objetivo, idempotencyKey, body,
    postStartedAtUtc: new Date().toISOString(), report: path.relative(raiz, informe) }, null, 2), { flag: 'wx' });
  evidencia.postAttempts = 1; guardar();
  const respuesta = await cliente.request({ method: 'POST', url: servidor.baseUrl + '/api/workflow/tareas/1119/terminaciones',
    headers: { ...headers, 'Content-Type': 'application/json', 'Idempotency-Key': idempotencyKey, 'X-Correlation-ID': correlationId }, data: body });
  evidencia.http.push(resumirHttp('terminate', respuesta));
  const notificacion = campo(respuesta.data?.data, 'notificacion');
  evidencia.notification = notificacion ? { state: campo(notificacion, 'estado'), alarmCode: campo(notificacion, 'codigoAlarma') } : null; guardar();
  const despuesDA = readBatch(conexiones.DA, consultasDA), despuesWF = readBatch(conexiones.WF, consultasWF);
  fs.writeFileSync(path.join(owned, 'front0133-snapshots-private.json'), JSON.stringify({ antesDA, antesWF, despuesDA, despuesWF }, null, 2));
  evidencia.snapshots.afterDA = hash(despuesDA); evidencia.snapshots.afterWF = hash(despuesWF);
  evidencia.after = { radicationStates: despuesDA[1].map(r => ({ id: campo(r, 'id_estado_radicado'), state: campo(r, 'estado'), task: campo(r, 'id_tarea_workflow') })),
    workflowStates: despuesWF[1].map(resumirEstado), idempotency: despuesWF[2].map(r => ({ state: campo(r, 'estado'), radicationUpdated: campo(r, 'radicacion_actualizada') })),
    auditCount: despuesWF[3].length, documentCount: despuesDA[4].length };
  if (respuesta.statusCode !== 200 || respuesta.data?.success !== true) {
    evidencia.status = respuesta.statusCode === 0 ? 'transport_uncertain_reconcile_before_retry'
      : hash(antesDA) === hash(despuesDA) && hash(antesWF) === hash(despuesWF) ? 'rejected_without_target_changes' : 'rejected_with_changes_reconcile';
    guardar(); process.exitCode = 1; return;
  }
  comprobar('HTTP_200_TERMINATION', true);
  const cerrado = despuesWF[1].find(e => Number(campo(e, 'id_Estado')) === objetivo.estadoWF);
  const nuevos = despuesWF[1].filter(e => !antesWF[1].some(a => campo(a, 'id_Estado') === campo(e, 'id_Estado')));
  comprobar('SOURCE_CLOSED_AND_EXACTLY_ONE_NEW_STATE', campo(cerrado, 'Fecha_Fin') != null && nuevos.length === 1 && despuesWF[1].length === 2);
  const recibido = nuevos[0];
  comprobar('SAME_TASK_FLOW_CORRECT_NODE_ACTIVITY', Number(campo(recibido, 'Inicio_Tareas_Workflow_id_Tarea')) === objetivo.tarea
    && Number(campo(recibido, 'ID_FLUJO_TRABAJO')) === objetivo.flujo
    && Number(campo(recibido, 'ID_ACTIVIDAD_FLUJO_TRABAJO')) === objetivo.nodoDestino
    && Number(campo(recibido, 'Id_Actividad')) === objetivo.actividadDestino);
  comprobar('MANAGED_RECEPTION_TO_MARIA_BLANCO', Number(campo(recibido, 'Id_Usuario')) === objetivo.usuarioDestino
    && campo(recibido, 'Fecha_Seleccion') == null && campo(recibido, 'Fecha_Fin') == null
    && Number(campo(recibido, 'Estado_Tarea')) === 0 && Number(campo(recibido, 'ESTADO_ACTIVIDA_MODULO_RAD')) === 0);
  comprobar('RADICATION_SENT_AND_SAME_WORKFLOW_LINK', despuesDA[1].length === 1 && Number(campo(despuesDA[1][0], 'estado')) === 2
    && Number(campo(despuesDA[1][0], 'id_tarea_workflow')) === objetivo.tarea);
  comprobar('ONE_COMPLETED_INTENT_AND_NEW_AUDIT', despuesWF[2].length === 1 && campo(despuesWF[2][0], 'estado') === 'COMPLETED'
    && despuesWF[3].length === antesWF[3].length + 1);
  comprobar('DOCUMENT_AND_GENERAL_RECORDS_PRESERVED', hash(antesDA[0]) === hash(despuesDA[0])
    && hash(antesDA[2]) === hash(despuesDA[2]) && hash(antesDA[3]) === hash(despuesDA[3]) && hash(antesDA[4]) === hash(despuesDA[4]));
  const [bandeja] = readBatch(conexiones.WF, ['SELECT e.id_Estado FROM estados_tarea_workflow e JOIN DAT_ADIC_TARCONTABILIDADCCV d ON d.INICIO_TAREAS_WORKFLOW_ID_TAREA=e.Inicio_Tareas_Workflow_id_Tarea WHERE e.Inicio_Tareas_Workflow_id_Tarea=1119 AND e.Id_Actividad=115 AND e.Id_Usuario=135 AND e.Fecha_Seleccion IS NULL AND e.Fecha_Fin IS NULL AND e.Estado_Tarea=0 AND e.ESTADO_ACTIVIDA_MODULO_RAD=0 AND d.estado_modulo_radicado=1']);
  evidencia.inbox = { kind: 'Consulta SQL equivalente de filtros de Gestión de Respuesta para Workflow135; sin UI ni login de la receptora', stateIds: bandeja.map(e => campo(e, 'id_Estado')) };
  comprobar('MANAGEMENT_INBOX_INCLUDES_RECEIVED_STATE', bandeja.length === 1 && Number(campo(bandeja[0], 'id_Estado')) === Number(campo(recibido, 'id_Estado')));
  comprobar('RESPONSE_MODULE_AND_REQUEST_PRESERVED', despuesDA[3].length === 1
    && Number(campo(despuesDA[3][0], 'ID_RESPUESTA_RADICADO')) === objetivo.respuesta
    && Number(campo(despuesDA[3][0], 'ID_REMIT_DEST_INT')) === objetivo.responsableGestion
    && Number(campo(despuesDA[3][0], 'ESTADO_RESPUESTA')) === 0
    && Number(campo(despuesWF[4][0], 'estado_modulo_radicado')) === 1);
  comprobar('MANAGED_AUDIT_WITHOUT_MANUAL_CONNECTOR', String(campo(despuesWF[3][despuesWF[3].length - 1], 'datos_operacion')).includes('origen=managed_destination')
    && String(campo(despuesWF[3][despuesWF[3].length - 1], 'datos_operacion')).includes('conector=null'));
  evidencia.status = 'completed_and_assignment_verified';
  evidencia.documentaryScope = { documentCountBefore: antesDA[4].length, documentCountAfter: despuesDA[4].length,
    policyPending: 'SCRUM-489; fuera de la aceptacion de esta prueba de terminacion y asignacion.' };
  guardar();
}
if (fs.existsSync(intencion)) {
  // Conservar el resultado original: no escribir otro informe ni iniciar lecturas/API.
  console.error(JSON.stringify({ status: 'blocked_existing_intent', postAttempts: 0,
    failureCode: 'INTENT_EXISTS_RECONCILE_DO_NOT_REPEAT', report: path.relative(raiz, informe) }));
  process.exitCode = 1;
} else ejecutar().catch(error => {
  evidencia.status = evidencia.postAttempts ? 'execution_failed_reconcile_before_any_retry' : 'preflight_blocked';
  evidencia.failureCode = /^[A-Z0-9_]+$/.test(error.message || '') ? error.message : 'E2E_EXECUTION_FAILED_SAFE_DIAGNOSTIC';
  process.exitCode = 1;
}).finally(async () => {
  evidencia.finishedAtUtc = new Date().toISOString(); guardar(); await detenerApisPropias();
  console.log(JSON.stringify({ status: evidencia.status, failureCode: evidencia.failureCode, postAttempts: evidencia.postAttempts,
    http: evidencia.http, after: evidencia.after, checks: evidencia.checks, report: path.relative(raiz, informe) }));
});
