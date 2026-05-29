const assert = require('node:assert/strict');
const test = require('node:test');
const { buildReport, buildFlowReport } = require('../src/reporter');

test('buildReport masks arbitrary tokenPreview and provides summary', () => {
  const report = buildReport({
    config: { environment: 'test', baseUrl: 'http://localhost' },
    auth: { loginStatus: 'passed', tokenPresent: true, tokenPreview: 'plain-token-value' },
    endpoints: [],
    startedAt: '2026-05-28T00:00:00Z',
    finishedAt: '2026-05-28T00:00:01Z',
    status: 'passed'
  });

  assert.equal(report.auth.tokenPreview, 'plain-to...masked');
  assert.equal(report.summary.endpointsDiscovered, 0);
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
    status: 'passed'
  });

  assert.equal(report.flow, 'auto');
  assert.equal(report.summary.plannedSteps, 1);
  assert.deepEqual(report.businessRuleValidations, []);
});
