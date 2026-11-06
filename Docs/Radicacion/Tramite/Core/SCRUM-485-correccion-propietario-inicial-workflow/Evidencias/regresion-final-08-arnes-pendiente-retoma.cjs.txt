'use strict';
// Prueba8 autorizada: solo 0→1→0 sobre el fixture propio125. No crea, cierra ni repara radicados.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const {readBatch, configString, startApi, detenerApisPropias, owned} = require('./run-scrum485-real.cjs');
const {loadConfig, configForAuthProfile} = require('./src/config');
const {createHttpClient} = require('./src/httpClient');
const {login} = require('./src/auth');
const root = path.resolve(__dirname, '../..'), api = path.resolve(root, '../DocuArchi.Api');
const objetivo = {radicado: '2600456700125', radicadoId: 1018, stateId: 297, taskId: 1111, radicador: 27, templateId: 67};
const resultado = {status: 'pending', case: 8, environment: 'Production', target: objetivo, checks: [], http: [], created: [], uploads: 0, closures: 0, finalState: null};
const leer = p => JSON.parse(fs.readFileSync(p, 'utf8'));
const hash = p => crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex');
const digest = value => crypto.createHash('sha256').update(JSON.stringify(value)).digest('hex');
const campo = (o, key) => o?.[Object.keys(o || {}).find(k => k.toUpperCase() === key.toUpperCase())];
function exigir(condicion, codigo) { if (!condicion) throw Error('PENDING485_' + codigo); }
function comprobar(code, condicion) { resultado.checks.push({code, passed: !!condicion}); exigir(condicion, code); }
function resumirHttp(operation, response) { return {operation, status: response.statusCode, success: response.data?.success, codes: (response.data?.errors || []).map(e => e.Code || e.code).filter(s => typeof s === 'string' && /^[A-Z0-9_]+$/.test(s)), requestId: response.data?.meta?.RequestId}; }
function leerGrupos(conns) {
  return [...readBatch(conns.DA, [
    "SELECT * FROM RAD_GESTION WHERE Consecutivo_Rad='2600456700125'",
    "SELECT * FROM ra_registro_general_radicacion WHERE Consecutivo_Rad='2600456700125'",
    "SELECT * FROM ra_respuesta_radicado WHERE RADICADO='2600456700125'",
    "SELECT * FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='2600456700125'",
    "SELECT l.* FROM ra_log_respuesta_radicado l JOIN ra_respuesta_radicado r ON r.ID_RESPUESTA_RADICADO=l.ID_RESPUESTA_RADICADO WHERE r.RADICADO='2600456700125' ORDER BY l.id_tran"
  ]), ...readBatch(conns.WF, [
    'SELECT * FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=1111',
    'SELECT * FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=1111 ORDER BY id_Estado',
    'SELECT * FROM DAT_ADIC_TARCONTABILIDADCCV WHERE INICIO_TAREAS_WORKFLOW_ID_TAREA=1111'
  ])];
}
function normalizarEstadoSoloParaComparacion(grupos) {
  const copia = structuredClone(grupos);
  const row = copia[3][0], key = Object.keys(row).find(k => k.toLowerCase() === 'estado');
  row[key] = 0;
  return copia;
}
function registrarComparacion(antes, despues, etapa, estadoEsperado) {
  const tables = ['RAD_GESTION', 'ra_registro_general_radicacion', 'ra_respuesta_radicado', 'ra_rad_estados_modulo_radicacion', 'ra_log_respuesta_radicado', 'INICIO_TAREAS_WORKFLOW', 'ESTADOS_TAREA_WORKFLOW', 'DAT_ADIC_TARCONTABILIDADCCV'];
  return tables.map((table, i) => {
    const a = antes[i], b = despues[i];
    if (a.length !== 1 || b.length !== 1) return {table, etapa, beforeRows: a.length, afterRows: b.length, columns: 0, unexpectedCardinality: true, differences: []};
    const keys = [...new Set([...Object.keys(a[0]), ...Object.keys(b[0])])];
    const differences = keys.filter(k => JSON.stringify(a[0][k]) !== JSON.stringify(b[0][k])).map(field => ({field, allowed: i === 3 && field.toLowerCase() === 'estado' && Number(b[0][field]) === estadoEsperado, reason: i === 3 && field.toLowerCase() === 'estado' ? 'Transición de estado DA explícitamente autorizada.' : 'Cambio adicional no esperado.'}));
    return {table, etapa, beforeRows: 1, afterRows: 1, columns: keys.length, differences};
  });
}
async function ejecutarPendienteYRetoma() {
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
  resultado.additionalSources = ['../DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionPendientesController.cs', '../MiApp.Services/Service/Radicacion/Tramite/EnviarRadicadoPendienteService.cs', '../MiApp.Repository/Repositorio/Radicador/Tramite/EnviarRadicadoPendienteRepository.cs', '../MiApp.Repository/Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs'].map(p => ({path: p, sha256: hash(path.resolve(root, p))}));
  resultado.assemblies = ['MiApp.Repository', 'MiApp.Services'].map(name => {
    const sha256 = hash(path.join(api, 'bin/Debug/net10.0', name + '.dll'));
    exigir(sha256 === hash(path.resolve(root, '..', name, 'bin/Debug/net10.0', name + '.dll')) && sha256 === hash(path.join(root, 'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0', name + '.dll')), 'BINARIOS_INCONSISTENTES');
    return {name, sha256};
  });
  resultado.harnessSha256 = hash(__filename);
  const proof = leer(path.join(root, 'Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias/regresion-final-07-normal-e2e-real.json'));
  comprobar('FIXTURE_PROPIO_PRUEBA7', proof.created.length === 1 && proof.created[0].radicado === objetivo.radicado && proof.created[0].radicadoId === objetivo.radicadoId && proof.created[0].stateId === objetivo.stateId && proof.created[0].taskId === objetivo.taskId);
  const antes = leerGrupos(conns);
  comprobar('UNA_FILA_EN_CADA_GRUPO_INICIAL', antes.every(g => g.length === 1));
  const da = antes[3][0], wf = antes[6][0];
  resultado.finalState = Number(campo(da, 'estado'));
  comprobar('ESTADO_PROPIO_ASIGNADO0', Number(campo(da, 'estado')) === 0 && Number(campo(da, 'id_estado_radicado')) === 297 && Number(campo(da, 'id_radicado')) === 1018 && Number(campo(da, 'id_tarea_workflow')) === 1111 && Number(campo(da, 'id_usuario_radicado')) === 27 && Number(campo(da, 'system_plantilla_radicado_id_Plantilla')) === 67);
  comprobar('TAREA_INICIAL_VALIDA', Number(campo(wf, 'Id_Usuario')) === 137 && Number(campo(wf, 'Id_Actividad')) === 91 && Number(campo(wf, 'ESTADO_ACTIVIDA_MODULO_RAD')) === 1 && campo(wf, 'Fecha_Seleccion') != null && campo(wf, 'Fecha_Fin') == null);
  fs.writeFileSync(path.join(owned, 'antes-privado.json'), JSON.stringify(antes, null, 2), {mode: 0o600});
  const leerContadores = () => [...readBatch(conns.DA, [
    'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
    'SELECT MAX(id_Radicado) MaxId,COUNT(*) Total FROM RAD_GESTION',
    'SELECT COUNT(*) Total FROM ra_entr_relacion_radicados',
    'SELECT COUNT(*) Total FROM ra_cierre_radicacion_auditoria WHERE id_estado_radicado=297'
  ]), ...readBatch(conns.WF, ['SELECT COUNT(*) Total FROM INICIO_TAREAS_WORKFLOW', 'SELECT COUNT(*) Total FROM ESTADOS_TAREA_WORKFLOW', 'SELECT COUNT(*) Total FROM DAT_ADIC_TARCONTABILIDADCCV'])];
  const contadorAntes = leerContadores(); resultado.countersBeforeSha256 = digest(contadorAntes);
  const leerActivosAjenos = () => readBatch(conns.DA, ['SELECT id_estado_radicado FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND id_estado_radicado<>297'])[0];
  comprobar('SIN_OTRO_ACTIVO', leerActivosAjenos().length === 0);
  require('dotenv').config({path: path.join(__dirname, '.env'), quiet: true});
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] = process.env['E2E_' + key];
  const overrides = {ConnectionStrings__MySqlConnection_DA: conns.DA, ConnectionStrings__MySqlConnection_WF: conns.WF, DbEngine: 'mysql'};
  for (const [key, value] of Object.entries(jwt)) overrides['Jwt__' + key] = value;
  resultado.phase = 'start-api'; const server = await startApi('pending-roundtrip', 'Production', overrides);
  const cfg = configForAuthProfile(loadConfig(path.join(__dirname, 'config.scrum402.local.json')), 'instrumentosManager'); cfg.baseUrl = server.baseUrl;
  const client = createHttpClient(cfg); let auth; try { auth = await login(cfg, client); } catch { throw Error('PENDING485_LOGIN_FALLIDO'); }
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  comprobar('ACTOR_REAL_141', Number(claims.usuarioid) === 141 && claims.defaulalias === 'DA' && claims.defaulaliaswf === 'WF');
  const headers = {Authorization: 'Bearer ' + auth.token, 'Content-Type': 'application/json'};
  resultado.phase = 'send-owned-fixture-to-pending';
  const pendiente = await client.request({method: 'POST', url: server.baseUrl + '/api/radicacion/pendientes/297/enviar-pendiente', headers, data: {}});
  resultado.http.push(resumirHttp('send-to-pending', pendiente));
  fs.writeFileSync(path.join(owned, 'respuesta-pendiente-privada.json'), JSON.stringify(pendiente.data, null, 2), {mode: 0o600});
  comprobar('PENDIENTE_HTTP200', pendiente.statusCode === 200 && pendiente.data?.success === true);
  comprobar('CONTRATO_PENDIENTE_0_A_1', Number(pendiente.data.data.IdEstadoRadicado) === 297 && Number(pendiente.data.data.EstadoAnterior) === 0 && Number(pendiente.data.data.EstadoActual) === 1);
  const enPendiente = leerGrupos(conns); resultado.finalState = Number(campo(enPendiente[3][0], 'estado'));
  fs.writeFileSync(path.join(owned, 'pendiente-privado.json'), JSON.stringify(enPendiente, null, 2), {mode: 0o600});
  comprobar('ESTADO_DA_PENDIENTE1', resultado.finalState === 1);
  resultado.pendingComparison = registrarComparacion(antes, enPendiente, 'pending', 1);
  comprobar('PENDIENTE_SOLO_CAMBIA_ESTADO_DA', digest(normalizarEstadoSoloParaComparacion(enPendiente)) === digest(antes));
  comprobar('CONTADORES_SIN_CAMBIOS_EN_PENDIENTE', digest(leerContadores()) === resultado.countersBeforeSha256);
  comprobar('SIN_OTRO_ACTIVO_ANTES_DE_RETOMA', leerActivosAjenos().length === 0);
  resultado.phase = 'take-same-pending-fixture';
  const toma = await client.request({method: 'POST', url: server.baseUrl + '/api/radicacion/pendientes/297/tomar', headers, data: {}});
  resultado.http.push(resumirHttp('take-same-pending', toma));
  fs.writeFileSync(path.join(owned, 'respuesta-retoma-privada.json'), JSON.stringify(toma.data, null, 2), {mode: 0o600});
  comprobar('RETOMA_HTTP200', toma.statusCode === 200 && toma.data?.success === true);
  const response = toma.data.data;
  comprobar('CONTRATO_RETOMA_MISMA_IDENTIDAD', Number(response.IdEstadoRadicado) === 297 && Number(response.IdRadicado) === 1018 && String(response.ConsecutivoRadicado) === objetivo.radicado && Number(response.IdTareaWorkflow) === 1111 && Number(response.EstadoAnterior) === 1 && Number(response.EstadoActual) === 0);
  comprobar('RETOMA_NO_CREO_WORKFLOW', response.MetadataOperativa?.WorkflowFueCreado === false);
  const despues = leerGrupos(conns); resultado.finalState = Number(campo(despues[3][0], 'estado'));
  fs.writeFileSync(path.join(owned, 'retomado-privado.json'), JSON.stringify(despues, null, 2), {mode: 0o600});
  resultado.finalComparison = registrarComparacion(antes, despues, 'retaken', 0);
  comprobar('RETOMA_RESTAURA_ASIGNADO0', resultado.finalState === 0);
  comprobar('OCHO_GRUPOS_IDENTICOS_AL_INICIO', digest(antes) === digest(despues));
  comprobar('TAREA_Y_FECHAS_WORKFLOW_INTACTAS', digest(antes.slice(5)) === digest(despues.slice(5)));
  comprobar('DOCUMENTO_Y_RESPUESTA_INTACTOS', digest([antes[0], antes[1], antes[2], antes[4]]) === digest([despues[0], despues[1], despues[2], despues[4]]));
  resultado.countersAfterSha256 = digest(leerContadores());
  comprobar('CONTADORES_FINALES_INTACTOS', resultado.countersBeforeSha256 === resultado.countersAfterSha256);
  resultado.snapshots = {beforeSha256: digest(antes), pendingSha256: digest(enPendiente), pendingWithOnlyStateNormalizedSha256: digest(normalizarEstadoSoloParaComparacion(enPendiente)), finalSha256: digest(despues)};
  resultado.snapshotColumns = resultado.finalComparison.reduce((n, t) => n + t.columns, 0);
  for (const source of [...resultado.sources, ...resultado.additionalSources]) exigir(hash(path.resolve(root, source.path)) === source.sha256, 'FUENTES_CAMBIARON_DURANTE_EJECUCION');
  resultado.phase = 'retained-assigned-for-user-review'; resultado.status = 'passed';
}
ejecutarPendienteYRetoma().catch(error => { resultado.status = 'failed'; resultado.failure = /^PENDING485_[A-Z0-9_]+$/.test(error.message) ? error.message : 'PENDING485_EJECUCION_FALLIDA'; process.exitCode = 1; }).finally(async () => {
  await detenerApisPropias(); fs.mkdirSync(owned, {recursive: true}); resultado.capturedAtUtc = new Date().toISOString();
  const file = path.join(owned, 'pending-roundtrip-sanitizado.json'); fs.writeFileSync(file, JSON.stringify(resultado, null, 2) + '\n');
  console.log(JSON.stringify({status: resultado.status, phase: resultado.phase, failure: resultado.failure, target: resultado.target, finalState: resultado.finalState, created: resultado.created, http: resultado.http, passed: resultado.checks.filter(c => c.passed).length, failed: resultado.checks.filter(c => !c.passed), report: path.relative(root, file)}));
});
