const assert = require('node:assert/strict');
const test = require('node:test');
const { applyTemplate, allowedByPolicy, runFlow } = require('../src/flowRunner');

function config() {
  return {
    baseUrl: 'http://localhost',
    environment: 'local',
    defaults: {},
    flow: {
      allowMutations: false,
      allowDestructiveMethods: false,
      stopOnFailure: true,
      requestDelayMs: 0
    },
    fixtures: { files: {} }
  };
}

test('applyTemplate replaces context variables', () => {
  assert.equal(applyTemplate('/api/{{id}}/status', { id: 10 }), '/api/10/status');
});

test('allowedByPolicy blocks mutations by default', () => {
  const result = allowedByPolicy({ method: 'POST', mutating: true, destructive: false }, config(), {});
  assert.equal(result.ok, false);
  assert.equal(result.reason, 'mutating_method_disabled');
});

test('runFlow saves output values for later steps', async () => {
  const calls = [];
  const result = await runFlow({
    plan: {
      flow: 'declared',
      steps: [
        { name: 'create', method: 'GET', path: '/api/create', requiresAuth: true, save: { id: 'data.id' } },
        { name: 'read', method: 'GET', path: '/api/{{id}}', requiresAuth: true }
      ],
      missingInputs: []
    },
    openApi: {},
    config: config(),
    token: 'token',
    options: {},
    httpClient: {
      async request(options) {
        calls.push(options.url);
        return { ok: true, statusCode: 200, durationMs: 1, data: { data: { id: 7 } } };
      }
    }
  });

  assert.equal(result.status, 'passed');
  assert.equal(calls[1], 'http://localhost/api/7');
});
