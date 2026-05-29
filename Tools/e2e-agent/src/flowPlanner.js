const { generateJsonBody } = require('./payloadFactory');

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

function findMissingInputs(steps, openApi) {
  const available = new Set();
  const missing = [];
  for (const step of steps) {
    for (const input of step.inputs) {
      const lower = input.name.toLowerCase();
      const produced = [...available].some((item) => item.toLowerCase().endsWith(lower));
      if (!produced && input.required) {
        missing.push({
          step: step.name,
          field: input.name,
          source: input.in,
          recommendation: `Agregar defaults.${input.name} o declarar un mapping en config.flows`
        });
      }
    }
    for (const output of step.outputs) available.add(output);
    if (step.requestBody && !generateJsonBody(openApi, step.requestBody)) {
      missing.push({
        step: step.name,
        field: 'requestBody',
        source: 'body',
        recommendation: 'Declarar body, bodyFrom=schema o fixture para este step'
      });
    }
  }
  return missing;
}

function planAutoFlow({ endpoints, openApi, config, flowName = 'auto' }) {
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
  const missingInputs = findMissingInputs(steps, openApi);

  return {
    flow: flowName,
    mode: 'inferred',
    status: missingInputs.length ? 'needs_input' : 'planned',
    confidence: selected.score > 0 ? Math.min(0.95, selected.score / 100) : 0.2,
    group: selected.key,
    steps,
    missingInputs,
    warnings: missingInputs.length ? ['Flow plan requires additional defaults or declarative mappings'] : [],
    recommendations: missingInputs.map((item) => item.recommendation)
  };
}

module.exports = {
  planAutoFlow,
  classifyStep,
  MUTATING,
  DESTRUCTIVE
};
