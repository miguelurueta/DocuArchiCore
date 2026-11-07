'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const h = require('../src/scrum490ContextoDocumentalLive.cjs');
const scenario = process.argv.find(x => x.startsWith('--case='))?.slice(7);
const enabled = process.argv.includes('--live');
const allowed = ['active-rejection', 'prepare-account', 'workflow-flow', 'support-no-workflow', 'workflow-direct', 'invalid-flow', 'invalid-flow-contract', 'document-download'];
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
function documentContext(data) { return g(data, 'ContextoDocumental'); }
function workflowTask(data) { return Number(g(data, 'IdTareaWorkflow') || g(g(data, 'MetadataOperativa'), 'idTareaWorkflow') || 0); }
function selectedType(cfg, id) {
  const [records] = rows(cfg, 'DA', ['SELECT id_Tipo_Doc_Entrante,Descripcion_Doc,util_tipo_modulo_envio,tipo_tramite,requiere_respuesta,ID_WF_FLUJOS_TRABAJO,nombre_gabinete_workflow,id_ruta FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=' + h.positive(id)]);
  check('TRAMITE_BACKEND_UNICO', records.length === 1);
  return records[0];
}
function workflowSnapshot(cfg, task) {
  return rows(cfg, 'WF', ['SELECT id_Tarea FROM INICIO_TAREAS_WORKFLOW WHERE id_Tarea=' + h.positive(task),
    'SELECT Inicio_Tareas_Workflow_id_Tarea,ID_FLUJO_TRABAJO,ID_ACTIVIDAD_FLUJO_TRABAJO,ID_USUARIO_WORKFLOW_FLUJO_TRABAJO,Id_Usuario,Id_Actividad,ESTADO_ACTIVIDA_MODULO_RAD FROM ESTADOS_TAREA_WORKFLOW WHERE Inicio_Tareas_Workflow_id_Tarea=' + h.positive(task)]);
}
async function uploadDocument(cfg, auth, server, data, type, catalog) {
  const pdf = fs.readFileSync(path.join(h.root, 'Docs/Radicacion/Tramite/Core/SCRUM-490-contexto-documental-workbench/Evidencias/E2E/SCRUM490-documento-propio.pdf'));
  const digest = crypto.createHash('sha256').update(pdf).digest('hex');
  const fileName = state.intent + '.pdf';
  const init = ok(await request(auth, server, 'upload-init', 'POST', '/api/gestor-documental/almacenamiento/upload-temporal/init',
    { NombreOriginal: fileName, Extension: '.pdf', TamanoBytes: pdf.length, HashSha256Esperado: digest, NumeroChunks: 1 }), 'INIT');
  const base = '/api/gestor-documental/almacenamiento/upload-temporal/' + encodeURIComponent(g(init, 'RutaTemporalId')) + '/' + encodeURIComponent(g(init, 'ArchivoTemporalId'));
  ok(await request(auth, server, 'upload-chunk', 'PUT', base + '/chunk/0', pdf, { 'Content-Type': 'application/octet-stream', 'Content-Length': String(pdf.length), 'X-Total-Chunks': '1' }), 'CHUNK');
  ok(await request(auth, server, 'upload-status', 'GET', base + '/status'), 'STATUS');
  ok(await request(auth, server, 'upload-complete', 'POST', base + '/complete', {}), 'COMPLETE');
  const types = g(catalog, 'tipologias');
  check('CATALOGO_CON_TIPOLOGIA_REAL', Array.isArray(types) && types.length > 0);
  const selected = types.find(t => g(t, 'obligatorio') === true) || types[0];
  const context = documentContext(data);
  const cabinet = g(context, 'NombreGabinete');
  check('GABINETE_DOCUMENTAL_BACKEND', cabinet === type.nombre_gabinete_workflow);
  const task = workflowTask(data), route = Number(g(context, 'IdRutaWorkflow'));
  const storage = { NombreGabinete: cabinet, RutaTemporalId: g(init, 'RutaTemporalId'), NombreDocumento: fileName,
    RequestId: state.intent + '-documento',
    Documentos: [{ IdDocumento: state.intent, ArchivoTemporalId: g(init, 'ArchivoTemporalId'), NombreOriginal: fileName, Extension: '.pdf', NumeroPaginas: 1 }],
    CamposIndexacion: [], Trd: { IdTipoDocumento: Number(g(selected, 'id')), NombreTipoDocumento: g(selected, 'descripcion') },
    Inventario: { IdUsuarioGestion: 141, IdEmpresa: 1, Radicado: state.created.number, FechaElaboracion: new Date().toISOString().slice(0, 10) },
    CabinetIndexSeed: { SourceModule: 'RADICACION', ProviderKey: 'RADICACION', Version: '1.0.0', Payload: { ModoResolucion: 'Radicacion' } },
    ...(task > 0 ? { Workflow: { IdTareaWorkflow: task, ...(route > 0 ? { IdRutaWorkflow: route } : {}) } } : {}), NumeroPaginasDeclaradas: 1 };
  state.storagePayload = storage; persist();
  const stored = ok(await request(auth, server, 'almacenar-documento', 'POST', '/api/gestor-documental/almacenamiento', storage), 'ALMACENAR');
  const doc = g(stored, 'Documento');
  result.document = { idAlmacen: h.positive(g(doc, 'IdAlmacen')), inventoryId: g(doc, 'IdRegistroProduccionDocumental'), cabinet,
    typology: selected, hashSha256: digest, bytes: pdf.length, workflow: g(stored, 'Workflow') };
  const [inventory] = rows(cfg, 'DA', ['SELECT ID_DOCUMENTO_DOCUARCHI_ALMACEN,RADICADO_DOCUMENTO,ID_TIPO_DOCUMENTO,NUMERO_FOLIOS FROM registro_producion_documental WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=' + h.positive(result.document.inventoryId)]);
  check('INVENTARIO_DOCUMENTO_RADICADO_TIPOLOGIA', inventory.length === 1 && Number(inventory[0].ID_DOCUMENTO_DOCUARCHI_ALMACEN) === result.document.idAlmacen && inventory[0].RADICADO_DOCUMENTO === state.created.number && Number(inventory[0].ID_TIPO_DOCUMENTO) === Number(g(selected, 'id')));
  result.inventory = inventory;
  persist();
}
async function documentaryCase(cfg, auth, server, typeId, expectedFlow) {
  check('SIN_ACTIVO_ANTES_DEL_ALTA', activeRows(cfg).length === 0 || !!state.created);
  const type = selectedType(cfg, typeId);
  result.fixtureType = type;
  const p = state.payload || payload(type);
  if (!state.payload && expectedFlow > 0) p.RE_flujo_trabajo = { NombreFlujo: 'FLUJO CONFIGURADO PARA PRUEBA', id_tipo_flujo_workflow: expectedFlow };
  state.payload = p; persist();
  let initial = [];
  if (expectedFlow > 0) {
    [initial] = rows(cfg, 'WF', ['SELECT ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO,listado_actividades_workflow_Id_Actividad,ID_USUARIO_WORKFLOW FROM wf_registro_actividaes_flujos_trabajo WHERE ACTIVIDAD_INICIO=1 AND wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=' + expectedFlow]);
    check('NODO_INICIAL_UNICO', initial.length === 1);
    result.initialFlowConfiguration = initial;
  }
  check('INTENCION_RECONCILIADA', ownRows(cfg).length === 0 || state.requests.alta?.completed === true);
  const alta = ok(await request(auth, server, 'alta', 'POST', '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1', p), 'ALTA');
  const identity = g(alta, 'ReturnRegistraRadicacion');
  state.created = { number: String(g(identity, 'ConsecutivoRadicado')), radicadoId: h.positive(g(identity, 'IdRadicado')), stateId: h.positive(g(identity, 'IdEstadoRadicado')) };
  result.created = [state.created]; persist();
  const context = documentContext(alta);
  check('ALTA_CLAVE_CONCRETA_DIRECCION', Number(g(context, 'IdTipoTramite')) === typeId && g(context, 'TipoPlantillaTramite') === 'RADICACION ENTRANTE');
  const task = workflowTask(alta);
  if (expectedFlow > 0) {
    check('TAREA_WORKFLOW_CONFIRMADA', task > 0);
    const snapshot = workflowSnapshot(cfg, task);
    check('UNA_TAREA_Y_UN_ESTADO_WORKFLOW', snapshot[0].length === 1 && snapshot[1].length === 1);
    const s = snapshot[1][0];
    check('FLUJO_Y_NODO_CANONICOS', Number(s.ID_FLUJO_TRABAJO) === expectedFlow && Number(s.ID_ACTIVIDAD_FLUJO_TRABAJO) === Number(initial[0].ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO));
    check('PROPIETARIO_Y_ACTIVIDAD_DEL_ACTOR', Number(s.Id_Usuario) === 137 && Number(s.Id_Actividad) === 91 && Number(g(context, 'IdRutaWorkflow')) === 9);
    check('USUARIO_ESPECIFICO_DEL_FLUJO_CONSERVADO', Number(s.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO || 0) === Number(initial[0].ID_USUARIO_WORKFLOW || 0));
    result.workflowBefore = snapshot;
  } else {
    check('SOPORTE_SIN_TAREA_NI_RUTA_EFECTIVA', task === 0 && g(alta, 'IdTareaWorkflow') === null && g(alta, 'IdRutaWorkflow') === null && g(context, 'IdRutaWorkflow') === null);
  }
  const activo = ok(await request(auth, server, 'activo-tras-alta', 'GET', '/api/radicacion/pendientes/estado-activo'), 'ACTIVO');
  check('ACTIVO_MISMA_CLAVE_Y_ESTADO', Number(g(documentContext(activo), 'IdTipoTramite')) === typeId && Number(g(activo, 'IdEstadoRadicado')) === state.created.stateId);
  const catalog = ok(await request(auth, server, 'catalogo-real', 'GET', '/api/gestor-documental/tipologias-documentales?versionContrato=2&contexto=RADICACION&idTipoTramite=' + typeId + '&tipoPlantillaTramite=RADICACION%20ENTRANTE'), 'CATALOGO');
  result.catalog = catalog;
  await uploadDocument(cfg, auth, server, activo, type, catalog);
  const id = state.created.stateId;
  const enviado = ok(await request(auth, server, 'enviar-pendiente', 'POST', '/api/radicacion/pendientes/' + id + '/enviar-pendiente', { Motivo: 'Matriz SCRUM490 autorizada sobre fixture propio' }), 'ENVIAR');
  check('TRANSICION_0_A_1', Number(g(enviado, 'EstadoActual')) === 1);
  const toma = ok(await request(auth, server, 'tomar', 'POST', '/api/radicacion/pendientes/' + id + '/tomar', {}), 'TOMA');
  check('TRANSICION_1_A_0', Number(g(toma, 'EstadoAnterior')) === 1 && Number(g(toma, 'EstadoActual')) === 0);
  const recuperado = ok(await request(auth, server, 'activo-recuperado', 'GET', '/api/radicacion/pendientes/estado-activo'), 'RECUPERACION');
  for (const [label, data] of [['TOMA', toma], ['RECUPERADO', recuperado]])
    check(label + '_CONTEXTO_Y_TAREA', Number(g(documentContext(data), 'IdTipoTramite')) === typeId && g(documentContext(data), 'TipoPlantillaTramite') === 'RADICACION ENTRANTE' && workflowTask(data) === task);
  const [da, duplicates, answers] = rows(cfg, 'DA', [
    'SELECT id_estado_radicado,estado,id_tarea_workflow,tipo_doc_entrante_id_Tipo_Doc_Entrante FROM ra_rad_estados_modulo_radicacion WHERE id_estado_radicado=' + id,
    'SELECT COUNT(*) AS Total FROM RAD_GESTION WHERE Asunto=' + h.literal(state.intent),
    'SELECT COUNT(*) AS Total FROM ra_respuesta_radicado WHERE RADICADO=' + h.literal(state.created.number)]);
  check('SIN_DUPLICAR_ALTA_Y_FK_ESTABLE', Number(duplicates[0].Total) === 1 && da.length === 1 && Number(da[0].tipo_doc_entrante_id_Tipo_Doc_Entrante) === typeId);
  if (expectedFlow > 0) {
    const after = workflowSnapshot(cfg, task);
    check('FLUJO_NODO_PROPIETARIO_INTACTOS_TRAS_TOMA', JSON.stringify(after) === JSON.stringify(result.workflowBefore));
    result.workflowAfter = after;
  } else check('SOPORTE_SIN_WF_NI_SOLICITUD_RESPUESTA', Number(da[0].id_tarea_workflow || 0) === 0 && Number(answers[0].Total) === 0 && g(result.document.workflow, 'LogInserted') !== true);
  result.persistence = { da, duplicateCount: duplicates, answers };
  ok(await request(auth, server, 'conservar-fixture-en-pendiente', 'POST', '/api/radicacion/pendientes/' + id + '/enviar-pendiente', { Motivo: 'Conservar fixture propio y habilitar siguiente caso autorizado SCRUM490' }), 'CONSERVAR');
  check('CUENTA_LIBRE_Y_REGISTROS_CONSERVADOS', activeRows(cfg).length === 0);
  result.finalRadicacionState = 1;
}
async function execute(cfg, auth, server) {
  if (scenario === 'document-download') {
    const headers = { Authorization: 'Bearer ' + auth.token, 'Content-Type': 'application/json' };
    const resolved = await auth.client.request({ method: 'POST', url: server.baseUrl + '/api/gestor-documental/documentos/visualizacion/resolve', headers,
      data: { NombreGabinete: 'CORRESPO', IdDocumento: 10061 }, responseType: 'text', transformResponse: [data => data] });
    fs.writeFileSync(path.join(dir, 'resolve-private.json'), resolved.data);
    result.http.push({ label: 'resolver-documento-propio', method: 'POST', route: '/api/gestor-documental/documentos/visualizacion/resolve', status: resolved.statusCode,
      durationMs: resolved.durationMs, privateBody: 'URL temporal con token; excluida del paquete compartido' });
    const body = JSON.parse(resolved.data);
    check('RESOLVER_DOCUMENTO_HTTP_200', resolved.statusCode === 200 && g(body, 'success') === true, { actual: resolved.statusCode });
    const data = g(body, 'data'), route = g(data, 'UrlTemporal');
    check('RUTA_TEMPORAL_DE_LA_MISMA_API', typeof route === 'string' && route.startsWith('/api/gestor-documental/documentos/visualizacion/download/'));
    const downloaded = await auth.client.request({ method: 'GET', url: server.baseUrl + route, headers, responseType: 'arraybuffer' });
    result.http.push({ label: 'descargar-pdf-propio', method: 'GET', route: '/api/gestor-documental/documentos/visualizacion/download/{token-omitido}', status: downloaded.statusCode,
      durationMs: downloaded.durationMs, contentType: downloaded.headers['content-type'] || null });
    check('DESCARGA_HTTP_200_PDF', downloaded.statusCode === 200 && String(downloaded.headers['content-type']).includes('application/pdf'), { actual: downloaded.statusCode });
    const received = Buffer.from(downloaded.data);
    fs.writeFileSync(path.join(dir, 'documento-descargado.pdf'), received);
    const digest = crypto.createHash('sha256').update(received).digest('hex');
    const expected = h.hash(path.join(h.root, 'Docs/Radicacion/Tramite/Core/SCRUM-490-contexto-documental-workbench/Evidencias/E2E/SCRUM490-documento-propio.pdf'));
    check('BYTES_DESCARGADOS_IGUALES_AL_PDF_ENVIADO', digest === expected, { expected, actual: digest });
    result.document = { idAlmacen: 10061, cabinet: 'CORRESPO', bytes: received.length, sha256: digest,
      name: g(data, 'FileName'), contentType: g(data, 'ContentType') };
    return;
  }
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
  if (scenario === 'workflow-flow') return documentaryCase(cfg, auth, server, 307, 22);
  if (scenario === 'support-no-workflow') return documentaryCase(cfg, auth, server, 6, 0);
  if (scenario === 'invalid-flow' || scenario === 'invalid-flow-contract') {
    const type = selectedType(cfg, 307), p = payload(type);
    p.RE_flujo_trabajo = { NombreFlujo: 'FLUJO INEXISTENTE DE PRUEBA', id_tipo_flujo_workflow: 2147483647 };
    const [known] = rows(cfg, 'WF', ['SELECT COUNT(*) AS Total FROM wf_registro_actividaes_flujos_trabajo WHERE wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO=2147483647']);
    check('FLUJO_INEXISTENTE_CONFIRMADO', Number(known[0].Total) === 0);
    const before = activeRows(cfg);
    check('SIN_ALTA_PREVIA_DE_LA_INTENCION', ownRows(cfg).length === 0);
    const r = await request(auth, server, 'alta-flujo-inexistente', 'POST', '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1', p);
    check('HTTP_400_VALIDACION_FLUJO', r.status === 400 && g(r.body, 'success') === false, { actual: r.status });
    if (scenario === 'invalid-flow-contract') {
      const error = g(r.body, 'errors')[0], meta = g(r.body, 'meta');
      check('CODIGO_PUBLICO_ESTABLE', g(error, 'Code') === 'RADICACION_REGISTRO_FLUJO_SIN_INICIO');
      check('USERMESSAGE_Y_MESSAGE_COMPATIBLES', g(error, 'UserMessage') === g(r.body, 'message') && g(r.body, 'message') === 'No existe actividad inicial configurada para el flujo workflow 2147483647');
      check('DIAGNOSTICO_VALIDACION_DISPONIBLE', g(g(meta, 'Metadata'), 'TechnicalCode') === 'WORKFLOW_INITIAL_ACTIVITY_NOT_CONFIGURED' && g(g(meta, 'Metadata'), 'Operation') === 'validar-actividad-inicial-workflow');
      check('CORRELACION_HTTP_DISPONIBLE', typeof g(meta, 'RequestId') === 'string' && g(meta, 'RequestId').length > 0);
    }
    check('SIN_ALTA_NI_CAMBIO_DE_ACTIVO', ownRows(cfg).length === 0 && JSON.stringify(activeRows(cfg)) === JSON.stringify(before));
    return;
  }
  if (scenario === 'workflow-direct') {
    check('CUENTA_SIN_ACTIVO', activeRows(cfg).length === 0);
    const type = selectedType(cfg, 2), p = state.payload || payload(type);
    state.payload = p; persist();
    check('MODALIDAD_DIRECTA_CONFIGURADA', Number(type.util_tipo_modulo_envio) === 1);
    const alta = ok(await request(auth, server, 'alta-workflow-directo', 'POST', '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1', p), 'ALTA_DIRECTA');
    const identity = g(alta, 'ReturnRegistraRadicacion'), meta = g(alta, 'MetadataOperativa');
    const task = h.positive(g(meta, 'idTareaWorkflow'));
    state.created = { number: String(g(identity, 'ConsecutivoRadicado')), radicadoId: h.positive(g(identity, 'IdRadicado')), task };
    result.created = [state.created]; persist();
    check('CONTINUIDAD_CONFIRMADA_CON_BOOLEANO_REAL', g(meta, 'traspasoWorkflowConfirmado') === true && Number(g(meta, 'idRutaWorkflow')) === 9);
    check('SIN_ESTADO_O_CONTEXTO_RADICACION_FABRICADO', Number(g(identity, 'IdEstadoRadicado') || 0) === 0 && documentContext(alta) === null && g(alta, 'EstadoActual') === null);
    const [states, document, answer] = rows(cfg, 'DA', [
      'SELECT COUNT(*) AS Total FROM ra_rad_estados_modulo_radicacion WHERE id_radicado=' + state.created.radicadoId + ' AND system_plantilla_radicado_id_Plantilla=67',
      'SELECT id_Radicado,Flag_Flow FROM RAD_GESTION WHERE id_Radicado=' + state.created.radicadoId,
      'SELECT ID_TAREA_WF,ID_RUTA_WF FROM ra_respuesta_radicado WHERE RADICADO=' + h.literal(state.created.number)]);
    check('SIN_FILA_DA_Y_MARCADOR_TRASPASO_CONFIRMADO', Number(states[0].Total) === 0 && document.length === 1 && Number(document[0].Flag_Flow) === 1);
    check('RESPUESTA_VINCULADA_A_LA_TAREA', answer.length === 1 && Number(answer[0].ID_TAREA_WF) === task && Number(answer[0].ID_RUTA_WF) === 9);
    const snapshot = workflowSnapshot(cfg, task);
    check('UNA_TAREA_DISPONIBLE_FUERA_DE_RADICACION', snapshot[0].length === 1 && snapshot[1].length === 1 && Number(snapshot[1][0].ESTADO_ACTIVIDA_MODULO_RAD) === 0 && Number(snapshot[1][0].Id_Usuario) === 137);
    result.persistence = { states, document, answer, workflow: snapshot };
    const active = ok(await request(auth, server, 'activo-tras-workflow-directo', 'GET', '/api/radicacion/pendientes/estado-activo'), 'SIN_ACTIVO');
    check('NINGUN_ACTIVO_DOCUMENTAL_CREADO', g(active, 'TieneActivoEstado0') === false);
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
  fs.copyFileSync(__filename, path.join(dir, 'harness-ejecutado.js'));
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
