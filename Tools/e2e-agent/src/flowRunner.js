const { joinUrl, getByPath, sleep } = require('./utils');
const { generateJsonBody, generateParam } = require('./payloadFactory');
const { classifyHttp } = require('./probeRunner');
const { resolveFixture, metadataOnly } = require('./fixtureManager');
const { validateContract } = require('./contractValidator');
const { validateStepInput } = require('./inputValidator');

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
  const pathParamValues = {};
  const queryParamValues = {};
  for (const param of step.pathParams || []) {
    const value = applyTemplates(
      context[param.name] ?? step.pathParamDefaults?.[param.name] ?? context.defaults?.[param.name] ?? generateParam(openApi, param),
      context
    );
    if (value == null || value === '') return { ok: false, reason: 'needs_input', field: param.name };
    pathParamValues[param.name] = value;
    path = path.replace(`{${param.name}}`, encodeURIComponent(String(value)));
  }
  const query = [];
  for (const param of step.queryParams || []) {
    const value = applyTemplates(
      context[param.name] ?? context.defaults?.[param.name] ?? (param.required ? generateParam(openApi, param) : undefined),
      context
    );
    if (!param.required && (value == null || value === '')) continue;
    if (value == null || value === '') return { ok: false, reason: 'needs_input', field: param.name };
    queryParamValues[param.name] = value;
    query.push(`${encodeURIComponent(param.name)}=${encodeURIComponent(String(value))}`);
  }
  return { ok: true, path: `${path}${query.length ? `?${query.join('&')}` : ''}`, pathParamValues, queryParamValues };
}

function buildBodyAndHeaders({ step, openApi, config, context, token, options = {} }) {
  const headers = step.requiresAuth === false ? {} : { Authorization: `Bearer ${token}` };
  if (step.fixture) {
    const fixtureName = options.fixture || context.__fixtureOverride || step.fixture;
    const fixture = resolveFixture(config, applyTemplate(fixtureName, context));
    if (!fixture.ok) return { ok: false, classification: 'fixture_missing', fixture };
    return {
      ok: true,
      headers: {
        ...headers,
        'Content-Type': step.contentType || fixture.contentType,
        ...(String(step.path || '').toLowerCase().includes('chunk')
          ? { 'X-Total-Chunks': String(config.requestDefaults?.NumeroChunks || config.defaults?.NumeroChunks || 1) }
          : {})
      },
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
    const body = generateJsonBody(openApi, step.requestBody, { ...(config.defaults || {}), ...(config.requestDefaults || {}), ...context });
    if (body === undefined) return { ok: true, headers };
    return {
      ok: true,
      headers: { ...headers, 'Content-Type': 'application/json' },
      body: applyTemplates(body, context)
    };
  }
  return { ok: true, headers };
}

function isChunkUploadStep(step, bodyResult, options = {}) {
  return Number(options.chunkSizeBytes || 0) > 0 &&
    Buffer.isBuffer(bodyResult.body) &&
    bodyResult.body.length > Number(options.chunkSizeBytes) &&
    (step.pathParams || []).some((param) => param.name === 'chunkIndex');
}

async function executeChunkedStep({ step, openApi, config, httpClient, context, options, bodyResult, base, started }) {
  const chunkSize = Number(options.chunkSizeBytes);
  const totalChunks = Math.ceil(bodyResult.body.length / chunkSize);
  const chunkResults = [];
  let aggregateClassification = 'passed';
  let lastStatusCode = null;

  for (let chunkIndex = 0; chunkIndex < totalChunks; chunkIndex += 1) {
    const chunkContext = { ...context, chunkIndex };
    const pathResult = buildPathAndQuery(step, openApi, chunkContext);
    if (!pathResult.ok) {
      return {
        ...base,
        classification: pathResult.reason,
        reason: `missing ${pathResult.field}`,
        missingInput: pathResult.field,
        durationMs: Date.now() - started,
        chunkResults
      };
    }
    const chunkBody = bodyResult.body.subarray(chunkIndex * chunkSize, Math.min(bodyResult.body.length, (chunkIndex + 1) * chunkSize));
    const headers = {
      ...bodyResult.headers,
      'X-Total-Chunks': String(totalChunks)
    };
    const inputValidation = validateStepInput({
      step,
      openApi,
      pathParamValues: pathResult.pathParamValues,
      queryParamValues: pathResult.queryParamValues,
      body: chunkBody
    });
    if (!inputValidation.valid) {
      return {
        ...base,
        resolvedPath: pathResult.path,
        durationMs: Date.now() - started,
        classification: inputValidation.classification,
        reason: inputValidation.errors[0]?.message || 'client validation failed',
        inputValidation,
        chunkResults
      };
    }
    await options.rateLimiter?.wait();
    const response = await httpClient.request({
      method: step.method,
      url: joinUrl(config.baseUrl, pathResult.path),
      headers,
      data: chunkBody
    });
    const classification = response.ok ? classifyHttp(response.statusCode, response.data) : 'warning';
    const contractValidation = validateContract(response.data, config);
    const finalClassification = contractValidation.valid ? classification : contractValidation.classification;
    options.circuitBreaker?.record(finalClassification);
    lastStatusCode = response.statusCode;
    chunkResults.push({
      chunkIndex,
      sizeBytes: chunkBody.length,
      resolvedPath: pathResult.path,
      statusCode: response.statusCode,
      classification: finalClassification,
      durationMs: response.durationMs,
      contractValidation
    });
    if (['unexpected_500', 'auth_failed', 'contract_invalid', 'metadata_missing', 'response_incomplete'].includes(finalClassification)) {
      aggregateClassification = finalClassification;
      break;
    }
    if (finalClassification !== 'passed' && aggregateClassification === 'passed') {
      aggregateClassification = finalClassification;
    }
  }

  return {
    ...base,
    resolvedPath: step.path,
    statusCode: lastStatusCode,
    durationMs: Date.now() - started,
    classification: aggregateClassification,
    reason: null,
    fixture: bodyResult.fixture,
    chunked: true,
    totalChunks,
    chunkSizeBytes: chunkSize,
    chunkResults
  };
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
  if (options.circuitBreaker && !options.circuitBreaker.canContinue()) {
    return { ...base, classification: 'blocked_by_policy', reason: 'circuit_breaker_open' };
  }

  const pathResult = buildPathAndQuery(step, openApi, context);
  if (!pathResult.ok) {
    return {
      ...base,
      classification: pathResult.reason,
      reason: `missing ${pathResult.field}`,
      missingInput: pathResult.field
    };
  }

  const bodyResult = buildBodyAndHeaders({ step, openApi, config, context, token, options });
  if (!bodyResult.ok) {
    return { ...base, classification: bodyResult.classification, reason: bodyResult.fixture.path };
  }

  if (isChunkUploadStep(step, bodyResult, options)) {
    return executeChunkedStep({ step, openApi, config, httpClient, context, options, bodyResult, base, started });
  }

  const inputValidation = validateStepInput({
    step,
    openApi,
    pathParamValues: pathResult.pathParamValues,
    queryParamValues: pathResult.queryParamValues,
    body: bodyResult.body
  });
  if (!inputValidation.valid) {
    return {
      ...base,
      resolvedPath: pathResult.path,
      durationMs: Date.now() - started,
      classification: inputValidation.classification,
      reason: inputValidation.errors[0]?.message || 'client validation failed',
      inputValidation
    };
  }

  await options.rateLimiter?.wait();
  const response = await httpClient.request({
    method: step.method,
    url: joinUrl(config.baseUrl, pathResult.path),
    headers: bodyResult.headers,
    data: bodyResult.body
  });
  let classification = response.ok
    ? classifyHttp(response.statusCode, response.data)
    : (String(response.error || '').toLowerCase().includes('timeout') ? 'timeout' : 'network_error');
  const contractValidation = validateContract(response.data, config);
  if (!contractValidation.valid) classification = contractValidation.classification;
  options.circuitBreaker?.record(classification);
  const saved = {};
  for (const [key, jsonPath] of Object.entries(step.save || {})) {
    const paths = Array.isArray(jsonPath) ? jsonPath : [jsonPath];
    let value;
    for (const candidatePath of paths) {
      value = getByPath(response.data, candidatePath);
      if (value !== undefined) break;
    }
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
    contractValidation,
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
      createdResources.push({
        type: 'flowOutput',
        step: result.name,
        values: result.saved,
        ownership: result.classification === 'passed' && step.mutating ? 'agent_created' : 'unknown',
        cleanupEligible: false
      });
    }
    if (result.missingInput) {
      missingInputs.push({ step: result.name, field: result.missingInput, recommendation: `Agregar defaults.${result.missingInput}` });
    }
    if (config.flow.stopOnFailure && ['unexpected_500', 'auth_failed', 'contract_invalid', 'metadata_missing', 'response_incomplete', 'client_validation_failed'].includes(result.classification)) break;
    if (config.flow.requestDelayMs > 0) await sleep(config.flow.requestDelayMs);
  }

  const failures = executedSteps.filter((step) => ['unexpected_500', 'auth_failed', 'contract_invalid', 'metadata_missing', 'response_incomplete'].includes(step.classification));
  const blocked = executedSteps.filter((step) => ['blocked_by_policy', 'fixture_missing', 'needs_input', 'client_validation_failed'].includes(step.classification));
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
