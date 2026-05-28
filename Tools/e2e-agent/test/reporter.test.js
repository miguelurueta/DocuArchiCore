const assert = require('node:assert/strict');
const test = require('node:test');
const { buildReport } = require('../src/reporter');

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
