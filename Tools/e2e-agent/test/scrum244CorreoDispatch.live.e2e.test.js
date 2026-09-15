const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

test('SCRUM-244 POST /api/correo/enviar â€” E2E live', async (t) => {
  if (process.env.RUN_SCRUM244_LIVE_E2E !== '1') {
    t.skip('Defina RUN_SCRUM244_LIVE_E2E=1 para ejecutar contra API y DB reales.');
    return;
  }

  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  assert.deepEqual(missing, [], `Faltan variables de entorno: ${missing.join(', ')}`);

  const configuredPath = process.env.E2E_CONFIG;
  const defaultPath = path.resolve(__dirname, '..', 'config.local.json');
  const examplePath = path.resolve(__dirname, '..', 'config.local.example.json');
  const configPath = configuredPath || (fs.existsSync(defaultPath) ? defaultPath : examplePath);
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.auth.body = {
    ...(config.auth.body || {}),
    IdEmpresa: Number(process.env.E2E_ID_EMPRESA || 2),
    IdModulo: Number(process.env.E2E_ID_MODULO || 12),
    User: process.env.E2E_USER,
    Password: process.env.E2E_PASSWORD
  };

  const httpClient = createHttpClient(config);
  let auth;
  try {
    auth = await login(config, httpClient);
  } catch (error) {
    const response = error?.details?.response;
    const serverMessage = response?.data?.message || response?.data?.Message;
    const serverErrors = response?.data?.errors || response?.data?.Errors;
    const detail = [serverMessage, Array.isArray(serverErrors) ? JSON.stringify(serverErrors) : '']
      .filter(Boolean)
      .join(' | ');
    throw new Error(detail ? `${error.message}: ${detail}` : error.message, { cause: error });
  }
  const correlationId = `e2e-scrum-244-${Date.now()}`;
  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/correo/enviar'),
    headers: {
      Authorization: `Bearer ${auth.token}`,
      'Content-Type': 'application/json',
      'X-Request-Id': correlationId
    },
    data: {
      CodigoProceso: process.env.E2E_CODIGO_PROCESO || 'LOGIN_OTP',
      EntidadNegocio: process.env.E2E_ENTIDAD_NEGOCIO || 'usuarios',
      IdEntidadNegocio: process.env.E2E_ID_ENTIDAD_NEGOCIO || correlationId,
      CorrelationId: correlationId,
      IdempotencyKey: `${correlationId}-idempotency`,
      FromEmail: process.env.E2E_FROM_EMAIL || 'sistema@test.local',
      To: String(process.env.E2E_TO_EMAILS || 'destino@test.local').split(',').map((email) => ({ Email: email.trim(), Name: 'E2E' })),
      Subject: process.env.E2E_SUBJECT || 'Prueba E2E SCRUM-244',
      TextBody: 'Mensaje sintÃ©tico de prueba'
    }
  });

  assert.equal(response.statusCode, 200, `HTTP ${response.statusCode}: ${JSON.stringify(response.data)}`);
  assert.equal(response.data?.success, true);
  assert.equal(response.data?.data?.CorrelationId ?? response.data?.data?.correlationId, correlationId);
});
