const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');

const RUN_LIVE = process.env.RUN_SCRUM294_LIVE_E2E === '1';
const ID_RESPUESTA_RADICADO = Number(process.env.SCRUM294_ID_RESPUESTA_RADICADO || 615);
const API_PATH = '/api/GestionCorrespondencia/respuestas/contexto-historico';
const REPORT_DIR = path.resolve(__dirname, '..', 'reports', 'scrum-294-context-history-tool-calling-live');

function loadLiveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.SCRUM294_HTTP_TIMEOUT_MS || process.env.E2E_TIMEOUT_MS || 60000)
  };
  return config;
}

function dataOf(response) {
  return response?.data?.data || response?.data?.Data || {};
}

function pick(value, pascal, camel) {
  return value?.[pascal] ?? value?.[camel];
}

function assertArray(value, field) {
  assert.ok(Array.isArray(value), `${field} debe ser arreglo`);
}

function assertNoSensitivePayload(payload) {
  const text = JSON.stringify(payload).toLowerCase();
  for (const forbidden of [
    'c:\\',
    '\\\\',
    '/var/',
    'select ',
    'insert ',
    'update ',
    'delete ',
    'password',
    'connection string',
    'bearer ',
    'access_token'
  ]) {
    assert.equal(text.includes(forbidden), false, `payload no debe exponer ${forbidden}`);
  }
}

function writeEvidence(evidence) {
  fs.mkdirSync(REPORT_DIR, { recursive: true });
  const fileName = `evidence-${new Date().toISOString().replace(/[:.]/g, '-')}.json`;
  const filePath = path.join(REPORT_DIR, fileName);
  fs.writeFileSync(filePath, `${JSON.stringify(evidence, null, 2)}\n`, 'utf8');
  return filePath;
}

async function buildAuthenticatedContext() {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login debe retornar JWT real');
  return { config, httpClient, token: loginResult.token };
}

test('SCRUM-294 contexto historico tool-calling live consulta API real y valida contrato', { skip: RUN_LIVE ? false : 'set RUN_SCRUM294_LIVE_E2E=1 para ejecutar contra API real' }, async () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
  assert.ok(ID_RESPUESTA_RADICADO > 0, 'SCRUM294_ID_RESPUESTA_RADICADO debe ser positivo');

  const context = await buildAuthenticatedContext();
  const payload = {
    idRespuestaRadicado: ID_RESPUESTA_RADICADO,
    maxRespuestas: Number(process.env.SCRUM294_MAX_RESPUESTAS || 10),
    maxDocumentos: Number(process.env.SCRUM294_MAX_DOCUMENTOS || 20),
    incluirResumen: true,
    incluirFragmentos: true,
    incluirUrlsTemporales: false,
    modo: 'contexto'
  };

  const response = await context.httpClient.request({
    method: 'POST',
    url: `${context.config.baseUrl}${API_PATH}`,
    headers: {
      Authorization: `Bearer ${context.token}`,
      'Content-Type': 'application/json',
      'X-Request-Id': `scrum-294-live-${Date.now()}`
    },
    data: payload
  });

  assert.equal(response.statusCode, 200, JSON.stringify(response.data, null, 2));
  assert.equal(response.data?.success, true, JSON.stringify(response.data, null, 2));

  const data = dataOf(response);
  const status = pick(data, 'ContextStatus', 'contextStatus');
  assert.ok(['ready', 'partial', 'empty'].includes(status), `contextStatus inesperado: ${status}`);
  assert.ok(pick(data, 'RequestId', 'requestId'), 'data.requestId debe existir');
  assertArray(pick(data, 'Respuestas', 'respuestas'), 'respuestas');
  assertArray(pick(data, 'Documentos', 'documentos'), 'documentos');
  assertArray(pick(data, 'Fuentes', 'fuentes'), 'fuentes');
  assertArray(pick(data, 'Warnings', 'warnings'), 'warnings');

  const sourceCoverage = pick(data, 'SourceCoverage', 'sourceCoverage');
  assert.ok(sourceCoverage && typeof sourceCoverage === 'object', 'sourceCoverage debe existir');
  assert.notEqual(pick(sourceCoverage, 'AfirmacionesSinSoporte', 'afirmacionesSinSoporte'), undefined, 'sourceCoverage debe reportar afirmacionesSinSoporte');
  assert.notEqual(pick(sourceCoverage, 'FragmentosOmitidos', 'fragmentosOmitidos'), undefined, 'sourceCoverage debe reportar fragmentosOmitidos');
  assertNoSensitivePayload(response.data);

  const contextos = pick(data, 'Respuestas', 'respuestas');
  const documentos = pick(data, 'Documentos', 'documentos');
  const fuentes = pick(data, 'Fuentes', 'fuentes');
  const evidencePath = writeEvidence({
    scrum: 'SCRUM-294',
    endpoint: API_PATH,
    baseUrl: context.config.baseUrl,
    idRespuestaRadicado: ID_RESPUESTA_RADICADO,
    statusCode: response.statusCode,
    contextStatus: status,
    respuestas: contextos.length,
    documentos: documentos.length,
    fuentes: fuentes.length,
    sourceCoverage: {
      truncated: pick(sourceCoverage, 'Truncated', 'truncated'),
      fragmentosOmitidos: pick(sourceCoverage, 'FragmentosOmitidos', 'fragmentosOmitidos'),
      resumenOmitido: pick(sourceCoverage, 'ResumenOmitido', 'resumenOmitido'),
      afirmacionesSinSoporte: pick(sourceCoverage, 'AfirmacionesSinSoporte', 'afirmacionesSinSoporte')
    }
  });

  console.log(`SCRUM-294 live evidence: ${evidencePath}`);
});
