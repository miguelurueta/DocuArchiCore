'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const h = require('../src/scrum490ContextoDocumentalLive.cjs');
const scenario = process.argv.find(x => x.startsWith('--case='))?.slice(7);
const enabled = process.argv.includes('--live');
const allowed = ['active-rejection', 'prepare-account', 'workflow-flow', 'support-no-workflow', 'workflow-direct', 'invalid-flow', 'document-download'];
const dir = path.join(h.root, '.tmp/scrum490-matriz', scenario || 'disabled');
const g = h.get;
let state;
const result = { scenario, status: 'pending', environment: 'Production', checks: [], http: [], created: [] };
function save(file, data) { fs.mkdirSync(dir, { recursive: true }); fs.writeFileSync(path.join(dir, file), JSON.stringify(data, null, 2) + '\n'); }
function persist() { save('state-private.json', state); save('resultado-real.json', result); }
function check(id, condition, detail) {
  result.checks.push({ id, status: condition ? 'passed' : 'failed', ...(detail ? { detail } : {}) });
  assert.ok(condition, id);
}
async function request(auth, server, label, method, route, body, extra = {}) {
  state.phase = label;
  const mutation = method !== 'GET';
  if (mutation && state.requests[label]) {
    h.ensure(state.requests[label].completed, 'MUTACION_INCIERTA_RECONCILIAR');
    const capture = JSON.parse(fs.readFileSync(path.join(dir, label + '-http.json'), 'utf8'));
    result.http.push({ ...capture, reusedRecordedResponse: true });
    return { status: capture.status, body: JSON.parse(fs.readFileSync(path.join(dir, label + '-body.json'), 'utf8')) };
  }
  if (mutation) state.requests[label] = { method, route, completed: false, attemptedAtUtc: new Date().toISOString() };
  persist();
  const r = await auth.client.request({ method, url: server.baseUrl + route,
    headers: { Authorization: 'Bearer ' + auth.token, 'Content-Type': 'application/json', ...extra },
    data: body, responseType: 'text', transformResponse: [data => data] });
  const raw = typeof r.data === 'string' ? r.data : JSON.stringify(r.data);
  fs.writeFileSync(path.join(dir, label + '-body.json'), raw ?? 'null');
  const capture = { label, method, route, status: r.statusCode, durationMs: r.durationMs, capturedAtUtc: new Date().toISOString(),
    bodyFile: label + '-body.json', bodySha256: h.hash(path.join(dir, label + '-body.json')), contentType: r.headers['content-type'] || null };
  result.http.push(capture); save(label + '-http.json', capture);
  if (mutation) state.requests[label] = { ...state.requests[label], completed: r.statusCode > 0, status: r.statusCode };
  persist();
  return { status: r.statusCode, body: JSON.parse(raw) };
}
function ok(r, label) {
  check(label + '_HTTP_200', r.status === 200, { actual: r.status });
  check(label + '_SUCCESS', g(r.body, 'success') === true);
  return g(r.body, 'data');
}
function payload(type) {
  const p = structuredClone(JSON.parse(fs.readFileSync(path.join(h.root, '.tmp/scrum490-live/run-state.json'), 'utf8')).payload);
  p.ASUNTO = state.intent;
  p.Tipo_tramite = { tipo_doc_entrante: Number(type.id_Tipo_Doc_Entrante), Descripcion: type.Descripcion_Doc };
  p.RE_flujo_trabajo = { NombreFlujo: '', id_tipo_flujo_workflow: 0 };
  p.Remitente.Nombre = 'PRUEBA TECNICA AUTORIZADA SCRUM490';
  return p;
}
function rows(cfg, alias, queries) { return h.readBatch(cfg.connections[alias], queries); }
function ownRows(cfg) { return rows(cfg, 'DA', ['SELECT id_Radicado,Consecutivo_Rad FROM RAD_GESTION WHERE Asunto=' + h.literal(state.intent)])[0]; }
function activeRows(cfg) { return rows(cfg, 'DA', ['SELECT id_estado_radicado,id_radicado,consecutivo_radicado,estado,id_tarea_workflow FROM ra_rad_estados_modulo_radicacion WHERE id_usuario_radicado=27 AND system_plantilla_radicado_id_Plantilla=67 AND estado=0'])[0]; }
async function ownedOriginal(cfg) {
  const [record] = rows(cfg, 'DA', ['SELECT id_estado_radicado,id_radicado,consecutivo_radicado,estado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=311']);
  check('FIXTURE_ORIGINAL_PROPIO', record.length === 1 && Number(record[0].id_radicado) === 1032 && record[0].consecutivo_radicado === '2600456700139');
  return record[0];
}
async function execute(cfg, auth, server) {
  if (scenario === 'active-rejection') {
    const original = await ownedOriginal(cfg);
    check('ACTIVO_ORIGINAL_ESTADO_0', Number(original.estado) === 0);
    const before = ownRows(cfg);
    check('INTENCION_NUEVA', before.length === 0);
    const r = await request(auth, server, 'alta-rechazada-por-activo', 'POST', '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1', payload({ id_Tipo_Doc_Entrante: 3, Descripcion_Doc: 'TUTELAS' }));
    check('HTTP_400_POR_ACTIVO', r.status === 400, { actual: r.status });
    check('CODIGO_ESTABLE_ACTIVE_EXISTS', g(r.body, 'errors').some(e => g(e, 'Code') === 'RADICACION_REGISTRO_ACTIVE_EXISTS'));
    check('NINGUNA_ALTA_NUEVA', ownRows(cfg).length === 0);
    const after = await ownedOriginal(cfg);
    check('ACTIVO_ORIGINAL_INTACTO', JSON.stringify(original) === JSON.stringify(after));
    result.persistence = { originalBefore: original, originalAfter: after, rejectedIntentRows: 0 };
    return;
  }
  if (scenario === 'prepare-account') {
    const original = await ownedOriginal(cfg);
    check('ACTIVO_SOLO_FIXTURE_PROPIO', activeRows(cfg).every(x => Number(x.id_estado_radicado) === 311));
    if (Number(original.estado) === 0) {
      const data = ok(await request(auth, server, 'enviar-fixture-propio-a-pendiente', 'POST', '/api/radicacion/pendientes/311/enviar-pendiente', { Motivo: 'Continuar matriz E2E autorizada SCRUM490 conservando el fixture propio' }), 'PREPARAR');
      check('TRANSICION_0_A_1', Number(g(data, 'EstadoAnterior')) === 0 && Number(g(data, 'EstadoActual')) === 1);
    }
    check('CUENTA_SIN_ACTIVO', activeRows(cfg).length === 0);
    const after = await ownedOriginal(cfg);
    check('REGISTRO_CONSERVADO_EN_PENDIENTE', Number(after.estado) === 1);
    result.persistence = after;
    return;
  }
  throw new Error('SCRUM490_CASO_PENDIENTE_DE_CONFIGURAR');
}
test('SCRUM490 matriz operativa: ' + (scenario || 'sin caso seleccionado'), { skip: !enabled, timeout: 480000 }, async () => {
  h.ensure(allowed.includes(scenario) && process.argv.includes('--current-test-db'), 'CASO_Y_ENTORNO_EXPLICITOS_REQUERIDOS');
  fs.mkdirSync(dir, { recursive: true });
  const statePath = path.join(dir, 'state-private.json');
  state = fs.existsSync(statePath) ? JSON.parse(fs.readFileSync(statePath, 'utf8')) : { intent: 'SCRUM490-' + scenario + '-' + crypto.randomUUID().slice(0, 12), requests: {}, startedAtUtc: new Date().toISOString() };
  h.ensure(!state.completedAtUtc, 'CASO_COMPLETADO_NO_REPETIR');
  result.intent = state.intent;
  result.authorizedBy = 'Usuario: continua con todas las pruebas necesarias una a una memuestras los resultados';
  result.harnessSha256 = h.hash(__filename);
  result.apiAssemblySha256 = h.hash(path.join(h.apiRoot, 'bin/Debug/net10.0/DocuArchi.Api.dll'));
  persist();
  const cfg = h.configuration();
  const server = await h.start(cfg);
  try {
    const auth = await h.authenticate(server.baseUrl);
    check('ACTOR_AUTENTICADO_ESPERADO', auth.actor === 141);
    await execute(cfg, auth, server);
    result.status = 'passed';
    state.completedAtUtc = new Date().toISOString();
    result.completedAtUtc = state.completedAtUtc;
    persist();
    console.log(JSON.stringify({ scenario, status: result.status, checks: result.checks.length,
      http: result.http.map(r => ({ operation: r.label, status: r.status })), created: result.created, report: path.relative(h.root, path.join(dir, 'resultado-real.json')) }));
  } catch (error) {
    result.status = 'failed'; result.failure = /^SCRUM490_[A-Z_]+$/.test(error.message) ? error.message : 'SCRUM490_ASERCION_O_EJECUCION_FALLIDA';
    result.failedChecks = result.checks.filter(x => x.status === 'failed');
    persist(); throw new Error(result.failure);
  } finally { server.child.kill(); }
});
