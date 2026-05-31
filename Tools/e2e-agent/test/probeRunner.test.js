const assert = require('node:assert/strict');
const test = require('node:test');
const {
  classifyHttp,
  preclassifyEndpoint,
  runProbe
} = require('../src/probeRunner');

function config() {
  return {
    baseUrl: 'http://localhost',
    probe: {
      includeMethods: ['GET', 'POST', 'DELETE'],
      allowDestructiveMethods: false,
      defaultRequiresAuth: true,
      timeoutMs: 1000,
      maxEndpoints: 0,
      requestDelayMs: 0,
      denylistEndpoints: []
    }
  };
}

test('classifyHttp maps business responses', () => {
  assert.equal(classifyHttp(409, { success: false, errors: [] }), 'business_or_validation');
});

test('classifyHttp maps 500 to unexpected_500', () => {
  assert.equal(classifyHttp(500, {}), 'unexpected_500');
});

test('preclassifyEndpoint blocks DELETE by default', () => {
  const result = preclassifyEndpoint({ method: 'DELETE', path: '/api/test', contentTypes: [] }, config());
  assert.equal(result.classification, 'not_executable');
  assert.equal(result.reason, 'destructive_method_disabled');
});

test('runProbe dry-run does not execute discovered endpoint requests', async () => {
  let calls = 0;
  const results = await runProbe({
    endpoints: [
      {
        method: 'GET',
        path: '/api/test',
        operationId: null,
        tags: [],
        requiresAuth: true,
        pathParams: [],
        queryParams: [],
        requestBody: null,
        contentTypes: []
      }
    ],
    openApi: {},
    config: config(),
    token: 'token',
    dryRun: true,
    httpClient: {
      async request() {
        calls += 1;
        return { ok: true, statusCode: 200, durationMs: 1, data: {} };
      }
    }
  });

  assert.equal(calls, 0);
  assert.equal(results[0].reason, 'dry_run');
});

test('runProbe reports contract validation failure when enabled', async () => {
  const cfg = config();
  cfg.contractValidation = { enabled: true, appResponseShape: true };
  const results = await runProbe({
    endpoints: [
      {
        method: 'GET',
        path: '/api/test',
        operationId: null,
        tags: [],
        requiresAuth: false,
        pathParams: [],
        queryParams: [],
        requestBody: null,
        contentTypes: []
      }
    ],
    openApi: {},
    config: cfg,
    token: 'token',
    dryRun: false,
    httpClient: {
      async request() {
        return { ok: true, statusCode: 200, durationMs: 1, data: { data: {} } };
      }
    }
  });

  assert.equal(results[0].classification, 'contract_invalid');
  assert.equal(results[0].contractValidation.valid, false);
});
