const { generateJsonBody, normalizeSchema } = require('./payloadFactory');
const { autoMapFlow } = require('./flowAutoMapper');

const MUTATING = new Set(['POST', 'PUT', 'PATCH']);
const DESTRUCTIVE = new Set(['DELETE']);

function commonPrefix(path) {
  const parts = String(path || '').split('/').filter(Boolean);
  return parts.slice(0, Math.min(3, parts.length)).join('/');
}

function scoreEndpoint(endpoint) {
  const text = `${endpoint.path} ${endpoint.operationId || ''} ${(endpoint.tags || []).join(' ')}`.toLowerCase();
  let score = 0;
  if (text.includes('init')) score += 20;
  if (text.includes('create') || text.includes('post')) score += 10;
  if (text.includes('upload') || text.includes('chunk')) score += 8;
  if (text.includes('status')) score += 6;
  if (text.includes('complete')) score += 5;
  if (endpoint.method === 'GET') score += 2;
  if (endpoint.method === 'DELETE') score -= 20;
  return score;
}

function classifyStep(endpoint) {
  return {
    name: endpoint.operationId || `${endpoint.method} ${endpoint.path}`,
    method: endpoint.method,
    path: endpoint.path,
    operationId: endpoint.operationId,
    tags: endpoint.tags || [],
    requiresAuth: endpoint.requiresAuth,
    mutating: MUTATING.has(endpoint.method),
    destructive: DESTRUCTIVE.has(endpoint.method),
    contentTypes: endpoint.contentTypes || [],
    pathParams: endpoint.pathParams || [],
    queryParams: endpoint.queryParams || [],
    requestBody: endpoint.requestBody || null,
    inputs: [
      ...(endpoint.pathParams || []).map((param) => ({ in: 'path', name: param.name, required: true })),
      ...(endpoint.queryParams || []).filter((param) => param.required).map((param) => ({ in: 'query', name: param.name, required: true }))
    ],
    outputs: inferOutputs(endpoint)
  };
}

function inferOutputs(endpoint) {
  const outputs = [];
  const responseSchemas = Object.values(endpoint.responses || {})
    .flatMap((response) => Object.values(response.content || {}))
    .map((content) => content.schema)
    .filter(Boolean);
  for (const schema of responseSchemas) {
    collectSchemaNames(schema, outputs);
  }
  return [...new Set(outputs)];
}

function collectSchemaNames(schema, outputs, prefix = '') {
  if (!schema || outputs.length > 25) return;
  if (schema.$ref) return;
  const properties = schema.properties || {};
  for (const [name, child] of Object.entries(properties)) {
    const path = prefix ? `${prefix}.${name}` : name;
    if (/id$/i.test(name) || /requestid/i.test(name)) outputs.push(path);
    collectSchemaNames(child, outputs, path);
  }
  if (schema.items) collectSchemaNames(schema.items, outputs, prefix);
}

function jsonSchemaFromRequestBody(requestBody) {
  const content = requestBody?.content || {};
  return content['application/json']?.schema || content['text/json']?.schema || content['application/*+json']?.schema || null;
}

function collectRequiredBodyFields(openApi, schema, fields, path = '', depth = 0) {
  if (!schema || depth > 8 || fields.length > 100) return;
  const normalized = normalizeSchema(openApi, schema);
  const properties = normalized.properties || {};
  const required = new Set(normalized.required || []);
  for (const [name, child] of Object.entries(properties)) {
    const fieldPath = path ? `${path}.${name}` : name;
    const childSchema = normalizeSchema(openApi, child);
    const isComposite = childSchema.type === 'array' || childSchema.properties;
    if (required.has(name) && !isComposite) {
      fields.push({
        name,
        path: fieldPath,
        normalized: normalizeFieldName(name),
        type: childSchema.type || (childSchema.properties ? 'object' : undefined)
      });
    }
    if (!required.has(name)) continue;
    if (childSchema.type === 'array') {
      collectRequiredBodyFields(openApi, childSchema.items || {}, fields, `${fieldPath}[]`, depth + 1);
    } else if (childSchema.properties) {
      collectRequiredBodyFields(openApi, childSchema, fields, fieldPath, depth + 1);
    }
  }
}

function normalizeFieldName(value) {
  return String(value || '').toLowerCase().replace(/[^a-z0-9]/g, '');
}

function hasConfiguredValue(name, config = {}) {
  const normalized = normalizeFieldName(name);
  return [config.defaults || {}, config.requestDefaults || {}].some((bag) =>
    Object.keys(bag).some((key) => normalizeFieldName(key) === normalized)
  );
}

function isSafelyGeneratedBodyField(field) {
  const normalized = field.normalized;
  return normalized === 'requestid' ||
    normalized.includes('guid') ||
    normalized === 'idempresa' ||
    normalized === 'idmodulo' ||
    normalized === 'usuarioid' ||
    normalized === 'chunkindex' ||
    normalized === 'numerochunks' ||
    normalized === 'totalchunks' ||
    normalized === 'extension' ||
    normalized === 'tamanobytes' ||
    normalized.includes('hashsha') ||
    normalized === 'nombreoriginal';
}

function isAvailableField(field, available) {
  return [...available].some((item) => {
    const normalized = normalizeFieldName(item);
    return normalized === field.normalized || normalized.endsWith(field.normalized);
  });
}

function findMissingInputs(steps, openApi, config = {}) {
  const available = new Set();
  const missing = [];
  for (const step of steps) {
    for (const input of step.inputs) {
      const lower = input.name.toLowerCase();
      const produced = [...available].some((item) => item.toLowerCase().endsWith(lower));
      const hasDefault = Object.prototype.hasOwnProperty.call(config.defaults || {}, input.name);
      if (!produced && input.required) {
        if (hasDefault) continue;
        missing.push({
          step: step.name,
          field: input.name,
          source: input.in,
          recommendation: `Agregar defaults.${input.name} o declarar un mapping en config.flows`
        });
      }
    }
    if (step.requestBody && !generateJsonBody(openApi, step.requestBody)) {
      if (step.fixture) continue;
      missing.push({
        step: step.name,
        field: 'requestBody',
        source: 'body',
        recommendation: 'Declarar body, bodyFrom=schema o fixture para este step'
      });
    }
    const requiredBodyFields = [];
    collectRequiredBodyFields(openApi, jsonSchemaFromRequestBody(step.requestBody), requiredBodyFields);
    for (const field of requiredBodyFields) {
      if (hasConfiguredValue(field.name, config)) continue;
      if (isAvailableField(field, available)) continue;
      if (isSafelyGeneratedBodyField(field)) continue;
      missing.push({
        step: step.name,
        field: field.path,
        source: 'body',
        recommendation: `Agregar requestDefaults.${field.name} o permitir que un paso anterior produzca ${field.name}`
      });
    }
    for (const output of step.outputs) available.add(output);
    for (const output of Object.keys(step.save || {})) available.add(output);
  }
  return missing;
}

function planAutoFlow({ endpoints, openApi, config, flowName = 'auto', filters = {} }) {
  const groups = new Map();
  for (const endpoint of endpoints) {
    const key = (endpoint.tags && endpoint.tags[0]) || commonPrefix(endpoint.path);
    if (!groups.has(key)) groups.set(key, []);
    groups.get(key).push(endpoint);
  }

  const candidates = [...groups.entries()]
    .map(([key, items]) => ({
      key,
      endpoints: items,
      score: items.reduce((sum, endpoint) => sum + scoreEndpoint(endpoint), 0)
    }))
    .sort((a, b) => b.score - a.score || b.endpoints.length - a.endpoints.length);

  const selected = candidates[0] || { key: flowName, endpoints: [], score: 0 };
  const steps = selected.endpoints
    .sort((a, b) => scoreEndpoint(b) - scoreEndpoint(a))
    .slice(0, config.flow.maxSteps)
    .map(classifyStep);
  const mapped = autoMapFlow({ steps, openApi, config });
  const missingInputs = findMissingInputs(mapped.steps, openApi, config);

  return {
    flow: flowName,
    mode: 'inferred',
    status: missingInputs.length ? 'needs_input' : 'planned',
    confidence: selected.score > 0 ? Math.min(0.95, selected.score / 100) : 0.2,
    group: selected.key,
    filters,
    steps: mapped.steps,
    autoMappings: mapped.mappings,
    missingInputs,
    warnings: missingInputs.length ? ['Flow plan requires additional defaults or declarative mappings'] : [],
    recommendations: missingInputs.map((item) => item.recommendation)
  };
}

module.exports = {
  planAutoFlow,
  classifyStep,
  findMissingInputs,
  MUTATING,
  DESTRUCTIVE
};
