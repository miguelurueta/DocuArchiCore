const fs = require('node:fs');
const path = require('node:path');
const { ensureDir, repoRelative, timestamp } = require('./utils');
const { mask, maskToken } = require('./masking');

function buildReport({ config, auth, endpoints, startedAt, finishedAt, status }) {
  const safeAuth = {
    ...auth,
    tokenPreview: auth?.tokenPreview ? maskToken(auth.tokenPreview) : auth?.tokenPreview
  };
  const summary = endpoints.summary || {
    endpointsDiscovered: endpoints.length,
    executed: 0,
    passed: 0,
    warnings: 0,
    businessOrValidation: 0,
    authFailed: 0,
    unexpected500: 0,
    notExecutable: 0
  };
  const failures = endpoints.filter((endpoint) =>
    ['unexpected_500', 'auth_failed', 'swagger_error'].includes(endpoint.classification)
  );
  const warnings = endpoints.filter((endpoint) => endpoint.classification === 'warning');

  return mask({
    runId: `api-probe-${timestamp()}`,
    environment: config.environment || 'local',
    baseUrl: config.baseUrl,
    startedAt,
    finishedAt,
    status,
    summary,
    auth: safeAuth,
    endpoints,
    failures,
    warnings
  });
}

function buildFlowReport({
  config,
  auth,
  plan,
  flowResult,
  businessRuleValidations = [],
  concurrency = null,
  startedAt,
  finishedAt,
  status
}) {
  const safeAuth = {
    ...auth,
    tokenPreview: auth?.tokenPreview ? maskToken(auth.tokenPreview) : auth?.tokenPreview
  };
  const executedSteps = flowResult?.executedSteps || [];
  const plannedSteps = plan?.steps || [];
  const missingInputs = flowResult?.missingInputs || plan?.missingInputs || [];
  const failures = flowResult?.failures || [];
  const warnings = [...(plan?.warnings || []), ...(flowResult?.warnings || [])];
  return mask({
    runId: `api-e2e-${plan?.flow || 'auto'}-${timestamp()}`,
    flow: plan?.flow || 'auto',
    mode: plan?.mode || 'unknown',
    environment: config.environment || 'local',
    baseUrl: config.baseUrl,
    startedAt,
    finishedAt,
    status,
    summary: {
      plannedSteps: plannedSteps.length,
      executedSteps: executedSteps.length,
      missingInputs: missingInputs.length,
      failures: failures.length,
      warnings: warnings.length
    },
    auth: safeAuth,
    context: flowResult?.context || {},
    plannedSteps,
    executedSteps,
    missingInputs,
    createdResources: flowResult?.createdResources || [],
    businessRuleValidations,
    concurrency,
    failures,
    warnings,
    recommendations: [...new Set([...(plan?.recommendations || []), ...missingInputs.map((item) => item.recommendation).filter(Boolean)])]
  });
}

function renderHtml(report) {
  const rows = report.endpoints
    .filter((item) => item && item.method)
    .map((item) => `
      <tr class="${item.classification}">
        <td>${escapeHtml(item.method)}</td>
        <td>${escapeHtml(item.path)}</td>
        <td>${escapeHtml(item.classification)}</td>
        <td>${escapeHtml(item.statusCode ?? '')}</td>
        <td>${escapeHtml(item.reason ?? '')}</td>
        <td>${escapeHtml(item.durationMs ?? 0)}</td>
      </tr>
    `)
    .join('');

  return `<!doctype html>
<html lang="es">
<head>
  <meta charset="utf-8">
  <title>${escapeHtml(report.runId)}</title>
  <style>
    body { font-family: Arial, sans-serif; margin: 24px; color: #222; }
    table { border-collapse: collapse; width: 100%; }
    th, td { border: 1px solid #ddd; padding: 8px; font-size: 13px; }
    th { background: #f2f2f2; text-align: left; }
    .unexpected_500, .auth_failed { background: #ffe1e1; }
    .warning { background: #fff4cc; }
    .business_or_validation { background: #eef5ff; }
    .not_executable, .unsupported_content_type { background: #f7f7f7; }
    .passed { background: #e7f8ed; }
    code { background: #f6f6f6; padding: 2px 4px; }
  </style>
</head>
<body>
  <h1>DocuArchi API Probe</h1>
  <p><strong>Run:</strong> <code>${escapeHtml(report.runId)}</code></p>
  <p><strong>Status:</strong> ${escapeHtml(report.status)}</p>
  <p><strong>Base URL:</strong> ${escapeHtml(report.baseUrl)}</p>
  <h2>Resumen</h2>
  <pre>${escapeHtml(JSON.stringify(report.summary, null, 2))}</pre>
  <h2>Endpoints</h2>
  <table>
    <thead>
      <tr><th>Method</th><th>Path</th><th>Classification</th><th>HTTP</th><th>Reason</th><th>Duration ms</th></tr>
    </thead>
    <tbody>${rows}</tbody>
  </table>
</body>
</html>`;
}

function renderFlowHtml(report) {
  const stepRows = (report.executedSteps || []).map((step) => `
    <tr class="${step.classification}">
      <td>${escapeHtml(step.name)}</td>
      <td>${escapeHtml(step.method)}</td>
      <td>${escapeHtml(step.path)}</td>
      <td>${escapeHtml(step.classification)}</td>
      <td>${escapeHtml(step.statusCode ?? '')}</td>
      <td>${escapeHtml(step.durationMs ?? 0)}</td>
      <td>${escapeHtml(step.reason ?? '')}</td>
    </tr>
  `).join('');
  const plannedRows = (report.plannedSteps || []).map((step) => `
    <tr>
      <td>${escapeHtml(step.name)}</td>
      <td>${escapeHtml(step.method)}</td>
      <td>${escapeHtml(step.path)}</td>
      <td>${escapeHtml(step.mutating ? 'yes' : 'no')}</td>
      <td>${escapeHtml(step.destructive ? 'yes' : 'no')}</td>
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
    .unexpected_500, .auth_failed { background: #ffe1e1; }
    .warning, .needs_input, .blocked_by_policy, .fixture_missing { background: #fff4cc; }
    .business_or_validation { background: #eef5ff; }
    .passed { background: #e7f8ed; }
    code { background: #f6f6f6; padding: 2px 4px; }
  </style>
</head>
<body>
  <h1>DocuArchi E2E Flow</h1>
  <p><strong>Run:</strong> <code>${escapeHtml(report.runId)}</code></p>
  <p><strong>Flow:</strong> ${escapeHtml(report.flow)}</p>
  <p><strong>Status:</strong> ${escapeHtml(report.status)}</p>
  <h2>Resumen</h2>
  <pre>${escapeHtml(JSON.stringify(report.summary, null, 2))}</pre>
  <h2>Plan</h2>
  <table><thead><tr><th>Name</th><th>Method</th><th>Path</th><th>Mutating</th><th>Destructive</th></tr></thead><tbody>${plannedRows}</tbody></table>
  <h2>Steps ejecutados</h2>
  <table><thead><tr><th>Name</th><th>Method</th><th>Path</th><th>Classification</th><th>HTTP</th><th>Duration ms</th><th>Reason</th></tr></thead><tbody>${stepRows}</tbody></table>
  <h2>Datos faltantes</h2>
  <pre>${escapeHtml(JSON.stringify(report.missingInputs || [], null, 2))}</pre>
  <h2>Concurrencia</h2>
  <pre>${escapeHtml(JSON.stringify(report.concurrency || {}, null, 2))}</pre>
  <h2>Reglas de negocio</h2>
  <pre>${escapeHtml(JSON.stringify(report.businessRuleValidations || [], null, 2))}</pre>
  <h2>Recomendaciones</h2>
  <pre>${escapeHtml(JSON.stringify(report.recommendations || [], null, 2))}</pre>
</body>
</html>`;
}

function escapeHtml(value) {
  return String(value)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;');
}

function writeReports(report) {
  const reportsDir = repoRelative('reports');
  ensureDir(reportsDir);
  const jsonPath = path.join(reportsDir, `${report.runId}.summary.json`);
  const htmlPath = path.join(reportsDir, `${report.runId}.report.html`);
  fs.writeFileSync(jsonPath, JSON.stringify(report, null, 2), 'utf8');
  fs.writeFileSync(htmlPath, renderHtml(report), 'utf8');
  return { jsonPath, htmlPath };
}

function writeFlowReports(report) {
  const reportsDir = repoRelative('reports');
  ensureDir(reportsDir);
  const jsonPath = path.join(reportsDir, `${report.runId}.summary.json`);
  const htmlPath = path.join(reportsDir, `${report.runId}.report.html`);
  fs.writeFileSync(jsonPath, JSON.stringify(report, null, 2), 'utf8');
  fs.writeFileSync(htmlPath, renderFlowHtml(report), 'utf8');
  return { jsonPath, htmlPath };
}

module.exports = {
  buildReport,
  buildFlowReport,
  renderHtml,
  renderFlowHtml,
  writeReports,
  writeFlowReports
};
