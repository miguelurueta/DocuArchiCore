const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM320_CONTADOR_PENDIENTES_LIVE_E2E === '1';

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

async function callContador(config, httpClient, token) {
  return await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, '/api/radicacion/pendientes/contador'),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
}

function getData(payload) {
  return payload?.data ?? payload?.Data ?? null;
}

function summarizeResponse(response) {
  const payload = response.data;
  const data = getData(payload);
  const meta = payload?.meta ?? payload?.Meta ?? {};
  const errors = payload?.errors ?? payload?.Errors ?? [];
  return {
    name: 'GET-contador-pendientes-radicacion',
    status: response.statusCode >= 200 && response.statusCode < 300 && payload?.success === true ? 'passed' : 'failed',
    httpStatus: response.statusCode,
    success: payload?.success,
    message: payload?.message ?? payload?.Message,
    requestId: meta.requestId ?? meta.RequestId,
    metaStatus: meta.status ?? meta.Status,
    totalPendientes: data?.totalPendientes ?? data?.TotalPendientes,
    errorCode: errors?.[0]?.code ?? errors?.[0]?.Code ?? null,
    errorMessage: errors?.[0]?.message ?? errors?.[0]?.Message ?? null,
    rawPayload: JSON.stringify(payload).slice(0, 1600)
  };
}

function assertContadorContract(check) {
  assert.equal(check.status, 'passed', `endpoint debe retornar AppResponses success. Evidencia: ${JSON.stringify(check)}`);
  assert.equal(typeof check.totalPendientes, 'number', 'totalPendientes debe ser number');
  assert.ok(Number.isInteger(check.totalPendientes), 'totalPendientes debe ser entero');
  assert.ok(check.totalPendientes >= 0, 'totalPendientes no debe ser negativo');
  assert.ok(['YES', 'Sin pendientes', 'OK'].includes(check.message), 'message debe ser funcional');
  assert.ok(check.requestId, 'meta.requestId debe existir');
}

function writeEvidence(evidence) {
  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-320-contador-pendientes-radicacion-live');
  fs.mkdirSync(outDir, { recursive: true });
  const outFile = path.join(outDir, 'summary.json');
  fs.writeFileSync(outFile, JSON.stringify(evidence, null, 2));
  return outFile;
}

test('SCRUM-320 E2E live contador pendientes radicacion', { skip: RUN_LIVE ? false : 'set RUN_SCRUM320_CONTADOR_PENDIENTES_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const response = await callContador(config, httpClient, loginResult.token);
  const check = summarizeResponse(response);
  const evidence = {
    issueKey: 'SCRUM-320',
    baseUrl: config.baseUrl,
    generatedAtUtc: new Date().toISOString(),
    login: {
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    },
    checks: [check]
  };

  const evidencePath = writeEvidence(evidence);
  assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia JSON de E2E real');
  assertContadorContract(check);
});
