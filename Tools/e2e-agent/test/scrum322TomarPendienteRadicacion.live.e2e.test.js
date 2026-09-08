const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM322_TOMAR_PENDIENTE_LIVE_E2E === '1';

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 30000)
  };
  return config;
}

async function callEstadoActivo(config, httpClient, token) {
  return await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, '/api/radicacion/pendientes/estado-activo'),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
}

async function postEnviarPendiente(config, httpClient, token, idEstadoRadicado) {
  return await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, `/api/radicacion/pendientes/${idEstadoRadicado}/enviar-pendiente`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: {
      motivo: 'SCRUM-322 E2E prepara pendiente real'
    }
  });
}

async function postTomarPendiente(config, httpClient, token, idEstadoRadicado, idTareaWorkflow) {
  return await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, `/api/radicacion/pendientes/${idEstadoRadicado}/tomar`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json',
      'Content-Type': 'application/json'
    },
    data: idTareaWorkflow ? { idTareaWorkflow } : {}
  });
}

function getData(payload) {
  return payload?.data ?? payload?.Data ?? null;
}

function summarizeEstadoActivo(response, name) {
  const payload = response.data;
  const data = getData(payload);
  const meta = payload?.meta ?? payload?.Meta ?? {};
  return {
    name,
    httpStatus: response.statusCode,
    success: payload?.success,
    message: payload?.message ?? payload?.Message,
    requestId: meta.requestId ?? meta.RequestId,
    metaStatus: meta.status ?? meta.Status,
    tieneActivoEstado0: data?.tieneActivoEstado0 ?? data?.TieneActivoEstado0,
    idEstadoRadicado: data?.idEstadoRadicado ?? data?.IdEstadoRadicado,
    idRadicado: data?.idRadicado ?? data?.IdRadicado,
    idTareaWorkflow: data?.idTareaWorkflow ?? data?.IdTareaWorkflow,
    estadoActual: data?.estadoActual ?? data?.EstadoActual,
    consecutivoRadicado: data?.consecutivoRadicado ?? data?.ConsecutivoRadicado,
    rawPayload: JSON.stringify(payload).slice(0, 1800)
  };
}

function summarizeTomar(response, name) {
  const payload = response.data;
  const data = getData(payload);
  const meta = payload?.meta ?? payload?.Meta ?? {};
  const errors = payload?.errors ?? payload?.Errors ?? [];
  return {
    name,
    status:
      response.statusCode >= 200 &&
      response.statusCode < 300 &&
      payload?.success === true &&
      (data?.estadoActual ?? data?.EstadoActual) === 0
        ? 'passed'
        : 'failed',
    httpStatus: response.statusCode,
    success: payload?.success,
    message: payload?.message ?? payload?.Message,
    requestId: meta.requestId ?? meta.RequestId,
    metaStatus: meta.status ?? meta.Status,
    idEstadoRadicado: data?.idEstadoRadicado ?? data?.IdEstadoRadicado,
    idRadicado: data?.idRadicado ?? data?.IdRadicado,
    idTareaWorkflow: data?.idTareaWorkflow ?? data?.IdTareaWorkflow,
    consecutivoRadicado: data?.consecutivoRadicado ?? data?.ConsecutivoRadicado,
    estadoAnterior: data?.estadoAnterior ?? data?.EstadoAnterior,
    estadoActual: data?.estadoActual ?? data?.EstadoActual,
    tieneTramiteDocumentalActivoEstado0:
      data?.tieneTramiteDocumentalActivoEstado0 ?? data?.TieneTramiteDocumentalActivoEstado0,
    destinoPostRegistro: data?.destinoPostRegistro ?? data?.DestinoPostRegistro,
    workflowFueCreado: data?.metadataOperativa?.workflowFueCreado ?? data?.MetadataOperativa?.WorkflowFueCreado,
    errorCode: errors?.[0]?.code ?? errors?.[0]?.Code ?? null,
    errorMessage: errors?.[0]?.message ?? errors?.[0]?.Message ?? null,
    rawPayload: JSON.stringify(payload).slice(0, 1800)
  };
}

function summarizeEnviar(response, source) {
  const payload = response.data;
  const data = getData(payload);
  const meta = payload?.meta ?? payload?.Meta ?? {};
  return {
    name: 'POST-enviar-pendiente-preparacion',
    source,
    httpStatus: response.statusCode,
    success: payload?.success,
    message: payload?.message ?? payload?.Message,
    requestId: meta.requestId ?? meta.RequestId,
    idEstadoRadicado: data?.idEstadoRadicado ?? data?.IdEstadoRadicado,
    consecutivoRadicado: data?.consecutivoRadicado ?? data?.ConsecutivoRadicado,
    estadoAnterior: data?.estadoAnterior ?? data?.EstadoAnterior,
    estadoActual: data?.estadoActual ?? data?.EstadoActual,
    destinoPostRegistro: data?.destinoPostRegistro ?? data?.DestinoPostRegistro,
    rawPayload: JSON.stringify(payload).slice(0, 1200)
  };
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-322-tomar-pendiente-radicacion-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test(
  'SCRUM-322 E2E live tomar radicado pendiente para contexto documental',
  { skip: RUN_LIVE ? false : 'set RUN_SCRUM322_TOMAR_PENDIENTE_LIVE_E2E=1 para ejecutar contra API y DB reales' },
  async () => {
    const config = loadLiveConfig();
    const httpClient = createHttpClient(config);
    const loginResult = await login(config, httpClient);
    assert.ok(loginResult.token, 'login real debe retornar token');

    const preparationChecks = [];
    const candidates = [];
    for (let i = 0; i < 5; i += 1) {
      const estadoResponse = await callEstadoActivo(config, httpClient, loginResult.token);
      const estadoCheck = summarizeEstadoActivo(estadoResponse, `GET-estado-activo-preparacion-${i + 1}`);
      preparationChecks.push(estadoCheck);
      assert.equal(estadoCheck.success, true, `estado-activo debe responder success: ${JSON.stringify(estadoCheck)}`);
      if (!estadoCheck.tieneActivoEstado0) {
        break;
      }

      assert.ok(estadoCheck.idEstadoRadicado, 'estado activo debe incluir idEstadoRadicado para preparar pendiente');
      const enviarResponse = await postEnviarPendiente(config, httpClient, loginResult.token, estadoCheck.idEstadoRadicado);
      const enviarCheck = summarizeEnviar(enviarResponse, estadoCheck);
      preparationChecks.push(enviarCheck);
      assert.equal(enviarCheck.success, true, `preparacion 0->1 debe ser exitosa: ${JSON.stringify(enviarCheck)}`);
      assert.equal(enviarCheck.estadoAnterior, 0);
      assert.equal(enviarCheck.estadoActual, 1);
      candidates.push({
        idEstadoRadicado: estadoCheck.idEstadoRadicado,
        idTareaWorkflow: estadoCheck.idTareaWorkflow,
        consecutivoRadicado: estadoCheck.consecutivoRadicado
      });
    }

    assert.ok(candidates.length > 0, 'la E2E requiere al menos un activo real convertido a pendiente real');
    const target = candidates[0];
    const tomarResponse = await postTomarPendiente(
      config,
      httpClient,
      loginResult.token,
      target.idEstadoRadicado,
      target.idTareaWorkflow
    );
    const tomarCheck = summarizeTomar(tomarResponse, 'POST-tomar-pendiente-success');

    const secondResponse = await postTomarPendiente(
      config,
      httpClient,
      loginResult.token,
      target.idEstadoRadicado,
      target.idTareaWorkflow
    );
    const secondCheck = summarizeTomar(secondResponse, 'POST-tomar-pendiente-rechazo-estado-activo');
    secondCheck.status =
      secondResponse.statusCode >= 400 &&
      secondResponse.statusCode < 500 &&
      secondResponse.data?.success === false
        ? 'passed'
        : 'failed';

    const finalEstadoResponse = await callEstadoActivo(config, httpClient, loginResult.token);
    const finalEstadoCheck = summarizeEstadoActivo(finalEstadoResponse, 'GET-estado-activo-final');

    const evidence = {
      issueKey: 'SCRUM-322',
      baseUrl: config.baseUrl,
      generatedAtUtc: new Date().toISOString(),
      login: {
        statusCode: loginResult.statusCode,
        durationMs: loginResult.durationMs
      },
      target,
      checks: [...preparationChecks, tomarCheck, secondCheck, finalEstadoCheck]
    };

    const evidencePath = writeEvidence(evidence);
    assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
    assert.equal(tomarCheck.status, 'passed', `POST tomar debe mutar 1->0. Evidencia: ${JSON.stringify(tomarCheck)}`);
    assert.equal(tomarCheck.estadoAnterior, 1);
    assert.equal(tomarCheck.estadoActual, 0);
    assert.equal(tomarCheck.tieneTramiteDocumentalActivoEstado0, true);
    assert.equal(tomarCheck.destinoPostRegistro, 'documentos');
    assert.equal(secondCheck.status, 'passed', `segundo POST debe ser rechazado. Evidencia: ${JSON.stringify(secondCheck)}`);
    assert.equal(finalEstadoCheck.tieneActivoEstado0, true, 'estado activo final debe estar disponible para Documentos');
    assert.equal(finalEstadoCheck.idEstadoRadicado, target.idEstadoRadicado);
  }
);
