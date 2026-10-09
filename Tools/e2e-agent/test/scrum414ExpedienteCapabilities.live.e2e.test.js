const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const RUN_LIVE = process.env.RUN_SCRUM414_LIVE_E2E === '1';

function config() {
  const cfg = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  cfg.baseUrl = process.env.E2E_BASE_URL || cfg.baseUrl;
  cfg.auth = { ...(cfg.auth || {}), body: { ...(cfg.auth?.body || {}) } };
  if (process.env.E2E_USER) cfg.auth.body.User = process.env.E2E_USER;
  if (process.env.E2E_PASSWORD) cfg.auth.body.Password = process.env.E2E_PASSWORD;
  cfg.probe = { ...(cfg.probe || {}), timeoutMs: Number(process.env.E2E_TIMEOUT_MS || 60000) };
  return cfg;
}

function decodePermissions(token) {
  const payload = JSON.parse(Buffer.from(token.split('.')[1], 'base64url').toString('utf8'));
  const raw = payload.perm;
  return new Set((Array.isArray(raw) ? raw : raw == null ? [] : [raw]).map(String));
}

async function getCapabilities(client, cfg, token) {
  const headers = { Accept: 'application/json' };
  if (token) headers.Authorization = 'Bearer ' + token;
  return client.request({
    method: 'GET',
    url: joinUrl(cfg.baseUrl, '/api/gestion-expedientes/capabilities'),
    headers
  });
}

async function getGestorDocumentalSwagger(client, cfg) {
  return client.request({
    method: 'GET',
    url: joinUrl(cfg.baseUrl, '/swagger/gestor-documental/swagger.json'),
    headers: { Accept: 'application/json' }
  });
}

function writeEvidence(evidence) {
  const directory = path.resolve(__dirname, '..', 'reports', 'scrum-414-expediente-capabilities-live');
  fs.mkdirSync(directory, { recursive: true });
  const file = path.join(directory, 'summary.json');
  fs.writeFileSync(file, JSON.stringify({ executedAtUtc: new Date().toISOString(), ...evidence }, null, 2));
  return file;
}

test('SCRUM-414 E2E real publica capabilities coherentes con los claims JWT', {
  skip: RUN_LIVE ? false : 'set RUN_SCRUM414_LIVE_E2E=1 y configure credenciales reales'
}, async () => {
  const cfg = config();
  const client = createHttpClient(cfg);
  const evidence = { status: 'failed', baseUrl: cfg.baseUrl, endpoint: 'GET /api/gestion-expedientes/capabilities' };

  try {
    const swagger = await getGestorDocumentalSwagger(client, cfg);
    assert.equal(swagger.statusCode, 200, JSON.stringify(swagger.data));
    const swaggerOperation = swagger.data?.paths?.['/api/gestion-expedientes/capabilities']?.get;
    assert.ok(swaggerOperation, 'Swagger GestorDocumental debe publicar GET capabilities');
    assert.ok(swaggerOperation.responses?.['200']);
    assert.ok(swaggerOperation.responses?.['401']);

    const unauthenticated = await getCapabilities(client, cfg, null);
    assert.equal(unauthenticated.statusCode, 401, JSON.stringify(unauthenticated.data));

    const auth = await login(cfg, client);
    assert.ok(auth.token, 'login real debe retornar JWT');
    const permissions = decodePermissions(auth.token);
    const expected = {
      puedeCrear: permissions.has('gd.exp.registrar'),
      puedeEditar: permissions.has('gd.exp.editar') || permissions.has('gd.manager.gestion'),
      puedeVerInstrumentosGlobales: permissions.has('gd.manager.gestion'),
      scopeInstrumentos: permissions.has('gd.manager.gestion') ? 'GLOBAL' : 'AREAS_AUTORIZADAS'
    };

    const response = await getCapabilities(client, cfg, auth.token);
    assert.equal(response.statusCode, 200, JSON.stringify(response.data));
    assert.equal(response.data?.success, true);
    assert.equal(response.data?.message, 'OK');
    assert.equal(response.data?.data?.puedeConsultar, true);
    assert.equal(response.data?.data?.puedeRelacionar, true);
    assert.equal(response.data?.data?.puedeCrear, expected.puedeCrear);
    assert.equal(response.data?.data?.puedeEditar, expected.puedeEditar);
    assert.equal(response.data?.data?.puedeVerInstrumentosGlobales, expected.puedeVerInstrumentosGlobales);
    assert.equal(response.data?.data?.scopeInstrumentos, expected.scopeInstrumentos);
    assert.ok(response.data?.meta?.RequestId || response.data?.meta?.requestId, 'meta.requestId es obligatorio');
    assert.deepEqual(response.data?.errors, []);

    const serialized = JSON.stringify(response.data);
    for (const forbidden of ['SELECT ', 'connection string', 'password=', 'Bearer ']) {
      assert.equal(serialized.toLowerCase().includes(forbidden.toLowerCase()), false,
        'la respuesta no debe exponer ' + forbidden);
    }

    evidence.status = 'passed';
    evidence.swagger = {
      statusCode: swagger.statusCode,
      routePresent: true,
      declaredResponses: Object.keys(swaggerOperation.responses || {}).sort()
    };
    evidence.unauthenticated = { statusCode: unauthenticated.statusCode };
    evidence.authenticated = {
      statusCode: response.statusCode,
      success: response.data.success,
      data: response.data.data,
      meta: {
        status: response.data.meta?.Status ?? response.data.meta?.status,
        requestIdPresent: Boolean(response.data.meta?.RequestId ?? response.data.meta?.requestId)
      },
      errors: response.data.errors
    };
    evidence.claimProjection = {
      registrar: permissions.has('gd.exp.registrar'),
      editar: permissions.has('gd.exp.editar'),
      managerGestion: permissions.has('gd.manager.gestion')
    };
    assert.ok(fs.existsSync(writeEvidence(evidence)));
  } catch (error) {
    evidence.error = { name: error?.name, message: error?.message };
    writeEvidence(evidence);
    throw error;
  }
});
