// Read-only CI enrichment; no dependency on workflow decisions or mutable state.
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const { execFileSync } = require('node:child_process');

const repos = new Set(['DocuArchiCore', 'DocuArchi.Api', 'MiApp.DTOs', 'MiApp.Models', 'MiApp.Repository', 'MiApp.Services', 'DocuArchiCore.Web', 'DocuArchiCore.Abstractions']);
const failures = new Set(['failure', 'timed_out', 'action_required', 'startup_failure']);
const conclusions = new Set(['success', 'failure', 'timed_out', 'action_required', 'startup_failure', 'cancelled', 'skipped', 'neutral', 'stale']);
const iso = value => Number.isFinite(Date.parse(value)) ? new Date(value).toISOString() : null;
const hash = value => crypto.createHash('sha256').update(String(value)).digest('hex').slice(0, 16);
const safeConclusion = value => conclusions.has(value) ? value : null;
function interval(start, end) { return iso(start) && iso(end) && Date.parse(end) >= Date.parse(start) ? [Date.parse(start), Date.parse(end)] : null; }
function union(intervals) {
  let total = 0, end = -Infinity;
  for (const [a, b] of intervals.filter(Boolean).sort((a, b) => a[0] - b[0])) { total += Math.max(0, b - Math.max(a, end)); end = Math.max(end, b); }
  return total;
}
function overlap(a, b) { const start = Math.max(a[0], b[0]), end = Math.min(a[1], b[1]); return end >= start ? [start, end] : null; }
function safePath(root, target) {
  const relative = path.relative(root, target);
  if (!relative || relative.startsWith('..') || path.isAbsolute(relative)) throw Error('OPSXJ_REPORT_PATH_INVALID');
  let cursor = target;
  while (cursor !== root) { if (fs.existsSync(cursor) && fs.lstatSync(cursor).isSymbolicLink()) throw Error('OPSXJ_REPORT_PATH_INVALID'); cursor = path.dirname(cursor); }
}
function readReports(root, issue) {
  if (!/^[A-Z]+-\d+$/.test(issue)) throw Error('OPSXJ_REPORT_ISSUE_INVALID');
  const directory = path.join(root, '.tmp/opsxj-publish-measurements', issue);
  safePath(root, directory);
  const reports = [], errors = [];
  let bytes = 0;
  for (const entry of fs.readdirSync(directory, { withFileTypes: true }).sort((a, b) => a.name.localeCompare(b.name))) {
    if (!entry.isDirectory() || entry.name.startsWith('summary-')) continue;
    const file = path.join(directory, entry.name, 'report.json');
    try {
      safePath(root, file);
      const size = fs.statSync(file).size;
      if (size > 4 * 1024 * 1024) throw Error();
      bytes += size;
      if (bytes > 32 * 1024 * 1024) { errors.push('input_bytes_limit'); break; }
      const report = JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, ''));
      if (report.issueKey !== issue || !interval(report.startedAtUtc, report.endedAtUtc) || !Array.isArray(report.events)) throw Error();
      reports.push(report);
    } catch { errors.push('session_unreadable'); }
    if (reports.length >= 1000) { errors.push('session_limit'); break; }
  }
  return { directory, reports, errors };
}
function classify(step) {
  if (/restore|nuget|dependenc|package/i.test(step)) return 'dependencies';
  if (/build|compil/i.test(step)) return 'build';
  if (/test/i.test(step)) return 'tests';
  if (/validat|gate|manifest|immutable/i.test(step)) return 'validation';
  if (/checkout|setup|install/i.test(step)) return 'setup';
  return 'unknown';
}
function createApi(root, maxSeconds = 45, maxRequests = 100) {
  let requests = 0;
  const deadline = Date.now() + maxSeconds * 1000;
  const api = endpoint => {
    if (requests >= maxRequests || Date.now() >= deadline) throw Error('collection_limit');
    requests++;
    const raw = execFileSync('gh', ['api', '--method', 'GET', endpoint], { cwd: root, encoding: 'utf8', timeout: Math.max(1, Math.min(10000, deadline - Date.now())), maxBuffer: 8 * 1024 * 1024, windowsHide: true, stdio: ['ignore', 'pipe', 'pipe'] });
    return JSON.parse(raw);
  };
  api.limits = { maxSeconds, maxRequests };
  api.requestCount = () => requests;
  api.budgetExhausted = () => requests >= maxRequests || Date.now() >= deadline;
  return api;
}
function consolidate(reports, { issue, collectCi = false, api, errors = [] } = {}) {
  const sessions = reports.map(r => interval(r.startedAtUtc, Number.isFinite(r.elapsedMs) && r.elapsedMs >= 0 ? new Date(Math.min(Date.parse(r.endedAtUtc), Date.parse(r.startedAtUtc) + r.elapsedMs)).toISOString() : r.endedAtUtc)).filter(Boolean);
  if (!sessions.length) throw Error('OPSXJ_REPORT_NO_SESSIONS');
  const window = [Math.min(...sessions.map(x => x[0])), Math.max(...reports.map(r => Date.parse(r.endedAtUtc)))];
  const runRefs = new Map(), prRefs = new Map(), decisions = [], invocationErrors = [];
  const coverage = { collection: collectCi ? 'requested' : 'not_requested', errors: [...errors], remoteRequests: 0, sourceCaptureErrors: 0, sourceDroppedEvents: 0, sourceTruncatedChecks: 0 };
  for (const r of reports) {
    coverage.sourceCaptureErrors += Number(r.coverage?.captureErrors) || 0;
    coverage.sourceDroppedEvents += Number(r.coverage?.droppedEvents) || 0;
    coverage.sourceTruncatedChecks += Number(r.coverage?.truncatedChecks) || 0;
    if (r.invocationOutcome === 'threw') invocationErrors.push({ atUtc: iso(r.startedAtUtc), code: /^OPSXJ_[A-Z0-9_]{1,96}$/.test(r.workflowErrorCode) ? r.workflowErrorCode : null });
    for (const e of r.events) {
      if (!repos.has(e.repository)) continue;
      if (e.kind === 'decision' && ['ci_failed', 'ci_pending', 'ci_missing', 'ci_rerun', 'blocked', 'waiting_dependencies', 'merged'].includes(e.action)) decisions.push({ repository: e.repository, action: e.action, atUtc: new Date(Date.parse(r.startedAtUtc) + (Number(e.elapsedMs) || 0)).toISOString() });
      if (e.kind !== 'remote_snapshot') continue;
      if (/^[0-9]{1,10}$/.test(String(e.prNumber))) prRefs.set(`${e.repository}/${e.prNumber}`, { repository: e.repository, number: e.prNumber });
      for (const c of e.checks || []) if (/^\d{1,20}$/.test(String(c.runId))) runRefs.set(`${e.repository}/${c.runId}`, { repository: e.repository, runId: String(c.runId) });
    }
  }
  if (coverage.sourceCaptureErrors || coverage.sourceDroppedEvents || coverage.sourceTruncatedChecks) coverage.errors.push('source_capture_incomplete');
  function get(endpoint) { coverage.remoteRequests++; return api(endpoint); }
  // Owner comes from the configured origin, never from untrusted report URLs.
  const attempts = [], collectionErrors = coverage.errors;
  if (collectCi) {
    const collectionStarted = Date.now();
    coverage.collectionLimits = api.limits || null;
    // api.owner is resolved by the CLI or provided explicitly by the test seam.
    const owner = api.owner;
    if (!/^[A-Za-z0-9_.-]+$/.test(owner || '')) throw Error('OPSXJ_REPORT_OWNER_INVALID');
    function pages(endpoint, field) {
      const result = [];
      for (let page = 1; page <= 10; page++) {
        const data = get(`${endpoint}${endpoint.includes('?') ? '&' : '?'}per_page=100&page=${page}`);
        const items = field ? data[field] : data;
        if (!Array.isArray(items)) throw Error('invalid_response');
        result.push(...items);
        if (items.length < 100) return result;
      }
      collectionErrors.push('pagination_limit'); return result;
    }
    // Discover runs for every PR commit, including failures superseded before a snapshot.
    for (const pr of prRefs.values()) {
      try {
        for (const commit of pages(`repos/${owner}/${pr.repository}/pulls/${pr.number}/commits`)) {
          if (!/^[a-f0-9]{40}$/i.test(commit.sha)) continue;
          for (const run of pages(`repos/${owner}/${pr.repository}/actions/runs?head_sha=${commit.sha}`, 'workflow_runs')) {
            if (/^\d{1,20}$/.test(String(run.id))) runRefs.set(`${pr.repository}/${run.id}`, { repository: pr.repository, runId: String(run.id) });
          }
        }
      } catch { collectionErrors.push('pr_history_unavailable'); }
    }
    for (const ref of runRefs.values()) {
      const base = `repos/${owner}/${ref.repository}/actions/runs/${ref.runId}`;
      try {
        const run = get(base);
        const count = Number(run.run_attempt);
        if (!Number.isInteger(count) || count < 1) throw Error();
        if (count > 20) collectionErrors.push('attempt_limit');
        for (let n = 1; n <= Math.min(count, 20); n++) {
          try {
            const detail = n === count ? run : get(`${base}/attempts/${n}`);
            const record = { ...ref, attempt: n, headSha: /^[a-f0-9]{40}$/i.test(detail.head_sha) ? detail.head_sha : null, conclusion: safeConclusion(detail.conclusion), createdAtUtc: n === 1 ? iso(detail.created_at) : null, startedAtUtc: iso(detail.run_started_at), endedAtUtc: detail.status === 'completed' ? iso(detail.updated_at) : null, jobsComplete: false, jobs: [] };
            attempts.push(record);
            for (const job of pages(`${base}/attempts/${n}/jobs`, 'jobs')) {
              const failedSteps = (job.steps || []).filter(s => failures.has(s.conclusion)).map(s => ({ number: Number.isInteger(s.number) ? s.number : null, category: classify(String(s.name || '')), conclusion: safeConclusion(s.conclusion) }));
              record.jobs.push({ jobId: /^\d{1,20}$/.test(String(job.id)) ? String(job.id) : null, nameFingerprint: hash(job.name), conclusion: safeConclusion(job.conclusion), createdAtUtc: iso(job.created_at), startedAtUtc: iso(job.started_at), endedAtUtc: job.status === 'completed' ? iso(job.completed_at) : null, failedSteps });
            }
            record.jobsComplete = true;
          } catch { collectionErrors.push('attempt_details_unavailable'); }
        }
      } catch { collectionErrors.push('run_unavailable'); }
    }
    if (api.budgetExhausted?.()) collectionErrors.push('collection_budget_exhausted');
    if (api.requestCount) coverage.remoteRequests = api.requestCount();
    coverage.collectionElapsedMs = Date.now() - collectionStarted;
    coverage.collection = collectionErrors.length ? 'partial' : 'complete_for_discovered_runs';
  }
  const queue = [], execution = [];
  for (const a of attempts) {
    const span = interval(a.startedAtUtc || a.createdAtUtc, a.endedAtUtc);
    a.inObservedWindow = span ? Boolean(overlap(span, window)) : null;
  }
  for (const a of attempts) for (const j of a.jobs) {
    const q = interval(j.createdAtUtc, j.startedAtUtc), e = interval(j.startedAtUtc, j.endedAtUtc);
    j.queueMs = q ? q[1] - q[0] : null; j.executionMs = e ? e[1] - e[0] : null;
    if (q) queue.push(q); if (e) execution.push(e);
  }
  const observedCi = [...queue, ...execution].map(i => overlap(i, window)).filter(Boolean);
  const active = sessions.map(i => overlap(i, window)).filter(Boolean);
  const ciOutsidePublishMs = union([...observedCi, ...active]) - union(active);
  const recovery = [];
  for (const ref of runRefs.values()) {
    const list = attempts.filter(a => a.repository === ref.repository && a.runId === ref.runId).sort((a, b) => a.attempt - b.attempt);
    for (const a of list.filter(a => failures.has(a.conclusion))) {
      const success = list.find(b => b.attempt > a.attempt && b.conclusion === 'success');
      const gap = success && interval(a.endedAtUtc, success.endedAtUtc);
      recovery.push({ ...ref, failedAttempt: a.attempt, recoveredAttempt: success?.attempt || null, recoveryMs: gap ? gap[1] - gap[0] : null });
    }
  }
  return { schemaVersion: 1, issueKey: issue, startedAtUtc: new Date(window[0]).toISOString(), endedAtUtc: new Date(window[1]).toISOString(), sessionCount: reports.length, wallMs: window[1] - window[0], publishActiveMs: union(active), ciObservedOutsidePublishMs: queue.length || execution.length ? ciOutsidePublishMs : null, unclassifiedMs: window[1] - window[0] - union(active) - ciOutsidePublishMs, ciQueueUnionMs: queue.length ? union(queue.map(i => overlap(i, window))) : null, ciExecutionUnionMs: execution.length ? union(execution.map(i => overlap(i, window))) : null, failedAttemptCount: attempts.filter(a => a.inObservedWindow && failures.has(a.conclusion)).length, rerunAttemptCount: attempts.filter(a => a.inObservedWindow && a.attempt > 1).length, invocationErrors, decisions, attempts, recovery, coverage, limitations: ['Window covers available publish sessions, not the entire ticket lifecycle.', 'Queue and execution unions may overlap; do not sum.', 'Unclassified time is not attributed to CI or human work.', 'Failure and rerun counts include only attempts intersecting the observed window; missing history or timestamps is not evidence of zero failures.', 'Recovery measures subsequent success of the same run; fixes in other runs remain uncorrelated.', 'Step categories identify the failure location, not a proven root cause. Raw names, logs and annotations are not stored.', 'Historical jobs or PR commits may be unavailable; collection completeness is limited to discovered runs.'] };
}
function markdown(r) {
  const seconds = ms => ms === null ? 'unknown' : `${(ms / 1000).toFixed(2)} s`;
  return ['# Consolidated publish / CI report', '', `Issue: ${r.issueKey}; sessions: ${r.sessionCount}; CI collection: ${r.coverage.collection}.`, '', '| Metric | Value |', '|---|---|', ...Object.entries({ 'Observed window': r.wallMs, 'Publish active (union)': r.publishActiveMs, 'CI outside publish (union)': r.ciObservedOutsidePublishMs, 'Unclassified time': r.unclassifiedMs, 'CI queue (union)': r.ciQueueUnionMs, 'CI execution (union)': r.ciExecutionUnionMs }).map(([k, v]) => `| ${k} | ${seconds(v)} |`), '', `Observed failed attempts in window: ${r.failedAttemptCount}; rerun attempts in window: ${r.rerunAttemptCount}; invocation errors: ${r.invocationErrors.length}; collection errors: ${r.coverage.errors.length}.`, '', '| Repository | Run | Attempt | Conclusion | In window | Failed job / step / category |', '|---|---|---|---|---|---|', ...r.attempts.map(a => `| ${a.repository} | ${a.runId} | ${a.attempt} | ${a.conclusion || 'unknown'} | ${a.inObservedWindow === null ? 'unknown' : a.inObservedWindow} | ${a.jobs.flatMap(j => j.failedSteps.map(s => `${j.jobId}/${s.number}/${s.category}`)).join(', ')} |`), '', ...r.limitations.map(l => `- ${l}`), ''].join('\n');
}
function main(args) {
  const value = name => args[args.indexOf(name) + 1];
  if (!args.includes('--repo-root') || !args.includes('--issue')) throw Error('OPSXJ_REPORT_ARGUMENTS_INVALID');
  const root = fs.realpathSync(value('--repo-root')), issue = value('--issue').toUpperCase();
  const { directory, reports, errors } = readReports(root, issue);
  const relative = path.relative(root, path.join(directory, 'summary.json')).replaceAll('\\', '/');
  execFileSync('git', ['check-ignore', '--quiet', '--', relative], { cwd: root, windowsHide: true, stdio: 'pipe' });
  if (execFileSync('git', ['ls-files', '--', '.tmp/opsxj-publish-measurements/'], { cwd: root, windowsHide: true, encoding: 'utf8' }).trim()) throw Error('OPSXJ_REPORT_OUTPUT_TRACKED');
  const maxSeconds = args.includes('--max-seconds') ? Number(value('--max-seconds')) : 45;
  const maxRequests = args.includes('--max-requests') ? Number(value('--max-requests')) : 100;
  if (!Number.isInteger(maxSeconds) || maxSeconds < 1 || maxSeconds > 300 || !Number.isInteger(maxRequests) || maxRequests < 1 || maxRequests > 500) throw Error('OPSXJ_REPORT_LIMIT_INVALID');
  const collectCi = args.includes('--collect-ci'), api = createApi(root, maxSeconds, maxRequests);
  if (collectCi) {
    const origin = execFileSync('git', ['remote', 'get-url', 'origin'], { cwd: root, windowsHide: true, encoding: 'utf8' }).trim();
    const match = /^(?:https:\/\/github\.com\/|git@github\.com:)([A-Za-z0-9_.-]+)\/[A-Za-z0-9_.-]+?(?:\.git)?$/.exec(origin);
    if (!match) throw Error('OPSXJ_REPORT_ORIGIN_INVALID');
    api.owner = match[1];
  }
  const report = consolidate(reports, { issue, collectCi, api, errors });
  // Unique output avoids overwriting parallel collectors and preserves evidence.
  const output = path.join(directory, `summary-${Date.now()}-${crypto.randomUUID()}`);
  safePath(root, output);
  for (const name of ['summary.json', 'summary.md']) execFileSync('git', ['check-ignore', '--quiet', '--', path.relative(root, path.join(output, name)).replaceAll('\\', '/')], { cwd: root, windowsHide: true, stdio: 'pipe' });
  fs.mkdirSync(output);
  for (const [name, text] of [['summary.json', JSON.stringify(report, null, 2)], ['summary.md', markdown(report)]]) fs.writeFileSync(path.join(output, name), text + '\n', { flag: 'wx' });
  return path.relative(root, output).replaceAll('\\', '/');
}
module.exports = { consolidate, union, markdown, readReports, main };
if (require.main === module) { try { console.log(main(process.argv.slice(2))); } catch { console.error('OPSXJ_REPORT_UNAVAILABLE: consolidated report could not be generated.'); process.exitCode = 1; } }
