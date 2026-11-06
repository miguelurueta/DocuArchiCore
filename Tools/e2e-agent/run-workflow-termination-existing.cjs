'use strict';
// Ejecuta un único POST explícitamente autorizado, sin reintentos automáticos ni reparación de datos.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const { readBatch, configString, startApi, detenerApisPropias, owned } = require('./run-scrum485-real.cjs');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const root = path.resolve(__dirname, '../..'), api = path.resolve(root, '../DocuArchi.Api');
const arg = key => { const i = process.argv.indexOf(key); return i < 0 ? null : process.argv[i + 1]; };
const radicado = arg('--radicado'), taskId = Number(arg('--task')), connectorId = Number(arg('--connector'));
const resumeRejected = process.argv.includes('--resume-rejected-intent');
const ci = (o, k) => o?.[Object.keys(o || {}).find(x => x.toLowerCase() === k.toLowerCase())];
const hash = value => crypto.createHash('sha256').update(Buffer.isBuffer(value) ? value : JSON.stringify(value)).digest('hex');
const exigir = (ok, code) => { if (!ok) throw Error(code); };
const evidence = { issueKey: 'SCRUM-485', executedAtUtc: new Date().toISOString(), status: 'pending',
  authorization: 'Usuario: ejecutala, después de presentar tarea1114 y conector258; autorización de una terminación real.',
  scope: 'Una terminación por el POST existente con datos frescos; sin crear otro radicado, cambios SQL manuales, subida de documentos ni reintentos de mutación.',
  environment: 'Production', postAttempts: 0, checks: [],
  processOverrides: { Logging__EventLog__LogLevel__Default: 'None', FeatureFlags__RADICACION_TERMINATION_POLICY: 'true',
    reason: 'Solo proceso de pruebas completo con las bases DA/WF actuales. Sin modificar archivos/configuración persistida.' } };
const check = (code, ok) => evidence.checks.push({ code, status: ok ? 'passed' : 'failed' });
let report, marker;
const save = () => { if (report) fs.writeFileSync(report, JSON.stringify(evidence, null, 2) + '\n'); };

async function main() {
  exigir(process.argv.includes('--execute-authorized') && process.argv.includes('--current-test-db'), 'AUTORIZACION_EXPLICITA_REQUERIDA');
  exigir(radicado === '2600496700128' && taskId === 1114 && connectorId === 258, 'SOLO_OBJETIVO_AUTORIZADO_0128_1114_258');
  const folder = path.join(root, 'Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias');
  const previousReport = path.join(folder, 'terminacion-2600496700128-tarea-1114-e2e-real.json');
  report = resumeRejected
    ? path.join(root, 'Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/Evidencias/e2e-flujo-normal-1-0128.json')
    : previousReport;
  marker = path.join(root, '.tmp/terminacion-0128-1114-258-intencion.json');
  let priorIntent, priorEvidence;
  if (resumeRejected) {
    exigir(fs.existsSync(marker) && fs.existsSync(previousReport) && !fs.existsSync(report), 'REANUDACION_REQUIERE_RECHAZO_PREVIO_Y_SIN_OTRA_EJECUCION');
    priorIntent = JSON.parse(fs.readFileSync(marker, 'utf8'));
    priorEvidence = JSON.parse(fs.readFileSync(previousReport, 'utf8'));
    exigir(priorIntent.taskId === taskId && priorIntent.connectorId === connectorId && priorIntent.radicado === radicado
      && priorEvidence.status === 'rejected_without_target_mutation' && priorEvidence.http.status === 503
      && priorEvidence.snapshots.beforeDa === priorEvidence.snapshots.afterDa
      && priorEvidence.snapshots.beforeWf === priorEvidence.snapshots.afterWf && !priorIntent.resumedPostStartedAtUtc,
      'INTENCION_PREVIA_NO_RECONCILIADA');
    evidence.issueKey = 'SCRUM-487';
    evidence.previousAttempt = { issueKey: 'SCRUM-485', status: priorEvidence.status, http: priorEvidence.http.status,
      report: path.relative(root, previousReport).replaceAll('\\', '/'), preserveIdempotencyKey: true };
  } else exigir(!fs.existsSync(marker), 'INTENCION_PREVIA_EXISTE_RECONCILIAR_ANTES_DE_OTRO_POST');
  require('dotenv').config({ path: path.join(__dirname, '.env'), quiet: true });
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA'])
    for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] ||= process.env['E2E_' + key];
  process.env.SCRUM307_MYSQL_DATA_DLL ||= path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  fs.mkdirSync(owned, { recursive: true });
  const conns = {}, jwt = {};
  for (const file of ['appsettings.json', 'appsettings.Development.json']) {
    const source = fs.readFileSync(path.join(api, file), 'utf8');
    for (const a of ['DA', 'WF']) conns[a] = configString(source, 'MySqlConnection_' + a) || conns[a];
    const section = source.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const k of ['Key', 'Issuer', 'Audience']) jwt[k] = configString(section[1], k) || jwt[k];
  }
  const daSql = [`SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='${radicado}'`,
    `SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='${radicado}' ORDER BY id_estado_radicado`,
    `SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='${radicado}'`,
    `SELECT * FROM ra_respuesta_radicado WHERE RADICADO='${radicado}'`];
  const wfSql = [`SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=${taskId}`,
    `SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId} ORDER BY id_Estado`,
    `SELECT * FROM workflow_terminaciones_idempotencia WHERE inicio_tareas_workflow_id_tarea=${taskId} ORDER BY id_terminacion_idempotencia`,
    `SELECT * FROM wf_log_workflow WHERE ID_TAREA_WORKFLOW=${taskId} ORDER BY id_log_workflow`];
  const beforeDa = readBatch(conns.DA, daSql), beforeWf = readBatch(conns.WF, wfSql);
  const daActive = beforeDa[1].filter(r => Number(ci(r, 'estado')) === 0);
  const current = beforeWf[1].filter(r => ci(r, 'Fecha_Fin') == null && ci(r, 'Fecha_Seleccion') != null && Number(ci(r, 'ESTADO_TAREA')) === 0);
  exigir(beforeDa[0].length === 1 && daActive.length === 1 && Number(ci(daActive[0], 'id_tarea_workflow')) === taskId && current.length === 1, 'ESTADO_PREVIO_CAMBIO');
  const sourceStateId = Number(ci(current[0], 'id_Estado'));
  if (resumeRejected) {
    exigir(hash(beforeDa) === priorEvidence.snapshots.afterDa && hash(beforeWf) === priorEvidence.snapshots.afterWf
      && beforeWf[2].length === 0 && sourceStateId === priorIntent.body.tokenVersion,
      'DATOS_CAMBIARON_TRAS_RECHAZO_NO_REPETIR');
    const resolverSource = fs.readFileSync(path.join(root, '../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs'), 'utf8');
    exigir(resolverSource.includes('PrepararEnvioInicialRadicacionAsync'), 'FUENTES_PRINCIPALES_SIN_CORRECCION_487');
  }
  const stateView = r => ({ id: Number(ci(r, 'id_Estado')), activityId: Number(ci(r, 'Id_Actividad')),
    owner: ci(r, 'Id_Usuario'), selected: ci(r, 'Fecha_Seleccion') != null, closed: ci(r, 'Fecha_Fin') != null,
    radicationMarker: Number(ci(r, 'ESTADO_ACTIVIDA_MODULO_RAD')), flowId: Number(ci(r, 'ID_FLUJO_TRABAJO')),
    flowNodeId: Number(ci(r, 'ID_ACTIVIDAD_FLUJO_TRABAJO')) });
  evidence.before = { radicado, radicationStateId: Number(ci(daActive[0], 'id_estado_radicado')), radicationState: 0,
    taskId, currentWorkflowState: stateView(current[0]), stateCount: beforeWf[1].length, idempotencyCount: beforeWf[2].length, auditCount: beforeWf[3].length };
  evidence.harnessSha256 = hash(fs.readFileSync(__filename));
  console.log(JSON.stringify({ phase: 'preflight', before: evidence.before })); save();
  const overrides = { ConnectionStrings__MySqlConnection_DA: conns.DA, ConnectionStrings__MySqlConnection_WF: conns.WF,
    DefaultDbAlias: 'DA', DbEngine: 'mysql', Logging__EventLog__LogLevel__Default: 'None',
    FeatureFlags__RADICACION_TERMINATION_POLICY: 'true',
    ...(resumeRejected ? { EmailDispatch__EnableDispatchService: 'false' } : {}),
    'Logging__LogLevel__MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskService': 'Information',
    'Logging__LogLevel__DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTaskTerminationsController': 'Information' };
  for (const [k, v] of Object.entries(jwt)) overrides['Jwt__' + k] = v;
  const server = await startApi('authorized-termination', 'Production', overrides);
  const cfg = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager');
  cfg.baseUrl = server.baseUrl; cfg.probe = { ...cfg.probe, timeoutMs: 60000, disableKeepAlive: true };
  const client = createHttpClient(cfg);
  let auth; try { auth = await login(cfg, client); } catch { throw Error('LOGIN_REAL_FALLIDO'); }
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  exigir(Number(ci(claims, 'usuarioid')) === 141 && Number(ci(claims, 'IdUsuarioWorkflow')) === 137 && ci(claims, 'defaulalias') === 'DA' && ci(claims, 'defaulaliaswf') === 'WF', 'ACTOR_O_ALIAS_INESPERADO');
  const headers = { Authorization: 'Bearer ' + auth.token };
  const policy = await client.request({ method: 'GET', url: server.baseUrl + `/api/radicacion/estados/${evidence.before.radicationStateId}/politica-terminacion`, headers });
  exigir(policy.statusCode === 200 && policy.data?.success === true && ci(policy.data.data, 'Mode') === 'WorkflowConnectorSelection' && Number(ci(ci(policy.data.data, 'Workflow'), 'TaskId')) === taskId, 'POLITICA_FRESCA_NO_COMPATIBLE');
  const preview = await client.request({ method: 'GET', url: server.baseUrl + `/api/workflow/tareas/${taskId}/transiciones`, headers });
  const transitions = ci(preview.data?.data, 'Transiciones');
  exigir(preview.statusCode === 200 && preview.data?.success === true && ci(preview.data.data, 'TokenVersion') === sourceStateId && Array.isArray(transitions), 'PREVIEW_FRESCO_NO_COMPATIBLE');
  const selected = transitions.filter(t => ci(t, 'IdConector') === connectorId && ci(t, 'ConnectorSource') === 'Flujo' && ci(t, 'Permitida') === true);
  exigir(selected.length === 1 && ci(ci(selected[0], 'Destino'), 'NombreActividad') === 'SUPERVISOR', 'CONECTOR_FRESCO_CAMBIO');
  check('POLITICA_Y_PREVIEW_FRESCOS', true);
  const idempotencyKey = resumeRejected ? priorIntent.idempotencyKey : crypto.randomUUID(), requestId = crypto.randomUUID();
  const body = { tokenVersion: sourceStateId, idConector: connectorId };
  if (resumeRejected) {
    exigir(JSON.stringify(body) === JSON.stringify(priorIntent.body), 'PAYLOAD_DISTINTO_NO_REUSAR_INTENCION');
    evidence.processOverrides.EmailDispatch__EnableDispatchService = 'false';
    evidence.notificationScope = 'Mismo aislamiento de correo que la E2E anterior487; se observa resultado de notificación, sin certificar envío externo.';
  }
  evidence.request = { endpoint: `/api/workflow/tareas/${taskId}/terminaciones`, body, idempotencyKey, correlationId: requestId };
  if (resumeRejected) {
    priorIntent.resumedPostStartedAtUtc = new Date().toISOString();
    priorIntent.resumedReport = path.relative(root, report).replaceAll('\\', '/');
    fs.writeFileSync(marker, JSON.stringify(priorIntent, null, 2) + '\n');
  } else fs.writeFileSync(marker, JSON.stringify({ radicado, taskId, connectorId, idempotencyKey, body, postStartedAtUtc: new Date().toISOString() }, null, 2) + '\n', { flag: 'wx' });
  evidence.postAttempts = 1; evidence.postStartedAtUtc = new Date().toISOString(); save();
  const response = await client.request({ method: 'POST', url: server.baseUrl + evidence.request.endpoint,
    headers: { ...headers, 'Content-Type': 'application/json', 'Idempotency-Key': idempotencyKey, 'X-Correlation-ID': requestId }, data: body });
  const envelope = response.data, meta = ci(envelope, 'meta'), result = ci(envelope, 'data'), metadata = ci(meta, 'Metadata');
  evidence.http = { status: response.statusCode, success: ci(envelope, 'success'), durationMs: response.durationMs,
    requestId: ci(meta, 'RequestId'), metaStatus: ci(meta, 'Status'),
    errors: (ci(envelope, 'errors') || []).map(e => ({ code: ci(e, 'Code'), type: ci(e, 'Type'), field: ci(e, 'Field'), userMessage: ci(e, 'UserMessage') })),
    diagnostic: metadata ? Object.fromEntries(['Stage', 'Operation', 'TechnicalCode', 'TechnicalDetail'].filter(k => ci(metadata, k) != null).map(k => [k, ci(metadata, k)])) : null,
    result: result ? Object.fromEntries(['idTareaCerrada', 'idTareaSucesora', 'radicacionActualizada', 'modoConsistencia', 'idAuditoria', 'idEstadoCreado', 'tipo'].map(k => [k, ci(result, k)])) : null,
    notification: result && ci(result, 'notificacion') ? { state: ci(ci(result, 'notificacion'), 'estado'), alarmCode: ci(ci(result, 'notificacion'), 'codigoAlarma') } : null };
  console.log(JSON.stringify({ phase: 'post-returned', http: evidence.http })); save();
  const afterDa = readBatch(conns.DA, daSql), afterWf = readBatch(conns.WF, wfSql);
  const oldState = afterWf[1].find(r => Number(ci(r, 'id_Estado')) === sourceStateId);
  const newStates = afterWf[1].filter(r => !beforeWf[1].some(b => Number(ci(b, 'id_Estado')) === Number(ci(r, 'id_Estado'))));
  evidence.after = { radicationStates: afterDa[1].map(r => ({ id: Number(ci(r, 'id_estado_radicado')), state: Number(ci(r, 'estado')), taskId: Number(ci(r, 'id_tarea_workflow')) })),
    sourceWorkflowState: oldState ? stateView(oldState) : null, newWorkflowStates: newStates.map(stateView),
    stateCount: afterWf[1].length, idempotencyCount: afterWf[2].length, auditCount: afterWf[3].length };
  evidence.snapshots = { beforeDa: hash(beforeDa), afterDa: hash(afterDa), beforeWf: hash(beforeWf), afterWf: hash(afterWf),
    daTables: ['RAD_GESTION', 'ra_rad_estados_modulo_radicacion', 'ra_registro_general_radicacion', 'ra_respuesta_radicado'],
    wfTables: ['INICIO_TAREAS_WORKFLOW', 'ESTADOS_TAREA_WORKFLOW', 'workflow_terminaciones_idempotencia', 'wf_log_workflow'] };
  check('HTTP_200_TERMINACION', response.statusCode === 200 && ci(envelope, 'success') === true);
  if (response.statusCode === 200 && ci(envelope, 'success') === true) {
    check('ESTADO_ORIGEN_CERRADO', oldState && ci(oldState, 'Fecha_Fin') != null);
    check('UN_ESTADO_SIGUIENTE', newStates.length === 1);
    check('DESTINO_ACTIVIDAD_130', newStates.length === 1 && Number(ci(newStates[0], 'Id_Actividad')) === 130);
    check('MISMA_TAREA_Y_NODO_179', newStates.length === 1 && Number(ci(newStates[0], 'Inicio_Tareas_Workflow_id_Tarea')) === taskId && Number(ci(newStates[0], 'ID_ACTIVIDAD_FLUJO_TRABAJO')) === 179);
    check('RADICACION_ESTADO_2', afterDa[1].some(r => Number(ci(r, 'id_estado_radicado')) === evidence.before.radicationStateId && Number(ci(r, 'estado')) === 2));
    evidence.status = evidence.checks.some(c => c.status === 'failed') ? 'completed_with_persistence_discrepancies' : 'completed_and_verified';
  } else {
    check('RECHAZO_CON_REGISTROS_DA_INTACTOS', hash(beforeDa) === hash(afterDa));
    check('RECHAZO_CON_REGISTROS_WF_INTACTOS', hash(beforeWf) === hash(afterWf));
    evidence.status = response.statusCode === 0 ? 'transport_uncertain_after_snapshot'
      : hash(beforeDa) === hash(afterDa) && hash(beforeWf) === hash(afterWf) ? 'rejected_without_target_mutation' : 'rejected_with_changes_requires_reconciliation';
  }
  evidence.binaryProvenance = ['DocuArchi.Api', 'MiApp.Services', 'MiApp.Repository', 'MiApp.Models'].map(name => ({ name, sha256: hash(fs.readFileSync(path.join(api, 'bin/Debug/net10.0', name + '.dll'))) }));
  evidence.sourceEvidence = ['../MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs',
    '../MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs', '../MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs',
    '../DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs']
    .map(file => ({ path: file, sha256: hash(fs.readFileSync(path.join(root, file))) }));
  evidence.limits = ['No application source or persisted configuration changed', 'No browser executed',
    'Only the listed target records are compared; not all databases or external notification systems',
    'Generic preparation rejection does not identify its specific internal guard by itself',
    'No second POST or automatic repair; durable intent file prevents accidental replay from this launcher'];
  console.log(JSON.stringify({ status: evidence.status, http: evidence.http, before: evidence.before, after: evidence.after, checks: evidence.checks }));
  if (evidence.status !== 'completed_and_verified') process.exitCode = 1;
}
main().catch(e => { evidence.status = evidence.postAttempts ? 'execution_failed_reconcile_before_retry' : 'preflight_blocked'; evidence.failureCode = /^[A-Z0-9_]+$/.test(e.message || '') ? e.message : 'DIAGNOSTICO_NO_PUBLICABLE'; console.error(JSON.stringify({ status: evidence.status, failureCode: evidence.failureCode, postAttempts: evidence.postAttempts })); process.exitCode = 1; })
  .finally(async () => { save(); await detenerApisPropias(); });
