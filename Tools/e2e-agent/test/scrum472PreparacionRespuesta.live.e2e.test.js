const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { loadConfig } = require('../src/config');
const { login } = require('../src/auth');
const { createHttpClient } = require('../src/httpClient');
const { first, decodeClaims, connectionString, queryRows } = require('../src/workflowLiveFixtures');
const output = path.resolve(__dirname, '../../../Docs/GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario/Evidencias/09-E2E-Login-Real.json');

// Reutiliza auth/HTTP/MySQL existentes. No crea fixtures, no modifica datos de negocio.
test('SCRUM-472 GET preparación con JWT real, contexto autorizado y sin escrituras', {
  skip: process.env.RUN_SCRUM472_LIVE_E2E === '1' ? false : 'requiere RUN_SCRUM472_LIVE_E2E=1 y entorno autorizado',
  timeout: 180000
}, async () => {
  const result = { issueKey: 'SCRUM-472', executedAtUtc: new Date().toISOString(), status: 'preparing', scenarios: [] };
  const save = () => fs.writeFileSync(output, JSON.stringify(result, null, 2));
  save();
  try {
    process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
    process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
    process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
    process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
    const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '../config.local.json'));
    config.baseUrl = process.env.SCRUM472_BASE_URL || config.baseUrl;
    config.auth.transportRetryAttempts = 1;
    config.probe = { ...config.probe, timeoutMs: 30000, disableKeepAlive: true };
    const http = createHttpClient(config);
    const auth = await login(config, http);
    result.scenarios.push({ name: 'login_real', status: 'passed', httpStatus: auth.statusCode });
    const claims = decodeClaims(auth.token);
    const usuario = Number(first(claims, ['usuarioid', 'uid']));
    const empresa = Number(first(claims, ['emp']));
    const alias = first(claims, ['defaulalias']);
    assert.ok(Number.isSafeInteger(usuario) && usuario > 0 && Number.isSafeInteger(empresa) && empresa > 0, 'Claims de identidad no válidos');
    const permissions = first(claims, ['perm']);
    assert.ok((Array.isArray(permissions) ? permissions : [permissions]).includes('ra.gestion.respuesta'), 'La cuenta configurada no posee ra.gestion.respuesta');
    const connection = connectionString(alias, 'radicacion');
    // Valores enteros de claims firmados, validados arriba; lectura conforme al helper existente.
    const candidates = queryRows(connection, `SELECT r.ID_RESPUESTA_RADICADO,r.ID_TAREA_WF
      FROM ra_respuesta_radicado r
      INNER JOIN remit_dest_interno u ON u.id_Remit_Dest_Int=COALESCE(NULLIF(r.id_usuario_gestion_propietario,0),r.ID_REMIT_DEST_INT)
      INNER JOIN system_plantilla_radicado p ON p.id_Plantilla=r.system_plantilla_radicado_id_plantilla
      WHERE u.id_Remit_Dest_Int=${usuario} AND u.Empresa_Gestion_Documental_id_empresa=${empresa}
        AND u.Estado_Usuario=1 AND u.estado_usuario_para_gestion_respuesta=1
        AND u.Areas_Dep_Radicacion_id_Areas_Dep=r.ID_AREA
        AND p.EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA=${empresa} AND p.Estado_Plantilla=1
        AND r.ID_TAREA_WF>0 AND r.ID_RUTA_WF>0 AND r.RADICADO IS NOT NULL
      ORDER BY r.ID_RESPUESTA_RADICADO DESC LIMIT 1`);
    assert.equal(candidates.length, 1, 'No hay respuesta existente autorizada para la cuenta configurada; no crear ni reasignar datos para forzar la prueba');
    const respuesta = Number(candidates[0][0]);
    const tarea = Number(candidates[0][1]);
    assert.ok(Number.isSafeInteger(respuesta) && respuesta > 0 && Number.isSafeInteger(tarea) && tarea > 0);
    const snapshot = () => queryRows(connection, `SELECT HEX(MD5(CONCAT_WS('|',ID_TAREA_WF,ID_RUTA_WF,ID_REMIT_DEST_INT,ID_AREA,COALESCE(UPDATED_AT,'')))) FROM ra_respuesta_radicado WHERE ID_RESPUESTA_RADICADO=${respuesta}`)[0]?.[0];
    const before = snapshot();
    assert.match(before, /^[A-Fa-f0-9]{32,64}$/);
    const endpoint = `${config.baseUrl}/api/gestion-correspondencia/respuestas/${respuesta}/preparacion?idTareaWf=${tarea}`;
    const headers = { Authorization: `Bearer ${auth.token}` };
    const response = await http.request({ method: 'GET', url: endpoint, headers });
    assert.equal(response.statusCode, 200, 'Preparación real debe devolver HTTP 200');
    assert.equal(response.data?.success, true);
    assert.equal(response.data?.data?.contexto?.idRespuestaRadicado, respuesta);
    assert.equal(response.data.data.puedeConfirmar, false);
    assert.equal(response.data.data.correoPrincipal.soloLectura, true);
    assert.equal('adjuntos' in response.data.data, false);
    assert.equal('cantidadAdjuntos' in response.data.data, false);
    assert.equal('operationId' in response.data.data, false);
    assert.equal(response.headers['x-request-id'], response.data.meta.RequestId);
    result.scenarios.push({ name: 'preparacion_real_autorizada', status: 'passed', httpStatus: 200, confirmationEnabled: false });
    const reload = await http.request({ method: 'GET', url: endpoint, headers });
    assert.equal(reload.statusCode, 200);
    assert.equal(reload.data.data.referenciaPreparacion, response.data.data.referenciaPreparacion);
    assert.equal(snapshot(), before);
    result.scenarios.push({ name: 'recarga_estable_sin_reasignacion_tarea', status: 'passed' });
    const conflict = await http.request({ method: 'GET', url: endpoint.replace(`idTareaWf=${tarea}`, `idTareaWf=${tarea + 1}`), headers });
    assert.equal(conflict.statusCode, 409);
    assert.equal(conflict.data.data, null);
    result.scenarios.push({ name: 'tarea_inconsistente_rechazada', status: 'passed', httpStatus: 409 });
    const anonymous = await http.request({ method: 'GET', url: endpoint });
    assert.equal(anonymous.statusCode, 401);
    result.scenarios.push({ name: 'sin_jwt_rechazado', status: 'passed', httpStatus: 401 });
    result.status = 'passed';
    result.environment = 'Development; API real, login/JWT y lecturas SQL reales; sin mutaciones de negocio';
    result.noPersonalDataRecorded = true;
    save();
  } catch {
    result.status = 'failed';
    result.reason = 'La prueba no completó sus precondiciones o aserciones; se omiten credenciales, tokens y payloads.';
    save();
    assert.fail(result.reason);
  }
});
