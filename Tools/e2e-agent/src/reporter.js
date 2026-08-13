const fs = require('node:fs');
const path = require('node:path');
const { ensureDir, repoRelative, timestamp } = require('./utils');
const { mask, maskToken } = require('./masking');

function buildReport({ config, auth, endpoints, startedAt, finishedAt, status, runtime = {} }) {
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
    ['unexpected_500', 'auth_failed', 'swagger_error', 'contract_invalid', 'metadata_missing', 'response_incomplete'].includes(endpoint.classification)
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
    runtime,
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
  status,
  runtime = {}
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
    runtime,
    context: flowResult?.context || {},
    filters: plan?.filters || {},
    plannedSteps,
    autoMappings: plan?.autoMappings || [],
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

function buildScenarioReport({ config, scenario, evidence, scenarioPath }) {
  return mask({
    runId: `api-e2e-scenario-${slug(scenario.id)}-${timestamp()}`,
    scenario: {
      id: scenario.id,
      ticket: scenario.ticket,
      tags: scenario.tags,
      source: scenarioPath
    },
    environment: config.environment || 'local',
    baseUrl: config.baseUrl,
    status: evidence.outcome,
    evidence
  });
}

function slug(value) {
  return String(value || '')
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-+|-+$/g, '')
    .slice(0, 60);
}

function reportFolderName(report) {
  const filterLabel = slug(report.filters?.target || report.filters?.tag || report.filters?.dependency || report.filters?.method);
  if (filterLabel) return `${report.runId}-${filterLabel}`;

  const firstPath = report.plannedSteps?.[0]?.path || report.endpoints?.[0]?.path || '';
  const pathLabel = slug(firstPath.split('/').filter(Boolean).slice(0, 3).join('-'));
  return pathLabel ? `${report.runId}-${pathLabel}` : report.runId;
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
    .unexpected_500, .auth_failed, .contract_invalid, .metadata_missing, .response_incomplete { background: #ffe1e1; }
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
  <h2>Runtime</h2>
  <pre>${escapeHtml(JSON.stringify(report.runtime || {}, null, 2))}</pre>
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
    .unexpected_500, .auth_failed, .contract_invalid, .metadata_missing, .response_incomplete { background: #ffe1e1; }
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
  <h2>Runtime</h2>
  <pre>${escapeHtml(JSON.stringify(report.runtime || {}, null, 2))}</pre>
  <h2>Plan</h2>
  <table><thead><tr><th>Name</th><th>Method</th><th>Path</th><th>Mutating</th><th>Destructive</th></tr></thead><tbody>${plannedRows}</tbody></table>
  <h2>Auto mappings</h2>
  <pre>${escapeHtml(JSON.stringify(report.autoMappings || [], null, 2))}</pre>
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

function renderScenarioHtml(report) {
  const stepRows = (report.evidence?.steps || []).map((step) => `
    <tr class="${escapeHtml(step.passed === false ? 'failed' : step.classification || 'passed')}">
      <td>${escapeHtml(step.id)}</td>
      <td>${escapeHtml(step.method)}</td>
      <td>${escapeHtml(step.path)}</td>
      <td>${escapeHtml(step.statusCode ?? '')}</td>
      <td>${escapeHtml(step.durationMs ?? '')}</td>
      <td>${escapeHtml(step.passed ?? step.classification ?? '')}</td>
    </tr>
  `).join('');
  return `<!doctype html>
<html lang="es"><head><meta charset="utf-8"><title>${escapeHtml(report.runId)}</title>
<style>body{font-family:Arial;margin:24px;color:#222}table{border-collapse:collapse;width:100%;margin-bottom:24px}th,td{border:1px solid #ddd;padding:8px;font-size:13px}th{background:#f2f2f2;text-align:left}.failed{background:#ffe1e1}.passed{background:#e7f8ed}.blocked_by_policy{background:#fff4cc}code{background:#f6f6f6;padding:2px 4px}</style>
</head><body><h1>DocuArchi E2E Scenario</h1>
<p><strong>Run:</strong> <code>${escapeHtml(report.runId)}</code></p>
<p><strong>Scenario:</strong> ${escapeHtml(report.scenario?.id)} | <strong>Status:</strong> ${escapeHtml(report.status)}</p>
<h2>Claims sanitizados</h2><pre>${escapeHtml(JSON.stringify(report.evidence?.claims || {}, null, 2))}</pre>
<h2>Pasos</h2><table><thead><tr><th>ID</th><th>Method</th><th>Path</th><th>HTTP</th><th>Duración ms</th><th>Resultado</th></tr></thead><tbody>${stepRows}</tbody></table>
<h2>Fallos</h2><pre>${escapeHtml(JSON.stringify(report.evidence?.failures || [], null, 2))}</pre>
</body></html>`;
}

function escapeHtml(value) {
  return String(value)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;');
}

function writeReports(report) {
  const reportsDir = repoRelative('reports', reportFolderName(report));
  ensureDir(reportsDir);
  const jsonPath = path.join(reportsDir, `${report.runId}.summary.json`);
  const htmlPath = path.join(reportsDir, `${report.runId}.report.html`);
  fs.writeFileSync(jsonPath, JSON.stringify(report, null, 2), 'utf8');
  fs.writeFileSync(htmlPath, renderHtml(report), 'utf8');
  return { jsonPath, htmlPath };
}

function writeFlowReports(report) {
  const reportsDir = repoRelative('reports', reportFolderName(report));
  ensureDir(reportsDir);
  const jsonPath = path.join(reportsDir, `${report.runId}.summary.json`);
  const htmlPath = path.join(reportsDir, `${report.runId}.report.html`);
  fs.writeFileSync(jsonPath, JSON.stringify(report, null, 2), 'utf8');
  fs.writeFileSync(htmlPath, renderFlowHtml(report), 'utf8');
  return { jsonPath, htmlPath };
}

function writeScenarioReports(report) {
  const reportsDir = repoRelative('reports', `${report.runId}-${slug(report.scenario?.id)}`);
  ensureDir(reportsDir);
  const jsonPath = path.join(reportsDir, `${report.runId}.summary.json`);
  const htmlPath = path.join(reportsDir, `${report.runId}.report.html`);
  fs.writeFileSync(jsonPath, JSON.stringify(report, null, 2), 'utf8');
  fs.writeFileSync(htmlPath, renderScenarioHtml(report), 'utf8');
  return { reportsDir, jsonPath, htmlPath };
}

function writeFlowInputTemplate(report, template) {
  const reportsDir = repoRelative('reports', reportFolderName(report));
  ensureDir(reportsDir);
  const inputPath = path.join(reportsDir, `${report.runId}.inputs.json`);
  fs.writeFileSync(inputPath, JSON.stringify(template, null, 2), 'utf8');
  return inputPath;
}

function writeFlowInputCsv(report, csvText) {
  const reportsDir = repoRelative('reports', reportFolderName(report));
  ensureDir(reportsDir);
  const csvPath = path.join(reportsDir, `${report.runId}.inputs.csv`);
  fs.writeFileSync(csvPath, csvText, 'utf8');
  return csvPath;
}

function writeFlowInputExcel(report, excelText) {
  const reportsDir = repoRelative('reports', reportFolderName(report));
  ensureDir(reportsDir);
  const excelPath = path.join(reportsDir, `${report.runId}.inputs.xls`);
  fs.writeFileSync(excelPath, excelText, 'utf8');
  return excelPath;
}

module.exports = {
  buildReport,
  buildFlowReport,
  buildScenarioReport,
  renderHtml,
  renderFlowHtml,
  renderScenarioHtml,
  reportFolderName,
  writeReports,
  writeFlowReports,
  writeScenarioReports,
  writeFlowInputCsv,
  writeFlowInputExcel,
  writeFlowInputTemplate
};
