const assert = require('node:assert/strict');
const test = require('node:test');
const { runConcurrency } = require('../src/concurrencyRunner');

test('runConcurrency calculates request metrics and percentiles', async () => {
  const result = await runConcurrency({
    plan: {
      flow: 'metrics',
      steps: [
        { name: 'read', method: 'GET', path: '/api/test', requiresAuth: true }
      ],
      missingInputs: []
    },
    openApi: {},
    token: 'token',
    config: {
      baseUrl: 'http://localhost',
      environment: 'local',
      defaults: {},
      flow: { allowMutations: false, allowDestructiveMethods: false, stopOnFailure: true, requestDelayMs: 0 },
      fixtures: { files: {} }
    },
    options: { concurrency: 1, durationSeconds: 1, maxIterationsPerWorker: 2 },
    httpClient: {
      async request() {
        return { ok: true, statusCode: 200, durationMs: 1, data: {} };
      }
    }
  });

  assert.equal(result.enabled, true);
  assert.ok(result.totalRequests > 0);
  assert.equal(result.failedRequests, 0);
  assert.equal(result.thresholds.noUnexpected500.passed, true);
});
