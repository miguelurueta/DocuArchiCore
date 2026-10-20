const assert = require('node:assert/strict');
const test = require('node:test');
const { evaluateCoverage } = require('../src/scrum421Coverage');
const catalog = require('../scenarios/scrum-421-coverage.json');

test('An empty report cannot claim E2E coverage', () => {
  const result = evaluateCoverage();
  assert.equal(result.status, 'incomplete');
  assert.equal(result.passed, 0);
  assert.equal(result.pending, catalog.cases.length);
});

test('Skipped, mocked or observation-free results never satisfy a real case', () => {
  for (const row of [
    { status: 'skipped' },
    { status: 'passed', executionKind: 'unit' },
    { status: 'passed', executionKind: 'real-e2e', transport: 'http-kestrel', database: 'mysql-real' }
  ]) {
    const result = evaluateCoverage({ cases: [{ id: catalog.cases[0].id, ...row }] });
    assert.equal(result.passed, 0);
    assert.equal(result.status, 'incomplete');
  }
});

test('Duplicates and unknown IDs are detected instead of inflating coverage', () => {
  const row = { id: catalog.cases[0].id, status: 'passed' };
  const result = evaluateCoverage({ cases: [row, row, { id: 'invented' }] });
  assert.equal(result.cases[0].reason, 'duplicate-result');
  assert.equal(result.findings[0].reason, 'unknown-case');
  assert.equal(result.passed, 0);
});

test('An incomplete documentary requirement family cannot count as a passed case', () => {
  const row={id:'regression/document-requirements',status:'passed',executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
    expected:{},observed:{},persistenceBefore:{},persistenceAfter:{},assertions:[{name:'fixture assertion',passed:true}],
    evidencePath:'test-only.json',executedAtUtc:'2026-10-19T00:00:00Z',variants:[{variant:'Estado_soicita_autorizacion',status:'passed'}]};
  const result=evaluateCoverage({cases:[row]});
  assert.equal(result.cases.find(item=>item.id===row.id).reason,'missing-flag-variants');
  assert.equal(result.passed,0);
});

test('Cancellation needs a real lock observation that excludes its own query', () => {
  const row={id:'contract/cancellation',status:'passed',executionKind:'real-e2e',transport:'http-kestrel',database:'mysql-real',
    expected:{},observed:{serverLockWaitCount:2},persistenceBefore:{},persistenceAfter:{},assertions:[{name:'fixture assertion',passed:true}],
    evidencePath:'test-only.json',executedAtUtc:'2026-10-20T00:00:00Z'};
  assert.equal(evaluateCoverage({cases:[row]}).cases.find(item=>item.id===row.id).reason,'lock-observation-includes-observer');
  row.observed.observerConnectionExcluded=true;
  assert.equal(evaluateCoverage({cases:[row]}).cases.find(item=>item.id===row.id).status,'passed');
});
