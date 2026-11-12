'use strict';
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const test = require('node:test');
const { root, directory, manifestPath, assertOwned, readBatch, literal } = require('../src/scrum496Fixtures.cjs');
const { startApi, detenerApisPropias, owned } = require('../run-scrum485-real.cjs');
const { createHttpClient } = require('../src/httpClient');
const { login } = require('../src/auth');
const { first, decodeClaims } = require('../src/workflowLiveFixtures');
const docs = path.join(root, 'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias');
const reportPath = path.join(docs, 'e2e-recorrido-real.json');
const hash = value => crypto.createHash('sha256').update(value).digest('hex');

test('SCRUM-496: recorrido real con login, plantilla entrante, alta y pendientes en MySQL local propio', {
  skip: process.env.RUN_SCRUM496_LIVE_E2E === '1' ? false : 'Requiere RUN_SCRUM496_LIVE_E2E=1, fixtures propios y entrega local development.',
  timeout: 600000
}, async () => {
  const evidence = { issueKey: 'SCRUM-496', startedAtUtc: new Date().toISOString(), environment: 'Production',
    scope: 'real_login_full_api_real_mysql_owned_schemas', status: 'running', http: [], checks: [], sourceRowsCopied: 0 };
  fs.mkdirSync(docs, { recursive: true });
  if (fs.existsSync(reportPath)) {
    fs.mkdirSync(path.join(docs, 'Historial'), { recursive: true });
    fs.copyFileSync(reportPath, path.join(docs, 'Historial', 'recorrido-real-' + Date.now() + '.json'));
  }
  const save = () => fs.writeFileSync(reportPath, JSON.stringify(evidence, null, 2) + '\n');
  const check = (code, ok) => { evidence.checks.push({ code, passed: Boolean(ok) }); save(); assert.ok(ok, code); };
  const phase = value => { evidence.phase = value; save(); };
  let e, server;
  try {
    phase('verify_environment');
    assert.ok(fs.existsSync(manifestPath), 'Preparar entorno antes de ejecutar el runner.');
    e = JSON.parse(fs.readFileSync(manifestPath, 'utf8')); assertOwned(e);
    assert.equal(e.state, 'seeded'); assert.equal(e.mode, 'real_creation');
    evidence.fixtureRun = e.id; evidence.schemas = e.schemas;
    const delivery = cp.spawnSync(process.execPath, [path.join(root, 'Tools/jira-open/local-delivery.cjs'), 'verify', root, 'SCRUM-496', 'development'],
      { encoding: 'utf8', windowsHide: true });
    const receipt = JSON.parse(delivery.stdout);
    check('LOCAL_DELIVERY_VERIFIED', delivery.status === 0 && receipt.state === 'verified');
    evidence.localDelivery = receipt;
    const overrides = { DbEngine: 'mysql', Jwt__Key: e.jwtKey, Jwt__Issuer: 'scrum496-isolated', Jwt__Audience: 'scrum496-isolated',
      DataProtection__KeysPath: path.join(directory, 'keys-' + e.id), RuntimePaths__Root: path.join(directory, 'api-' + e.id),
      RuntimePaths__Logs: path.join(directory, 'logs-' + e.id), StoragePaths__Logs: path.join(directory, 'logs-' + e.id),
      EmailDispatch__EnableDispatchService: 'false', DocumentProcessing__StorageIntegration__Enabled: 'false',
      DocumentProcessing__OcrWorker__Enabled: 'false', DocumentProcessing__OfficeWorker__Enabled: 'false',
      'Logging__LogLevel__DocuArchi.Api.Infrastructure.Filters.FiltroDiagnosticoSeleccionPlantilla': 'Information' };
    for (const file of ['appsettings.json', 'appsettings.Development.json']) {
      const content = fs.readFileSync(path.resolve(root, '../DocuArchi.Api', file), 'utf8');
      for (const match of content.matchAll(/"(MySqlConnection_[A-Za-z0-9_]+)"\s*:/g))
        overrides['ConnectionStrings__' + match[1]] = /_WF/i.test(match[1]) ? e.connections.WF : e.connections.DA;
    }
    overrides.ConnectionStrings__MySqlConnection_DA = e.connections.DA;
    overrides.ConnectionStrings__MySqlConnection_WF = e.connections.WF;
    phase('start_owned_api'); fs.mkdirSync(owned, { recursive: true });
    server = await startApi('scrum496', 'Production', overrides);
    const config = { baseUrl: server.baseUrl, probe: { timeoutMs: 30000, disableKeepAlive: true }, auth: {
      loginUrl: '/api/accout/ValidaUserAplicacion', method: 'POST', tokenPath: 'data.token', transportRetryAttempts: 1,
      body: { IdEmpresa: 9001, IdModulo: 9001, User: e.actors.A.login, Password: e.actors.A.password } } };
    const client = createHttpClient(config);
    phase('real_login');
    const auth = await login(config, client);
    const claims = decodeClaims(auth.token);
    check('AUTHENTICATED_ACTOR', Number(first(claims, ['usuarioid'])) === e.actors.A.id);
    check('AUTHENTICATED_ALIAS', first(claims, ['defaulalias']) === 'DA');
    evidence.login = { httpStatus: auth.statusCode, actorId: e.actors.A.id, realLogin: true };
    const call = async (operation, method, route, body) => {
      phase(operation);
      const requestId = 'scrum496-' + e.id + '-' + evidence.http.length;
      const response = await client.request({ method, url: server.baseUrl + route, data: body,
        headers: { Authorization: 'Bearer ' + auth.token, 'Content-Type': 'application/json', 'X-Correlation-ID': requestId } });
      evidence.http.push({ operation, method, route, httpStatus: response.statusCode, durationMs: response.durationMs,
        requestId: first(first(response.data, ['meta']), ['RequestId']) || response.headers['x-correlation-id'], body: response.data });
      save(); return response;
    };
    const ok = (response, code) => check(code, response.statusCode === 200 && response.data?.success === true);
    const snapshot = () => {
      const [sequence, incoming, outgoing, states, responses, general] = readBatch(e.connections.DA, [
        'SELECT Consecutivo_Rad,Consecutivo_CodBarra FROM system_plantilla_consecutivo_radicado',
        'SELECT id_Radicado,Consecutivo_Rad,Asunto FROM scrum496_tramite ORDER BY id_Radicado',
        'SELECT id_Radicado,Consecutivo_Rad FROM scrum496_saliente ORDER BY id_Radicado',
        'SELECT id_estado_radicado,system_plantilla_radicado_id_Plantilla,id_radicado,consecutivo_radicado,estado,id_usuario_radicado,id_tarea_workflow FROM ra_rad_estados_modulo_radicacion ORDER BY id_estado_radicado',
        'SELECT ID_RESPUESTA_RADICADO,RADICADO,ID_TAREA_WF,ID_REMIT_DEST_INT,id_usuario_gestion_propietario FROM ra_respuesta_radicado ORDER BY ID_RESPUESTA_RADICADO',
        'SELECT * FROM ra_registro_general_radicacion ORDER BY 1'
      ]);
      const [tasks] = readBatch(e.connections.WF, ['SELECT id_Tarea,Rutas_Workflow_id_Ruta FROM inicio_tareas_workflow ORDER BY id_Tarea']);
      return { sequence, incoming, outgoing, states, responses, general, tasks };
    };
    const marker = 'SCRUM496-ALTA-' + e.id;
    const [existing] = readBatch(e.connections.DA, ['SELECT COUNT(*) AS Total FROM scrum496_tramite WHERE ASUNTO=' + literal(marker)]);
    check('NO_BLIND_REGISTRATION_RETRY', Number(existing[0].Total) === 0);
    const before = snapshot(); evidence.before = before; save();
    let response = await call('default', 'GET', '/api/PlantillaRadicado/plantilla-default'); ok(response, 'DEFAULT_HTTP200');
    check('DEFAULT_INCOMING_NOT_HIGHER_OUTGOING', Number(first(response.data.data, ['IdPlantillaRadicado'])) === 9001
      && first(response.data.data, ['NombrePlantilla']) === 'scrum496_tramite');
    response = await call('structure', 'GET', '/api/PlantillaRadicado/listaPlantilla'); ok(response, 'STRUCTURE_HTTP200');
    check('STRUCTURE_INCOMING_METADATA', JSON.stringify(response.data.data).includes('scrum496_tramite')
      && !JSON.stringify(response.data.data).includes('SCRUM496 SALIENTE'));
    response = await call('token', 'POST', '/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado', { TextoBuscado: 'SCRUM496' }); ok(response, 'TOKEN_HTTP200');
    check('TOKEN_INCOMING_EXCLUSIVE', JSON.stringify(response.data.data).includes('SCRUM496-ENTRANTE-HISTORICO')
      && !JSON.stringify(response.data.data).includes('SCRUM496-SALIENTE-EXCLUSIVO'));
    response = await call('date_explicit', 'GET', '/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=9001&fechaBase=2026-11-01'); ok(response, 'DATE_HTTP200');
    // Normalizar domingo 1 + feriado lunes 2 a martes 3; diez hábiles siguientes terminan el martes 17.
    check('DATE_KNOWN_CALENDAR', first(response.data.data, ['FechaLimiteRespuesta']) === '2026-11-17');
    response = await call('date_foreign_procedure', 'GET', '/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=9999&fechaBase=2026-11-01');
    check('FOREIGN_PROCEDURE_REJECTED', response.statusCode === 400 && response.data.success === false
      && response.data.errors.some(error => error.Code === 'PLANTILLA_RADICACION_TRAMITE_INCOMPATIBLE'));
    response = await call('active_before', 'GET', '/api/radicacion/pendientes/estado-activo'); ok(response, 'ACTIVE_BEFORE_HTTP200');
    response = await call('counter_before', 'GET', '/api/radicacion/pendientes/contador'); ok(response, 'COUNTER_BEFORE_HTTP200');
    const counterBefore = Number(first(response.data.data, ['TotalPendientes']));
    phase('verify_read_only_persistence');
    check('READS_DONT_CONSUME_OR_WRITE', hash(JSON.stringify(snapshot())) === hash(JSON.stringify(before)));
    const payload = { IdPlantilla: 9999, ASUNTO: marker,
      Remitente: { Nombre: 'Peticionario sintetico SCRUM496', id_Dest_Ext: 9001 },
      Destinatario: { Destinatario: 'Sintetico A', id_Remit_Dest_Int: e.actors.A.id },
      Tipo_tramite: { tipo_doc_entrante: 9001, Descripcion: 'SCRUM496 tramite' },
      TipoRadicado: { IdTipoRadicado: 1, TipoRadicacion: 'EXTERNA' },
      TipoPlantillaRadicado: { IdTipoPlantillaRdicado: 1, TipoPlantillaRadicado: 'NUEVO' },
      RE_flujo_trabajo: { NombreFlujo: '', id_tipo_flujo_workflow: 0 }, expedienteRelacionado: { idExpediente: 0, Expediente: '' },
      radicadoRelacionados: [], FECHALIMITERESPUESTA: '2026-11-17', numeroFolios: 1, ANEXOS_COR: 'SIN ANEXOS', Campos: [] };
    response = await call('register', 'POST', '/api/radicacion/registrar-entrante?tipoModuloRadicacion=1', payload); ok(response, 'REGISTER_HTTP200');
    const data = response.data.data, result = first(data, ['ReturnRegistraRadicacion']);
    const stateId = Number(first(result, ['IdEstadoRadicado'])); const consecutive = String(first(data, ['ConsecutivoRadicado']));
    check('REGISTRATION_IDENTITIES', Number.isSafeInteger(stateId) && stateId > 0 && consecutive.length > 0);
    evidence.created = { stateId, consecutive }; save();
    const registered = snapshot(); evidence.afterRegistration = registered; save();
    check('ONE_DOCUMENT_INCOMING', registered.incoming.length === before.incoming.length + 1);
    check('NO_DOCUMENT_OUTGOING', hash(JSON.stringify(registered.outgoing)) === hash(JSON.stringify(before.outgoing)));
    check('GLOBAL_SEQUENCE_EXACTLY_ONE_INCREMENT', registered.sequence.length === 1 && before.sequence.length === 1
      && Number(registered.sequence[0].Consecutivo_Rad) === Number(before.sequence[0].Consecutivo_Rad) + 1
      && Number(registered.sequence[0].Consecutivo_CodBarra) === Number(before.sequence[0].Consecutivo_CodBarra) + 1);
    const state = registered.states.find(s => Number(s.id_estado_radicado) === stateId);
    check('BACKEND_TEMPLATE_AND_OWNER', Number(state?.system_plantilla_radicado_id_Plantilla) === 9001
      && Number(state.id_usuario_radicado) === e.actors.A.id && String(state.consecutivo_radicado) === consecutive && Number(state.estado) === 0);
    response = await call('active_registered', 'GET', '/api/radicacion/pendientes/estado-activo'); ok(response, 'ACTIVE_REGISTERED_HTTP200');
    check('ACTIVE_SAME_ID', Number(first(response.data.data, ['IdEstadoRadicado'])) === stateId);
    response = await call('send', 'POST', `/api/radicacion/pendientes/${stateId}/enviar-pendiente`, {}); ok(response, 'SEND_HTTP200');
    response = await call('counter_pending', 'GET', '/api/radicacion/pendientes/contador'); ok(response, 'COUNTER_PENDING_HTTP200');
    check('COUNTER_PLUS_ONE', Number(first(response.data.data, ['TotalPendientes'])) === counterBefore + 1);
    response = await call('list_get', 'GET', '/api/tramite/tramites/apListaRadicadosPendientes'); ok(response, 'LIST_GET_HTTP200');
    check('LIST_GET_CONTAINS_SAME_CONSECUTIVE', JSON.stringify(response.data.data).includes(consecutive));
    response = await call('list_post', 'POST', '/api/tramite/tramites/apListaRadicadosPendientes',
      { Page: 1, PageSize: 1, Search: consecutive, SortField: 'id_estado_radicado', SortDir: 'DESC', IncludeConfig: true }); ok(response, 'LIST_POST_HTTP200');
    check('LIST_POST_FILTERED_CONSECUTIVE', JSON.stringify(response.data.data).includes(consecutive));
    response = await call('take', 'POST', `/api/radicacion/pendientes/${stateId}/tomar`, { IdTareaWorkflow: 999999 }); ok(response, 'TAKE_HTTP200');
    check('TAKE_SAME_ID', Number(first(response.data.data, ['IdEstadoRadicado'])) === stateId);
    response = await call('counter_taken', 'GET', '/api/radicacion/pendientes/contador'); ok(response, 'COUNTER_TAKEN_HTTP200');
    check('COUNTER_MINUS_ONE', Number(first(response.data.data, ['TotalPendientes'])) === counterBefore);
    const final = snapshot(); evidence.final = final; save();
    check('FINAL_STATE_ACTIVE', Number(final.states.find(s => Number(s.id_estado_radicado) === stateId)?.estado) === 0);
    check('TRANSITIONS_DONT_CONSUME_SEQUENCE', hash(JSON.stringify(final.sequence)) === hash(JSON.stringify(registered.sequence)));
    check('NO_DUPLICATED_WORKFLOW_ON_TAKE', final.tasks.length === registered.tasks.length);
    evidence.status = 'passed'; evidence.phase = 'complete';
    evidence.limitations = ['Este recorrido no sustituye las matrices negativas y de concurrencia pendientes. No hay prueba de navegador.'];
  } catch (error) {
    evidence.status = 'failed';
    evidence.failureCode = /^SCRUM[0-9]+_[A-Z_]+$/.test(error.message) ? error.message : 'SCRUM496_PRECONDITION_OR_ASSERTION_FAILED';
    evidence.failureLine = error.stack?.split('\n').find(line => line.includes('scrum496PlantillaPredeterminadaDireccion.live.e2e.test.js'))?.match(/test\.js:\d+:\d+/)?.[0];
    assert.fail('SCRUM496_E2E_FAILED: revisar evidencia segura y persistencia antes de repetir cualquier alta.');
  } finally {
    await detenerApisPropias(); evidence.apiStopped = true;
    evidence.cleanupStatus = 'schemas_retained_for_review_and_remaining_scenarios';
    evidence.completedAtUtc = new Date().toISOString(); save();
  }
});
