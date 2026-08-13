const fs = require('node:fs');
const path = require('node:path');

const SCENARIO_SCHEMA_VERSION = 1;
const HTTP_METHODS = new Set(['GET', 'POST', 'PUT', 'PATCH', 'DELETE']);
const SENSITIVE_HEADERS = new Set(['authorization', 'cookie', 'set-cookie']);

class ScenarioError extends Error {
  constructor(message) {
    super(message);
    this.name = 'ScenarioError';
  }
}

function isObject(value) {
  return value != null && typeof value === 'object' && !Array.isArray(value);
}

function assert(condition, message) {
  if (!condition) throw new ScenarioError(message);
}

function normalizeStringArray(value, label) {
  if (value == null) return [];
  assert(Array.isArray(value), `${label} must be an array`);
  return value.map((item) => {
    assert(typeof item === 'string' && item.trim(), `${label} must contain non-empty strings`);
    return item.trim();
  });
}

function validateExpected(expected, label) {
  assert(isObject(expected), `${label}.expect must be an object`);
  const statuses = expected.statuses ?? expected.status;
  const normalizedStatuses = Array.isArray(statuses) ? statuses : [statuses];
  assert(normalizedStatuses.length > 0, `${label}.expect.statuses is required`);
  for (const status of normalizedStatuses) {
    assert(Number.isInteger(status) && status >= 100 && status <= 599, `${label}.expect.statuses must contain HTTP codes`);
  }
  if (expected.appResponseSuccess != null) {
    assert(typeof expected.appResponseSuccess === 'boolean', `${label}.expect.appResponseSuccess must be boolean`);
  }
  const fields = expected.fields || [];
  assert(Array.isArray(fields), `${label}.expect.fields must be an array`);
  for (const field of fields) {
    assert(isObject(field) && typeof field.path === 'string' && field.path.trim(), `${label}.expect.fields requires path`);
    if (field.exists != null) assert(typeof field.exists === 'boolean', `${label}.expect.fields.exists must be boolean`);
  }
  return { ...expected, statuses: normalizedStatuses, fields };
}

function validateOperation(step, label) {
  const requiresOperationMetadata = ['POST', 'PUT', 'PATCH', 'DELETE'].includes(step.method);
  if (!requiresOperationMetadata) return { classification: 'read', safe: true };
  const operation = step.operation;
  assert(isObject(operation), `${label}.operation is required for ${step.method}`);
  assert(['read', 'negative', 'mutating', 'destructive'].includes(operation.classification), `${label}.operation.classification is invalid`);
  assert(operation.safe === true, `${label}.operation.safe must be true`);
  assert(typeof operation.reason === 'string' && operation.reason.trim(), `${label}.operation.reason is required`);
  if (operation.classification === 'negative' || operation.classification === 'mutating') {
    assert(operation.dryRun === true || operation.negative === true, `${label}.operation must declare dryRun or negative`);
  }
  if (step.method === 'DELETE' || operation.classification === 'destructive') {
    assert(step.method === 'DELETE', `${label}.operation.destructive requires DELETE`);
    assert(operation.reviewed === true, `${label}.operation.reviewed must be true for DELETE`);
  }
  return { ...operation };
}

function validateStep(step, index, ids) {
  const label = `steps[${index}]`;
  assert(isObject(step), `${label} must be an object`);
  assert(typeof step.id === 'string' && /^[a-z0-9][a-z0-9-]*$/i.test(step.id), `${label}.id is required and must be stable`);
  assert(!ids.has(step.id), `${label}.id must be unique`);
  ids.add(step.id);
  const method = String(step.method || '').toUpperCase();
  assert(HTTP_METHODS.has(method), `${label}.method is invalid`);
  assert(typeof step.path === 'string' && step.path.startsWith('/'), `${label}.path must start with /`);
  for (const header of Object.keys(step.headers || {})) {
    assert(!SENSITIVE_HEADERS.has(header.toLowerCase()), `${label}.headers cannot define ${header}`);
  }
  assert(step.query == null || isObject(step.query), `${label}.query must be an object`);
  assert(step.headers == null || isObject(step.headers), `${label}.headers must be an object`);
  const operation = validateOperation({ ...step, method }, label);
  return {
    ...step,
    method,
    query: step.query || {},
    headers: step.headers || {},
    operation,
    expect: validateExpected(step.expect, label),
    save: step.save || {}
  };
}

function validateScenario(scenario) {
  assert(isObject(scenario), 'Scenario must be an object');
  assert(scenario.schemaVersion === SCENARIO_SCHEMA_VERSION, `scenario.schemaVersion must be ${SCENARIO_SCHEMA_VERSION}`);
  assert(typeof scenario.id === 'string' && /^[a-z0-9][a-z0-9-]*$/i.test(scenario.id), 'scenario.id is required and must be stable');
  assert(typeof scenario.objective === 'string' && scenario.objective.trim(), 'scenario.objective is required');
  assert(typeof scenario.authProfile === 'string' && scenario.authProfile.trim(), 'scenario.authProfile is required');
  const claims = scenario.claims || {};
  const required = normalizeStringArray(claims.required, 'scenario.claims.required');
  const forbidden = normalizeStringArray(claims.forbidden, 'scenario.claims.forbidden');
  assert(Array.isArray(scenario.steps) && scenario.steps.length > 0, 'scenario.steps must contain at least one step');
  const ids = new Set();
  return {
    ...scenario,
    ticket: scenario.ticket || null,
    tags: normalizeStringArray(scenario.tags, 'scenario.tags'),
    claims: { required, forbidden },
    steps: scenario.steps.map((step, index) => validateStep(step, index, ids))
  };
}

function resolveScenarioPath(scenarioInput, scenariosRoot = path.resolve(__dirname, '..', 'scenarios')) {
  const raw = String(scenarioInput || '').trim();
  assert(raw, 'Missing --scenario');
  const candidates = raw.endsWith('.json')
    ? [path.resolve(process.cwd(), raw), path.resolve(scenariosRoot, raw)]
    : [path.join(scenariosRoot, `${raw}.scenario.json`)];
  const resolved = candidates.find((candidate) => fs.existsSync(candidate));
  assert(resolved, `Scenario file not found: ${raw}`);
  return resolved;
}

function loadScenario(scenarioInput, scenariosRoot) {
  const absolutePath = resolveScenarioPath(scenarioInput, scenariosRoot);
  let parsed;
  try {
    parsed = JSON.parse(fs.readFileSync(absolutePath, 'utf8'));
  } catch (error) {
    throw new ScenarioError(`Invalid scenario JSON: ${error.message}`);
  }
  return { absolutePath, scenario: validateScenario(parsed) };
}

module.exports = {
  SCENARIO_SCHEMA_VERSION,
  ScenarioError,
  validateScenario,
  resolveScenarioPath,
  loadScenario
};
