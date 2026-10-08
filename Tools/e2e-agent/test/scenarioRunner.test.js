const assert = require('node:assert/strict');
const test = require('node:test');
const { validateScenario } = require('../src/scenarioSchema');
const { applyTemplates, buildScenarioDryRun, runScenario, summarizeClaims } = require('../src/scenarioRunner');
const { runScenarioLoad, scenarioItems } = require('../src/scenarioLoadRunner');

function jwt(payload) {
  const header = Buffer.from(JSON.stringify({ alg: 'none', typ: 'JWT' })).toString('base64url');
  const body = Buffer.from(JSON.stringify(payload)).toString('base64url');
  return `${header}.${body}.signature`;
}

function scenarioDefinition() {
  return validateScenario({
    schemaVersion: 1,
    id: 'rbac-negativa',
    objective: 'Lectura permitida y backfill denegado.',
    authProfile: 'soloLectura',
    claims: { required: ['permiso.lectura'], forbidden: ['permiso.operar'] },
    steps: [
      { id: 'estado', method: 'GET', path: '/api/estado', expect: { statuses: [200], appResponseSuccess: true, contract: true } },
      {
        id: 'denegado', method: 'POST', path: '/api/backfill',
        query: { requestedPermission: 'permiso.operar' },
        headers: { 'X-Client-Permissions': 'permiso.operar' },
        body: { dryRun: true, requestedPermission: 'permiso.operar', from: '{{desdeId}}' },
        operation: { classification: 'negative', safe: true, dryRun: true, reason: 'Tampering de permisos controlado' },
        expect: { statuses: [403], appResponseSuccess: false, contract: true }
      }
    ]
  });
}

function config() {
  return {
    baseUrl: 'http://localhost',
    environment: 'test',
    defaults: { desdeId: 1 },
    auth: { method: 'POST', loginUrl: '/login', tokenPath: 'data.token', body: {} },
    contractValidation: { enabled: true, appResponseShape: true, requireMeta: false, requireErrors: false },
    flow: { allowDestructiveMethods: false }
  };
}

test('scenario recognizes value-bearing JWT claims as present', () => {
  const claims = summarizeClaims(
    { defaulalias: 'DA', usuarioid: '42', empty: '', disabled: false },
    { required: ['defaulalias', 'usuarioid'], forbidden: ['empty', 'disabled'] }
  );
  assert.equal(claims.preconditionsMet, true);
  assert.deepEqual(claims.required, { defaulalias: true, usuarioid: true });
  assert.deepEqual(claims.forbidden, { empty: false, disabled: false });
});

test('exact template placeholders preserve numeric and null JSON types', () => {
  const rendered = applyTemplates(
    { entityId: '{{entityId}}', templateId: '{{templateId}}', text: 'id={{entityId}}' },
    { entityId: 911, templateId: null }
  );
  assert.equal(rendered.entityId, 911);
  assert.equal(rendered.templateId, '{{templateId}}');
  assert.equal(rendered.text, 'id=911');
});

test('scenario dry run is local and only exposes safe plan metadata', () => {
  const dryRun = buildScenarioDryRun(scenarioDefinition());
  assert.equal(dryRun.mode, 'dry_run_local');
  assert.equal(dryRun.steps[1].requestTransports.headerKeys[0], 'X-Client-Permissions');
  assert.equal(JSON.stringify(dryRun).includes('Authorization'), false);
});

test('scenario checks claims and records sanitized evidence for a negative permission probe', async () => {
  const requests = [];
  const token = jwt({ perm: ['permiso.lectura'] });
  const evidence = await runScenario({
    scenario: scenarioDefinition(),
    config: config(),
    options: { allowMutations: true },
    httpClient: {
      async request(request) {
        requests.push(request);
        if (request.url.endsWith('/login')) return { ok: true, statusCode: 200, durationMs: 2, data: { data: { token } }, headers: {} };
        if (request.url.includes('/api/estado')) return { ok: true, statusCode: 200, durationMs: 3, data: { success: true, message: 'OK', data: { idInstrumento: 3, nombreInstrumento: 'TRD real', secreto: 'omitido' }, meta: { requestId: 'req-estado', status: 'ok' } }, headers: {} };
        return { ok: true, statusCode: 403, durationMs: 4, data: { success: false, message: 'Forbidden', data: null }, headers: {} };
      }
    }
  });
  assert.equal(evidence.outcome, 'passed');
  assert.equal(evidence.claims.required['permiso.lectura'], true);
  assert.equal(evidence.claims.forbidden['permiso.operar'], false);
  assert.equal(evidence.steps[1].requestTransports.headerKeys[0], 'X-Client-Permissions');
  assert.equal(evidence.steps[0].responseContract.requestId, 'req-estado');
  assert.equal(evidence.steps[0].responseContract.metaStatus, 'ok');
  assert.deepEqual(evidence.steps[0].responseDataSample, { idInstrumento: 3, nombreInstrumento: 'TRD real' });
  assert.equal(JSON.stringify(evidence).includes(token), false);
  assert.equal(requests.length, 3);
});

test('scenario stops before business requests when required claim is absent', async () => {
  const token = jwt({ perm: [] });
  let requests = 0;
  const evidence = await runScenario({
    scenario: scenarioDefinition(),
    config: config(),
    httpClient: {
      async request() {
        requests += 1;
        return { ok: true, statusCode: 200, durationMs: 1, data: { data: { token } }, headers: {} };
      }
    }
  });
  assert.equal(evidence.outcome, 'blocked_precondition');
  assert.equal(evidence.steps.length, 0);
  assert.equal(requests, 1);
});

test('scenario blocks a negative mutation without explicit CLI approval', async () => {
  const token = jwt({ perm: ['permiso.lectura'] });
  const evidence = await runScenario({
    scenario: scenarioDefinition(),
    config: config(),
    httpClient: {
      async request(request) {
        if (request.url.endsWith('/login')) return { ok: true, statusCode: 200, durationMs: 1, data: { data: { token } }, headers: {} };
        return { ok: true, statusCode: 200, durationMs: 1, data: { success: true, message: 'OK', data: {} }, headers: {} };
      }
    }
  });
  assert.equal(evidence.outcome, 'blocked_by_policy');
  assert.equal(evidence.steps.at(-1).reason, 'mutation_requires_allow_mutations');
});

test('scenario load authenticates once per virtual user with isolated profiles', async () => {
  const scenario = validateScenario({
    schemaVersion: 1,
    id: 'lectura-carga',
    objective: 'Lectura concurrente.',
    authProfile: 'alpha',
    claims: { required: ['permiso.lectura'] },
    steps: [{ id: 'consulta', method: 'GET', path: '/api/consulta', expect: { statuses: [200], appResponseSuccess: true } }]
  });
  const logins = [];
  const authorizations = [];
  const tokens = { alpha: jwt({ perm: ['permiso.lectura'] }), beta: jwt({ perm: ['permiso.lectura'] }) };
  const schedule = await runScenarioLoad({
    scenario,
    config: {
      ...config(),
      authProfiles: {
        alpha: { body: { User: 'alpha' } },
        beta: { body: { User: 'beta' } }
      }
    },
    httpClient: {
      async request(request) {
        authorizations.push(request.headers.Authorization);
        return { ok: true, statusCode: 200, durationMs: 1, data: { success: true, message: 'OK', data: {} }, headers: {} };
      }
    },
    loadOptions: { users: 2, iterations: 2, authPerUser: true, authProfiles: ['alpha', 'beta'], requestDelayMs: 0, durationSeconds: null, rampUpSeconds: 0, stopOnError: false, maxFailures: 0, allowMutations: false, allowDestructiveMethods: false },
    loginFn: async (profileConfig) => {
      const profile = profileConfig.auth.body.User;
      logins.push(profile);
      return { token: tokens[profile], statusCode: 200, durationMs: 1 };
    }
  });
  assert.deepEqual(logins.sort(), ['alpha', 'beta']);
  assert.equal(schedule.virtualUsers.every((item) => item.identity?.isolated), true);
  assert.ok(authorizations.includes(`Bearer ${tokens.alpha}`));
  assert.ok(authorizations.includes(`Bearer ${tokens.beta}`));
});

test('scenario load classifies unmet preconditions as a critical outcome', () => {
  const items = scenarioItems({ scenario: 'lectura', outcome: 'blocked_precondition', durationMs: 1, steps: [] }, 'vu-001', 1, 'request-1');
  assert.equal(items.length, 1);
  assert.equal(items[0].classification, 'scenario_precondition_failed');
});
