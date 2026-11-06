'use strict';
// Una solicitud negativa por ejecución; no reintenta POST ni libera radicados activos.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const {readBatch, configString, startApi, detenerApisPropias, owned} = require('./run-scrum485-real.cjs');
const {loadConfig, configForAuthProfile} = require('./src/config');
const {createHttpClient} = require('./src/httpClient');
const {login} = require('./src/auth');
const root = path.resolve(__dirname, '../..'), api = path.resolve(root, '../DocuArchi.Api');
const caseIndex = process.argv.indexOf('--case');
const caso = caseIndex >= 0 ? process.argv[caseIndex + 1] : undefined;
const scenarios = {
  'expediente-obligatorio-ausente': {code: 'RADICACION_EXPEDIENTE_REQUIRED', change: 'Omitir expediente obligatorio conservando la referencia valida.'},
  'expediente-identidad-invalida': {code: 'RADICACION_EXPEDIENTE_INVALID', change: 'Expediente con identidad negativa; referencia valida conservada.'},
  'expediente-sin-identidad': {code: 'RADICACION_EXPEDIENTE_INVALID', change: 'Texto de expediente sin identidad; referencia valida conservada.'},
  'expediente-inexistente': {code: 'RADICACION_EXPEDIENTE_NOT_FOUND', change: 'Identidad positiva cuya ausencia se verifica previamente en DA.'},
  'expediente-no-disponible': {code: 'RADICACION_EXPEDIENTE_NOT_AVAILABLE', change: 'Expediente existente no activo con codigo canonico, sin alterar su estado.'},
  'relacionado-inexistente': {code: 'RADICACION_RELACION_NOT_FOUND', change: 'Referencia inexistente conservando expediente647 valido.'},
  'relacionado-identidad-cruzada': {code: 'RADICACION_RELACION_INCONSISTENT', change: 'Referencia0082 con identidad positiva del documento1028; expediente647 conservado.'},
  'relacionado-identidad-invalida': {code: 'RADICACION_RELACION_INVALID', change: 'Referencia0082 con identidad negativa; expediente647 conservado.'},
  'relacionado-sin-referencias': {code: 'RADICACION_RELACION_REQUIRED', change: 'Modalidad3 explicita sin referencias; expediente647 conservado.'},
};
const scenario = Object.hasOwn(scenarios, caso) ? scenarios[caso] : undefined;
const guardPath = path.join(root, '.tmp/scrum485-rq28-negatives', scenario ? caso : 'invalid-case', 'intencion.json');
const report = {issueKey: 'SCRUM-485', requirement: 'RQ-28', case: caso, status: 'pending', environment: 'Production',
  scope: 'API/login/base DA-WF reales; un rechazo, sin solicitud válida de alta ni cambios a React',
  startedAtUtc: new Date().toISOString(), checks: [], postAttempts: 0, created: []};
const sha = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
const digest = value => crypto.createHash('sha256').update(JSON.stringify(value)).digest('hex');
const exigir = (condition, code) => { if (!condition) throw Error('NEG485_' + code); };
const check = (code, condition) => { report.checks.push({code, passed: !!condition}); exigir(condition, code); };
let guard;
function saveGuard() { fs.writeFileSync(guardPath, JSON.stringify(guard, null, 2) + '\n'); }

async function ejecutar() {
  exigir(!!scenario && process.argv.includes('--current-test-db'), 'CASO_Y_BASE_EXPLICITOS');
  // La guarda se comprueba antes de login, consultas o arranque de API, también en preflight.
  exigir(!fs.existsSync(guardPath), 'CASO_YA_INTENTADO_NO_REPETIR_POST');
  process.env.SCRUM307_MYSQL_DATA_DLL = path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  const conns = {}, jwt = {};
  for (const name of ['appsettings.json', 'appsettings.Development.json']) {
    const source = fs.readFileSync(path.join(api, name), 'utf8');
    for (const alias of ['DA', 'WF']) conns[alias] = configString(source, 'MySqlConnection_' + alias) || conns[alias];
    const section = source.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  const previousGuard = JSON.parse(fs.readFileSync(path.join(root, '.tmp/scrum485-rq28-e2e/ambos/intencion.json'), 'utf8'));
  const previousInput = path.join(path.dirname(path.resolve(root, previousGuard.report)), 'entrada-privada.json');
  check('ENTRADA_POSITIVA_ANTERIOR_INTEGRA', previousGuard.status === 'COMPLETED' && sha(previousInput) === previousGuard.inputSha256);
  const payload = JSON.parse(fs.readFileSync(previousInput, 'utf8'));
  const missingReference = '99999999999999999999', missingExpedienteId = 2147483647;
  const [types, expediente, child, pending, active, missingExpediente, missingChild, crossedChild, inactiveExpediente] = readBatch(conns.DA, [
    'SELECT id_Tipo_Doc_Entrante,Descripcion_Doc,estado_tipo_documento,tipo_tramite,system_plantilla_radicado_id_plantilla,obliga_exp_radicado,util_tipo_modulo_envio FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=295',
    'SELECT ID_EXPEDIENTE,ESTADO_EXPEDIENTE FROM expediente_archivo WHERE ID_EXPEDIENTE=647',
    "SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION WHERE Consecutivo_Rad='2600576700082'",
    'SELECT id_estado_radicado,id_radicado,id_tarea_workflow,estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado IN(307,308,309,310) ORDER BY id_estado_radicado',
    'SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND estado=0',
    'SELECT ID_EXPEDIENTE FROM expediente_archivo WHERE ID_EXPEDIENTE=2147483647',
    "SELECT id_Radicado_plantilla FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='99999999999999999999'",
    "SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION WHERE id_Radicado=1028",
    "SELECT ID_EXPEDIENTE,ESTADO_EXPEDIENTE FROM expediente_archivo WHERE ESTADO_EXPEDIENTE<>1 AND CODIGO_UNICO IS NOT NULL AND TRIM(CODIGO_UNICO)<>'' ORDER BY ID_EXPEDIENTE LIMIT 1",
  ]);
  check('TRAMITE295_HABILITADO_Y_EXPEDIENTE_OBLIGATORIO', types.length === 1 && Number(types[0].estado_tipo_documento) === 1 && Number(types[0].tipo_tramite) === 1 && Number(types[0].system_plantilla_radicado_id_plantilla) === 67 && Number(types[0].obliga_exp_radicado) === 1 && Number(types[0].util_tipo_modulo_envio) === 2);
  check('EXPEDIENTE_DE_LA_ENTRADA_BASE_ABIERTO', expediente.length === 1 && Number(expediente[0].ESTADO_EXPEDIENTE) === 1 && Number(payload.expedienteRelacionado.idExpediente) === 647);
  check('REFERENCIA0082_SIGUE_EXISTIENDO', child.length === 1 && Number(child[0].id_Radicado) === 975 && payload.radicadoRelacionados.length === 1 && payload.radicadoRelacionados[0].consecutivoRelacionadohijo === '2600576700082');
  check('CUATRO_CASOS_SIGUEN_PENDIENTES', pending.length === 4 && pending.every(r => Number(r.estado) === 1));
  check('SIN_ACTIVO_INCOMPATIBLE', active.length === 0);
  check('IDENTIDADES_NEGATIVAS_CONTRASTADAS', missingExpediente.length === 0 && missingChild.length === 0 && crossedChild.length === 1 && Number(crossedChild[0].id_Radicado) !== Number(child[0].id_Radicado));
  if (caso === 'expediente-no-disponible' && inactiveExpediente.length === 0) {
    report.status = 'precondition_unavailable_no_post';
    report.reason = 'No hay expediente no activo con codigo canonico; no se crea ni modifica un fixture para forzar este caso.';
    return;
  }
  const inactiveId = inactiveExpediente.length === 1 ? Number(inactiveExpediente[0].ID_EXPEDIENTE) : 0;
  if (caso === 'expediente-no-disponible') check('EXPEDIENTE_INACTIVO_EXISTENTE', inactiveId > 0 && Number(inactiveExpediente[0].ESTADO_EXPEDIENTE) !== 1);
  report.sources = [
    '../DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs',
    '../MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs',
    '../MiApp.Services/Service/Radicacion/Tramite/ModalidadDocumentalRadicacionService.cs',
    '../MiApp.Services/Service/Radicacion/Tramite/ValidacionRadicadosRelacionadosService.cs',
    '../MiApp.Services/Service/Radicacion/Tramite/Errors/ExpedienteRelacionadoRadicacionErrors.cs',
    '../MiApp.Services/Service/Radicacion/Tramite/Errors/RadicadosRelacionadosRadicacionErrors.cs',
    '../MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs',
    '../MiApp.Repository/Repositorio/Radicador/Tramite/ConsultaRadicadosRelacionados.cs',
    '../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs',
  ].map(relative => ({path: relative, sha256: sha(path.resolve(root, relative))}));
  report.assemblies = ['MiApp.Services', 'MiApp.Repository'].map(name => {
    const apiHash = sha(path.join(api, 'bin/Debug/net10.0', name + '.dll'));
    check('BINARIO_VIGENTE_' + name.replaceAll('.', '_'), apiHash === sha(path.join(root, '..', name, 'bin/Debug/net10.0', name + '.dll')) && apiHash === sha(path.join(root, 'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0', name + '.dll')));
    return {name, sha256: apiHash};
  });
  report.harnessSha256 = sha(__filename);
  report.scenario = {tramiteId: 295, plantillaId: 67, actorGestionId: 141, radicadorId: 27, relatedRadicado: '2600576700082',
    changedInput: scenario.change,
    expectedHttp: 400, expectedErrorCode: scenario.code, expectedNewRegistrations: 0};
  switch (caso) {
    case 'expediente-obligatorio-ausente': payload.expedienteRelacionado = {idExpediente: 0, Expediente: ''}; break;
    case 'expediente-identidad-invalida': payload.expedienteRelacionado = {idExpediente: -1, Expediente: ''}; break;
    case 'expediente-sin-identidad': payload.expedienteRelacionado = {idExpediente: 0, Expediente: 'TEXTO-SIN-IDENTIDAD'}; break;
    case 'expediente-inexistente': payload.expedienteRelacionado = {idExpediente: missingExpedienteId, Expediente: ''}; break;
    case 'expediente-no-disponible': payload.expedienteRelacionado = {idExpediente: inactiveId, Expediente: ''}; break;
    case 'relacionado-inexistente': payload.radicadoRelacionados = [{consecutivoRelacionadohijo: missingReference, idregistroradicadohijo: 0, idplantillahijo: 0}]; break;
    case 'relacionado-identidad-cruzada': payload.radicadoRelacionados[0].idregistroradicadohijo = Number(crossedChild[0].id_Radicado); break;
    case 'relacionado-identidad-invalida': payload.radicadoRelacionados[0].idregistroradicadohijo = -1; break;
    case 'relacionado-sin-referencias': payload.TipoPlantillaRadicado = {IdTipoPlantillaRdicado: 3, TipoPlantillaRadicado: 'RELACIONADO'}; payload.radicadoRelacionados = []; break;
    default: exigir(false, 'CASO_NO_IMPLEMENTADO');
  }
  report.negativeFixture = {expedienteId: payload.expedienteRelacionado.idExpediente, relatedCount: payload.radicadoRelacionados.length};
  if (!process.argv.includes('--live')) { report.status = 'preflight_passed_no_post'; return; }
  exigir(process.argv.includes('--authorize-one-rejection'), 'AUTORIZACION_DE_UN_RECHAZO_REQUERIDA');
  require('dotenv').config({path: path.join(__dirname, '.env'), quiet: true});
  exigir(process.env.E2E_USER && process.env.E2E_PASSWORD, 'CREDENCIALES_REALES_REQUERIDAS');
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA'])
    for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] = process.env['E2E_' + key];
  fs.mkdirSync(owned, {recursive: true});
  const marker = 'SCRUM485-RQ28-NEG-' + caso + '-' + crypto.randomUUID();
  payload.ASUNTO = marker;
  const inputFile = path.join(owned, 'entrada-negativa-privada.json');
  fs.writeFileSync(inputFile, JSON.stringify(payload, null, 2));
  report.inputSha256 = sha(inputFile);
  const overrides = {ConnectionStrings__MySqlConnection_DA: conns.DA, ConnectionStrings__MySqlConnection_WF: conns.WF, DbEngine: 'mysql'};
  for (const [key, value] of Object.entries(jwt)) overrides['Jwt__' + key] = value;
  const server = await startApi('rq28-negative-' + caso, 'Production', overrides);
  const config = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager');
  config.baseUrl = server.baseUrl;
  config.probe = {...config.probe, disableKeepAlive: true, timeoutMs: 30000};
  const client = createHttpClient(config), auth = await login(config, client);
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  check('LOGIN_REAL_LUZ141', Number(claims.usuarioid) === 141 && claims.defaulalias === 'DA' && claims.defaulaliaswf === 'WF');
  const snapshot = () => ({
    da: readBatch(conns.DA, [
      'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
      'SELECT COUNT(*) Total FROM RAD_GESTION', 'SELECT COUNT(*) Total FROM ra_registro_general_radicacion',
      'SELECT COUNT(*) Total FROM ra_entr_relacion_radicados', 'SELECT COUNT(*) Total FROM ra_respuesta_radicado',
      'SELECT COUNT(*) Total FROM ra_log_respuesta_radicado', 'SELECT COUNT(*) Total FROM ra_rad_estados_modulo_radicacion',
      "SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad IN('2600456700100','2600576700082','2600456700135','2600456700136','2600456700137','2600456700138') ORDER BY id_Radicado",
      'SELECT * FROM expediente_archivo WHERE ID_EXPEDIENTE IN(647,' + inactiveId + ') ORDER BY ID_EXPEDIENTE',
      'SELECT * FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado IN(307,308,309,310) ORDER BY id_estado_radicado',
      'SELECT * FROM ra_entr_relacion_radicados ORDER BY ID_RELACION',
      'SELECT * FROM ra_registro_general_radicacion WHERE id_Radicado_plantilla IN(975,1028,1029,1030,1031) AND System_Plantilla_Radicado_id_Plantilla=67 ORDER BY id_registro_general_radicado',
    ]),
    wf: readBatch(conns.WF, [
      'SELECT COUNT(*) Total FROM INICIO_TAREAS_WORKFLOW', 'SELECT COUNT(*) Total FROM ESTADOS_TAREA_WORKFLOW',
      'SELECT COUNT(*) Total FROM DAT_ADIC_TARCONTABILIDADCCV',
      'SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea IN(1120,1121,1122,1123) ORDER BY id_Tarea',
      'SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea IN(1120,1121,1122,1123) ORDER BY id_Estado',
      'SELECT * FROM DAT_ADIC_TARCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA IN(1120,1121,1122,1123) ORDER BY INICIO_TAREAS_WORKFLOW_ID_TAREA',
    ]),
  });
  const before = snapshot();
  for (const s of report.sources) exigir(sha(path.resolve(root, s.path)) === s.sha256, 'FUENTE_CAMBIO_DURANTE_PREFLIGHT');
  guard = {case: caso, status: 'POST_INTENDED', atUtc: new Date().toISOString(), authorization: 'Usuario: continua con el flujo; matriz negativa backend, una solicitud por caso y ninguna alta valida.',
    expectedErrorCode: report.scenario.expectedErrorCode, postAttempts: 1, marker, inputSha256: report.inputSha256,
    report: path.relative(root, path.join(owned, 'resultado-negativo.json'))};
  fs.mkdirSync(path.dirname(guardPath), {recursive: true});
  fs.writeFileSync(guardPath, JSON.stringify(guard, null, 2) + '\n', {flag: 'wx'});
  report.postAttempts = 1;
  const response = await client.request({method: 'POST', url: server.baseUrl + '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1',
    headers: {Authorization: 'Bearer ' + auth.token, 'Content-Type': 'application/json'}, data: payload});
  fs.writeFileSync(path.join(owned, 'respuesta-negativa-privada.json'), JSON.stringify(response.data, null, 2));
  guard.status = 'RECONCILIATION_REQUIRED'; guard.httpStatus = response.statusCode; saveGuard();
  // Reconciliar aunque el HTTP sea inesperado; no confundir timeout con ausencia de persistencia.
  const after = snapshot();
  const [created] = readBatch(conns.DA, ["SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION WHERE Asunto=CONVERT(0x" + Buffer.from(marker).toString('hex') + ' USING utf8)']);
  report.created = created.map(row => ({idRadicado: Number(row.id_Radicado), consecutivo: String(row.Consecutivo_Rad)}));
  report.beforeSha256 = digest(before); report.afterSha256 = digest(after);
  report.persistence = {counterUnchanged: digest(before.da[0]) === digest(after.da[0]),
    daRowCountsBefore: before.da.slice(1,7).map(rows => Number(rows[0].Total)), daRowCountsAfter: after.da.slice(1,7).map(rows => Number(rows[0].Total)),
    wfRowCountsBefore: before.wf.slice(0,3).map(rows => Number(rows[0].Total)), wfRowCountsAfter: after.wf.slice(0,3).map(rows => Number(rows[0].Total)),
    pending: after.da[9].map(row => ({idEstado: Number(row.id_estado_radicado), estado: Number(row.estado), tarea: Number(row.id_tarea_workflow)}))};
  const body = response.data, error = body?.errors?.[0], meta = body?.meta, metadata = meta?.Metadata;
  report.http = {status: response.statusCode, success: body?.success, errorCode: error?.Code, userMessage: error?.UserMessage,
    requestId: meta?.RequestId, stage: metadata?.Stage, operation: metadata?.Operation, technicalCode: metadata?.TechnicalCode, technicalDetail: metadata?.TechnicalDetail};
  check('CERO_RADICADOS_CREADOS', report.created.length === 0);
  check('CONSECUTIVOS_Y_TABLAS_DA_WF_INTACTOS', report.beforeSha256 === report.afterSha256);
  check('HTTP400_RECHAZO_ESPERADO', response.statusCode === 400 && body?.success === false && error?.Code === report.scenario.expectedErrorCode);
  check('CONTRATO_COMPATIBLE', body.data === null && body.message === error.UserMessage && typeof error.UserMessage === 'string' && error.UserMessage.length > 0);
  check('DIAGNOSTICO_PRODUCTION', meta.Status === 'ERROR' && typeof meta.RequestId === 'string' && meta.RequestId.length > 0 && ['Stage','Operation','TechnicalCode','TechnicalDetail'].every(k => typeof metadata[k] === 'string' && metadata[k].length > 0));
  const serialized = JSON.stringify(body);
  check('DIAGNOSTICO_SIN_DATOS_FORMULARIO', !serialized.includes(marker) && !serialized.includes('2600576700082') && !serialized.includes('token=') && !serialized.includes('SELECT ') && !serialized.includes('C:\\'));
  let log;
  for (let attempt = 0; attempt < 20 && !log; attempt++) {
    const lines = fs.readFileSync(server.log, 'utf8').split(/\r?\n/);
    for (const line of lines) { try { const entry = JSON.parse(line); if (entry.Category === 'MiApp.Services.Service.Radicacion.Tramite.RegistrarRadicacionEntranteService' && entry.State?.RequestId === meta.RequestId) log = entry; } catch {} }
    if (!log) await new Promise(resolve => setTimeout(resolve, 100));
  }
  check('LOG_CORRELACIONADO', !!log && log.State.ErrorCode === error.Code && log.State.Stage === metadata.Stage && log.State.Operation === metadata.Operation && log.State.MetaStatus === 'ERROR' && Number(log.State.UsuarioId) === 141 && Number(log.State.DurationMs) >= 0);
  const serializedLog = JSON.stringify(log);
  check('LOG_SIN_DATOS_FORMULARIO', !serializedLog.includes(marker) && !serializedLog.includes('2600576700082') && !serializedLog.includes(missingReference) && !serializedLog.includes('TEXTO-SIN-IDENTIDAD') && !serializedLog.includes('SELECT ') && !serializedLog.includes('token=') && !serializedLog.includes('C:\\'));
  report.logEvidence = {requestId: log.State.RequestId, stage: log.State.Stage, operation: log.State.Operation, errorCode: log.State.ErrorCode,
    metaStatus: log.State.MetaStatus, durationMs: Number(log.State.DurationMs), usuarioId: Number(log.State.UsuarioId), rawLogPublished: false};
  report.status = 'passed';
  guard.status = 'COMPLETED'; guard.completedAtUtc = new Date().toISOString(); guard.created = []; guard.errorCode = error.Code; saveGuard();
}

ejecutar().catch(error => {
  report.status = 'failed'; report.failure = /^NEG485_[A-Z0-9_]+$/.test(error.message) ? error.message : 'NEG485_EJECUCION_FALLIDA';
  if (guard) { guard.status = 'RECONCILIATION_REQUIRED'; saveGuard(); }
  process.exitCode = 1;
}).finally(async () => {
  await detenerApisPropias();
  fs.mkdirSync(owned, {recursive: true}); report.finishedAtUtc = new Date().toISOString();
  const file = path.join(owned, 'resultado-negativo.json'); fs.writeFileSync(file, JSON.stringify(report, null, 2) + '\n');
  console.log(JSON.stringify({status: report.status, case: caso, failure: report.failure, postAttempts: report.postAttempts,
    created: report.created, http: report.http, checksPassed: report.checks.filter(c => c.passed).length,
    failedChecks: report.checks.filter(c => !c.passed), report: path.relative(root, file)}));
});
