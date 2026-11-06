'use strict';
// Una alta por caso/autorización. No modifica React ni libera activos; no repite un POST incierto.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const {readBatch, configString, startApi, detenerApisPropias, owned} = require('./run-scrum485-real.cjs');
const {loadConfig, configForAuthProfile} = require('./src/config');
const {createHttpClient} = require('./src/httpClient');
const {login} = require('./src/auth');
const root = path.resolve(__dirname, '../..'), api = path.resolve(root, '../DocuArchi.Api');
const options = {
  nuevo: {tramite: 3, expediente: false, relacionados: false, recibida: 2, esperada: 1},
  anexo: {tramite: 295, expediente: true, relacionados: false, recibida: 1, esperada: 2},
  relacionado: {tramite: 3, expediente: false, relacionados: true, recibida: 1, esperada: 3},
  ambos: {tramite: 295, expediente: true, relacionados: true, recibida: 2, esperada: 3},
};
const caso = process.argv[process.argv.indexOf('--case') + 1];
const configCaso = options[caso];
const guardPath = configCaso ? path.join(root, '.tmp/scrum485-rq28-e2e', caso, 'intencion.json') : null;
const summary = {scrum: 'SCRUM-485', requirement: 'RQ-28', case: caso, status: 'pending', environment: 'Production',
  startedAtUtc: new Date().toISOString(), scope: 'API real y lectura DA/WF; sin UI React, cargas, pendiente, toma ni terminación',
  checks: [], http: [], created: [], postAttempts: 0};
let guard;
const hash = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
const digest = value => crypto.createHash('sha256').update(JSON.stringify(value)).digest('hex');
const get = (object, name) => object?.[Object.keys(object || {}).find(key => key.toLowerCase() === name.toLowerCase())];
const literal = value => 'CONVERT(0x' + Buffer.from(String(value), 'utf8').toString('hex') + ' USING utf8)';
const fecha = value => String(value ?? '').replace('T', ' ').slice(0, 19);
function exigir(condition, code) { if (!condition) throw new Error('MOD485_' + code); }
function check(code, condition) { summary.checks.push({code, passed: !!condition}); exigir(condition, code); }
function httpResult(operation, response) {
  return {operation, status: response.statusCode, success: response.data?.success, durationMs: response.durationMs,
    requestId: response.data?.meta?.RequestId,
    codes: (response.data?.errors || []).map(error => error.Code || error.code).filter(code => typeof code === 'string' && /^[A-Z0-9_]+$/.test(code))};
}
function guardarGuard() { fs.writeFileSync(guardPath, JSON.stringify(guard, null, 2)); }
async function ejecutar() {
  exigir(configCaso && process.argv.includes('--current-test-db'), 'CASO_Y_BASE_EXPLICITOS_REQUERIDOS');
  exigir(!fs.existsSync(guardPath), 'CASO_YA_INTENTADO_NO_REPETIR_POST');
  process.env.SCRUM307_MYSQL_DATA_DLL = path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  fs.mkdirSync(owned, {recursive: true});
  const conns = {}, jwt = {};
  for (const name of ['appsettings.json', 'appsettings.Development.json']) {
    const source = fs.readFileSync(path.join(api, name), 'utf8');
    for (const alias of ['DA', 'WF']) conns[alias] = configString(source, 'MySqlConnection_' + alias) || conns[alias];
    const section = source.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  const [types, active, reference, clock, configuration, expedientes, children] = readBatch(conns.DA, [
    'SELECT id_Tipo_Doc_Entrante,Descripcion_Doc,estado_tipo_documento,tipo_tramite,system_plantilla_radicado_id_plantilla,util_tipo_modulo_envio,requiere_respuesta,obliga_exp_radicado,id_ruta,ID_WF_FLUJOS_TRABAJO FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=' + configCaso.tramite,
    'SELECT id_estado_radicado,consecutivo_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND estado=0',
    "SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='2600456700100'",
    "SELECT DATE_FORMAT(NOW(),'%Y-%m-%d') Fecha",
    'SELECT id_rad_config_plantilla_radicacion,Tipo_radicacion_plantilla,Descripcion_tipo_radicacion FROM ra_rad_config_plantilla_radicacion WHERE system_plantilla_radicado_id_Plantilla=67 AND Tipo_radicacion_plantilla=1',
    'SELECT ID_EXPEDIENTE,CODIGO_UNICO,ESTADO_EXPEDIENTE FROM expediente_archivo WHERE ID_EXPEDIENTE=647',
    "SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION WHERE Consecutivo_Rad='2600576700082'",
  ]);
  const type = types[0], legacy = reference[0];
  check('TRAMITE_HABILITADO_MODALIDAD_ENVIO2', types.length === 1 && Number(type.estado_tipo_documento) === 1 && Number(type.tipo_tramite) === 1 && Number(type.system_plantilla_radicado_id_plantilla) === 67 && Number(type.util_tipo_modulo_envio) === 2);
  check('RUTA9_SIN_FLUJO_Y_RESPUESTA', Number(type.id_ruta) === 9 && Number(type.ID_WF_FLUJOS_TRABAJO || 0) === 0 && Number(type.requiere_respuesta) === 1);
  check('OBLIGATORIEDAD_EXPEDIENTE_COMPATIBLE', configCaso.expediente || Number(type.obliga_exp_radicado || 0) === 0);
  check('SIN_OTRO_ACTIVO', active.length === 0);
  check('REFERENCIA_Y_CONFIGURACION_NORMAL_UNICAS', reference.length === 1 && configuration.length === 1 && configuration[0].Descripcion_tipo_radicacion === 'RADICACION');
  if (configCaso.expediente) check('EXPEDIENTE_ABIERTO647', expedientes.length === 1 && Number(expedientes[0].ESTADO_EXPEDIENTE) === 1 && !!expedientes[0].CODIGO_UNICO);
  if (configCaso.relacionados) check('REFERENCIA_HIJO975', children.length === 1 && Number(children[0].id_Radicado) === 975);
  summary.scenario = {...configCaso, actorGestion: 141, radicador: 27, propietarioWorkflow: 137, plantilla: 67, tipoRadicadoId: 2,
    configuracionEsperadaId: Number(configuration[0].id_rad_config_plantilla_radicacion)};
  summary.sourceEvidence = [
    '../MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs',
    '../MiApp.Services/Service/Radicacion/Tramite/ModalidadDocumentalRadicacionService.cs',
    '../MiApp.Services/Service/Radicacion/Tramite/ValidacionRadicadosRelacionadosService.cs',
    '../MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs',
    '../MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs',
    '../MiApp.Repository/Repositorio/Radicador/Configuracion/ConfiguracionPlantillaRepository.cs',
  ].map(relative => ({path: relative, sha256: hash(path.resolve(root, relative))}));
  summary.assemblies = ['MiApp.Services', 'MiApp.Repository'].map(name => {
    const sha256 = hash(path.join(api, 'bin/Debug/net10.0', name + '.dll'));
    check('BINARIO_' + name.replaceAll('.', '_') + '_COINCIDE_CON_PRUEBAS', sha256 === hash(path.join(root, 'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0', name + '.dll')) && sha256 === hash(path.join(root, '..', name, 'bin/Debug/net10.0', name + '.dll')));
    return {name, sha256};
  });
  summary.harnessSha256 = hash(__filename);
  if (!process.argv.includes('--live')) { summary.status = 'preflight_passed_no_post'; return; }
  exigir(process.argv.includes('--authorize-one-registration'), 'AUTORIZACION_DE_UNA_ALTA_REQUERIDA');
  require('dotenv').config({path: path.join(__dirname, '.env'), quiet: true});
  exigir(process.env.E2E_USER && process.env.E2E_PASSWORD, 'CREDENCIALES_REALES_NO_DISPONIBLES');
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] = process.env['E2E_' + key];
  const original = JSON.parse(fs.readFileSync(path.join(root, '.tmp/scrum485-1793726266369-9bc4c1/entrada-positiva-privada.json'), 'utf8'));
  const placa = original.Campos.find(field => field.NombreCampo.toUpperCase() === 'PLACA')?.Valor;
  exigir(!!String(placa || '').trim(), 'PLACA_PREVIA_NO_DISPONIBLE');
  const marker = 'SCRUM485-RQ28-' + caso.toUpperCase() + '-' + crypto.randomUUID();
  const date = String(clock[0].Fecha);
  exigir(/^\d{4}-\d{2}-\d{2}$/.test(date), 'FECHA_NO_DISPONIBLE');
  const payload = {...original, IdPlantilla: 67, ASUNTO: marker,
    Tipo_tramite: {tipo_doc_entrante: configCaso.tramite, Descripcion: type.Descripcion_Doc},
    TipoRadicado: {IdTipoRadicado: 2, TipoRadicacion: 'INTERNA'},
    TipoPlantillaRadicado: {IdTipoPlantillaRdicado: configCaso.recibida, TipoPlantillaRadicado: configCaso.recibida === 2 ? 'ANEXO' : 'NUEVO'},
    RE_flujo_trabajo: {id_tipo_flujo_workflow: 0, NombreFlujo: ''},
    expedienteRelacionado: configCaso.expediente ? {idExpediente: 647, Expediente: expedientes[0].CODIGO_UNICO} : {idExpediente: 0, Expediente: ''},
    radicadoRelacionados: configCaso.relacionados ? [{consecutivoRelacionadohijo: '2600576700082', idregistroradicadohijo: 0, idplantillahijo: 0}] : [],
    Remitente: {Nombre: get(legacy, 'Remitente_Cor'), id_Dest_Ext: Number(get(legacy, 'Remit_Dest_Interno_id_Remit_Dest_Int'))},
    Destinatario: {Destinatario: get(legacy, 'Destinatario_Cor'), id_Remit_Dest_Int: Number(get(legacy, 'Destinatario_Externo_id_Dest_Ext'))},
    ANEXOS_COR: String(get(legacy, 'Anexos_Cor') || ''), numeroFolios: Number(get(legacy, 'Numero_Folios')),
  };
  const fields = ['IDENTIFICACION_REMITENTE','GRUPOSOCIAL','GRUPOETNICO','MEDIORECEPCION','NOMBREPETICIONA','CODIGOCLIENTE','PERIODOFACTURA','CITARADICADO'];
  payload.Campos = fields.filter(name => get(legacy, name) != null).map(name => ({IdDetallePlantillaRadicado: 0, NombreCampo: name, Valor: String(get(legacy, name))}));
  payload.Campos.push({IdDetallePlantillaRadicado: 0, NombreCampo: 'Fecha_Documento', Valor: date}, {IdDetallePlantillaRadicado: 0, NombreCampo: 'PLACA', Valor: String(placa)});
  const overrides = {ConnectionStrings__MySqlConnection_DA: conns.DA, ConnectionStrings__MySqlConnection_WF: conns.WF, DbEngine: 'mysql'};
  for (const [key, value] of Object.entries(jwt)) overrides['Jwt__' + key] = value;
  summary.phase = 'start-api';
  const server = await startApi('modalidad-' + caso, 'Production', overrides);
  const config = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager');
  config.baseUrl = server.baseUrl; config.probe = {...config.probe, disableKeepAlive: true, timeoutMs: 30000};
  const client = createHttpClient(config), auth = await login(config, client);
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  check('LOGIN_REAL_LUZ141', Number(claims.usuarioid) === 141 && claims.defaulalias === 'DA' && claims.defaulaliaswf === 'WF');
  const headers = {Authorization: 'Bearer ' + auth.token, 'Content-Type': 'application/json'};
  const due = await client.request({method: 'GET', url: server.baseUrl + '/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=' + configCaso.tramite + '&fechaBase=' + date, headers});
  summary.http.push(httpResult('fecha-limite', due));
  check('FECHA_LIMITE_API_REAL', due.statusCode === 200 && due.data?.success === true);
  payload.FECHALIMITERESPUESTA = String(due.data.data.FechaLimiteRespuesta);
  exigir(/^\d{4}-\d{2}-\d{2}$/.test(payload.FECHALIMITERESPUESTA), 'FECHA_LIMITE_INVALIDA');
  fs.writeFileSync(path.join(owned, 'entrada-privada.json'), JSON.stringify(payload, null, 2));
  summary.inputSha256 = hash(path.join(owned, 'entrada-privada.json'));
  summary.inputPolicy = {source: 'Entrada legacy0100 persistida y PLACA del fixture moderno ya probado; asunto único y fechas actuales explícitos',
    documentaryDate: date, dueDate: payload.FECHALIMITERESPUESTA, modalidadRecibida: configCaso.recibida, tipoRadicado: 'INTERNA/2',
    expected: configCaso.esperada, links: {expediente: configCaso.expediente, relacionados: configCaso.relacionados}, placaIndependentOfInternaExterna: true};
  const counters = () => readBatch(conns.DA, [
    'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
    'SELECT COUNT(*) Total FROM RAD_GESTION', 'SELECT COUNT(*) Total FROM ra_entr_relacion_radicados',
  ]);
  const references = () => readBatch(conns.DA, ["SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad IN('2600456700100','2600576700082') ORDER BY id_Radicado", 'SELECT * FROM expediente_archivo WHERE ID_EXPEDIENTE=647']);
  const referenceBefore = references(), before = counters();
  summary.referenceBeforeSha256 = digest(referenceBefore); summary.countersBefore = before;
  const [stillNoActive] = readBatch(conns.DA, ['SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND estado=0']);
  check('SIN_ACTIVO_INMEDIATAMENTE_ANTES_DEL_POST', stillNoActive.length === 0);
  for (const source of summary.sourceEvidence) exigir(hash(path.resolve(root, source.path)) === source.sha256, 'FUENTES_CAMBIARON_DURANTE_PREFLIGHT');
  fs.mkdirSync(path.dirname(guardPath), {recursive: true});
  guard = {case: caso, status: 'POST_INTENDED', atUtc: new Date().toISOString(), marker, inputSha256: summary.inputSha256,
    authorization: 'Usuario: continua con el flujo; una E2E por aprobación y sin modificar React', postAttempts: 1, report: path.relative(root, path.join(owned, 'resultado-modalidad.json'))};
  fs.writeFileSync(guardPath, JSON.stringify(guard, null, 2), {flag: 'wx'});
  summary.phase = 'single-registration'; summary.postAttempts = 1;
  const response = await client.request({method: 'POST', url: server.baseUrl + '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1', headers, data: payload});
  summary.http.push(httpResult('registrar', response));
  fs.writeFileSync(path.join(owned, 'respuesta-privada.json'), JSON.stringify(response.data, null, 2));
  const [newRows] = readBatch(conns.DA, ['SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION WHERE Asunto=' + literal(marker)]);
  for (const row of newRows) summary.created.push({radicado: String(row.Consecutivo_Rad), radicadoId: Number(row.id_Radicado), retained: true});
  guard.created = summary.created; guard.httpStatus = response.statusCode; guard.status = 'RECONCILIATION_REQUIRED'; guardarGuard();
  check('ALTA_HTTP200_EXITOSA', response.statusCode === 200 && response.data?.success === true);
  check('UNA_SOLA_ALTA_PROPIA', summary.created.length === 1);
  const own = summary.created[0], number = literal(own.radicado);
  const [states] = readBatch(conns.DA, ['SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado=' + number]);
  check('ESTADO_DA_UNICO', states.length === 1);
  own.stateId = Number(states[0].id_estado_radicado); own.taskId = Number(states[0].id_tarea_workflow); own.finalState = Number(states[0].estado);
  guard.created = summary.created; guardarGuard();
  exigir(Number.isSafeInteger(own.taskId) && own.taskId > 0, 'TAREA_NO_CONFIRMADA');
  const groups = [...readBatch(conns.DA, [
    'SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad=' + number,
    'SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad=' + number,
    'SELECT * FROM ra_respuesta_radicado WHERE RADICADO=' + number,
    'SELECT l.* FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO=' + number,
    'SELECT * FROM ra_entr_relacion_radicados WHERE ID_RADICADO_GENERAL_PADRE=' + number,
  ]), ...readBatch(conns.WF, [
    'SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=' + own.taskId,
    'SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=' + own.taskId + ' ORDER BY id_Estado',
    'SELECT * FROM DAT_ADIC_TARCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=' + own.taskId,
  ])];
  fs.writeFileSync(path.join(owned, 'registros-privados.json'), JSON.stringify({groups, states}, null, 2));
  const [docs, generals, replies, audits, relations, headersWf, statesWf, dynamicRows] = groups;
  summary.tables = ['RAD_GESTION','ra_registro_general_radicacion','ra_respuesta_radicado','ra_log_respuesta_radicado','ra_entr_relacion_radicados','INICIO_TAREAS_WORKFLOW','ESTADOS_TAREA_WORKFLOW','DAT_ADIC_TARCONTABILIDADCCV'].map((table, i) => ({table, rows: groups[i].length}));
  summary.tables.push({table: 'ra_rad_estados_modulo_radicacion', rows: states.length});
  check('FILAS_ESPERADAS_UNICAS', [docs,generals,replies,audits,headersWf,statesWf,dynamicRows].every(rows => rows.length === 1));
  const [doc, general, reply, audit, header, stateWf, dynamic] = [docs,generals,replies,audits,headersWf,statesWf,dynamicRows].map(rows => rows[0]);
  const da = states[0];
  check('MODALIDAD_CANONICA_POR_VINCULOS', Number(get(doc, 'Tipo_radicado_plantilla')) === configCaso.esperada);
  check('CLASIFICACION_INTERNA2_INDEPENDIENTE', Number(get(doc, 'IdtipoRadicado')) === 2 && get(doc, 'TipoRadicado') === 'INTERNA');
  check('EXPEDIENTE_CORRECTO', Number(get(doc, 'id_Expediente') || 0) === (configCaso.expediente ? 647 : 0) && String(get(doc, 'Expediente') || '').trim() === (configCaso.expediente ? String(expedientes[0].CODIGO_UNICO).trim() : ''));
  check('CANTIDAD_RELACIONES_CORRECTA', relations.length === (configCaso.relacionados ? 1 : 0));
  if (configCaso.relacionados) check('RELACION_PADRE_HIJO_COMPLETA', Number(relations[0].ID_RADICADO_PLANTILLA_PADRE) === own.radicadoId && String(relations[0].ID_RADICADO_GENERAL_PADRE) === own.radicado && Number(relations[0].ID_RADICADO_PLANTILLA_HIJO) === 975 && String(relations[0].ID_RADICADO_GENERAL_HIJO) === '2600576700082' && Number(relations[0].ID_PLANTILLA_RADICACION_PADRE) === 67 && Number(relations[0].ID_PLANTILLA_RADICACION_HIJO) === 67);
  check('RADICADOR27_ASIGNADO0', Number(get(da, 'estado')) === 0 && Number(get(da, 'id_usuario_radicado')) === 27 && Number(get(da, 'system_plantilla_radicado_id_Plantilla')) === 67);
  check('DOCUMENTO_GENERAL_ESTADO_COHERENTES', Number(get(general, 'id_Radicado_plantilla')) === own.radicadoId && Number(get(da, 'id_radicado')) === own.radicadoId);
  check('TAREA_Y_CONSECUTIVOS_COHERENTES', Number(get(header, 'id_Tarea')) === own.taskId && Number(get(stateWf, 'Inicio_Tareas_Workflow_id_Tarea')) === own.taskId && Number(get(dynamic, 'INICIO_TAREAS_WORKFLOW_ID_TAREA')) === own.taskId && [[general,'Consecutivo_Rad'],[reply,'RADICADO'],[da,'consecutivo_radicado'],[dynamic,'RADICADO']].every(([row,key]) => String(get(row,key)) === own.radicado));
  check('RESPUESTA_Y_AUDITORIA_COHERENTES', Number(get(reply, 'ID_TAREA_WF')) === own.taskId && Number(get(reply, 'ID_RUTA_WF')) === 9 && Number(get(audit, 'ID_RESPUESTA_RADICADO')) === Number(get(reply, 'ID_RESPUESTA_RADICADO')));
  check('ACTOR_PROPIETARIO137_ACTIVIDAD91', Number(get(stateWf, 'Id_Usuario')) === 137 && Number(get(stateWf, 'Id_Actividad')) === 91);
  check('DESTINATARIO_Y_REMITENTE_SEPARADOS', Number(get(doc, 'Destinatario_Externo_id_Dest_Ext')) === payload.Destinatario.id_Remit_Dest_Int && Number(get(doc, 'Remit_Dest_Interno_id_Remit_Dest_Int')) === payload.Remitente.id_Dest_Ext && Number(get(reply, 'ID_REMIT_DEST_INT')) === payload.Destinatario.id_Remit_Dest_Int);
  check('RUTA9_SIN_NODO_DE_FLUJO', Number(get(header, 'Rutas_Workflow_id_Ruta')) === 9 && Number(get(stateWf, 'ID_FLUJO_TRABAJO') || 0) === 0 && Number(get(stateWf, 'ID_ACTIVIDAD_FLUJO_TRABAJO') || 0) === 0);
  check('MARCADOR1_SELECCION_Y_ESTADO_ABIERTO', Number(get(stateWf, 'ESTADO_ACTIVIDA_MODULO_RAD')) === 1 && get(stateWf, 'Fecha_Seleccion') != null && get(stateWf, 'Fecha_Fin') == null && Number(get(stateWf, 'Estado_Tarea')) === 0);
  check('MARCADORES_PLANTILLA7_GENERAL0', Number(get(doc, 'Flag_Flow')) === 7 && Number(get(general, 'Flag_Flow')) === 0);
  check('FECHAS_DOCUMENTAL_Y_VENCIMIENTO', fecha(get(doc, 'Fecha_Documento')).slice(0,10) === date && fecha(get(doc, 'FECHALIMITERESPUESTA')).slice(0,10) === payload.FECHALIMITERESPUESTA);
  check('INSTANTE_OPERATIVO_COMPARTIDO', [get(da,'fecha_registro'),get(reply,'FECHA_REGISTRO'),get(header,'Fecha_Ini_Workflow'),get(stateWf,'Fecha_Inicio'),get(stateWf,'Fecha_Seleccion'),get(dynamic,'FECHARADICADO')].every(value => fecha(value) === fecha(get(doc,'Fecha_Radicado'))));
  check('AUDITORIA_FECHA_COMPLETA', fecha(get(audit,'HORA_REGISTRO')) === fecha(get(doc,'Fecha_Radicado')));
  check('CAMPOS_FORMULARIO_CONSERVADOS', get(doc, 'Asunto') === marker && Number(get(doc, 'Numero_Folios')) === payload.numeroFolios && String(get(doc,'PLACA')) === String(placa));
  const after = counters(); summary.countersAfter = after;
  check('CONSECUTIVO_Y_DOCUMENTO_INCREMENTAN_UNO', Number(after[0][0].Consecutivo_Rad) === Number(before[0][0].Consecutivo_Rad) + 1 && Number(after[0][0].Consecutivo_CodBarra) === Number(before[0][0].Consecutivo_CodBarra) + 1 && Number(after[1][0].Total) === Number(before[1][0].Total) + 1);
  check('RELACIONES_INCREMENTAN_LO_ESPERADO', Number(after[2][0].Total) === Number(before[2][0].Total) + (configCaso.relacionados ? 1 : 0));
  summary.referenceAfterSha256 = digest(references());
  check('REFERENCIAS_Y_EXPEDIENTE_MAESTRO_INTACTOS', summary.referenceAfterSha256 === summary.referenceBeforeSha256);
  const [activeAfter] = readBatch(conns.DA, ['SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND estado=0']);
  check('UN_ACTIVO_PROPIO', activeAfter.length === 1 && Number(activeAfter[0].id_estado_radicado) === own.stateId);
  summary.status = 'automatic_passed_user_acceptance_pending'; summary.phase = 'retained-assigned-for-user-review';
  guard.status = 'COMPLETED'; guard.completedAtUtc = new Date().toISOString(); guardarGuard();
}
ejecutar().catch(error => {
  summary.status = 'failed'; summary.failure = /^MOD485_[A-Z0-9_]+$/.test(error.message) ? error.message : 'MOD485_EJECUCION_FALLIDA';
  if (guard) { guard.status = 'RECONCILIATION_REQUIRED'; guardarGuard(); }
  process.exitCode = 1;
}).finally(async () => {
  await detenerApisPropias(); fs.mkdirSync(owned, {recursive: true}); summary.finishedAtUtc = new Date().toISOString();
  const file = path.join(owned, 'resultado-modalidad.json'); fs.writeFileSync(file, JSON.stringify(summary, null, 2));
  console.log(JSON.stringify({status: summary.status, case: caso, phase: summary.phase, failure: summary.failure, created: summary.created,
    postAttempts: summary.postAttempts, http: summary.http, passed: summary.checks.filter(check => check.passed).length,
    failed: summary.checks.filter(check => !check.passed), report: path.relative(root, file)}));
});
