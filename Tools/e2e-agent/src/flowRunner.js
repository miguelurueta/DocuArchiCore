const { joinUrl, getByPath, sleep } = require('./utils');
const { generateJsonBody, generateParam } = require('./payloadFactory');
const { classifyHttp } = require('./probeRunner');
const { resolveFixture, metadataOnly } = require('./fixtureManager');

function applyTemplate(value, context) {
  if (typeof value !== 'string') return value;
  return value.replace(/\{\{([^}]+)\}\}/g, (_, key) => {
    const trimmed = key.trim();
    const resolved = context[trimmed] ?? getByPath(context, trimmed);
    return resolved == null ? '' : String(resolved);
  });
}

function applyTemplates(value, context) {
  if (Array.isArray(value)) return value.map((item) => applyTemplates(item, context));
  if (value && typeof value === 'object') {
    return Object.fromEntries(Object.entries(value).map(([key, child]) => [key, applyTemplates(child, context)]));
  }
  return applyTemplate(value, context);
}

function allowedByPolicy(step, config, options = {}) {
  const allowMutations = options.allowMutations === true || config.flow.allowMutations === true;
  const allowDestructive = options.allowDestructive === true || config.flow.allowDestructiveMethods === true;
  const environment = String(options.env || config.environment || '').toLowerCase();
  if (environment === 'production' && (step.mutating || step.destructive)) {
    return { ok: false, classification: 'blocked_by_policy', reason: 'production_mutation_blocked' };
  }
  if (step.destructive && !allowDestructive) {
    return { ok: false, classification: 'blocked_by_policy', reason: 'destructive_method_disabled' };
  }
  if (step.mutating && !allowMutations) {
    return { ok: false, classification: 'blocked_by_policy', reason: 'mutating_method_disabled' };
  }
  return { ok: true };
}

function buildPathAndQuery(step, openApi, context) {
  let path = applyTemplate(step.path, context);
  for (const param of step.pathParams || []) {
    const value = context[param.name] ?? context.defaults?.[param.name] ?? generateParam(openApi, param);
    if (value == null || value === '') return { ok: false, reason: 'needs_input', field: param.name };
    path = path.replace(`{${param.name}}`, encodeURIComponent(String(value)));
  }
  const query = [];
  for (const param of step.queryParams || []) {
    if (!param.required) continue;
    const value = context[param.name] ?? context.defaults?.[param.name] ?? generateParam(openApi, param);
    if (value == null || value === '') return { ok: false, reason: 'needs_input', field: param.name };
    query.push(`${encodeURIComponent(param.name)}=${encodeURIComponent(String(value))}`);
  }
  return { ok: true, path: `${path}${query.length ? `?${query.join('&')}` : ''}` };
}

function buildBodyAndHeaders({ step, openApi, config, context, token }) {
  const headers = step.requiresAuth === false ? {} : { Authorization: `Bearer ${token}` };
  if (step.fixture) {
    const fixture = resolveFixture(config, applyTemplate(step.fixture, context));
    if (!fixture.ok) return { ok: false, classification: 'fixture_missing', fixture };
    return {
      ok: true,
      headers: { ...headers, 'Content-Type': step.contentType || fixture.contentType },
      body: fixture.bytes,
      fixture: metadataOnly(fixture)
    };
  }
  if (step.body) {
    return {
      ok: true,
      headers: { ...headers, 'Content-Type': step.contentType || 'application/json' },
      body: applyTemplates(step.body, context)
    };
  }
  if (step.bodyFrom === 'schema' || step.requestBody) {
    const body = generateJsonBody(openApi, step.requestBody);
    if (body === undefined) return { ok: true, headers };
    return {
      ok: true,
      headers: { ...headers, 'Content-Type': 'application/json' },
      body: applyTemplates(body, context)
    };
  }
  return { ok: true, headers };
}

async function executeStep({ step, openApi, config, httpClient, token, context, options }) {
  const started = Date.now();
  const policy = allowedByPolicy(step, config, options);
  const base = {
    name: step.name,
    method: step.method,
    path: step.path,
    statusCode: null,
    durationMs: 0,
    classification: 'not_executed',
    reason: null,
    saved: {}
  };
  if (!policy.ok) return { ...base, classification: policy.classification, reason: policy.reason };

  const pathResult = buildPathAndQuery(step, openApi, context);
  if (!pathResult.ok) {
    return {
      ...base,
      classification: pathResult.reason,
      reason: `missing ${pathResult.field}`,
      missingInput: pathResult.field
    };
  }

  const bodyResult = buildBodyAndHeaders({ step, openApi, config, context, token });
  if (!bodyResult.ok) {
    return { ...base, classification: bodyResult.classification, reason: bodyResult.fixture.path };
  }

  const response = await httpClient.request({
    method: step.method,
    url: joinUrl(config.baseUrl, pathResult.path),
    headers: bodyResult.headers,
    data: bodyResult.body
  });
  const classification = response.ok ? classifyHttp(response.statusCode, response.data) : 'warning';
  const saved = {};
  for (const [key, jsonPath] of Object.entries(step.save || {})) {
    const value = getByPath(response.data, jsonPath);
    if (value !== undefined) {
      context[key] = value;
      saved[key] = value;
    }
  }

  return {
    ...base,
    resolvedPath: pathResult.path,
    statusCode: response.statusCode,
    durationMs: Date.now() - started,
    classification,
    reason: response.error || null,
    fixture: bodyResult.fixture,
    saved
  };
}

async function runFlow({ plan, openApi, config, httpClient, token, options = {} }) {
  const context = { ...(config.defaults || {}), defaults: config.defaults || {} };
  const executedSteps = [];
  const missingInputs = [...(plan.missingInputs || [])];
  const createdResources = [];

  for (const step of plan.steps || []) {
    const result = await executeStep({ step, openApi, config, httpClient, token, context, options });
    executedSteps.push(result);
    if (Object.keys(result.saved || {}).length > 0) {
      createdResources.push({ type: 'flowOutput', step: result.name, values: result.saved });
    }
    if (result.missingInput) {
      missingInputs.push({ step: result.name, field: result.missingInput, recommendation: `Agregar defaults.${result.missingInput}` });
    }
    if (config.flow.stopOnFailure && ['unexpected_500', 'auth_failed'].includes(result.classification)) break;
    if (config.flow.requestDelayMs > 0) await sleep(config.flow.requestDelayMs);
  }

  const failures = executedSteps.filter((step) => ['unexpected_500', 'auth_failed'].includes(step.classification));
  const blocked = executedSteps.filter((step) => ['blocked_by_policy', 'fixture_missing', 'needs_input'].includes(step.classification));
  const status = failures.length ? 'failed' : (missingInputs.length || blocked.length ? 'needs_input' : 'passed');

  return {
    status,
    context,
    executedSteps,
    missingInputs,
    createdResources,
    failures,
    warnings: blocked
  };
}

module.exports = {
  applyTemplate,
  applyTemplates,
  allowedByPolicy,
  executeStep,
  runFlow
};
