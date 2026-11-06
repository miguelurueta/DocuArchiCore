'use strict';
// Una sola alta normal autorizada. Conserva asignado0; nunca libera activos ni repite el POST.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const {readBatch, configString, startApi, detenerApisPropias, owned} = require('./run-scrum485-real.cjs');
const {loadConfig, configForAuthProfile} = require('./src/config');
const {createHttpClient} = require('./src/httpClient');
const {login} = require('./src/auth');
const root = path.resolve(__dirname, '../..'), api = path.resolve(root, '../DocuArchi.Api');
const leer = p => JSON.parse(fs.readFileSync(p, 'utf8'));
const hash = p => crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
const digest = value => crypto.createHash('sha256').update(JSON.stringify(value)).digest('hex');
const campo = (obj, key) => obj?.[Object.keys(obj || {}).find(k => k.toUpperCase() === key.toUpperCase())];
const literal = value => 'CONVERT(0x' + Buffer.from(String(value), 'utf8').toString('hex') + ' USING utf8)';
const resultado = {status: 'pending', case: 7, environment: 'Production', checks: [], http: [], created: [], uploads: 0, pendingOperations: 0, closures: 0};
function exigir(condicion, codigo) { if (!condicion) throw Error('NORMAL485_' + codigo); }
function comprobar(codigo, condicion) { resultado.checks.push({code: codigo, passed: !!condicion}); exigir(condicion, codigo); }
function enteroPositivo(valor) { const id = Number(valor); exigir(Number.isSafeInteger(id) && id > 0, 'IDENTIFICADOR_INVALIDO'); return id; }
function resumirHttp(operation, response) { return {operation, status: response.statusCode, success: response.data?.success, codes: (response.data?.errors || []).map(e => e.Code || e.code).filter(s => typeof s === 'string' && /^[A-Z0-9_]+$/.test(s)), requestId: response.data?.meta?.RequestId}; }
function leerGruposRadicado(conns, numero, tarea) {
  const n = literal(numero), id = enteroPositivo(tarea);
  return [...readBatch(conns.DA, [
    'SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad=' + n,
    'SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad=' + n,
    'SELECT * FROM ra_respuesta_radicado WHERE RADICADO=' + n,
    'SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado=' + n,
    'SELECT l.* FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO=' + n + ' ORDER BY l.id_tran'
  ]), ...readBatch(conns.WF, [
    'SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=' + id,
    'SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=' + id + ' ORDER BY id_Estado',
    'SELECT * FROM DAT_ADIC_TARCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=' + id
  ])];
}
async function ejecutarAltaNormal() {
  exigir(process.argv.includes('--live') && process.argv.includes('--current-test-db'), 'HABILITACION_REQUERIDA');
  process.env.SCRUM307_MYSQL_DATA_DLL = path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  const conns = {}, jwt = {};
  for (const name of ['appsettings.json', 'appsettings.Development.json']) {
    const text = fs.readFileSync(path.join(api, name), 'utf8');
    for (const alias of ['DA', 'WF']) conns[alias] = configString(text, 'MySqlConnection_' + alias) || conns[alias];
    const section = text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  fs.mkdirSync(owned, {recursive: true});
  const review = leer(path.join(root, 'openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/architecture-review.json'));
  resultado.sources = review.sourceEvidence;
  for (const source of resultado.sources) exigir(hash(path.resolve(root, source.path)) === source.sha256, 'FUENTES_CAMBIARON');
  resultado.assemblies = ['MiApp.Repository', 'MiApp.Services'].map(name => {
    const sha256 = hash(path.join(api, 'bin/Debug/net10.0', name + '.dll'));
    exigir(sha256 === hash(path.resolve(root, '..', name, 'bin/Debug/net10.0', name + '.dll')) && sha256 === hash(path.join(root, 'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0', name + '.dll')), 'BINARIOS_INCONSISTENTES');
    return {name, sha256};
  });
  resultado.harnessSha256 = hash(__filename);
  const [tipos, activos, referencias, reloj, config] = readBatch(conns.DA, [
    'SELECT id_Tipo_Doc_Entrante,Descripcion_Doc,estado_tipo_documento,tipo_tramite,system_plantilla_radicado_id_plantilla,util_tipo_modulo_envio,requiere_respuesta,obliga_exp_radicado,id_ruta,ID_WF_FLUJOS_TRABAJO FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=3',
    'SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND estado=0',
    "SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='2600456700100'",
    "SELECT DATE_FORMAT(NOW(),'%Y-%m-%d') Fecha",
    'SELECT id_rad_config_plantilla_radicacion FROM ra_rad_config_plantilla_radicacion WHERE system_plantilla_radicado_id_Plantilla=67 AND Tipo_radicacion_plantilla=1'
  ]);
  const tipo = tipos[0], legado = referencias[0];
  comprobar('CONFIGURACION_NORMAL_TUTELAS', tipos.length === 1 && Number(campo(tipo, 'tipo_tramite')) === 1 && Number(campo(tipo, 'estado_tipo_documento')) === 1 && Number(campo(tipo, 'system_plantilla_radicado_id_plantilla')) === 67 && Number(campo(tipo, 'util_tipo_modulo_envio')) === 2 && Number(campo(tipo, 'requiere_respuesta')) === 1 && Number(campo(tipo, 'obliga_exp_radicado') || 0) === 0 && Number(campo(tipo, 'id_ruta')) === 9 && Number(campo(tipo, 'ID_WF_FLUJOS_TRABAJO') || 0) === 0);
  comprobar('CONFIGURACION_DOCUMENTAL_NUEVO1', config.length === 1);
  comprobar('SIN_ACTIVO_INCOMPATIBLE', activos.length === 0);
  comprobar('REFERENCIA_LEGACY_NORMAL', referencias.length === 1 && Number(campo(legado, 'Tipo_radicado_plantilla')) === 1 && Number(campo(legado, 'tipo_doc_entrante_id_tipo_doc_entrante')) === 3 && Number(campo(legado, 'id_Expediente') || 0) === 0);
  const inicial = ['DA-legacy.json', 'WF-legacy.json'].flatMap(name => leer(path.join(root, '.tmp/comparacion-radicado-0100', name)).results.map(result => { exigir(result.rows.length === 1, 'CAPTURA_INICIAL_NO_UNICA'); return result.rows; }));
  exigir(inicial.length === 8, 'CAPTURA_INICIAL_INCOMPLETA');
  fs.writeFileSync(path.join(owned, 'legacy-inicial-privado.json'), JSON.stringify(inicial, null, 2));
  const referenciaAntes = leerGruposRadicado(conns, '2600456700100', 1091);
  resultado.referenceBeforeSha256 = digest(referenciaAntes);
  const leerContadores = () => readBatch(conns.DA, [
    'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
    'SELECT MAX(id_Radicado) MaxId,COUNT(*) Total FROM RAD_GESTION',
    'SELECT COUNT(*) Total FROM ra_entr_relacion_radicados'
  ]);
  const antes = leerContadores(); resultado.countersBefore = antes[0][0];
  const payload = structuredClone(leer(path.join(root, '.tmp/scrum485-1793726266369-9bc4c1/entrada-positiva-privada.json')));
  const placa = payload.Campos.find(c => c.NombreCampo.toUpperCase() === 'PLACA')?.Valor;
  const fecha = String(reloj[0].Fecha), marker = 'SCRUM485-NORMAL-' + crypto.randomUUID();
  exigir(/^\d{4}-\d{2}-\d{2}$/.test(fecha) && !!String(placa || '').trim(), 'FECHA_O_PLACA_NO_DISPONIBLE');
  payload.IdPlantilla = 67;
  payload.Tipo_tramite = {tipo_doc_entrante: 3, Descripcion: String(campo(tipo, 'Descripcion_Doc'))};
  payload.TipoPlantillaRadicado = {IdTipoPlantillaRdicado: 1, TipoPlantillaRadicado: 'RADICACION'};
  payload.RE_flujo_trabajo = {NombreFlujo: '', id_tipo_flujo_workflow: 0};
  payload.expedienteRelacionado = {idExpediente: 0, Expediente: ''}; payload.radicadoRelacionados = [];
  payload.Remitente = {Nombre: String(campo(legado, 'Remitente_Cor')), id_Dest_Ext: enteroPositivo(campo(legado, 'Remit_Dest_Interno_id_Remit_Dest_Int'))};
  payload.Destinatario = {Destinatario: String(campo(legado, 'Destinatario_Cor')), id_Remit_Dest_Int: enteroPositivo(campo(legado, 'Destinatario_Externo_id_Dest_Ext'))};
  payload.ASUNTO = marker; payload.ANEXOS_COR = String(campo(legado, 'Anexos_Cor') || ''); payload.numeroFolios = Number(campo(legado, 'Numero_Folios'));
  const campos = ['IDENTIFICACION_REMITENTE', 'GRUPOSOCIAL', 'GRUPOETNICO', 'MEDIORECEPCION', 'NOMBREPETICIONA', 'CODIGOCLIENTE', 'PERIODOFACTURA', 'CITARADICADO'];
  payload.Campos = campos.filter(key => campo(legado, key) != null).map(key => ({IdDetallePlantillaRadicado: 0, NombreCampo: key, Valor: String(campo(legado, key))}));
  payload.Campos.push({IdDetallePlantillaRadicado: 0, NombreCampo: 'Fecha_Documento', Valor: fecha}, {IdDetallePlantillaRadicado: 0, NombreCampo: 'PLACA', Valor: String(placa)});
  require('dotenv').config({path: path.join(__dirname, '.env'), quiet: true});
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] = process.env['E2E_' + key];
  const overrides = {ConnectionStrings__MySqlConnection_DA: conns.DA, ConnectionStrings__MySqlConnection_WF: conns.WF, DbEngine: 'mysql'};
  for (const [key, value] of Object.entries(jwt)) overrides['Jwt__' + key] = value;
  resultado.phase = 'start-api'; const server = await startApi('normal-registration', 'Production', overrides);
  const cfg = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager'); cfg.baseUrl = server.baseUrl;
  const client = createHttpClient(cfg); let auth; try { auth = await login(cfg, client); } catch { throw Error('NORMAL485_LOGIN_FALLIDO'); }
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  comprobar('ACTOR_REAL_141', Number(claims.usuarioid) === 141 && claims.defaulalias === 'DA' && claims.defaulaliaswf === 'WF');
  const headers = {Authorization: 'Bearer ' + auth.token, 'Content-Type': 'application/json'};
  const vencimiento = await client.request({method: 'GET', url: server.baseUrl + '/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=3&fechaBase=' + fecha, headers});
  resultado.http.push(resumirHttp('resolve-due-date', vencimiento));
  comprobar('VENCIMIENTO_API', vencimiento.statusCode === 200 && vencimiento.data?.success === true);
  payload.FECHALIMITERESPUESTA = String(vencimiento.data.data.FechaLimiteRespuesta);
  exigir(/^\d{4}-\d{2}-\d{2}$/.test(payload.FECHALIMITERESPUESTA), 'VENCIMIENTO_INVALIDO');
  resultado.dates = {documentaryDate: fecha, dueDate: payload.FECHALIMITERESPUESTA, source: 'Current database day and existing deadline API'};
  fs.writeFileSync(path.join(owned, 'entrada-privada.json'), JSON.stringify(payload, null, 2), {mode: 0o600});
  resultado.inputSha256 = hash(path.join(owned, 'entrada-privada.json'));
  const [activosAntes] = readBatch(conns.DA, ['SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND estado=0']);
  comprobar('SIN_ACTIVO_ANTES_DEL_POST', activosAntes.length === 0);
  resultado.phase = 'single-registration';
  const response = await client.request({method: 'POST', url: server.baseUrl + '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1', headers, data: payload});
  resultado.http.push(resumirHttp('single-normal-registration', response));
  fs.writeFileSync(path.join(owned, 'respuesta-privada.json'), JSON.stringify(response.data, null, 2), {mode: 0o600});
  const [nuevos] = readBatch(conns.DA, ['SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION WHERE Asunto=' + literal(marker)]);
  if (nuevos.length === 1) {
    const numero = String(nuevos[0].Consecutivo_Rad);
    const [estados] = readBatch(conns.DA, ['SELECT id_estado_radicado,id_tarea_workflow,estado FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado=' + literal(numero)]);
    resultado.created.push({radicado: numero, radicadoId: Number(nuevos[0].id_Radicado), stateId: Number(estados[0]?.id_estado_radicado) || 0, taskId: Number(estados[0]?.id_tarea_workflow) || 0, finalState: estados[0] ? Number(estados[0].estado) : null, retained: true});
  }
  comprobar('ALTA_HTTP200', response.statusCode === 200 && response.data?.success === true);
  comprobar('ALTA_PROPIA_UNICA', resultado.created.length === 1 && resultado.created[0].radicadoId > Number(antes[1][0].MaxId));
  const own = resultado.created[0]; enteroPositivo(own.taskId); enteroPositivo(own.stateId);
  const actual = leerGruposRadicado(conns, own.radicado, own.taskId);
  fs.writeFileSync(path.join(owned, 'registros-privados.json'), JSON.stringify(actual, null, 2), {mode: 0o600});
  comprobar('UNA_FILA_POR_GRUPO', actual.every(group => group.length === 1));
  const [doc, general, reply, da, audit, header, wf, dynamic] = actual.map(group => group[0]);
  comprobar('CONSERVA_NUEVO1', Number(campo(doc, 'Tipo_radicado_plantilla')) === 1);
  const [relaciones, cierre] = readBatch(conns.DA, ['SELECT COUNT(*) Total FROM ra_entr_relacion_radicados WHERE ID_RADICADO_GENERAL_PADRE=' + literal(own.radicado), 'SELECT COUNT(*) Total FROM ra_cierre_radicacion_auditoria WHERE id_estado_radicado=' + enteroPositivo(own.stateId)]);
  comprobar('SIN_RELACIONES_INSERTADAS', Number(relaciones[0].Total) === 0);
  comprobar('SIN_EXPEDIENTE', Number(campo(doc, 'id_Expediente') || 0) === 0 && !String(campo(doc, 'Expediente') || '').trim());
  comprobar('CONSERVA_TUTELAS3', Number(campo(doc, 'tipo_doc_entrante_id_tipo_doc_entrante')) === 3);
  comprobar('ASIGNADO0_AL_RADICADOR', Number(campo(da, 'estado')) === 0 && Number(campo(da, 'id_usuario_radicado')) === 27);
  comprobar('DOCUMENTO_GENERAL_Y_DA', Number(campo(general, 'id_Radicado_plantilla')) === own.radicadoId && Number(campo(da, 'id_radicado')) === own.radicadoId);
  comprobar('CONSECUTIVOS_COHERENTES', [[doc, 'Consecutivo_Rad'], [general, 'Consecutivo_Rad'], [da, 'consecutivo_radicado'], [reply, 'RADICADO'], [dynamic, 'RADICADO']].every(([obj, key]) => String(campo(obj, key)) === own.radicado));
  comprobar('TAREA_VINCULADA', Number(campo(da, 'id_tarea_workflow')) === own.taskId && Number(campo(header, 'id_Tarea')) === own.taskId && Number(campo(wf, 'Inicio_Tareas_Workflow_id_Tarea')) === own.taskId && Number(campo(dynamic, 'INICIO_TAREAS_WORKFLOW_ID_TAREA')) === own.taskId);
  comprobar('RESPUESTA_Y_AUDITORIA_VINCULADAS', Number(campo(reply, 'ID_TAREA_WF')) === own.taskId && Number(campo(reply, 'ID_RUTA_WF')) === 9 && Number(campo(audit, 'ID_RESPUESTA_RADICADO')) === Number(campo(reply, 'ID_RESPUESTA_RADICADO')));
  comprobar('PROPIETARIO_Y_ACTIVIDAD', Number(campo(wf, 'Id_Usuario')) === 137 && Number(campo(wf, 'Id_Actividad')) === 91);
  comprobar('RUTA9_SIN_FLUJO', Number(campo(header, 'Rutas_Workflow_id_Ruta')) === 9 && Number(campo(wf, 'ID_FLUJO_TRABAJO') || 0) === 0 && Number(campo(wf, 'ID_ACTIVIDAD_FLUJO_TRABAJO') || 0) === 0);
  comprobar('MARCADOR1_Y_SELECCION_INICIAL', Number(campo(wf, 'ESTADO_ACTIVIDA_MODULO_RAD')) === 1 && campo(wf, 'Fecha_Seleccion') != null && campo(wf, 'Fecha_Fin') == null);
  comprobar('MARCADORES_PLANTILLA_GENERAL', Number(campo(doc, 'Flag_Flow')) === 7 && Number(campo(general, 'Flag_Flow')) === 0);
  comprobar('FECHAS_SOLICITADAS', String(campo(doc, 'Fecha_Documento')).slice(0, 10) === fecha && String(campo(doc, 'FECHALIMITERESPUESTA')).slice(0, 10) === payload.FECHALIMITERESPUESTA);
  comprobar('ASUNTO_Y_FOLIOS_SOLICITADOS', campo(doc, 'Asunto') === marker && Number(campo(doc, 'Numero_Folios')) === payload.numeroFolios);
  comprobar('SIN_CARGA_NI_CIERRE', Number(campo(doc, 'Id_Imagen') || 0) === 0 && Number(cierre[0].Total) === 0);
  const despues = leerContadores(); resultado.countersAfter = despues[0][0];
  comprobar('UN_INCREMENTO_DE_CONSECUTIVOS', Number(despues[0][0].Consecutivo_Rad) === Number(antes[0][0].Consecutivo_Rad) + 1 && Number(despues[0][0].Consecutivo_CodBarra) === Number(antes[0][0].Consecutivo_CodBarra) + 1);
  comprobar('UN_DOCUMENTO_SIN_NUEVAS_RELACIONES', Number(despues[1][0].Total) === Number(antes[1][0].Total) + 1 && Number(despues[2][0].Total) === Number(antes[2][0].Total));
  resultado.referenceAfterSha256 = digest(leerGruposRadicado(conns, '2600456700100', 1091));
  comprobar('REFERENCIA_LEGACY_INTACTA', resultado.referenceBeforeSha256 === resultado.referenceAfterSha256);
  for (const source of resultado.sources) exigir(hash(path.resolve(root, source.path)) === source.sha256, 'FUENTES_CAMBIARON_DURANTE_EJECUCION');
  resultado.phase = 'retained-for-user-review'; resultado.status = 'passed';
}
ejecutarAltaNormal().catch(error => { resultado.status = 'failed'; resultado.failure = /^NORMAL485_[A-Z0-9_]+$/.test(error.message) ? error.message : 'NORMAL485_EJECUCION_FALLIDA'; process.exitCode = 1; }).finally(async () => {
  await detenerApisPropias(); fs.mkdirSync(owned, {recursive: true}); resultado.capturedAtUtc = new Date().toISOString();
  const file = path.join(owned, 'normal-registration-sanitizado.json'); fs.writeFileSync(file, JSON.stringify(resultado, null, 2) + '\n');
  console.log(JSON.stringify({status: resultado.status, phase: resultado.phase, failure: resultado.failure, created: resultado.created, http: resultado.http, passed: resultado.checks.filter(c => c.passed).length, failed: resultado.checks.filter(c => !c.passed), report: path.relative(root, file)}));
});
