const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM321_ENVIAR_PENDIENTE_LIVE_E2E === '1';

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
      motivo: 'SCRUM-321 E2E live'
    }
  });
}

function getData(payload) {
  return payload?.data ?? payload?.Data ?? null;
}

function summarizeEstadoActivo(response) {
  const payload = response.data;
  const data = getData(payload);
  const meta = payload?.meta ?? payload?.Meta ?? {};
  return {
    name: 'GET-estado-activo-previo',
    httpStatus: response.statusCode,
    success: payload?.success,
    message: payload?.message ?? payload?.Message,
    requestId: meta.requestId ?? meta.RequestId,
    tieneActivoEstado0: data?.tieneActivoEstado0 ?? data?.TieneActivoEstado0,
    idEstadoRadicado: data?.idEstadoRadicado ?? data?.IdEstadoRadicado,
    estadoActual: data?.estadoActual ?? data?.EstadoActual,
    consecutivoRadicado: data?.consecutivoRadicado ?? data?.ConsecutivoRadicado,
    rawPayload: JSON.stringify(payload).slice(0, 1600)
  };
}

function summarizeEnviar(response, name) {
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
      (data?.estadoActual ?? data?.EstadoActual) === 1
        ? 'passed'
        : 'failed',
    httpStatus: response.statusCode,
    success: payload?.success,
    message: payload?.message ?? payload?.Message,
    requestId: meta.requestId ?? meta.RequestId,
    metaStatus: meta.status ?? meta.Status,
    idEstadoRadicado: data?.idEstadoRadicado ?? data?.IdEstadoRadicado,
    consecutivoRadicado: data?.consecutivoRadicado ?? data?.ConsecutivoRadicado,
    estadoAnterior: data?.estadoAnterior ?? data?.EstadoAnterior,
    estadoActual: data?.estadoActual ?? data?.EstadoActual,
    tieneTramiteDocumentalActivoEstado0:
      data?.tieneTramiteDocumentalActivoEstado0 ?? data?.TieneTramiteDocumentalActivoEstado0,
    destinoPostRegistro: data?.destinoPostRegistro ?? data?.DestinoPostRegistro,
    errorCode: errors?.[0]?.code ?? errors?.[0]?.Code ?? null,
    errorMessage: errors?.[0]?.message ?? errors?.[0]?.Message ?? null,
    rawPayload: JSON.stringify(payload).slice(0, 1600)
  };
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-321-enviar-pendiente-radicacion-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test(
  'SCRUM-321 E2E live enviar radicado activo a pendiente',
  { skip: RUN_LIVE ? false : 'set RUN_SCRUM321_ENVIAR_PENDIENTE_LIVE_E2E=1 para ejecutar contra API y DB reales' },
  async () => {
    const config = loadLiveConfig();
    const httpClient = createHttpClient(config);
    const loginResult = await login(config, httpClient);
    assert.ok(loginResult.token, 'login real debe retornar token');

    const estadoResponse = await callEstadoActivo(config, httpClient, loginResult.token);
    const estadoCheck = summarizeEstadoActivo(estadoResponse);
    assert.equal(estadoCheck.success, true, `estado-activo debe retornar success. Evidencia: ${JSON.stringify(estadoCheck)}`);
    assert.equal(
      estadoCheck.tieneActivoEstado0,
      true,
      `se requiere un radicado activo estado=0 para mutacion real. Evidencia: ${JSON.stringify(estadoCheck)}`
    );
    assert.ok(estadoCheck.idEstadoRadicado, 'estado activo debe incluir idEstadoRadicado');
    assert.equal(estadoCheck.estadoActual, 0, 'el registro base debe estar en estado 0');

    const firstResponse = await postEnviarPendiente(config, httpClient, loginResult.token, estadoCheck.idEstadoRadicado);
    const firstCheck = summarizeEnviar(firstResponse, 'POST-enviar-pendiente-success');

    const secondResponse = await postEnviarPendiente(config, httpClient, loginResult.token, estadoCheck.idEstadoRadicado);
    const secondCheck = summarizeEnviar(secondResponse, 'POST-enviar-pendiente-concurrency-reject');
    secondCheck.status =
      secondResponse.statusCode >= 400 &&
      secondResponse.statusCode < 500 &&
      secondResponse.data?.success === false
        ? 'passed'
        : 'failed';

    const evidence = {
      issueKey: 'SCRUM-321',
      baseUrl: config.baseUrl,
      generatedAtUtc: new Date().toISOString(),
      login: {
        statusCode: loginResult.statusCode,
        durationMs: loginResult.durationMs
      },
      checks: [estadoCheck, firstCheck, secondCheck]
    };

    const evidencePath = writeEvidence(evidence);
    assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
    assert.equal(firstCheck.status, 'passed', `primer POST debe mutar 0->1. Evidencia: ${JSON.stringify(firstCheck)}`);
    assert.equal(firstCheck.estadoAnterior, 0);
    assert.equal(firstCheck.estadoActual, 1);
    assert.equal(firstCheck.tieneTramiteDocumentalActivoEstado0, false);
    assert.equal(firstCheck.destinoPostRegistro, 'resumen');
    assert.equal(secondCheck.status, 'passed', `segundo POST debe ser rechazado. Evidencia: ${JSON.stringify(secondCheck)}`);
  }
);
