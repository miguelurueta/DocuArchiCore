const fs = require('node:fs');
const path = require('node:path');
const { ensureDir, repoRelative, timestamp } = require('./utils');
const { mask, maskToken } = require('./masking');
const { calculateMetrics, groupByEndpoint } = require('./loadMetrics');

function slug(value) {
  return String(value || '')
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-+|-+$/g, '')
    .slice(0, 60);
}

function buildLoadReport({ config, auth, mode, target, plan, loadOptions, schedule, startedAt, finishedAt, dryRun = false, guard = null, inputCopy = null }) {
  const runId = `api-e2e-load-${timestamp()}`;
  const items = schedule?.items || [];
  const metrics = calculateMetrics(items, schedule?.startedAtMs || Date.now(), schedule?.finishedAtMs || Date.now());
  const failed = metrics.failed > 0 || (guard && !guard.ok);
  const safeAuth = {
    ...auth,
    tokenPreview: auth?.tokenPreview ? maskToken(auth.tokenPreview) : auth?.tokenPreview
  };
  return mask({
    runId,
    environment: config.environment || 'local',
    baseUrl: config.baseUrl,
    target,
    mode,
    dryRun,
    startedAt,
    finishedAt,
    durationMs: metrics.durationMs,
    status: guard && !guard.ok ? 'load_guard_blocked' : (failed ? 'failed' : 'passed'),
    auth: safeAuth,
    load: {
      users: loadOptions.users,
      iterations: loadOptions.iterations,
      durationSeconds: loadOptions.durationSeconds,
      rampUpSeconds: loadOptions.rampUpSeconds,
      requestDelayMs: loadOptions.requestDelayMs,
      timeoutMs: loadOptions.timeoutMs,
      authPerUser: loadOptions.authPerUser,
      authProfiles: loadOptions.authPerUser ? loadOptions.authProfiles : [],
      allowMutations: loadOptions.allowMutations,
      allowDestructiveMethods: loadOptions.allowDestructiveMethods,
      force: loadOptions.force
    },
    securityWarnings: [
      ...(loadOptions.allowMutations ? ['mutations_enabled'] : []),
      ...(loadOptions.allowDestructiveMethods ? ['destructive_methods_enabled'] : []),
      ...(loadOptions.force ? ['load_limits_forced'] : [])
    ],
    summary: metrics,
    metrics,
    endpoints: groupByEndpoint(items),
    virtualUsers: schedule?.virtualUsers || [],
    errors: schedule?.errors || guard?.failures || [],
    plan: plan ? {
      flow: plan.flow,
      mode: plan.mode,
      filters: plan.filters,
      steps: (plan.steps || []).map((step) => ({
        name: step.name,
        method: step.method,
        path: step.path,
        operationId: step.operationId,
        mutating: step.mutating,
        destructive: step.destructive
      })),
      missingInputs: plan.missingInputs || []
    } : null,
    inputCopy
  });
}

function renderLoadHtml(report) {
  const endpointRows = (report.endpoints || []).map((item) => `
    <tr class="${item.classification}">
      <td>${escapeHtml(item.method)}</td>
      <td>${escapeHtml(item.path)}</td>
      <td>${escapeHtml(item.classification)}</td>
      <td>${escapeHtml(item.total)}</td>
      <td>${escapeHtml(item.passed)}</td>
      <td>${escapeHtml(item.failed)}</td>
      <td>${escapeHtml(JSON.stringify(item.statusCodes || {}))}</td>
      <td>${escapeHtml(Math.round(item.metrics?.p95Ms || 0))}</td>
    </tr>
  `).join('');
  const vuRows = (report.virtualUsers || []).map((item) => `
    <tr class="${item.status}">
      <td>${escapeHtml(item.virtualUserId)}</td>
      <td>${escapeHtml(item.status)}</td>
      <td>${escapeHtml(item.iterations?.length || 0)}</td>
      <td>${escapeHtml(item.durationMs || 0)}</td>
    </tr>
  `).join('');

  return `<!doctype html>
<html lang="es">
<head>
  <meta charset="utf-8">
  <title>${escapeHtml(report.runId)}</title>
  <style>
    body { font-family: Arial, sans-serif; margin: 24px; color: #222; }
    table { border-collapse: collapse; width: 100%; margin-bottom: 24px; }
    th, td { border: 1px solid #ddd; padding: 8px; font-size: 13px; }
    th { background: #f2f2f2; text-align: left; }
    .failed, .unexpected_500, .auth_failed, .timeout, .network_error { background: #ffe1e1; }
    .warning, .business_or_validation, .load_guard_blocked { background: #fff4cc; }
    .passed { background: #e7f8ed; }
    code { background: #f6f6f6; padding: 2px 4px; }
  </style>
</head>
<body>
  <h1>DocuArchi E2E Load</h1>
  <p><strong>Run:</strong> <code>${escapeHtml(report.runId)}</code></p>
  <p><strong>Mode:</strong> ${escapeHtml(report.mode)} | <strong>Status:</strong> ${escapeHtml(report.status)}</p>
  <p><strong>Target:</strong> ${escapeHtml(report.target || '')} | <strong>Base URL:</strong> ${escapeHtml(report.baseUrl)}</p>
  <h2>Configuracion</h2>
  <pre>${escapeHtml(JSON.stringify(report.load, null, 2))}</pre>
  <h2>Resumen</h2>
  <pre>${escapeHtml(JSON.stringify(report.summary, null, 2))}</pre>
  <h2>Advertencias de seguridad</h2>
  <pre>${escapeHtml(JSON.stringify(report.securityWarnings || [], null, 2))}</pre>
  <h2>Endpoints</h2>
  <table><thead><tr><th>Method</th><th>Path</th><th>Classification</th><th>Total</th><th>Passed</th><th>Failed</th><th>Status codes</th><th>p95 ms</th></tr></thead><tbody>${endpointRows}</tbody></table>
  <h2>Usuarios virtuales</h2>
  <table><thead><tr><th>VU</th><th>Status</th><th>Iterations</th><th>Duration ms</th></tr></thead><tbody>${vuRows}</tbody></table>
  <h2>Errores</h2>
  <pre>${escapeHtml(JSON.stringify(report.errors || [], null, 2))}</pre>
  <h2>Plan</h2>
  <pre>${escapeHtml(JSON.stringify(report.plan || {}, null, 2))}</pre>
</body>
</html>`;
}

function writeLoadReports(report) {
  const label = slug(report.target || report.mode || 'load');
  const reportsDir = repoRelative('reports', label ? `${report.runId}-${label}` : report.runId);
  ensureDir(reportsDir);
  const jsonPath = path.join(reportsDir, `${report.runId}.summary.json`);
  const htmlPath = path.join(reportsDir, `${report.runId}.report.html`);
  const metricsPath = path.join(reportsDir, `${report.runId}.metrics.json`);
  const errorsPath = path.join(reportsDir, `${report.runId}.errors.json`);
  fs.writeFileSync(jsonPath, JSON.stringify(report, null, 2), 'utf8');
  fs.writeFileSync(htmlPath, renderLoadHtml(report), 'utf8');
  fs.writeFileSync(metricsPath, JSON.stringify(report.metrics || {}, null, 2), 'utf8');
  fs.writeFileSync(errorsPath, JSON.stringify(report.errors || [], null, 2), 'utf8');
  return { reportsDir, jsonPath, htmlPath, metricsPath, errorsPath };
}

function escapeHtml(value) {
  return String(value ?? '')
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;');
}

module.exports = {
  buildLoadReport,
  renderLoadHtml,
  writeLoadReports
};
