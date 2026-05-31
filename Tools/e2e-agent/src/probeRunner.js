const { joinUrl, matchesAny, sleep } = require('./utils');
const { generateJsonBody, generateParam } = require('./payloadFactory');
const { validateContract } = require('./contractValidator');

const JSON_TYPES = new Set(['application/json', 'text/json', 'application/*+json']);
const UNSUPPORTED_TYPES = new Set(['multipart/form-data', 'application/octet-stream']);

function classifyHttp(statusCode, data) {
  if (statusCode >= 500) return 'unexpected_500';
  if (statusCode === 401 || statusCode === 403) return 'auth_failed';
  if (statusCode === 429) return 'rate_limited';
  if ([400, 404, 409].includes(statusCode) && data && (data.success === false || data.errors)) {
    return 'business_or_validation';
  }
  if (statusCode >= 200 && statusCode < 400) return 'passed';
  return 'warning';
}

function isJsonEndpoint(endpoint) {
  if (!endpoint.requestBody) return false;
  if (endpoint.contentTypes.length === 0) return true;
  return endpoint.contentTypes.some((type) => JSON_TYPES.has(type));
}

function hasUnsupportedContentType(endpoint) {
  return endpoint.contentTypes.some((type) => UNSUPPORTED_TYPES.has(type));
}

function fillPath(openApi, endpoint) {
  let resolved = endpoint.path;
  for (const param of endpoint.pathParams) {
    const value = generateParam(openApi, param);
    if (value == null || value === '') {
      return { ok: false, reason: 'missing_path_param' };
    }
    resolved = resolved.replace(`{${param.name}}`, encodeURIComponent(String(value)));
  }
  if (/\{[^}]+\}/.test(resolved)) return { ok: false, reason: 'missing_path_param' };
  return { ok: true, path: resolved };
}

function queryString(openApi, endpoint) {
  const pairs = [];
  for (const param of endpoint.queryParams) {
    if (!param.required) continue;
    const value = generateParam(openApi, param);
    if (value == null || value === '') return { ok: false, reason: 'missing_required_schema' };
    pairs.push(`${encodeURIComponent(param.name)}=${encodeURIComponent(String(value))}`);
  }
  return { ok: true, value: pairs.length ? `?${pairs.join('&')}` : '' };
}

function preclassifyEndpoint(endpoint, config) {
  const probe = config.probe || {};
  const key = `${endpoint.method} ${endpoint.path}`;
  if (probe.allowlistEndpoints?.length && !matchesAny(endpoint.path, probe.allowlistEndpoints)) {
    return { classification: 'not_executable', reason: 'not_allowlisted' };
  }
  if (matchesAny(endpoint.path, probe.denylistEndpoints || [])) {
    return { classification: 'not_executable', reason: 'denylisted' };
  }
  if (endpoint.method === 'DELETE' && !probe.allowDestructiveMethods) {
    return { classification: 'not_executable', reason: 'destructive_method_disabled' };
  }
  if (hasUnsupportedContentType(endpoint)) {
    return { classification: 'unsupported_content_type', reason: 'unsupported_content_type' };
  }
  return { classification: 'ready', reason: null, key };
}

function applyContractClassification(data, config, classification) {
  const contract = validateContract(data, config);
  if (!contract.valid) {
    return { classification: contract.classification, contractValidation: contract };
  }
  return { classification, contractValidation: contract };
}

async function requestWithRuntime(httpClient, request, runtime = {}) {
  await runtime.rateLimiter?.wait();
  return httpClient.request(request);
}

async function probeEndpoint({ endpoint, openApi, config, httpClient, token, dryRun, runtime = {} }) {
  const pre = preclassifyEndpoint(endpoint, config);
  const baseRecord = {
    method: endpoint.method,
    path: endpoint.path,
    operationId: endpoint.operationId,
    tags: endpoint.tags,
    dependencyType: endpoint.dependencyType || 'unknown',
    requiresAuth: endpoint.requiresAuth,
    statusCode: null,
    durationMs: 0,
    classification: pre.classification,
    reason: pre.reason,
    probes: []
  };

  if (pre.classification !== 'ready') return baseRecord;
  if (dryRun) return { ...baseRecord, classification: 'not_executable', reason: 'dry_run' };
  if (runtime.circuitBreaker && !runtime.circuitBreaker.canContinue()) {
    return { ...baseRecord, classification: 'blocked_by_policy', reason: 'circuit_breaker_open' };
  }

  const pathResult = fillPath(openApi, endpoint);
  if (!pathResult.ok) return { ...baseRecord, classification: pathResult.reason, reason: pathResult.reason };
  const queryResult = queryString(openApi, endpoint);
  if (!queryResult.ok) return { ...baseRecord, classification: queryResult.reason, reason: queryResult.reason };

  const url = joinUrl(config.baseUrl, `${pathResult.path}${queryResult.value}`);
  const probes = [];

  if (endpoint.requiresAuth) {
    const withoutToken = await requestWithRuntime(httpClient, { method: endpoint.method, url }, runtime);
    probes.push({
      name: 'without_token',
      statusCode: withoutToken.statusCode,
      durationMs: withoutToken.durationMs,
      classification: [401, 403].includes(withoutToken.statusCode) ? 'passed' : 'warning'
    });
  }

  const body = isJsonEndpoint(endpoint) ? generateJsonBody(openApi, endpoint.requestBody, { ...(config.defaults || {}), ...(config.requestDefaults || {}) }) : undefined;
  const withToken = await requestWithRuntime(httpClient, {
    method: endpoint.method,
    url,
    headers: {
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(body !== undefined ? { 'Content-Type': 'application/json' } : {})
    },
    data: body
  }, runtime);
  const baseTokenClassification = withToken.ok
    ? classifyHttp(withToken.statusCode, withToken.data)
    : (String(withToken.error || '').toLowerCase().includes('timeout') ? 'timeout' : 'network_error');
  const tokenClassification = applyContractClassification(
    withToken.data,
    config,
    baseTokenClassification
  );
  probes.push({
    name: 'with_token',
    statusCode: withToken.statusCode,
    durationMs: withToken.durationMs,
    classification: tokenClassification.classification,
    contractValidation: tokenClassification.contractValidation
  });

  if (['POST', 'PUT', 'PATCH'].includes(endpoint.method) && isJsonEndpoint(endpoint)) {
    const emptyBody = await requestWithRuntime(httpClient, {
      method: endpoint.method,
      url,
      headers: {
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
        'Content-Type': 'application/json'
      },
      data: {}
    }, runtime);
    const baseEmptyClassification = emptyBody.ok
      ? (emptyBody.statusCode >= 500 ? 'unexpected_500' : classifyHttp(emptyBody.statusCode, emptyBody.data))
      : (String(emptyBody.error || '').toLowerCase().includes('timeout') ? 'timeout' : 'network_error');
    const emptyClassification = applyContractClassification(
      emptyBody.data,
      config,
      baseEmptyClassification
    );
    probes.push({
      name: 'empty_body',
      statusCode: emptyBody.statusCode,
      durationMs: emptyBody.durationMs,
      classification: emptyClassification.classification,
      contractValidation: emptyClassification.contractValidation
    });
  }

  const worst = probes.find((probe) => probe.classification === 'unexpected_500')
    || probes.find((probe) => probe.name === 'with_token' && probe.classification === 'auth_failed')
    || probes.find((probe) => probe.classification === 'contract_invalid')
    || probes.find((probe) => probe.classification === 'metadata_missing')
    || probes.find((probe) => probe.classification === 'response_incomplete')
    || probes.find((probe) => probe.classification === 'warning')
    || probes.find((probe) => probe.classification === 'business_or_validation')
    || probes[probes.length - 1];
  runtime.circuitBreaker?.record(worst?.classification || 'passed');

  return {
    ...baseRecord,
    statusCode: worst?.statusCode ?? null,
    durationMs: probes.reduce((sum, probe) => sum + probe.durationMs, 0),
    classification: worst?.classification || 'passed',
    reason: null,
    contractValidation: worst?.contractValidation,
    probes
  };
}

async function runProbe({ endpoints, openApi, config, httpClient, token, dryRun, runtime = {} }) {
  const selected = config.probe.maxEndpoints > 0
    ? endpoints.slice(0, config.probe.maxEndpoints)
    : endpoints;
  const results = [];

  for (const endpoint of selected) {
    results.push(await probeEndpoint({ endpoint, openApi, config, httpClient, token, dryRun, runtime }));
    if (config.probe.requestDelayMs > 0) await sleep(config.probe.requestDelayMs);
  }

  return results;
}

function summarize(results) {
  const summary = {
    endpointsDiscovered: results.length,
    executed: results.filter((item) => item.probes?.length > 0).length,
    passed: 0,
    warnings: 0,
    businessOrValidation: 0,
    authFailed: 0,
    unexpected500: 0,
    notExecutable: 0,
    unsupportedContentType: 0,
    missingPathParam: 0,
    missingRequiredSchema: 0,
    contractInvalid: 0,
    metadataMissing: 0,
    responseIncomplete: 0,
    sourceOfTruthInconsistent: 0,
    blockedByPolicy: 0
  };

  for (const result of results) {
    if (result.classification === 'passed') summary.passed += 1;
    if (result.classification === 'warning') summary.warnings += 1;
    if (result.classification === 'business_or_validation') summary.businessOrValidation += 1;
    if (result.classification === 'auth_failed') summary.authFailed += 1;
    if (result.classification === 'unexpected_500') summary.unexpected500 += 1;
    if (result.classification === 'not_executable') summary.notExecutable += 1;
    if (result.classification === 'unsupported_content_type') summary.unsupportedContentType += 1;
    if (result.classification === 'missing_path_param') summary.missingPathParam += 1;
    if (result.classification === 'missing_required_schema') summary.missingRequiredSchema += 1;
    if (result.classification === 'contract_invalid') summary.contractInvalid += 1;
    if (result.classification === 'metadata_missing') summary.metadataMissing += 1;
    if (result.classification === 'response_incomplete') summary.responseIncomplete += 1;
    if (result.classification === 'source_of_truth_inconsistent') summary.sourceOfTruthInconsistent += 1;
    if (result.classification === 'blocked_by_policy') summary.blockedByPolicy += 1;
  }

  return summary;
}

module.exports = {
  classifyHttp,
  fillPath,
  queryString,
  preclassifyEndpoint,
  probeEndpoint,
  runProbe,
  summarize
};
