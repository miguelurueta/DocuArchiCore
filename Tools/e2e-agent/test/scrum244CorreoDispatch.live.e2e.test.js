const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loginDiagnostic, fingerprintLogin } = require('../src/loginDiagnostic');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const field = (obj, name) => obj?.[name] ?? obj?.[name[0].toLowerCase() + name.slice(1)];
const errorCode = response => field(field(response.data, 'Errors')?.[0], 'Code');

test('SCRUM-244/245 live: company sender, replay and isolation', async (t) => {
  if (process.env.RUN_SCRUM244_LIVE_E2E !== '1') return t.skip('Requires interactive test credentials and local API.');
  assert.ok(process.env.E2E_USER && process.env.E2E_PASSWORD, 'Test credentials required.');
  const root = path.resolve(__dirname, '..');
  const configPath = process.env.E2E_CONFIG || (fs.existsSync(path.join(root, 'config.local.json'))
    ? path.join(root, 'config.local.json') : path.join(root, 'config.local.example.json'));
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  const company = Number(process.env.E2E_ID_EMPRESA || 2);
  const moduleId = Number(process.env.E2E_ID_MODULO || 12);
  const http = createHttpClient(config);
  const report = { startedAt: new Date().toISOString(), company, moduleId,
    primaryAccountFingerprint: fingerprintLogin({ company, moduleId, user: process.env.E2E_USER }), checks: [], success: false };
  const reportPath = path.join(root, 'reports', 'scrum245-live-latest.json');
  async function authenticate(id, user, password) {
    const profile = { ...config, auth: { ...config.auth, body: { ...(config.auth.body || {}),
      IdEmpresa: id, IdModulo: moduleId, User: user, Password: password } } };
    let auth;
    try { auth = await login(profile, http); }
    catch (err) {
      report.authentication = { company: id, moduleId,
        accountFingerprint: fingerprintLogin({ company: id, moduleId, user }), ...loginDiagnostic(err?.details?.response) };
      throw new Error(`Login failed: HTTP ${report.authentication.status}; reason=${report.authentication.reason}; fields=${report.authentication.fields.join(',') || 'none'}. Credentials and response omitted.`);
    }
    const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
    assert.equal(Number(claims.emp), id, 'Authenticated company differs from requested company.');
    assert.ok(claims.defaulalias, 'Token has no database alias.');
    return { token: auth.token, alias: claims.defaulalias };
  }
  async function send(token, data) {
    return http.request({ method: 'POST', url: joinUrl(config.baseUrl, '/api/correo/enviar'),
      headers: { ...(token ? { Authorization: `Bearer ${token}` } : {}), 'Content-Type': 'application/json' }, data });
  }
  function expect(response, status, label, code) {
    report.checks.push({ label, expectedStatus: status, status: response.statusCode, code: errorCode(response) || null });
    assert.equal(response.statusCode, status, `${label}: HTTP ${response.statusCode}, code=${errorCode(response) || 'none'}`);
    if (code) assert.equal(errorCode(response), code);
  }
  try {
    const auth = await authenticate(company, process.env.E2E_USER, process.env.E2E_PASSWORD);
    report.alias = auth.alias;
    const run = `scrum245-${Date.now()}`;
    const request = { CodigoProceso: process.env.E2E_CODIGO_PROCESO || 'LOGIN_OTP',
      EntidadNegocio: process.env.E2E_ENTIDAD_NEGOCIO || 'usuarios', IdEntidadNegocio: process.env.E2E_ID_ENTIDAD_NEGOCIO || run,
      CorrelationId: run, IdempotencyKey: run, To: [{ Email: 'destino@example.invalid', Name: 'E2E' }],
      Subject: 'SCRUM-245 sender validation', TextBody: 'Synthetic test message' };
    // Deliberately omit FromEmail: the server must resolve the configured company sender.
    const first = await send(auth.token, request);
    expect(first, 200, 'implicit-company-sender');
    assert.equal(first.data?.success, true);
    const result = field(first.data, 'Data');
    report.messageId = field(result, 'MessageId');
    report.outboxId = field(result, 'IdEmailOutbox');
    report.correlationId = run;
    report.expectedFrom = process.env.E2E_EXPECTED_FROM || 'notificaciones@empresa.com';
    report.expectedName = process.env.E2E_EXPECTED_NAME || 'Notificaciones de la empresa';
    const replay = await send(auth.token, request);
    expect(replay, 200, 'idempotent-replay');
    assert.equal(field(field(replay.data, 'Data'), 'MessageId'), report.messageId);
    assert.equal(field(field(replay.data, 'Data'), 'FueIdempotente'), true);
    const invalid = await send(auth.token, { ...request, IdempotencyKey: `${run}-unauthorized`, FromEmail: `${run}@unauthorized.invalid` });
    expect(invalid, 409, 'unauthorized-sender', 'EMAIL_SENDER_NOT_CONFIGURED');
    expect(await send(null, request), 401, 'unauthenticated-request');
    if (process.env.E2E_OTHER_USER && process.env.E2E_OTHER_PASSWORD && process.env.E2E_OTHER_COMPANY) {
      const otherCompany = Number(process.env.E2E_OTHER_COMPANY);
      assert.notEqual(otherCompany, company);
      const other = await authenticate(otherCompany, process.env.E2E_OTHER_USER, process.env.E2E_OTHER_PASSWORD);
      report.otherCompany = otherCompany;
      report.otherAlias = other.alias;
      const isolated = await send(other.token, { ...request, IdempotencyKey: `${run}-other-company`, FromEmail: report.expectedFrom });
      expect(isolated, 409, 'other-company-cannot-use-company-2-sender', 'EMAIL_SENDER_NOT_CONFIGURED');
    } else report.checks.push({ label: 'other-company', status: 'not-run', reason: 'No second company credentials supplied.' });
    report.success = true;
  } finally {
    report.finishedAt = new Date().toISOString();
    fs.mkdirSync(path.dirname(reportPath), { recursive: true });
    fs.writeFileSync(reportPath, JSON.stringify(report, null, 2));
  }
});
