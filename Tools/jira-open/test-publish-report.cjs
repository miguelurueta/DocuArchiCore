const { test } = require('node:test');
const assert = require('node:assert/strict');
const { consolidate, union, markdown, readReports } = require('./publish-report.cjs');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const at = seconds => new Date(Date.UTC(2026, 0, 1) + seconds * 1000).toISOString();
const session = (start, end, events = []) => ({ issueKey: 'SCRUM-999', startedAtUtc: at(start), endedAtUtc: at(end), events });
const snapshot = { kind: 'remote_snapshot', repository: 'MiApp.Services', prNumber: 42, checks: [{ runId: '700' }, { runId: '700' }] };
function apiFixture({ fail = false, missingTime = false, pagination = false } = {}) {
  const calls = [];
  const api = endpoint => {
    calls.push(endpoint);
    if (fail) throw Error('PASSWORD-SENTINEL');
    if (endpoint.includes('/pulls/')) return [];
    if (endpoint.includes('/jobs')) {
      if (endpoint.endsWith('page=2')) return { jobs: [] };
      const failed = endpoint.includes('/attempts/1/');
      const job = { id: failed ? 800 : 801, name: 'PASSWORD-SENTINEL', status: 'completed', conclusion: failed ? 'failure' : 'success', created_at: missingTime ? null : at(failed ? 10 : 45), started_at: at(failed ? 20 : 50), completed_at: at(failed ? 30 : 70), steps: failed ? [{ number: 3, name: 'Run tests PASSWORD-SENTINEL', conclusion: 'failure' }] : [] };
      return { jobs: pagination ? Array.from({ length: 100 }, (_, i) => ({ ...job, id: job.id + i })) : [job] };
    }
    const failed = endpoint.endsWith('/attempts/1');
    return { run_attempt: 2, head_sha: 'a'.repeat(40), status: 'completed', conclusion: failed ? 'failure' : 'success', created_at: at(10), run_started_at: at(failed ? 10 : 45), updated_at: at(failed ? 30 : 70) };
  };
  api.owner = 'example'; api.calls = calls; return api;
}
test('union avoids double counting concurrent jobs and invocations', () => {
  assert.equal(union([[0, 10], [5, 20], [30, 40]]), 30);
  const r = consolidate([session(0, 10), session(5, 20), session(90, 100)], { issue: 'SCRUM-999' });
  assert.equal(r.wallMs, 100000); assert.equal(r.publishActiveMs, 30000); assert.equal(r.unclassifiedMs, 70000);
  assert.equal(r.ciObservedOutsidePublishMs, null);
});
test('CI attempts deduplicated, queues measured, failures and recovery linked', () => {
  const api = apiFixture();
  const r = consolidate([session(0, 5, [snapshot]), session(95, 100, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api });
  assert.equal(api.calls.filter(c => /runs\/700$/.test(c)).length, 1);
  assert.equal(r.failedAttemptCount, 1); assert.equal(r.rerunAttemptCount, 1);
  assert.equal(r.ciQueueUnionMs, 15000); assert.equal(r.ciExecutionUnionMs, 30000);
  assert.equal(r.ciObservedOutsidePublishMs, 45000); assert.equal(r.unclassifiedMs, 45000);
  assert.equal(r.recovery[0].recoveryMs, 40000);
  assert.equal(r.attempts[0].jobs[0].failedSteps[0].category, 'tests');
  assert.ok(!JSON.stringify(r).includes('PASSWORD-SENTINEL'));
  assert.ok(!markdown(r).includes('PASSWORD-SENTINEL'));
});
test('missing queue timestamp stays unknown', () => {
  const r = consolidate([session(0, 100, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api: apiFixture({ missingTime: true }) });
  assert.equal(r.ciQueueUnionMs, null); assert.equal(r.attempts[0].jobs[0].queueMs, null);
});
test('remote errors are partial and sanitized, never workflow failures', () => {
  const r = consolidate([session(0, 100, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api: apiFixture({ fail: true }) });
  assert.equal(r.coverage.collection, 'partial'); assert.ok(r.coverage.errors.includes('run_unavailable'));
  assert.ok(!JSON.stringify(r).includes('PASSWORD-SENTINEL')); assert.equal(r.ciQueueUnionMs, null);
});
test('observed gate failures and rerun decisions are not counted as distinct CI attempts', () => {
  const r = consolidate([session(0, 10, [{ kind: 'decision', repository: 'MiApp.Services', action: 'ci_failed' }]), session(90, 100, [{ kind: 'decision', repository: 'MiApp.Services', action: 'ci_failed' }])], { issue: 'SCRUM-999' });
  assert.equal(r.failedAttemptCount, 0); assert.equal(r.decisions.length, 2);
});
test('jobs pagination and concurrent intervals retain correct totals', () => {
  const api = apiFixture({ pagination: true });
  const r = consolidate([session(0, 100, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api });
  assert.ok(api.calls.some(c => c.endsWith('page=2'))); assert.equal(r.attempts[0].jobs.length, 100);
  assert.equal(r.ciExecutionUnionMs, 30000);
});
test('PR commits discover runs superseded between observations', () => {
  const original = apiFixture();
  const api = endpoint => endpoint.includes('/pulls/') ? [{ sha: 'b'.repeat(40) }] : endpoint.includes('?head_sha=') ? { workflow_runs: [{ id: 701 }] } : original(endpoint);
  api.owner = 'example';
  const r = consolidate([session(0, 100, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api });
  assert.equal(r.attempts.length, 4); assert.equal(r.failedAttemptCount, 2);
});
test('durations are clipped to observation window', () => {
  const r = consolidate([session(25, 35, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api: apiFixture() });
  assert.equal(r.ciExecutionUnionMs, 5000); assert.equal(r.unclassifiedMs, 0);
});
test('historic attempts outside window are retained but not counted as current failures', () => {
  const r = consolidate([session(90, 100, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api: apiFixture() });
  assert.equal(r.failedAttemptCount, 0); assert.equal(r.rerunAttemptCount, 0);
  assert.equal(r.attempts.length, 2); assert.equal(r.attempts[0].inObservedWindow, false);
});
test('attempt cap declares partial history', () => {
  const original = apiFixture();
  const api = endpoint => /runs\/700$/.test(endpoint) ? { ...original(endpoint), run_attempt: 25 } : original(endpoint);
  api.owner = 'example';
  const r = consolidate([session(0, 100, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api });
  assert.equal(r.attempts.length, 20); assert.equal(r.coverage.collection, 'partial');
  assert.ok(r.coverage.errors.includes('attempt_limit'));
});
test('incomplete jobs do not imply measured zero CI time', () => {
  const original = apiFixture();
  const api = endpoint => { if (endpoint.includes('/jobs')) throw Error('PASSWORD-SENTINEL'); return original(endpoint); };
  api.owner = 'example';
  const r = consolidate([session(0, 100, [snapshot])], { issue: 'SCRUM-999', collectCi: true, api });
  assert.equal(r.ciObservedOutsidePublishMs, null); assert.equal(r.attempts[0].jobsComplete, false);
  assert.equal(r.coverage.collection, 'partial');
});
test('source truncation, invocation errors and unsafe codes remain explicit', () => {
  const s = session(0, 100); s.coverage = { droppedEvents: 2 }; s.invocationOutcome = 'threw'; s.workflowErrorCode = 'PASSWORD-SENTINEL';
  const r = consolidate([s], { issue: 'SCRUM-999' });
  assert.equal(r.coverage.sourceDroppedEvents, 2); assert.equal(r.invocationErrors[0].code, null);
});
test('reader excludes summaries and rejects redirected session files', () => {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'opsxj-summary-'));
  try {
    const base = path.join(root, '.tmp/opsxj-publish-measurements/SCRUM-999');
    fs.mkdirSync(path.join(base, 'session'), { recursive: true });
    fs.writeFileSync(path.join(base, 'session/report.json'), JSON.stringify(session(0, 10)));
    fs.mkdirSync(path.join(base, 'summary-1')); fs.writeFileSync(path.join(base, 'summary-1/summary.json'), '{}');
    fs.mkdirSync(path.join(base, 'corrupt')); fs.writeFileSync(path.join(base, 'corrupt/report.json'), '{}');
    const { reports, errors } = readReports(root, 'SCRUM-999');
    assert.equal(reports.length, 1); assert.deepEqual(errors, ['session_unreadable']);
    assert.throws(() => readReports(root, '../unsafe'));
  } finally { fs.rmSync(root, { recursive: true, force: true }); }
});
