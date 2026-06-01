const test = require('node:test');
const assert = require('node:assert/strict');
const { normalizeLoadOptions, validateLoadGuards } = require('../src/loadGuards');
const { runLoadSchedule } = require('../src/loadScheduler');
const { calculateMetrics } = require('../src/loadMetrics');
const { replacePlaceholders } = require('../src/loadRunner');
const { buildLoadReport } = require('../src/loadReporter');

const baseConfig = {
  environment: 'local',
  baseUrl: 'http://localhost',
  load: {
    defaultUsers: 3,
    defaultIterations: 5,
    maxUsersWithoutForce: 20,
    maxIterationsWithoutForce: 100
  }
};

test('normalizeLoadOptions rejects invalid users', () => {
  assert.throws(() => normalizeLoadOptions(baseConfig, { users: 0 }), /users must be greater than zero/);
});

test('validateLoadGuards blocks excessive users without force', () => {
  const options = normalizeLoadOptions(baseConfig, { users: 21, iterations: 1 });
  const guard = validateLoadGuards(options);
  assert.equal(guard.ok, false);
  assert.equal(guard.failures[0].classification, 'load_guard_blocked');
});

test('validateLoadGuards allows excessive users with force', () => {
  const options = normalizeLoadOptions(baseConfig, { users: 21, iterations: 1, force: true });
  const guard = validateLoadGuards(options);
  assert.equal(guard.ok, true);
});

test('runLoadSchedule executes users by iterations', async () => {
  const loadOptions = normalizeLoadOptions(baseConfig, { users: 2, iterations: 3 });
  const result = await runLoadSchedule({
    loadOptions,
    iterationFn: async ({ virtualUserId, iteration }) => ({
      items: [{ virtualUserId, iteration, method: 'GET', path: '/api/test', classification: 'passed', durationMs: 10, statusCode: 200 }]
    })
  });
  assert.equal(result.virtualUsers.length, 2);
  assert.equal(result.items.length, 6);
});

test('calculateMetrics returns percentiles and throughput', () => {
  const metrics = calculateMetrics([
    { classification: 'passed', durationMs: 10 },
    { classification: 'passed', durationMs: 20 },
    { classification: 'unexpected_500', durationMs: 30 }
  ], 0, 1000);
  assert.equal(metrics.totalRequests, 3);
  assert.equal(metrics.failed, 1);
  assert.equal(metrics.p95Ms, 30);
  assert.equal(metrics.throughputPerSecond, 3);
});

test('replacePlaceholders resolves per iteration values', () => {
  const resolved = replacePlaceholders({
    requestId: 'req-{{runId}}-{{virtualUserId}}-{{iteration}}',
    uid: '{{uuid}}'
  }, {
    runId: 'run1',
    virtualUserId: 'vu-001',
    iteration: 2
  });
  assert.equal(resolved.requestId, 'req-run1-vu-001-2');
  assert.match(resolved.uid, /^[0-9a-f-]{36}$/i);
});

test('replacePlaceholders resolves numeric range from global sequence', () => {
  const first = replacePlaceholders({ idAlmacen: '{{range:15576:16150}}' }, { sequence: 1 });
  const second = replacePlaceholders({ idAlmacen: '{{range:15576:16150}}' }, { sequence: 2 });
  const wrapped = replacePlaceholders({ idAlmacen: '{{range:15576:16150}}' }, { sequence: 576 });

  assert.equal(first.idAlmacen, 15576);
  assert.equal(second.idAlmacen, 15577);
  assert.equal(wrapped.idAlmacen, 15576);
});

test('replacePlaceholders preserves flow runtime placeholders', () => {
  const resolved = replacePlaceholders({
    RutaTemporalId: '{{rutaTemporalId}}',
    requestId: '{{requestId}}'
  }, {
    requestId: 'req-1'
  });
  assert.equal(resolved.RutaTemporalId, '{{rutaTemporalId}}');
  assert.equal(resolved.requestId, 'req-1');
});

test('buildLoadReport masks auth token and exposes metrics', () => {
  const report = buildLoadReport({
    config: baseConfig,
    auth: { loginStatus: 'passed', tokenPresent: true, tokenPreview: 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.payload.signature' },
    mode: 'flow:load',
    target: 'almacenamiento',
    loadOptions: normalizeLoadOptions(baseConfig, { users: 1, iterations: 1 }),
    schedule: {
      startedAtMs: 0,
      finishedAtMs: 1000,
      items: [{ method: 'GET', path: '/api/test', classification: 'passed', durationMs: 10, statusCode: 200 }],
      virtualUsers: [],
      errors: []
    },
    startedAt: '2026-05-31T00:00:00.000Z',
    finishedAt: '2026-05-31T00:00:01.000Z'
  });
  assert.equal(report.summary.totalRequests, 1);
  assert.notEqual(report.auth.tokenPreview, 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.payload.signature');
});
