'use strict';
// Consulta una política real sobre un radicado existente. No crea/clona/libera/cierra fixtures.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const Module = require('node:module');
const { readBatch, configString, startApi, detenerApisPropias, owned } = require('./run-scrum485-real.cjs');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { createHttpClient } = require('./src/httpClient');
const { login } = require('./src/auth');
const root = path.resolve(__dirname, '../..');
const api = path.resolve(root, '../DocuArchi.Api');
const arg = name => { const i = process.argv.indexOf(name); return i < 0 ? null : process.argv[i + 1]; };
const numero = arg('--radicado');
const get = (o, k) => o?.[Object.keys(o || {}).find(x => x.toLowerCase() === k.toLowerCase())];
const hash = value => crypto.createHash('sha256').update(typeof value === 'string' || Buffer.isBuffer(value) ? value : JSON.stringify(value)).digest('hex');
const exigir = (ok, code) => { if (!ok) throw new Error(code); };
const positivo = value => { const n = Number(value); exigir(Number.isSafeInteger(n) && n > 0, 'ID_INVALIDO'); return n; };
const checks = [];
const comprobar = (code, ok) => { checks.push({ code, status: ok ? 'passed' : 'failed' }); };
const evidence = { issueKey: 'SCRUM-485', status: 'pending', executedAtUtc: new Date().toISOString(),
  scope: 'HTTP real sobre un radicado existente; solo login y GET de política. Sin crear fixtures ni ejecutar comandos de terminación.',
  checks, references: ['Tools/e2e-agent/test/scrum417RadicationWorkflowPolicy.live.e2e.test.js'],
  environment: 'Production', configurationOverride: { FeatureFlags__RADICACION_TERMINATION_POLICY: 'true',
    Logging__EventLog__LogLevel__Default: 'None',
    reason: 'Solo proceso efímero para probar la funcionalidad; Development habilita la política y Production base la deshabilita. EventLog de Windows se excluye del arnés y se conserva Console para correlación. No modifica archivos.' } };
let report;

function probarParserReact(payload, taskId) {
  const frontend = 'D:/imagenesda/React/DocuArchiCore.react';
  const source = path.join(frontend, 'src/modules/radicacion/terminarTarea/types/radicationCompletionPolicy.parser.ts');
  if (!fs.existsSync(source)) return { status: 'not_available' };
  const esbuild = require(path.join(frontend, 'node_modules/esbuild'));
  const code = esbuild.buildSync({ entryPoints: [source], bundle: true, platform: 'node', format: 'cjs', write: false, logLevel: 'silent' }).outputFiles[0].text;
  const compiled = new Module(source, module); compiled.filename = source; compiled.paths = module.paths; compiled._compile(code, source);
  try {
    const policy = compiled.exports.parseRadicationCompletionPolicy(payload);
    return { status: 'accepted', mode: policy.mode, taskMatches: Number(policy.workflow?.taskId) === taskId,
      sourceSha256: hash(fs.readFileSync(source)) };
  } catch (error) {
    return { status: 'rejected', errorType: error.name === 'RadicationCompletionPolicyContractError' ? error.name : 'ParserExecutionError',
      sourceSha256: hash(fs.readFileSync(source)), responseMetaKeys: Object.keys(payload?.meta || {}),
      responseDataKeys: Object.keys(payload?.data || {}) };
  }
}

async function main() {
  exigir(/^\d{10,30}$/.test(numero || ''), 'RADICADO_NUMERICO_REQUERIDO');
  exigir(process.argv.includes('--current-test-db'), 'BASE_PRUEBAS_EXPLICITA_REQUERIDA');
  require('dotenv').config({ path: path.join(__dirname, '.env'), quiet: true });
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA'])
    for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] ||= process.env['E2E_' + key];
  process.env.SCRUM307_MYSQL_DATA_DLL ||= path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  fs.mkdirSync(owned, { recursive: true });
  const conns = {}, jwt = {};
  for (const file of ['appsettings.json', 'appsettings.Development.json']) {
    const text = fs.readFileSync(path.join(api, file), 'utf8');
    for (const alias of ['DA', 'WF']) conns[alias] = configString(text, 'MySqlConnection_' + alias) || conns[alias];
    const section = text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  const daSql = [
    `SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='${numero}'`,
    `SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='${numero}' ORDER BY id_estado_radicado`,
    `SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='${numero}'`,
    `SELECT * FROM ra_respuesta_radicado WHERE RADICADO='${numero}'`
  ];
  const beforeDa = readBatch(conns.DA, daSql);
  exigir(beforeDa[0].length === 1, 'RADICADO_NO_UNICO');
  const active = beforeDa[1].filter(r => Number(get(r, 'estado')) === 0);
  exigir(active.length === 1, 'ESTADO_ASIGNADO_NO_UNICO');
  const stateId = positivo(get(active[0], 'id_estado_radicado'));
  const taskId = positivo(get(active[0], 'id_tarea_workflow'));
  const typeId = positivo(get(active[0], 'tipo_doc_entrante_id_Tipo_Doc_Entrante'));
  const [types] = readBatch(conns.DA, [`SELECT id_Tipo_Doc_Entrante,Descripcion_Doc,system_plantilla_radicado_id_plantilla,util_tipo_modulo_envio,requiere_respuesta,obliga_exp_radicado,id_ruta,ID_WF_FLUJOS_TRABAJO FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=${typeId}`]);
  exigir(types.length === 1, 'TRAMITE_NO_UNICO');
  const type = types[0];
  const wfSql = [`SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=${taskId}`,
    `SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId} ORDER BY id_Estado`];
  const beforeWf = readBatch(conns.WF, wfSql);
  const open = beforeWf[1].filter(r => get(r, 'Fecha_Fin') == null);
  evidence.fixture = { radicado: numero, stateId, taskId, typeId, typeDescription: type.Descripcion_Doc,
    radicador: Number(get(active[0], 'id_usuario_radicado')), templateId: Number(get(active[0], 'system_plantilla_radicado_id_Plantilla')),
    state: 0, utilTipoModuloEnvio: Number(type.util_tipo_modulo_envio), requiereRespuesta: Number(type.requiere_respuesta),
    documentalMode: Number(get(beforeDa[0][0], 'Tipo_radicado_plantilla')),
    openWorkflowStates: open.map(r => ({ stateId: Number(get(r, 'id_Estado')), owner: Number(get(r, 'Id_Usuario')),
      activityId: Number(get(r, 'Id_Actividad')), routeId: Number(get(r, 'Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta')),
      flowId: Number(get(r, 'ID_FLUJO_TRABAJO')), flowNodeId: Number(get(r, 'ID_ACTIVIDAD_FLUJO_TRABAJO')),
      selected: get(r, 'Fecha_Seleccion') != null, radicationMarker: Number(get(r, 'ESTADO_ACTIVIDA_MODULO_RAD')) })) };
  console.log(JSON.stringify({ preflight: evidence.fixture }));
  if (process.argv.includes('--preflight')) return;
  exigir(process.argv.includes('--live'), 'EJECUCION_LIVE_EXPLICITA_REQUERIDA');
  const folder = path.join(root, 'Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias');
  report = path.join(folder, `politica-terminacion-${numero}-e2e-real.json`);
  const expectedMode = Number(type.util_tipo_modulo_envio) === 3 ? 'CloseRadication'
    : Number(type.util_tipo_modulo_envio) === 2 ? Number(type.requiere_respuesta) === 1 ? 'WorkflowManagedDestination' : 'WorkflowConnectorSelection' : null;
  evidence.expectedModeFromImplementedRules = expectedMode;
  evidence.provenance = ['DocuArchi.Api', 'MiApp.Services', 'MiApp.Repository', 'MiApp.Models'].map(name => {
    const file = path.join(api, 'bin/Debug/net10.0', name + '.dll');
    const own = path.join(root, '..', name, 'bin/Debug/net10.0', name + '.dll');
    return { name, apiAssemblySha256: hash(fs.readFileSync(file)), matchesSiblingOutput: fs.existsSync(own) && hash(fs.readFileSync(file)) === hash(fs.readFileSync(own)) };
  });
  const overrides = { ConnectionStrings__MySqlConnection_DA: conns.DA, ConnectionStrings__MySqlConnection_WF: conns.WF,
    DefaultDbAlias: 'DA', DbEngine: 'mysql', FeatureFlags__RADICACION_TERMINATION_POLICY: 'true',
    Logging__LogLevel__Default: 'Critical',
    Logging__EventLog__LogLevel__Default: 'None',
    'Logging__LogLevel__DocuArchi.Api.Controllers.Radicacion.Terminar.RadicationCompletionPolicyController': 'Information',
    'Logging__LogLevel__MiApp.Services.Service.Radicacion.Terminar.WorkflowTerminationPolicyGateway': 'Information' };
  for (const [key, value] of Object.entries(jwt)) overrides['Jwt__' + key] = value;
  const server = await startApi('existing-policy', 'Production', overrides);
  const cfg = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager');
  cfg.baseUrl = server.baseUrl; cfg.probe = { ...cfg.probe, timeoutMs: 30000 };
  const client = createHttpClient(cfg);
  let auth;
  try { auth = await login(cfg, client); } catch { throw new Error('LOGIN_REAL_FALLIDO'); }
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  const actor = Number(get(claims, 'usuarioid'));
  exigir(actor === 141, 'ACTOR_DISTINTO_DEL_AUTORIZADO');
  const daAlias = get(claims, 'defaulalias'), wfAlias = get(claims, 'defaulaliaswf');
  exigir(daAlias === 'DA' && wfAlias === 'WF', 'ALIAS_AUTENTICADO_INESPERADO');
  evidence.authentication = { http: auth.statusCode, managementUserId: actor, aliasesMatch: true, tokenRecorded: false };
  const endpoint = `/api/radicacion/estados/${stateId}/politica-terminacion`;
  evidence.endpoint = endpoint;
  const unauthorized = await client.request({ method: 'GET', url: server.baseUrl + endpoint });
  comprobar('SIN_TOKEN_HTTP_401', unauthorized.statusCode === 401);
  const response = await client.request({ method: 'GET', url: server.baseUrl + endpoint, headers: { Authorization: 'Bearer ' + auth.token } });
  const body = response.data, data = get(body, 'data'), meta = get(body, 'meta'), workflow = get(data, 'workflow');
  const action = get(data, 'action'), next = get(data, 'nextAction'), destination = get(workflow, 'managedDestinationPreview');
  evidence.http = { status: response.statusCode, success: get(body, 'success'), durationMs: response.durationMs,
    mode: get(data, 'mode') || null, policyVersion: get(data, 'policyVersion') || null,
    action: action ? { key: get(action, 'key'), label: get(action, 'label'), requiresConfirmation: get(action, 'requiresConfirmation') } : null,
    workflow: workflow ? { taskId: get(workflow, 'taskId'), tokenVersion: get(workflow, 'tokenVersion'),
      transitionsPreviewUri: get(workflow, 'transitionsPreviewUri') || null,
      hasManagedDestination: !!destination, hasDestinationLabel: !!get(destination, 'destinationLabel'), hasPreviewToken: !!get(destination, 'previewToken') } : null,
    nextAction: next ? { operation: get(next, 'operation'), commandUri: get(next, 'commandUri') } : null,
    requestId: get(meta, 'requestId') || null, metaKeys: Object.keys(meta || {}),
    diagnosticKeys: Object.keys(get(meta, 'metadata') || {}),
    errors: (get(body, 'errors') || []).map(e => ({ code: get(e, 'code'), field: get(e, 'field'), userMessage: get(e, 'userMessage') })) };
  comprobar('HTTP_200', response.statusCode === 200);
  comprobar('RESPUESTA_EXITOSA', get(body, 'success') === true);
  comprobar('MODO_COINCIDE_CON_REGLA_IMPLEMENTADA', get(data, 'mode') === expectedMode);
  comprobar('REQUEST_ID_PRESENTE', !!get(meta, 'requestId'));
  if (workflow) {
    comprobar('TAREA_CORRECTA', Number(get(workflow, 'taskId')) === taskId);
    comprobar('TOKEN_VERSION_ES_ESTADO_ABIERTO', open.some(r => Number(get(r, 'id_Estado')) === Number(get(workflow, 'tokenVersion'))));
    if (expectedMode === 'WorkflowConnectorSelection') comprobar('URI_PREVIEW_CORRECTA', get(workflow, 'transitionsPreviewUri') === `/api/workflow/tareas/${taskId}/transiciones`);
  }
  if (get(body, 'success') === true) evidence.reactParser = probarParserReact(body, taskId);
  const afterDa = readBatch(conns.DA, daSql), afterWf = readBatch(conns.WF, wfSql);
  evidence.invariants = { daTables: ['RAD_GESTION', 'ra_rad_estados_modulo_radicacion', 'ra_registro_general_radicacion', 'ra_respuesta_radicado'],
    wfTables: ['INICIO_TAREAS_WORKFLOW', 'ESTADOS_TAREA_WORKFLOW'],
    beforeDaSha256: hash(beforeDa), afterDaSha256: hash(afterDa), beforeWfSha256: hash(beforeWf), afterWfSha256: hash(afterWf) };
  comprobar('REGISTROS_DA_SIN_CAMBIOS', hash(beforeDa) === hash(afterDa));
  comprobar('REGISTROS_WF_SIN_CAMBIOS', hash(beforeWf) === hash(afterWf));
  const log = fs.existsSync(server.log) ? fs.readFileSync(server.log, 'utf8') : '';
  evidence.logCorrelationObserved = !!get(meta, 'requestId') && log.includes(String(get(meta, 'requestId')));
  evidence.status = checks.some(c => c.status === 'failed') ? 'failed_api_checks'
    : evidence.reactParser?.status === 'rejected' ? 'passed_api_rejected_by_react_parser' : 'passed_api';
  evidence.limits = ['No browser executed', 'No transition preview, connector resolution or termination called',
    'Snapshots cover only the listed target business records, not every database table',
    'Assembly hashes identify executed binaries; equality with sibling output alone does not prove source-to-binary identity',
    'Other procedure types not executed by this run'];
  console.log(JSON.stringify({ status: evidence.status, endpoint, http: evidence.http, reactParser: evidence.reactParser,
    invariantsUnchanged: hash(beforeDa) === hash(afterDa) && hash(beforeWf) === hash(afterWf), checks }));
  if (checks.some(c => c.status === 'failed')) process.exitCode = 1;
}
main().catch(error => {
  evidence.status = 'blocked_or_execution_failed';
  evidence.failureCode = /^[A-Z0-9_]+$/.test(error.message || '') ? error.message : 'DIAGNOSTICO_NO_PUBLICABLE';
  console.error(JSON.stringify({ status: evidence.status, failureCode: evidence.failureCode })); process.exitCode = 1;
}).finally(async () => {
  if (report) fs.writeFileSync(report, JSON.stringify(evidence, null, 2) + '\n');
  await detenerApisPropias();
});
