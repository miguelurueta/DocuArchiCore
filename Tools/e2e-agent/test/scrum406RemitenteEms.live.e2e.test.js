const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM406_REMITENTE_EMS_LIVE_E2E === '1';
const reportDir = path.resolve(__dirname, '..', 'reports', 'scrum-406-remitente-ems');

function firstValue(object, names) {
  if (!object || typeof object !== 'object') return undefined;
  const key = Object.keys(object).find((candidate) =>
    names.some((name) => candidate.toLowerCase() === name.toLowerCase()));
  return key ? object[key] : undefined;
}

function loadLiveConfig() {
  process.env.E2E_INSTRUMENTOS_MANAGER_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_MANAGER_PASSWORD ||= process.env.E2E_PASSWORD;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_USER ||= process.env.E2E_USER;
  process.env.E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD ||= process.env.E2E_PASSWORD;
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  return config;
}

test('SCRUM-406 E2E real remitente con semilla EMS retorna sugerencias', {
  skip: RUN_LIVE ? false : 'requiere RUN_SCRUM406_REMITENTE_EMS_LIVE_E2E=1'
}, async () => {
  const config = loadLiveConfig();
  const authClient = createHttpClient(config);
  const auth = await login(config, authClient);
  const client = createHttpClient({ ...config, token: auth.token });
  const response = await client.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/radicacion/consulta-previa/plantillas/67/campos/remitente/autocomplete'),
    headers: { Authorization: `Bearer ${auth.token}`, Accept: 'application/json' },
    data: { tipo: 'entrante', texto: 'EMS', limite: 20, contexto: {} }
  });

  const errors = firstValue(response.data, ['errors', 'Errors']) || [];
  const evidence = {
    request: {
      method: 'POST',
      route: '/api/radicacion/consulta-previa/plantillas/67/campos/remitente/autocomplete',
      body: { tipo: 'entrante', texto: 'EMS', limite: 20, contexto: {} }
    },
    response: {
      statusCode: response.statusCode,
      success: firstValue(response.data, ['success', 'Success']),
      message: firstValue(response.data, ['message', 'Message']),
      data: firstValue(response.data, ['data', 'Data']),
      errors: errors.map((error) => ({
        type: firstValue(error, ['type', 'Type']),
        code: firstValue(error, ['code', 'Code']),
        message: firstValue(error, ['message', 'Message']),
        userMessage: firstValue(error, ['userMessage', 'UserMessage']),
        field: firstValue(error, ['field', 'Field'])
      })),
      meta: {
        status: firstValue(firstValue(response.data, ['meta', 'Meta']), ['status', 'Status']),
        responseVersion: firstValue(firstValue(response.data, ['meta', 'Meta']), ['responseVersion', 'ResponseVersion'])
      }
    }
  };

  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'contract-output.json'), JSON.stringify(evidence, null, 2));

  assert.equal(response.statusCode, 200, JSON.stringify(evidence.response));
  assert.equal(evidence.response.success, true);
  const items = firstValue(evidence.response.data, ['items', 'Items']);
  assert.ok(Array.isArray(items) && items.length > 0);
  assert.ok(items.some((item) => String(firstValue(item, ['value', 'Value'])).toUpperCase().includes('EMS')));
});
