const { login } = require('./auth');
const { getByPath, joinUrl } = require('./utils');
const { validateContract } = require('./contractValidator');
const { mask } = require('./masking');

function applyTemplates(value, context) {
  if (typeof value === 'string') {
    const exact = value.match(/^\{\{\s*([^}]+?)\s*\}\}$/);
    if (exact) {
      const resolved = getByPath(context, exact[1].trim());
      if (resolved != null) return resolved;
    }
    return value.replace(/\{\{([^}]+)\}\}/g, (_, key) => {
      const resolved = getByPath(context, String(key).trim());
      return resolved == null ? `{{${key}}}` : String(resolved);
    });
  }
  if (Array.isArray(value)) return value.map((item) => applyTemplates(item, context));
  if (value && typeof value === 'object') {
    return Object.fromEntries(Object.entries(value).map(([key, child]) => [key, applyTemplates(child, context)]));
  }
  return value;
}

function decodeJwtPayload(token) {
  const parts = String(token || '').split('.');
  if (parts.length < 2) throw new Error('Login did not return a JWT payload');
  const payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
  return JSON.parse(Buffer.from(payload, 'base64').toString('utf8'));
}

function extractPermissions(payload) {
  const permissions = [];
  for (const [key, value] of Object.entries(payload || {})) {
    if (String(key).toLowerCase() !== 'perm') continue;
    if (Array.isArray(value)) permissions.push(...value.map(String));
    else if (value != null) permissions.push(String(value));
  }
  return permissions;
}

function hasClaim(payload, permissions, claim) {
  if (permissions.includes(claim)) return true;
  const direct = getByPath(payload, claim);
  if (direct == null || direct === false) return false;
  if (typeof direct === 'string') return direct.trim().length > 0;
  if (Array.isArray(direct)) return direct.length > 0;
  return true;
}

function summarizeClaims(payload, claims) {
  const permissions = extractPermissions(payload);
  const required = Object.fromEntries(claims.required.map((claim) => [claim, hasClaim(payload, permissions, claim)]));
  const forbidden = Object.fromEntries(claims.forbidden.map((claim) => [claim, hasClaim(payload, permissions, claim)]));
  return {
    totalPermissionCount: permissions.length,
    required,
    forbidden,
    preconditionsMet: Object.values(required).every(Boolean) && Object.values(forbidden).every((value) => value === false)
  };
}

function resolvePath(pathValue, query) {
  const queryEntries = Object.entries(query || {}).filter(([, value]) => value != null);
  if (!queryEntries.length) return pathValue;
  const delimiter = pathValue.includes('?') ? '&' : '?';
  return `${pathValue}${delimiter}${queryEntries.map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(String(value))}`).join('&')}`;
}

function unresolvedTemplateNames(value) {
  const serialized = JSON.stringify(value);
  return [...new Set([...serialized.matchAll(/\{\{\s*([^}]+?)\s*\}\}/g)].map((match) => match[1].trim()))];
}

function appResponseSuccess(data) {
  return data?.success ?? data?.Success;
}

function evaluateExpected(response, expected, config) {
  const assertions = [];
  assertions.push({ name: 'status', passed: expected.statuses.includes(response.statusCode), expected: expected.statuses, actual: response.statusCode });
  if (expected.appResponseSuccess != null) {
    assertions.push({
      name: 'appResponseSuccess',
      passed: appResponseSuccess(response.data) === expected.appResponseSuccess,
      expected: expected.appResponseSuccess,
      actual: appResponseSuccess(response.data)
    });
  }
  if (expected.contract === true) {
    const contract = validateContract(response.data, config);
    assertions.push({ name: 'contract', passed: contract.valid, classification: contract.classification || 'passed' });
  }
  for (const field of expected.fields || []) {
    const actual = getByPath(response.data, field.path);
    const existsPassed = field.exists == null || (field.exists ? actual !== undefined : actual === undefined);
    const equalsPassed = !Object.prototype.hasOwnProperty.call(field, 'equals') || JSON.stringify(actual) === JSON.stringify(field.equals);
    assertions.push({ name: `field:${field.path}`, passed: existsPassed && equalsPassed });
  }
  return assertions;
}

function policyForStep(step, config, options) {
  if (!['POST', 'PUT', 'PATCH', 'DELETE'].includes(step.method)) return { ok: true };
  if (step.operation.classification === 'read') return { ok: true };
  if (step.method === 'DELETE') {
    const allowed = options.allowDestructive === true && config.flow?.allowDestructiveMethods === true && step.operation.reviewed === true;
    return allowed ? { ok: true } : { ok: false, reason: 'destructive_operation_requires_config_and_cli_approval' };
  }
  return options.allowMutations === true
    ? { ok: true }
    : { ok: false, reason: 'mutation_requires_allow_mutations' };
}

function sanitizeInstrumentData(data) {
  const project = (item) => {
    if (!item || typeof item !== 'object') return item;
    const allowed = [
      'idInstrumento', 'nombreInstrumento', 'idTipoInstrumento',
      'tipoInstrumento', 'idOrganigrama', 'activo', 'scopeEfectivo',
      'descripcion', 'mode', 'contextCode', 'entityId', 'documentId',
      'templateDefinitionId', 'templateId', 'templateVersion', 'templateCode',
      'documentTitle', 'formatCode', 'statusCode', 'createdBy', 'updatedBy',
      'createdAt', 'updatedAt', 'images'
    ];
    return Object.fromEntries(allowed.filter((key) => Object.prototype.hasOwnProperty.call(item, key)).map((key) => [key, item[key]]));
  };
  return Array.isArray(data) ? data.slice(0, 5).map(project) : project(data);
}

function buildEvidenceStep(step, response, assertions, resolvedPath) {
  const appResponse = response.data || {};
  const meta = appResponse.meta || appResponse.Meta || {};
  const errors = appResponse.errors || appResponse.Errors || [];
  return mask({
    id: step.id,
    method: step.method,
    path: step.path,
    resolvedPath,
    operation: step.operation.classification,
    requestTransports: {
      body: step.body != null,
      queryKeys: Object.keys(step.query || {}),
      headerKeys: Object.keys(step.headers || {})
    },
    statusCode: response.statusCode,
    durationMs: response.durationMs,
    appResponseSuccess: appResponseSuccess(response.data),
    responseContract: {
      requestId: meta.requestId ?? meta.RequestId ?? null,
      metaStatus: meta.status ?? meta.Status ?? null,
      errorCodes: Array.isArray(errors)
        ? errors.map((error) => error?.code ?? error?.Code).filter(Boolean)
        : []
    },
    responseDataSample: sanitizeInstrumentData(appResponse.data ?? appResponse.Data),
    assertions,
    passed: assertions.every((item) => item.passed)
  });
}

async function runScenarioWithToken({ scenario, config, httpClient, token, loginResult, options = {} }) {
  const evidence = {
    schemaVersion: 1,
    scenario: scenario.id,
    ticket: scenario.ticket,
    environment: config.environment || 'local',
    outcome: 'failed',
    claims: null,
    login: null,
    steps: [],
    failures: []
  };
  const started = Date.now();
  evidence.login = { statusCode: loginResult.statusCode, durationMs: loginResult.durationMs };
  const payload = decodeJwtPayload(token);
  evidence.claims = summarizeClaims(payload, scenario.claims);
  if (!evidence.claims.preconditionsMet) {
    evidence.outcome = 'blocked_precondition';
    evidence.durationMs = Date.now() - started;
    return evidence;
  }

  const context = { ...(config.defaults || {}) };
  for (const step of scenario.steps) {
    const policy = policyForStep(step, config, options);
    if (!policy.ok) {
      evidence.steps.push({ id: step.id, method: step.method, path: step.path, classification: 'blocked_by_policy', reason: policy.reason });
      evidence.failures.push({ step: step.id, reason: policy.reason });
      evidence.outcome = 'blocked_by_policy';
      break;
    }
    const query = applyTemplates(step.query, context);
    const resolvedPath = resolvePath(applyTemplates(step.path, context), query);
    const body = step.body == null ? undefined : applyTemplates(step.body, context);
    const headers = applyTemplates(step.headers, context) || {};
    const missingInputs = unresolvedTemplateNames({ path: resolvedPath, query, headers, body });
    if (missingInputs.length) {
      evidence.steps.push({ id: step.id, method: step.method, path: step.path, classification: 'missing_input', missingInputs });
      evidence.failures.push({ step: step.id, reason: `missing_input:${missingInputs.join(',')}` });
      evidence.outcome = 'blocked_precondition';
      break;
    }
    const response = await httpClient.request({
      method: step.method,
      url: joinUrl(config.baseUrl, resolvedPath),
      headers: {
        Authorization: `Bearer ${token}`,
        ...headers,
        ...(body != null ? { 'Content-Type': 'application/json' } : {})
      },
      data: body
    });
    const assertions = evaluateExpected(response, step.expect, config);
    const evidenceStep = buildEvidenceStep(step, response, assertions, resolvedPath);
    evidence.steps.push(evidenceStep);
    for (const [name, jsonPath] of Object.entries(step.save || {})) {
      const saved = getByPath(response.data, jsonPath);
      if (saved !== undefined) context[name] = saved;
    }
    if (!evidenceStep.passed) {
      evidence.failures.push({ step: step.id, reason: 'expectation_failed' });
      evidence.outcome = 'failed';
      break;
    }
  }
  if (!evidence.failures.length && evidence.steps.length === scenario.steps.length) evidence.outcome = 'passed';
  evidence.durationMs = Date.now() - started;
  return mask(evidence);
}

async function runScenario({ scenario, config, httpClient, options = {} }) {
  const loginResult = await login(config, httpClient);
  return runScenarioWithToken({
    scenario,
    config,
    httpClient,
    token: loginResult.token,
    loginResult,
    options
  });
}

function buildScenarioDryRun(scenario) {
  return {
    schemaVersion: 1,
    scenario: scenario.id,
    ticket: scenario.ticket,
    mode: 'dry_run_local',
    steps: scenario.steps.map((step) => ({
      id: step.id,
      method: step.method,
      path: step.path,
      operation: step.operation.classification,
      expectedStatuses: step.expect.statuses,
      requestTransports: {
        body: step.body != null,
        queryKeys: Object.keys(step.query || {}),
        headerKeys: Object.keys(step.headers || {})
      }
    }))
  };
}

module.exports = {
  applyTemplates,
  decodeJwtPayload,
  extractPermissions,
  summarizeClaims,
  policyForStep,
  unresolvedTemplateNames,
  runScenarioWithToken,
  runScenario,
  buildScenarioDryRun
};
