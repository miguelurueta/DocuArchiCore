'use strict';
// Cierre real autorizado de un radicado concreto de soporte; no crea otro caso ni reintenta.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const { readBatch, configString, startApi, detenerApisPropias, owned } = require('./run-scrum485-real.cjs');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const raiz = path.resolve(__dirname, '../..'), api = path.resolve(raiz, '../DocuArchi.Api');
const carpeta = path.join(raiz, 'Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/Evidencias');
const informe = path.join(carpeta, 'e2e-front0134-cierre-soporte.json');
const intencion = path.join(raiz, '.tmp/cierre-0134-306-intencion.json');
const objetivo = Object.freeze({ radicado: '2600456700134', documento: 1027, estadoDA: 306, tramite: 6 });
const campo = (o, k) => o?.[Object.keys(o || {}).find(n => n.toLowerCase() === k.toLowerCase())];
const hash = x => crypto.createHash('sha256').update(Buffer.isBuffer(x) ? x : JSON.stringify(x)).digest('hex');
const exigir = (valor, codigo) => { if (!valor) throw Error(codigo); };
const evidencia = { issueKey: 'SCRUM-487', requirement: 'RQ-05/control-sin-Workflow', status: 'pending',
  startedAtUtc: new Date().toISOString(), environment: 'Production', objetivo, postAttempts: 0,
  authorization: 'Usuario solicita crear y ejecutar E2E para terminar2600456700134 y comprobar su funcionamiento.',
  scope: 'Politica y un unico POST de cierre confirmado del estado306; sin alta, Workflow, documentos, reasignacion SQL ni replay.',
  http: [], checks: [], limitations: ['Sin navegador ni aceptacion visual.', 'Politica documental SCRUM-489 fuera de aceptacion.',
    'Correo externo desactivado solo para el proceso propio; sin certificar entrega externa.', 'Matriz global487 permanece abierta.'] };
function guardar() {
  fs.mkdirSync(carpeta, { recursive: true });
  fs.writeFileSync(informe, JSON.stringify(evidencia, null, 2) + '\n');
}
function comprobar(code, valor) {
  evidencia.checks.push({ code, passed: !!valor }); guardar(); exigir(valor, code);
}
function resumirHttp(operation, r) {
  return { operation, status: r.statusCode, success: campo(r.data, 'success'), durationMs: r.durationMs,
    requestId: campo(campo(r.data, 'meta'), 'RequestId'),
    errors: (campo(r.data, 'errors') || []).map(e => ({ code: campo(e, 'Code'), field: campo(e, 'Field'), userMessage: campo(e, 'UserMessage') })) };
}
async function ejecutar() {
  exigir(process.argv.includes('--current-test-db'), 'CURRENT_TEST_DB_REQUIRED');
  exigir(!fs.existsSync(intencion), 'INTENT_EXISTS_RECONCILE_DO_NOT_REPEAT');
  require('dotenv').config({ path: path.join(__dirname, '.env'), quiet: true });
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA'])
    for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] ||= process.env['E2E_' + key];
  process.env.SCRUM307_MYSQL_DATA_DLL ||= path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  const conexiones = {}, jwt = {};
  for (const f of ['appsettings.json', 'appsettings.Development.json']) {
    const t = fs.readFileSync(path.join(api, f), 'utf8');
    for (const alias of ['DA', 'WF']) conexiones[alias] = configString(t, 'MySqlConnection_' + alias) || conexiones[alias];
    const s = t.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (s) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(s[1], key) || jwt[key];
  }
  fs.mkdirSync(owned, { recursive: true });
  const consultasDA = [
    "SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='2600456700134'",
    "SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='2600456700134' ORDER BY id_estado_radicado",
    "SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='2600456700134'",
    "SELECT * FROM ra_respuesta_radicado WHERE RADICADO='2600456700134'",
    "SELECT l.* FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO='2600456700134'",
    "SELECT ID,ID_TIPODOCUMENTO FROM CORRESPO WHERE NUMERORADICA='2600456700134'",
    "SELECT * FROM ra_entr_relacion_radicados WHERE ID_RADICADO_GENERAL_PADRE='2600456700134'",
    "SELECT * FROM ra_relacion_radicado_externo_expediente WHERE RadicadoExterno='2600456700134'",
    'SELECT * FROM ra_cierre_radicacion_idempotencia WHERE id_estado_radicado=306 ORDER BY id_cierre_idempotencia',
    'SELECT * FROM ra_cierre_radicacion_auditoria WHERE id_estado_radicado=306 ORDER BY id_cierre_auditoria'
  ];
  const consultasWF = [
    "SELECT * FROM DAT_ADIC_TARCONTABILIDADCCV WHERE RADICADO='2600456700134'",
    "SELECT e.id_Estado,e.Inicio_Tareas_Workflow_id_Tarea FROM estados_tarea_workflow e JOIN DAT_ADIC_TARCONTABILIDADCCV d ON d.INICIO_TAREAS_WORKFLOW_ID_TAREA=e.Inicio_Tareas_Workflow_id_Tarea WHERE d.RADICADO='2600456700134'",
    "SELECT t.id_Tarea,t.Rutas_Workflow_id_Ruta FROM inicio_tareas_workflow t JOIN DAT_ADIC_TARCONTABILIDADCCV d ON d.INICIO_TAREAS_WORKFLOW_ID_TAREA=t.id_Tarea WHERE d.RADICADO='2600456700134'"
  ];
  const antesDA = readBatch(conexiones.DA, consultasDA), antesWF = readBatch(conexiones.WF, consultasWF);
  comprobar('ACTIVE_TARGET_UNIQUE_AND_OWNED', antesDA[0].length === 1 && antesDA[1].length === 1
    && Number(campo(antesDA[0][0], 'id_Radicado')) === objetivo.documento
    && Number(campo(antesDA[0][0], 'tipo_doc_entrante_id_tipo_doc_entrante')) === objetivo.tramite
    && Number(campo(antesDA[1][0], 'id_estado_radicado')) === objetivo.estadoDA
    && Number(campo(antesDA[1][0], 'estado')) === 0 && Number(campo(antesDA[1][0], 'id_usuario_radicado')) === 27);
  comprobar('NO_WORKFLOW_OR_RESPONSE_BEFORE', Number(campo(antesDA[1][0], 'id_tarea_workflow')) === 0
    && antesWF.every(r => r.length === 0) && antesDA[3].length === 0 && antesDA[4].length === 0);
  comprobar('NO_PREVIOUS_CLOSE_INTENT_OR_AUDIT', antesDA[8].length === 0 && antesDA[9].length === 0);
  const [tipos] = readBatch(conexiones.DA, ['SELECT id_Tipo_Doc_Entrante,system_plantilla_radicado_id_plantilla,util_tipo_modulo_envio,requiere_respuesta FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=6']);
  comprobar('BACKEND_SUPPORT_MODE', tipos.length === 1 && Number(campo(tipos[0], 'util_tipo_modulo_envio')) === 3
    && Number(campo(tipos[0], 'system_plantilla_radicado_id_plantilla')) === 67);
  evidencia.before = { state: 0, documentCount: antesDA[5].length, workflowTaskId: 0, closeAuditCount: 0 };
  evidencia.snapshots = { beforeDA: hash(antesDA), beforeWF: hash(antesWF) };
  evidencia.harnessSha256 = hash(fs.readFileSync(__filename));
  evidencia.binaryProvenance = ['DocuArchi.Api', 'MiApp.Services', 'MiApp.Repository', 'MiApp.Models']
    .map(name => ({ name, sha256: hash(fs.readFileSync(path.join(api, 'bin/Debug/net10.0', name + '.dll'))) }));
  for (const name of ['MiApp.Services', 'MiApp.Repository']) comprobar('RUNTIME_MATCHES_' + name.replaceAll('.', '_'),
    hash(fs.readFileSync(path.join(api, 'bin/Debug/net10.0', name + '.dll')))
      === hash(fs.readFileSync(path.join(raiz, '..', name, 'bin/Debug/net10.0', name + '.dll'))));
  evidencia.sourceEvidence = ['../MiApp.Services/Service/Radicacion/Terminar/CloseRadicationService.cs',
    '../MiApp.Repository/Repositorio/Radicacion/Terminar/CloseRadicationRepository.cs',
    '../MiApp.Models/Models/Radicacion/Terminar/CloseRadicationModels.cs',
    '../DocuArchi.Api/Controllers/Radicacion/Terminar/CloseRadicationController.cs']
    .map(file => ({ path: file, sha256: hash(fs.readFileSync(path.join(raiz, file))) }));
  const overrides = { ConnectionStrings__MySqlConnection_DA: conexiones.DA, ConnectionStrings__MySqlConnection_WF: conexiones.WF,
    DefaultDbAlias: 'DA', DbEngine: 'mysql', Logging__EventLog__LogLevel__Default: 'None',
    FeatureFlags__RADICACION_TERMINATION_POLICY: 'true', EmailDispatch__EnableDispatchService: 'false' };
  for (const [k, v] of Object.entries(jwt)) overrides['Jwt__' + k] = v;
  const server = await startApi('front0134-close', 'Production', overrides);
  const config = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager');
  config.baseUrl = server.baseUrl; config.probe = { ...config.probe, timeoutMs: 60000, disableKeepAlive: true };
  const client = createHttpClient(config);
  let auth; try { auth = await login(config, client); } catch { throw Error('REAL_LOGIN_FAILED'); }
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  comprobar('REAL_AUTHENTICATED_ACTOR', Number(campo(claims, 'usuarioid')) === 141 && campo(claims, 'defaulalias') === 'DA');
  const headers = { Authorization: 'Bearer ' + auth.token };
  const policy = await client.request({ method: 'GET', url: server.baseUrl + '/api/radicacion/estados/306/politica-terminacion', headers });
  evidencia.http.push(resumirHttp('close-policy', policy)); guardar();
  const next = campo(policy.data?.data, 'NextAction'), policyVersion = campo(policy.data?.data, 'PolicyVersion');
  comprobar('POLICY_CLOSE_RADICATION_COMPLETE', policy.statusCode === 200 && policy.data?.success === true
    && campo(policy.data.data, 'Mode') === 'CloseRadication' && campo(next, 'CommandUri') === '/api/radicacion/estados/306/cierre'
    && campo(next, 'Operation') === 'CloseRadication' && typeof policyVersion === 'string' && policyVersion.length > 0);
  evidencia.policy = { mode: 'CloseRadication', policyVersion, commandUri: campo(next, 'CommandUri') };
  if (!process.argv.includes('--execute-authorized')) { evidencia.status = 'preflight_passed_no_mutations'; guardar(); return; }
  comprobar('TARGET_UNCHANGED_BEFORE_POST', hash(readBatch(conexiones.DA, consultasDA)) === hash(antesDA)
    && hash(readBatch(conexiones.WF, consultasWF)) === hash(antesWF));
  const key = crypto.randomUUID(), body = { policyVersion, confirmed: true };
  fs.writeFileSync(intencion, JSON.stringify({ objetivo, idempotencyKey: key, body,
    postStartedAtUtc: new Date().toISOString(), report: path.relative(raiz, informe) }, null, 2), { flag: 'wx' });
  evidencia.postAttempts = 1; guardar();
  const response = await client.request({ method: 'POST', url: server.baseUrl + campo(next, 'CommandUri'),
    headers: { ...headers, 'Content-Type': 'application/json', 'Idempotency-Key': key }, data: body });
  evidencia.http.push(resumirHttp('close', response)); guardar();
  const despuesDA = readBatch(conexiones.DA, consultasDA), despuesWF = readBatch(conexiones.WF, consultasWF);
  fs.writeFileSync(path.join(owned, 'front0134-snapshots-private.json'), JSON.stringify({ antesDA, antesWF, despuesDA, despuesWF }, null, 2));
  evidencia.snapshots.afterDA = hash(despuesDA); evidencia.snapshots.afterWF = hash(despuesWF);
  evidencia.after = { state: Number(campo(despuesDA[1][0], 'estado')), workflowTaskId: Number(campo(despuesDA[1][0], 'id_tarea_workflow')),
    closeIntents: despuesDA[8].map(r => ({ id: campo(r, 'id_cierre_idempotencia'), status: campo(r, 'estado'), auditId: campo(r, 'id_cierre_auditoria') })),
    closeAudits: despuesDA[9].map(r => ({ id: campo(r, 'id_cierre_auditoria'), previous: campo(r, 'estado_anterior'), current: campo(r, 'estado_nuevo'),
      actor: campo(r, 'id_usuario_gestion'), radicator: campo(r, 'id_usuario_radicacion'), operation: campo(r, 'operacion'), requestId: campo(r, 'request_id') })),
    documentCount: despuesDA[5].length, responseCount: despuesDA[3].length, workflowRows: despuesWF.map(r => r.length) };
  if (response.statusCode !== 200 || response.data?.success !== true) {
    evidencia.status = response.statusCode === 0 ? 'transport_uncertain_reconcile_before_retry'
      : hash(antesDA) === hash(despuesDA) && hash(antesWF) === hash(despuesWF) ? 'rejected_without_target_changes' : 'rejected_with_changes_reconcile';
    guardar(); process.exitCode = 1; return;
  }
  comprobar('HTTP_200_CLOSE', true);
  const result = response.data.data;
  comprobar('CANONICAL_CLOSE_RESULT', Number(campo(result, 'IdEstadoRadicado')) === 306 && Number(campo(result, 'PreviousState')) === 0
    && Number(campo(result, 'CurrentState')) === 2 && campo(result, 'Replayed') === false && !!campo(result, 'ClosedAtUtc'));
  comprobar('RADICATION_CHANGED_ONLY_TO_CLOSED', despuesDA[1].length === 1 && Number(campo(despuesDA[1][0], 'estado')) === 2
    && Object.keys(antesDA[1][0]).every(k => k.toLowerCase() === 'estado' || JSON.stringify(antesDA[1][0][k]) === JSON.stringify(despuesDA[1][0][k])));
  comprobar('ONE_COMPLETED_INTENT_AND_AUDIT', despuesDA[8].length === 1 && campo(despuesDA[8][0], 'estado') === 'COMPLETED'
    && despuesDA[9].length === 1 && Number(campo(despuesDA[9][0], 'id_cierre_auditoria')) === Number(campo(result, 'AuditId'))
    && campo(despuesDA[8][0], 'id_cierre_auditoria') === campo(despuesDA[9][0], 'id_cierre_auditoria'));
  const audit = despuesDA[9][0];
  comprobar('AUDIT_CORRELATES_ACTOR_AND_TRANSITION', Number(campo(audit, 'estado_anterior')) === 0 && Number(campo(audit, 'estado_nuevo')) === 2
    && Number(campo(audit, 'id_usuario_gestion')) === 141 && Number(campo(audit, 'id_usuario_radicacion')) === 27
    && campo(audit, 'operacion') === 'CLOSE_RADICATION' && campo(audit, 'request_id') === campo(campo(response.data, 'meta'), 'RequestId'));
  comprobar('NO_WORKFLOW_OR_RESPONSE_CREATED', despuesWF.every(r => r.length === 0)
    && Number(campo(despuesDA[1][0], 'id_tarea_workflow')) === 0 && despuesDA[3].length === 0 && despuesDA[4].length === 0);
  comprobar('DOCUMENT_GENERAL_RELATIONS_AND_ATTACHMENTS_PRESERVED', [0, 2, 3, 4, 5, 6, 7].every(i => hash(antesDA[i]) === hash(despuesDA[i])));
  comprobar('TEMPLATE_STILL_PREPARED', Number(campo(despuesDA[0][0], 'Flag_Flow')) === 7);
  evidencia.status = 'completed_and_close_verified'; guardar();
}
if (fs.existsSync(intencion)) {
  console.error(JSON.stringify({ status: 'blocked_existing_intent', postAttempts: 0,
    failureCode: 'INTENT_EXISTS_RECONCILE_DO_NOT_REPEAT', report: path.relative(raiz, informe) })); process.exitCode = 1;
} else ejecutar().catch(error => {
  evidencia.status = evidencia.postAttempts ? 'execution_failed_reconcile_before_any_retry' : 'preflight_blocked';
  evidencia.failureCode = /^[A-Z0-9_]+$/.test(error.message || '') ? error.message : 'E2E_EXECUTION_FAILED_SAFE_DIAGNOSTIC';
  process.exitCode = 1;
}).finally(async () => {
  evidencia.finishedAtUtc = new Date().toISOString(); guardar(); await detenerApisPropias();
  console.log(JSON.stringify({ status: evidencia.status, failureCode: evidencia.failureCode, postAttempts: evidencia.postAttempts,
    http: evidencia.http, after: evidencia.after, checks: evidencia.checks, report: path.relative(raiz, informe) }));
});
