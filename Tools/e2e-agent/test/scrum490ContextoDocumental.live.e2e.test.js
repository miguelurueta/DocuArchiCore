'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const h = require('../src/scrum490ContextoDocumentalLive.cjs');

const enabled = process.argv.includes('--live');
const stateFile = path.join(h.own, 'run-state.json');
const report = { status: 'pending', environment: 'Production', transport: 'HTTP real; autenticación real; MySQL DA/WF operativas', checks: [], http: [], created: [] };
const get = h.get;
let state;
function check(id, condition, detail) {
  report.checks.push({ id, status: condition ? 'passed' : 'failed', ...(detail ? { detail } : {}) });
  assert.ok(condition, id);
}
function persist() { h.save('run-state.json', state); h.save('resultado-real.json', report); }
function loadState() {
  if (fs.existsSync(stateFile)) return JSON.parse(fs.readFileSync(stateFile, 'utf8'));
  return { intent: 'SCRUM490-' + crypto.randomUUID(), startedAtUtc: new Date().toISOString(), phase: 'preflight', requests: {} };
}
async function request(auth, baseUrl, label, method, route, body, extraHeaders = {}) {
  state.phase = label;
  const isMutation = method !== 'GET';
  if (isMutation && state.requests[label]) {
    h.ensure(state.requests[label].completed === true, 'POST_PREVIO_INCIERTO_RECONCILIAR');
    const raw = fs.readFileSync(path.join(h.own, label + '-body.json'), 'utf8');
    report.http.push({ ...JSON.parse(fs.readFileSync(path.join(h.own, label + '-http.json'), 'utf8')), reusedRecordedResponse: true });
    return { status: state.requests[label].status, body: JSON.parse(raw), reusedRecordedResponse: true };
  }
  if (isMutation) state.requests[label] = { attemptedAtUtc: new Date().toISOString(), completed: false, method, route };
  persist();
  const response = await auth.client.request({ method, url: baseUrl + route,
    headers: { Authorization: 'Bearer ' + auth.token, 'Content-Type': 'application/json', ...extraHeaders },
    data: body, responseType: 'text', transformResponse: [data => data] });
  const raw = typeof response.data === 'string' ? response.data : JSON.stringify(response.data);
  fs.writeFileSync(path.join(h.own, label + '-body.json'), raw ?? 'null');
  const capture = { label, method, route, status: response.statusCode, durationMs: response.durationMs,
    capturedAtUtc: new Date().toISOString(), bodyFile: label + '-body.json', bodySha256: h.hash(path.join(h.own, label + '-body.json')),
    contentType: response.headers['content-type'] ?? null };
  report.http.push(capture);
  h.save(label + '-http.json', capture);
  if (isMutation) state.requests[label] = { ...state.requests[label], completed: response.statusCode > 0, status: response.statusCode };
  persist();
  let parsed;
  try { parsed = JSON.parse(raw); } catch { throw new Error('SCRUM490_RESPUESTA_NO_JSON'); }
  return { status: response.statusCode, body: parsed };
}
function expectOk(response, label) {
  check(label + '_HTTP_200', response.status === 200, { status: response.status });
  check(label + '_SUCCESS', get(response.body, 'success') === true);
  return get(response.body, 'data');
}
function rowsForIntent(cfg, template, marker) {
  return h.readBatch(cfg.connections.DA, ['SELECT id_Radicado,Consecutivo_Rad FROM ' + h.sqlId(template.Nombre_Plantilla_Radicado) + ' WHERE Asunto=' + h.literal(marker)])[0];
}
function documentaryContext(data) {
  const value = get(data, 'ContextoDocumental');
  h.ensure(value && Number(get(value, 'IdTipoTramite')) > 0, 'CONTEXTO_DOCUMENTAL_AUSENTE');
  return value;
}
function makePayload() {
  const previous = JSON.parse(fs.readFileSync(path.join(h.root, '.tmp/scrum485-implementation/entrada-positiva-privada.json'), 'utf8')).payload;
  const payload = structuredClone(previous);
  payload.ASUNTO = state.intent;
  payload.Remitente.Nombre = 'PRUEBA TECNICA AUTORIZADA SCRUM490';
  payload.RE_flujo_trabajo = { NombreFlujo: '', id_tipo_flujo_workflow: 0 };
  payload.expedienteRelacionado = { idExpediente: 0, Expediente: '' };
  payload.radicadoRelacionados = [];
  payload.ANEXOS_COR = 'Documento sintetico propio SCRUM490';
  payload.FECHALIMITERESPUESTA = new Date(Date.now() + 7 * 86400000).toISOString().slice(0, 10);
  payload.Campos = payload.Campos.map(field => ({ ...field,
    Valor: field.NombreCampo === 'Fecha_Documento' ? new Date().toISOString().slice(0, 10) : field.Valor }));
  return payload;
}
function ownPdf() {
  const content = 'BT /F1 14 Tf 50 760 Td (SCRUM-490 - Documento sintetico autorizado) Tj ET';
  const objects = ['<< /Type /Catalog /Pages 2 0 R >>', '<< /Type /Pages /Kids [3 0 R] /Count 1 >>',
    '<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>',
    '<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>', '<< /Length ' + Buffer.byteLength(content) + ' >>\nstream\n' + content + '\nendstream'];
  let pdf = '%PDF-1.4\n';
  const offsets = [0];
  objects.forEach((object, i) => { offsets.push(Buffer.byteLength(pdf)); pdf += (i + 1) + ' 0 obj\n' + object + '\nendobj\n'; });
  const start = Buffer.byteLength(pdf);
  pdf += 'xref\n0 6\n0000000000 65535 f \n' + offsets.slice(1).map(o => String(o).padStart(10, '0') + ' 00000 n \n').join('');
  pdf += 'trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n' + start + '\n%%EOF\n';
  const bytes = Buffer.from(pdf, 'ascii');
  fs.writeFileSync(path.join(h.own, 'SCRUM490-documento-propio.pdf'), bytes);
  return bytes;
}
async function storeDocument(auth, baseUrl, cabinetName, radicado, context, catalog) {
  const pdf = ownPdf();
  const documentHash = crypto.createHash('sha256').update(pdf).digest('hex');
  const fileName = state.intent + '.pdf';
  const init = expectOk(await request(auth, baseUrl, 'upload-init', 'POST', '/api/gestor-documental/almacenamiento/upload-temporal/init',
    { NombreOriginal: fileName, TamanoBytes: pdf.length, Extension: '.pdf', HashSha256Esperado: documentHash, NumeroChunks: 1 }), 'UPLOAD_INIT');
  const uploadRoute = '/api/gestor-documental/almacenamiento/upload-temporal/' + encodeURIComponent(get(init, 'RutaTemporalId')) + '/' + encodeURIComponent(get(init, 'ArchivoTemporalId'));
  expectOk(await request(auth, baseUrl, 'upload-chunk', 'PUT', uploadRoute + '/chunk/0', pdf,
    { 'Content-Type': 'application/octet-stream', 'Content-Length': String(pdf.length), 'X-Total-Chunks': '1' }), 'UPLOAD_CHUNK');
  expectOk(await request(auth, baseUrl, 'upload-status', 'GET', uploadRoute + '/status'), 'UPLOAD_STATUS');
  expectOk(await request(auth, baseUrl, 'upload-complete', 'POST', uploadRoute + '/complete', {}), 'UPLOAD_COMPLETE');
  const typologies = get(catalog, 'tipologias');
  check('TIPOLOGIA_VALIDA_DISPONIBLE', Array.isArray(typologies) && typologies.length > 0);
  const selected = typologies.find(t => get(t, 'obligatorio') === true) || typologies[0];
  const task = Number(get(context, 'IdTareaWorkflow'));
  const route = Number(get(documentaryContext(context), 'IdRutaWorkflow'));
  const payload = { NombreGabinete: cabinetName, RutaTemporalId: get(init, 'RutaTemporalId'),
    NombreDocumento: fileName, RequestId: state.intent + '-documento',
    Documentos: [{ IdDocumento: state.intent, ArchivoTemporalId: get(init, 'ArchivoTemporalId'), NombreOriginal: fileName, Extension: '.pdf', NumeroPaginas: 1 }],
    CamposIndexacion: [], Trd: { IdTipoDocumento: h.positive(get(selected, 'id')), NombreTipoDocumento: get(selected, 'descripcion') },
    Inventario: { IdUsuarioGestion: auth.actor, IdEmpresa: 1, Radicado: radicado, FechaElaboracion: new Date().toISOString().slice(0, 10) },
    ...(task > 0 ? { Workflow: { IdTareaWorkflow: task, ...(route > 0 ? { IdRutaWorkflow: route } : {}) } } : {}),
    CabinetIndexSeed: { SourceModule: 'RADICACION', ProviderKey: 'RADICACION', Version: '1.0.0', Payload: { ModoResolucion: 'Radicacion' } },
    NumeroPaginasDeclaradas: 1 };
  state.storagePayload = payload;
  persist();
  const result = expectOk(await request(auth, baseUrl, 'almacenar-documento', 'POST', '/api/gestor-documental/almacenamiento', payload), 'ALMACENAR');
  const idAlmacen = h.positive(get(get(result, 'Documento'), 'IdAlmacen'));
  report.document = { idAlmacen, cabinetName, fileName, sha256: documentHash, byteLength: pdf.length,
    selectedTypology: selected, result };
  state.document = report.document;
  persist();
  return report.document;
}

test('SCRUM-490: ciclo documental operativo, cuerpos HTTP reales e intención reconciliable', { skip: !enabled, timeout: 480000 }, async () => {
  h.ensure(process.argv.includes('--current-test-db'), 'ENTORNO_OPERATIVO_EXPLICITO_REQUERIDO');
  const authorization = JSON.parse(fs.readFileSync(path.join(h.own, 'authorization.json'), 'utf8'));
  h.ensure(authorization.authorized === true && authorization.issue === 'SCRUM-490', 'FIXTURE_NO_AUTORIZADO');
  state = loadState();
  report.intent = state.intent;
  report.authorizedBy = authorization.userMessage;
  const cfg = h.configuration();
  const server = await h.start(cfg);
  report.apiAssemblySha256 = h.hash(path.join(h.apiRoot, 'bin/Debug/net10.0/DocuArchi.Api.dll'));
  report.satelliteAssemblies = ['MiApp.DTOs', 'MiApp.Repository', 'MiApp.Services'].map(name => ({ name,
    sha256: h.hash(path.join(h.apiRoot, 'bin/Debug/net10.0', name + '.dll')) }));
  try {
    const auth = await h.authenticate(server.baseUrl);
    const [actors, templates, types] = h.readBatch(cfg.connections.DA, [
      'SELECT id_Remit_Dest_Int,Relacion_Id_Usuario_Radicacion,Relacion_Workflow FROM remit_dest_interno WHERE id_Remit_Dest_Int=' + auth.actor,
      'SELECT id_Plantilla,Nombre_Plantilla_Radicado,util_estado_pendiente_rad FROM system_plantilla_radicado WHERE util_default_radicado=1 ORDER BY id_Plantilla DESC LIMIT 1',
      'SELECT id_Tipo_Doc_Entrante,Descripcion_Doc,tipo_tramite,util_tipo_modulo_envio,requiere_respuesta,id_gabinete,nombre_gabinete_workflow,nombre_tramite,id_ruta FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=3'
    ]);
    check('ACTOR_PLANTILLA_TRAMITE_UNICOS', actors.length === 1 && templates.length === 1 && types.length === 1);
    const actor = actors[0], template = templates[0], type = types[0];
    report.fixture = { actorGestion: auth.actor, radicador: actor.Relacion_Id_Usuario_Radicacion, template, type };
    const [active] = h.readBatch(cfg.connections.DA, ['SELECT id_estado_radicado,id_radicado,consecutivo_radicado FROM ra_rad_estados_modulo_radicacion WHERE estado=0 AND id_usuario_radicado=' + h.positive(actor.Relacion_Id_Usuario_Radicacion) + ' AND system_plantilla_radicado_id_Plantilla=' + h.positive(template.id_Plantilla)]);
    const prior = rowsForIntent(cfg, template, state.intent);
    check('INTENCION_NO_DUPLICADA', prior.length <= 1);
    check('NINGUN_ACTIVO_AJENO_SE_MODIFICA', active.length === 0 || (prior.length === 1 && active.length === 1 && String(active[0].consecutivo_radicado) === String(prior[0].Consecutivo_Rad)));
    check('MODALIDAD_DOCUMENTAL_Y_DIFERENCIA_DE_CLASIFICACION', [2, 3].includes(Number(type.util_tipo_modulo_envio)) && Number(type.id_Tipo_Doc_Entrante) !== Number(type.tipo_tramite));
    const catalog = expectOk(await request(auth, server.baseUrl, 'catalogo-preflight', 'GET', '/api/gestor-documental/tipologias-documentales?versionContrato=2&contexto=RADICACION&idTipoTramite=3&tipoPlantillaTramite=RADICACION%20ENTRANTE'), 'CATALOGO');
    report.catalog = catalog;
    if (process.argv.includes('--inspect')) {
      report.status = 'preflight_only'; persist();
      console.log(JSON.stringify({ status: report.status, fixture: report.fixture, catalog, activeCount: active.length, mutationExecuted: false }));
      return;
    }
    h.ensure(!state.completedAtUtc, 'CICLO_YA_COMPLETADO_NO_REPETIR');
    const payload = state.payload || makePayload();
    state.payload = payload;
    persist();
    h.ensure(prior.length === 0 || state.requests.alta?.completed === true, 'ALTA_EXISTENTE_RECONCILIAR_SIN_REPETIR');
    const alta = expectOk(await request(auth, server.baseUrl, 'alta', 'POST', '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1', payload), 'ALTA');
    const registered = get(alta, 'ReturnRegistraRadicacion');
    const number = String(get(registered, 'ConsecutivoRadicado'));
    const stateId = h.positive(get(registered, 'IdEstadoRadicado'));
    const radicadoId = h.positive(get(registered, 'IdRadicado'));
    const context = documentaryContext(alta);
    state.created = { number, stateId, radicadoId };
    report.created = [state.created];
    persist();
    check('ALTA_ID_CONCRETO', Number(get(context, 'IdTipoTramite')) === 3);
    check('ALTA_DIRECCION', get(context, 'TipoPlantillaTramite') === 'RADICACION ENTRANTE');
    const activo = expectOk(await request(auth, server.baseUrl, 'activo-tras-alta', 'GET', '/api/radicacion/pendientes/estado-activo'), 'ACTIVO');
    check('ACTIVO_MISMO_ESTADO', Number(get(activo, 'IdEstadoRadicado')) === stateId);
    check('ACTIVO_MISMO_CONTEXTO', Number(get(documentaryContext(activo), 'IdTipoTramite')) === 3);
    const cabinet = expectOk(await request(auth, server.baseUrl, 'gabinete-real', 'GET', '/api/workflow/ruta-trabajo/radicados/' + encodeURIComponent(number) + '/gabinete'), 'GABINETE');
    report.cabinet = cabinet;
    console.log(JSON.stringify({phase:'alta-y-activo-confirmados',created:report.created,context}));
    const cabinetName = get(cabinet, 'NombreGabinete');
    check('GABINETE_REAL_RESUELTO', typeof cabinetName === 'string' && cabinetName.length > 0);
    const before = h.readBatch(cfg.connections.DA, [
      'SELECT id_estado_radicado,id_radicado,consecutivo_radicado,estado,id_tarea_workflow,tipo_doc_entrante_id_Tipo_Doc_Entrante,tipo_plantilla_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=' + stateId,
      'SELECT id_Radicado,Consecutivo_Rad,Fecha_Documento FROM ' + h.sqlId(template.Nombre_Plantilla_Radicado) + ' WHERE id_Radicado=' + radicadoId
    ]);
    const document = await storeDocument(auth, server.baseUrl, cabinetName, number, activo, catalog);
    const enviado = expectOk(await request(auth, server.baseUrl, 'enviar-pendiente', 'POST', '/api/radicacion/pendientes/' + stateId + '/enviar-pendiente', { Motivo: 'SCRUM490 prueba autorizada sobre radicado propio' }), 'ENVIAR_PENDIENTE');
    check('ENVIO_ESTADO_1', Number(get(enviado, 'EstadoActual')) === 1);
    const sinActivo = expectOk(await request(auth, server.baseUrl, 'activo-tras-envio', 'GET', '/api/radicacion/pendientes/estado-activo'), 'SIN_ACTIVO');
    check('ENVIO_RETIRA_ACTIVO_PROPIO', Number(get(sinActivo, 'IdEstadoRadicado') || 0) === 0);
    const tomado = expectOk(await request(auth, server.baseUrl, 'tomar-pendiente', 'POST', '/api/radicacion/pendientes/' + stateId + '/tomar', {}), 'TOMAR');
    check('TOMA_TRANSICION_1_A_0', Number(get(tomado, 'EstadoAnterior')) === 1 && Number(get(tomado, 'EstadoActual')) === 0);
    const recuperado = expectOk(await request(auth, server.baseUrl, 'activo-recuperado', 'GET', '/api/radicacion/pendientes/estado-activo'), 'RECUPERAR');
    for (const [label, data] of [['alta', alta], ['toma', tomado], ['recuperado', recuperado]]) {
      const c = documentaryContext(data);
      check(label.toUpperCase() + '_MISMA_CLAVE_Y_DIRECCION', Number(get(c, 'IdTipoTramite')) === 3 && get(c, 'TipoPlantillaTramite') === 'RADICACION ENTRANTE');
    }
    check('RECUPERACION_MISMO_RADICADO', Number(get(recuperado, 'IdEstadoRadicado')) === stateId && Number(get(recuperado, 'IdRadicado')) === radicadoId);
    const after = h.readBatch(cfg.connections.DA, [
      'SELECT id_estado_radicado,id_radicado,consecutivo_radicado,estado,id_tarea_workflow,tipo_doc_entrante_id_Tipo_Doc_Entrante,tipo_plantilla_radicado FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=' + stateId,
      'SELECT id_Radicado,Consecutivo_Rad,Fecha_Documento FROM ' + h.sqlId(template.Nombre_Plantilla_Radicado) + ' WHERE id_Radicado=' + radicadoId,
      'SELECT ID,PAG,DBT FROM ' + h.sqlId(cabinetName) + ' WHERE ID=' + document.idAlmacen,
      'SELECT ID_REGISTRO_PRODUCION_DOCUMENTAL,ID_DOCUMENTO_DOCUARCHI_ALMACEN,RADICADO_DOCUMENTO,ID_TIPO_DOCUMENTO,NUMERO_FOLIOS,NOMBRE_GABINETE FROM registro_producion_documental WHERE ID_DOCUMENTO_DOCUARCHI_ALMACEN=' + document.idAlmacen + ' AND NOMBRE_GABINETE=' + h.literal(cabinetName),
      'SELECT COUNT(*) AS Total FROM ' + h.sqlId(template.Nombre_Plantilla_Radicado) + ' WHERE Asunto=' + h.literal(state.intent),
      'SELECT COUNT(*) AS Total FROM ra_rad_estados_modulo_radicacion WHERE id_radicado=' + radicadoId + ' AND system_plantilla_radicado_id_Plantilla=' + h.positive(template.id_Plantilla)
    ]);
    report.persistence = { before, after };
    check('UNA_ALTA_UN_ESTADO', Number(after[4][0].Total) === 1 && Number(after[5][0].Total) === 1);
    check('ESTADO_FINAL_ACTIVO_Y_TAREA_PRESERVADA', after[0].length === 1 && Number(after[0][0].estado) === 0 && String(after[0][0].id_tarea_workflow) === String(before[0][0].id_tarea_workflow));
    check('FECHA_DOCUMENTAL_PRESERVADA', JSON.stringify(after[1]) === JSON.stringify(before[1]));
    check('DOCUMENTO_E_INVENTARIO_RELACIONADOS', after[2].length === 1 && after[3].length === 1 && String(after[3][0].RADICADO_DOCUMENTO) === number && Number(after[3][0].ID_TIPO_DOCUMENTO) === Number(get(document.selectedTypology, 'id')));
    const taskId = Number(after[0][0].id_tarea_workflow);
    if (taskId > 0) {
      const [tasks] = h.readBatch(cfg.connections.WF, ['SELECT COUNT(*) AS Total FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=' + taskId]);
      check('UNA_TAREA_WORKFLOW', Number(tasks[0].Total) === 1);
    }
    state.completedAtUtc = new Date().toISOString();
    report.completedAtUtc = state.completedAtUtc;
    report.status = 'passed';
    report.uiAcceptance = 'No ejecutada; ciclo backend operativo por HTTP real.';
    report.retainedRecords = true;
    persist();
    console.log(JSON.stringify({ status: report.status, created: report.created, document: { idAlmacen: document.idAlmacen, cabinetName, typology: get(document.selectedTypology, 'id') }, checks: report.checks.length, report: path.relative(h.root, path.join(h.own, 'resultado-real.json')) }));
  } catch (error) {
    report.status = 'failed';
    report.failureType = error.name;
    report.failureFrames = String(error.stack || '').split('\n').slice(1, 5).map(line => line.replaceAll(h.root, '[coordinator]'));
    report.failure = /^SCRUM490_[A-Z_]+$/.test(error.message) ? error.message : 'SCRUM490_ASERCION_O_EJECUCION_FALLIDA';
    persist();
    throw new Error(report.failure);
  } finally { server.child.kill(); }
});
