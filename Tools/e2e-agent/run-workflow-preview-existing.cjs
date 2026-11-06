'use strict';
// E2E HTTP de preview sobre un registro existente. Solo login y GET; no crea ni elimina fixtures.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto'), Module = require('node:module');
const { readBatch, configString, startApi, detenerApisPropias, owned } = require('./run-scrum485-real.cjs');
const { loadConfig, configForAuthProfile } = require('./src/config');
const { login } = require('./src/auth');
const { createHttpClient } = require('./src/httpClient');
const root = path.resolve(__dirname, '../..'), api = path.resolve(root, '../DocuArchi.Api');
const argument = key => { const i = process.argv.indexOf(key); return i < 0 ? null : process.argv[i + 1]; };
const numero = argument('--radicado'), taskId = Number(argument('--task'));
const get = (o, k) => o?.[Object.keys(o || {}).find(x => x.toLowerCase() === k.toLowerCase())];
const exigir = (condition, code) => { if (!condition) throw Error(code); };
const hash = value => crypto.createHash('sha256').update(Buffer.isBuffer(value) ? value : JSON.stringify(value)).digest('hex');
const entero = value => { const n = Number(value); exigir(Number.isSafeInteger(n) && n > 0, 'ID_INVALIDO'); return n; };
const evidence = { issueKey: 'SCRUM-485', executedAtUtc: new Date().toISOString(), status: 'pending',
  scope: 'Login y GET de transiciones del radicado autorizado existente; sin POST de terminación, cambios de selección ni fixtures.',
  references: ['Tools/e2e-agent/test/scrum390WorkflowPreview.live.e2e.test.js'], checks: [],
  environment: 'Production', processOverrides: { Logging__EventLog__LogLevel__Default: 'None',
    note: 'API efímera con bases actuales y configuración JWT/DA/WF en memoria. Console conserva diagnóstico; no cambia configuración persistida.' } };
const comprobar = (code, condition) => evidence.checks.push({ code, status: condition ? 'passed' : 'failed' });
let report;

function probarParser(payload) {
  const frontend = 'D:/imagenesda/React/DocuArchiCore.react';
  const source = path.join(frontend, 'src/modules/Workflow/Terminar/types/workflowTransitionPreview.parser.ts');
  const esbuild = require(path.join(frontend, 'node_modules/esbuild'));
  const code = esbuild.buildSync({ entryPoints: [source], platform: 'node', format: 'cjs', bundle: true, write: false, logLevel: 'silent' }).outputFiles[0].text;
  const loaded = new Module(source, module); loaded.filename = source; loaded.paths = module.paths; loaded._compile(code, source);
  const result = { sourceSha256: hash(fs.readFileSync(source)) };
  try {
    const parsed = loaded.exports.parseWorkflowPreview(payload, taskId);
    return { ...result, status: 'accepted', taskId: parsed.idTareaWorkflow, tokenVersion: parsed.tokenVersion,
      connectors: parsed.connectors.map(x => ({ id: x.idConector, source: x.source, permitted: x.permitted })) };
  } catch (e) { return { ...result, status: 'rejected', errorType: e.name === 'WorkflowPreviewContractError' ? e.name : 'ParserExecutionError' }; }
}

async function main() {
  exigir(/^\d{10,30}$/.test(numero || '') && Number.isSafeInteger(taskId) && taskId > 0, 'RADICADO_Y_TAREA_REQUERIDOS');
  exigir(process.argv.includes('--live') && process.argv.includes('--current-test-db'), 'EJECUCION_REAL_EXPLICITA_REQUERIDA');
  report = path.join(root, `Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias/transiciones-${numero}-tarea-${taskId}-e2e-real.json`);
  require('dotenv').config({ path: path.join(__dirname, '.env'), quiet: true });
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA'])
    for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] ||= process.env['E2E_' + key];
  process.env.SCRUM307_MYSQL_DATA_DLL ||= path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  fs.mkdirSync(owned, { recursive: true });
  const conns = {}, jwt = {};
  for (const name of ['appsettings.json', 'appsettings.Development.json']) {
    const source = fs.readFileSync(path.join(api, name), 'utf8');
    for (const alias of ['DA', 'WF']) conns[alias] = configString(source, 'MySqlConnection_' + alias) || conns[alias];
    const section = source.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  const daSql = [`SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='${numero}'`,
    `SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='${numero}' ORDER BY id_estado_radicado`,
    `SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='${numero}'`,
    `SELECT * FROM ra_respuesta_radicado WHERE RADICADO='${numero}'`];
  const beforeDa = readBatch(conns.DA, daSql);
  exigir(beforeDa[0].length === 1, 'RADICADO_NO_UNICO');
  const assigned = beforeDa[1].filter(r => Number(get(r, 'estado')) === 0);
  exigir(assigned.length === 1 && Number(get(assigned[0], 'id_tarea_workflow')) === taskId, 'VINCULO_ASIGNADO_CAMBIO');
  const wfSql = [`SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=${taskId}`,
    `SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=${taskId} ORDER BY id_Estado`];
  const beforeWf = readBatch(conns.WF, wfSql);
  const active = beforeWf[1].filter(r => get(r, 'Fecha_Fin') == null && get(r, 'Fecha_Seleccion') != null && Number(get(r, 'ESTADO_TAREA')) === 0);
  exigir(active.length === 1, 'ESTADO_WORKFLOW_SELECCIONADO_NO_UNICO');
  const task = active[0], stateId = entero(get(task, 'id_Estado')), flowId = entero(get(task, 'ID_FLUJO_TRABAJO'));
  const flowNode = entero(get(task, 'ID_ACTIVIDAD_FLUJO_TRABAJO')), owner = entero(get(task, 'Id_Usuario'));
  const routeId = entero(get(task, 'Inicio_Tareas_Workflow_Rutas_Workflow_id_Ruta')), activityId = entero(get(task, 'Id_Actividad'));
  const connectorSql = `SELECT c.*, a.NOMBRE_ACTIVIDAD AS DestinationActivityName FROM wf_registro_conectores_actividades_envio_flujo_trabajo c INNER JOIN wf_registro_actividaes_flujos_trabajo d ON d.ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO=c.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO AND d.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=c.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO AND d.listado_actividades_workflow_Id_Actividad=c.ID_ACTIVIDAD_DESTINO INNER JOIN listado_actividades_workflow a ON a.ID_ACTIVIDAD=d.listado_actividades_workflow_Id_Actividad WHERE c.wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=${flowId} AND c.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE=${flowNode} AND (c.ID_USUARIO_WORKFLOW_FUENTE IS NULL OR c.ID_USUARIO_WORKFLOW_FUENTE=0 OR c.ID_USUARIO_WORKFLOW_FUENTE=${owner}) ORDER BY c.ID_REGISTRO_ACTIVIDAD_ENVIO`;
  const [configured] = readBatch(conns.WF, [connectorSql]);
  evidence.fixture = { radicado: numero, radicationStateId: Number(get(assigned[0], 'id_estado_radicado')), taskId,
    stateId, owner, routeId, activityId, flowId, flowNode, radicationMarker: Number(get(task, 'ESTADO_ACTIVIDA_MODULO_RAD')) };
  evidence.configuredConnectors = configured.map(c => ({ id: Number(c.ID_REGISTRO_ACTIVIDAD_ENVIO),
    sourceActivityId: Number(c.ID_ACTIVIDAD_FUENTE), destinationActivityId: Number(c.ID_ACTIVIDAD_DESTINO),
    sourceNode: Number(c.IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE), destinationNode: Number(c.IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO),
    destinationActivityName: c.DestinationActivityName }));
  console.log(JSON.stringify({ preflight: evidence.fixture, configuredConnectors: evidence.configuredConnectors }));
  const overrides = { ConnectionStrings__MySqlConnection_DA: conns.DA, ConnectionStrings__MySqlConnection_WF: conns.WF,
    DefaultDbAlias: 'DA', DbEngine: 'mysql', Logging__EventLog__LogLevel__Default: 'None',
    'Logging__LogLevel__MiApp.Services.Service.Workflow.Terminar.ConsultarTransicionesDisponiblesService': 'Information' };
  for (const [key, val] of Object.entries(jwt)) overrides['Jwt__' + key] = val;
  const server = await startApi('existing-transitions', 'Production', overrides);
  const config = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager');
  config.baseUrl = server.baseUrl; config.probe = { ...config.probe, timeoutMs: 30000 };
  const client = createHttpClient(config);
  let auth; try { auth = await login(config, client); } catch { throw Error('LOGIN_REAL_FALLIDO'); }
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  exigir(Number(get(claims, 'usuarioid')) === 141 && get(claims, 'defaulalias') === 'DA' && get(claims, 'defaulaliaswf') === 'WF', 'ACTOR_O_ALIAS_INESPERADO');
  evidence.actorGestion = 141;
  const endpoint = `/api/workflow/tareas/${taskId}/transiciones`; evidence.endpoint = endpoint;
  const anonymous = await client.request({ method: 'GET', url: server.baseUrl + endpoint });
  comprobar('SIN_TOKEN_HTTP_401', anonymous.statusCode === 401);
  const response = await client.request({ method: 'GET', url: server.baseUrl + endpoint, headers: { Authorization: 'Bearer ' + auth.token } });
  const body = response.data, data = get(body, 'data'), meta = get(body, 'meta');
  const route = get(data, 'RutaEfectiva'), transitions = get(data, 'Transiciones');
  evidence.http = { status: response.statusCode, success: get(body, 'success'), durationMs: response.durationMs,
    requestId: get(meta, 'RequestId'), taskId: get(data, 'IdTarea'), state: get(data, 'EstadoTarea'),
    tokenVersion: get(data, 'TokenVersion'), effectiveRoute: route,
    transitions: Array.isArray(transitions) ? transitions.map(t => ({ id: get(t, 'IdConector'),
      source: get(t, 'ConnectorSource'), name: get(t, 'Nombre'), destination: get(get(t, 'Destino'), 'NombreActividad'),
      permitted: get(t, 'Permitida'), requirements: (get(t, 'Requisitos') || []).map(r => ({ code: get(r, 'Codigo'), description: get(r, 'Descripcion'), source: get(r, 'Procedencia') })) })) : null,
    errors: (get(body, 'errors') || []).map(e => ({ code: get(e, 'Code'), field: get(e, 'Field'), userMessage: get(e, 'UserMessage') })) };
  comprobar('HTTP_200', response.statusCode === 200);
  comprobar('RESPUESTA_EXITOSA', get(body, 'success') === true);
  comprobar('ID_TAREA_CORRECTO', get(data, 'IdTarea') === taskId);
  comprobar('VERSION_ES_ESTADO_ACTUAL', get(data, 'TokenVersion') === stateId);
  comprobar('RUTA_Y_ACTIVIDAD_ACTUALES', get(route, 'IdRuta') === routeId && get(route, 'IdActividadActual') === activityId);
  comprobar('LISTA_DE_TRANSICIONES', Array.isArray(transitions));
  comprobar('REQUEST_ID_PRESENTE', typeof get(meta, 'RequestId') === 'string' && get(meta, 'RequestId').length >= 8);
  if (Array.isArray(transitions)) {
    const expected = [...new Set(configured.map(c => Number(c.ID_REGISTRO_ACTIVIDAD_ENVIO)))].sort((a, b) => a - b);
    const actual = transitions.map(t => get(t, 'IdConector')).sort((a, b) => a - b);
    comprobar('CONECTORES_COINCIDEN_CON_CONFIGURACION_FILTRADA', hash(expected) === hash(actual));
    comprobar('ORIGEN_FLUJO_Y_PERMITIDAS', transitions.every(t => get(t, 'ConnectorSource') === 'Flujo' && get(t, 'Permitida') === true));
    comprobar('DESTINOS_COINCIDEN_CON_BASE', transitions.every(t => configured.some(c => Number(c.ID_REGISTRO_ACTIVIDAD_ENVIO) === get(t, 'IdConector') && String(c.DestinationActivityName).trim() === get(get(t, 'Destino'), 'NombreActividad'))));
    comprobar('SIN_CAMPOS_INTERNOS_DE_EJECUCION', transitions.every(t => !Object.keys(t).some(k => /^(TransitionKind|Prioridad|AnexoObligatorio|ConnectorRuleSet)$/i.test(k))));
  }
  if (get(body, 'success') === true) {
    evidence.reactParser = probarParser(body);
    comprobar('PARSER_REACT_ACEPTA_RESPUESTA_REAL', evidence.reactParser.status === 'accepted');
  }
  const afterDa = readBatch(conns.DA, daSql), afterWf = readBatch(conns.WF, wfSql), [afterConfig] = readBatch(conns.WF, [connectorSql]);
  evidence.invariants = { daTables: ['RAD_GESTION', 'ra_rad_estados_modulo_radicacion', 'ra_registro_general_radicacion', 'ra_respuesta_radicado'],
    wfTables: ['INICIO_TAREAS_WORKFLOW', 'ESTADOS_TAREA_WORKFLOW'], connectorConfiguration: 'Filtered current-flow connectors and destination activity names',
    beforeDa: hash(beforeDa), afterDa: hash(afterDa), beforeWf: hash(beforeWf), afterWf: hash(afterWf), beforeConfiguration: hash(configured), afterConfiguration: hash(afterConfig) };
  comprobar('REGISTROS_DA_SIN_CAMBIOS', hash(beforeDa) === hash(afterDa));
  comprobar('REGISTROS_WF_SIN_CAMBIOS', hash(beforeWf) === hash(afterWf));
  comprobar('CONFIGURACION_FILTRADA_SIN_CAMBIOS', hash(configured) === hash(afterConfig));
  evidence.binaryProvenance = ['DocuArchi.Api', 'MiApp.Services', 'MiApp.Repository', 'MiApp.Models'].map(name => {
    const file = path.join(api, 'bin/Debug/net10.0', name + '.dll'), sibling = path.join(root, '..', name, 'bin/Debug/net10.0', name + '.dll');
    return { name, sha256: hash(fs.readFileSync(file)), matchesSiblingOutput: fs.existsSync(sibling) && hash(fs.readFileSync(file)) === hash(fs.readFileSync(sibling)) };
  });
  evidence.sourceEvidence = [__filename, path.join(__dirname, 'test/scrum390WorkflowPreview.live.e2e.test.js'),
    path.join(api, 'Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs'),
    path.join(root, '../MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs'),
    path.join(root, '../MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs'),
    path.join(root, '../MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs')]
    .map(file => ({ path: path.relative(root, file).replaceAll('\\', '/'), sha256: hash(fs.readFileSync(file)) }));
  evidence.limits = ['No browser executed; frontend parser invoked in memory with the real response',
    'Permitida=true previews canonical connector eligibility, not successful completion of every execution prerequisite',
    'No termination, connector selection command, upload, pending or reassignment executed',
    'Snapshot checks cover the listed target records and filtered configuration, not all database tables',
    'This launcher requires a flow task; route-only and other actors/configurations not certified',
    'Binary hashes identify executed assemblies; equality with sibling output does not prove source-to-binary identity'];
  evidence.status = evidence.checks.some(c => c.status === 'failed') ? 'failed_checks' : 'passed_api_and_react_parser';
  console.log(JSON.stringify({ status: evidence.status, endpoint, http: evidence.http, reactParser: evidence.reactParser, checks: evidence.checks }));
  if (evidence.checks.some(c => c.status === 'failed')) process.exitCode = 1;
}
main().catch(e => { evidence.status = 'blocked_or_execution_failed'; evidence.failureCode = /^[A-Z0-9_]+$/.test(e.message || '') ? e.message : 'DIAGNOSTICO_NO_PUBLICABLE'; console.error(JSON.stringify({ status: evidence.status, failureCode: evidence.failureCode })); process.exitCode = 1; })
  .finally(async () => { if (report) fs.writeFileSync(report, JSON.stringify(evidence, null, 2) + '\n'); await detenerApisPropias(); });
