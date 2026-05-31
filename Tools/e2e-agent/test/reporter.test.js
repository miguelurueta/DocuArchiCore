const assert = require('node:assert/strict');
const test = require('node:test');
const { buildReport, buildFlowReport, reportFolderName } = require('../src/reporter');

test('buildReport masks arbitrary tokenPreview and provides summary', () => {
  const report = buildReport({
    config: { environment: 'test', baseUrl: 'http://localhost' },
    auth: { loginStatus: 'passed', tokenPresent: true, tokenPreview: 'plain-token-value' },
    endpoints: [],
    startedAt: '2026-05-28T00:00:00Z',
    finishedAt: '2026-05-28T00:00:01Z',
    status: 'passed',
    runtime: {
      openApiCache: { status: 'hit' },
      rateLimit: { enabled: true, delayedRequests: 1 },
      circuitBreaker: { enabled: true, opened: false }
    }
  });

  assert.equal(report.auth.tokenPreview, 'plain-to...masked');
  assert.equal(report.summary.endpointsDiscovered, 0);
  assert.equal(report.runtime.openApiCache.status, 'hit');
});

test('buildFlowReport includes extended flow fields', () => {
  const report = buildFlowReport({
    config: { environment: 'local', baseUrl: 'http://localhost' },
    auth: { loginStatus: 'passed', tokenPresent: true, tokenPreview: 'plain-token-value' },
    plan: { flow: 'auto', mode: 'inferred', steps: [{ name: 'read', method: 'GET', path: '/api' }], missingInputs: [] },
    flowResult: { executedSteps: [], missingInputs: [], createdResources: [], failures: [], warnings: [], context: {} },
    businessRuleValidations: [],
    concurrency: null,
    startedAt: '2026-01-01T00:00:00Z',
    finishedAt: '2026-01-01T00:00:01Z',
    status: 'passed',
    runtime: {
      durations: { authMs: 10, plannerMs: 2 },
      circuitBreaker: { opened: false }
    }
  });

  assert.equal(report.flow, 'auto');
  assert.equal(report.summary.plannedSteps, 1);
  assert.deepEqual(report.businessRuleValidations, []);
  assert.equal(report.runtime.durations.authMs, 10);
});

test('reportFolderName includes target when available', () => {
  const report = buildFlowReport({
    config: { environment: 'local', baseUrl: 'http://localhost' },
    auth: { loginStatus: 'passed', tokenPresent: true, tokenPreview: 'plain-token-value' },
    plan: {
      flow: 'auto',
      mode: 'inferred',
      filters: { target: 'almacenamiento documental' },
      steps: [{ name: 'read', method: 'GET', path: '/api/gestor-documental/almacenamiento' }],
      missingInputs: []
    },
    flowResult: { executedSteps: [], missingInputs: [], createdResources: [], failures: [], warnings: [], context: {} },
    startedAt: '2026-01-01T00:00:00Z',
    finishedAt: '2026-01-01T00:00:01Z',
    status: 'passed'
  });

  assert.match(reportFolderName(report), /^api-e2e-auto-\d{8}T\d{6}Z-almacenamiento-documental$/);
});
