const { normalizeSchema, resolveRef } = require('./payloadFactory');

function normalizeName(value) {
  return String(value || '').toLowerCase().replace(/[^a-z0-9]/g, '');
}

function collectResponseFields(openApi, endpoint) {
  const fields = [];
  const responses = Object.values(endpoint.responses || {});
  for (const response of responses) {
    for (const content of Object.values(response.content || {})) {
      collectSchemaFields(openApi, content.schema, fields);
    }
  }
  return fields;
}

function collectSchemaFields(openApi, schema, fields, prefix = '') {
  if (!schema || fields.length > 100) return;
  const resolved = schema.$ref ? resolveRef(openApi, schema.$ref) : schema;
  if (!resolved) return;
  if (resolved.items) collectSchemaFields(openApi, resolved.items, fields, prefix);
  const properties = resolved.properties || {};
  for (const [name, child] of Object.entries(properties)) {
    const path = prefix ? `${prefix}.${name}` : name;
    fields.push({ name, path, normalized: normalizeName(name) });
    collectSchemaFields(openApi, child, fields, path);
  }
}

function responsePathForField(field) {
  if (!field?.path) return null;
  return field.path.startsWith('data.') || field.path === 'data'
    ? field.path
    : `data.${field.path}`;
}

function candidateResponsePaths(fieldName) {
  const pascal = String(fieldName || '').charAt(0).toUpperCase() + String(fieldName || '').slice(1);
  return [
    `data.${fieldName}`,
    `data.${pascal}`,
    fieldName,
    pascal,
    `data.result.${fieldName}`,
    `data.result.${pascal}`,
    `result.${fieldName}`,
    `result.${pascal}`
  ];
}

function jsonSchemaFromRequestBody(requestBody) {
  const content = requestBody?.content || {};
  return content['application/json']?.schema || content['text/json']?.schema || content['application/*+json']?.schema || null;
}

function collectRequiredBodyInputNames(openApi, schema, names, depth = 0) {
  if (!schema || depth > 8 || names.length > 100) return;
  const normalized = normalizeSchema(openApi, schema);
  const properties = normalized.properties || {};
  const required = new Set(normalized.required || []);
  for (const [name, child] of Object.entries(properties)) {
    const childSchema = normalizeSchema(openApi, child);
    if (required.has(name) && normalizeName(name).endsWith('id') && normalizeName(name) !== 'requestid') {
      names.push(name);
    }
    if (!required.has(name)) continue;
    if (childSchema.type === 'array') {
      collectRequiredBodyInputNames(openApi, childSchema.items || {}, names, depth + 1);
    } else if (childSchema.properties) {
      collectRequiredBodyInputNames(openApi, childSchema, names, depth + 1);
    }
  }
}

function pathSegments(path) {
  return String(path || '')
    .toLowerCase()
    .split('/')
    .filter(Boolean)
    .map((segment) => segment.replace(/[{}]/g, ''));
}

function hasActionSegment(step, actions) {
  const segments = pathSegments(step.path);
  const operationId = String(step.operationId || '').toLowerCase();
  return actions.some((action) =>
    segments.includes(action) ||
    segments.some((segment) => segment.endsWith(`-${action}`) || segment.endsWith(`_${action}`)) ||
    operationId.includes(action)
  );
}

function stepPhase(step) {
  const text = `${step.method} ${step.path} ${step.operationId || ''}`.toLowerCase();
  if (step.destructive) return 90;
  if (hasActionSegment(step, ['init', 'start', 'begin', 'create'])) return 10;
  if (hasActionSegment(step, ['chunk', 'part', 'segment'])) return 20;
  if (hasActionSegment(step, ['status', 'state', 'progress'])) return 30;
  if (hasActionSegment(step, ['complete', 'finish', 'final', 'finalize', 'commit'])) return 40;
  if (text.includes('upload') && step.mutating) return 45;
  if (step.mutating) return 50;
  if (step.method === 'GET') return 60;
  return 60;
}

function isProducerStep(step) {
  return stepPhase(step) <= 10 || ((step.mutating || step.method === 'POST') && !(step.inputs || []).some((input) => input.in === 'path'));
}

function defaultForInput(input) {
  const name = String(input.name || '').toLowerCase();
  if (name.includes('index')) return 0;
  if (name.includes('page')) return 1;
  return undefined;
}

function applyBinaryFixture(step, config) {
  const contentTypes = step.contentTypes || [];
  const needsBinary = contentTypes.some((type) =>
    ['application/octet-stream', 'multipart/form-data'].includes(type)
  );
  if (!needsBinary || step.fixture) return step;
  const files = config.fixtures?.files || {};
  const fixture = files.smallPdf ? 'smallPdf' : Object.keys(files)[0];
  if (!fixture) return step;
  return {
    ...step,
    fixture,
    contentType: contentTypes.includes('application/octet-stream')
      ? 'application/octet-stream'
      : contentTypes[0]
  };
}

function autoMapFlow({ steps, openApi, config }) {
  const ordered = [...steps].sort((a, b) => stepPhase(a) - stepPhase(b));
  const requiredInputs = [...new Set(ordered.flatMap((step) =>
    [
      ...(step.inputs || []).filter((input) => input.required).map((input) => input.name),
      ...(() => {
        const names = [];
        collectRequiredBodyInputNames(openApi, jsonSchemaFromRequestBody(step.requestBody), names);
        return names;
      })()
    ]
  ))];
  const available = new Map();
  const mappings = [];
  const unresolved = [];

  const mapped = ordered.map((step) => {
    const save = { ...(step.save || {}) };
    const pathParamDefaults = { ...(step.pathParamDefaults || {}) };
    const inputs = step.inputs || [];
    const next = { ...step };

    for (const input of inputs) {
      if (!input.required) continue;
      const normalized = normalizeName(input.name);
      if (config.defaults && Object.prototype.hasOwnProperty.call(config.defaults, input.name)) continue;
      const generatedDefault = defaultForInput(input);
      if (generatedDefault !== undefined) {
        pathParamDefaults[input.name] = generatedDefault;
        continue;
      }
      if (available.has(normalized)) {
        mappings.push({
          consumerStep: step.name,
          field: input.name,
          producerStep: available.get(normalized).step,
          sourcePath: available.get(normalized).sourcePath
        });
      } else {
        unresolved.push({ step: step.name, field: input.name, source: input.in });
      }
    }

    for (const field of collectResponseFields(openApi, step)) {
      const normalized = field.normalized;
      if (!available.has(normalized)) {
        const sourcePath = responsePathForField(field);
        available.set(normalized, { step: step.name, sourcePath });
      }
      const isUsefulOutput = ordered.some((candidate) =>
        (candidate.inputs || []).some((input) => normalizeName(input.name) === normalized)
      );
      if (isUsefulOutput && !save[field.name]) save[field.name] = responsePathForField(field);
    }

    if (isProducerStep(step)) {
      for (const fieldName of requiredInputs) {
        const normalized = normalizeName(fieldName);
        if (available.has(normalized) || save[fieldName]) continue;
        const sourcePath = candidateResponsePaths(fieldName);
        save[fieldName] = sourcePath;
        available.set(normalized, { step: step.name, sourcePath });
      }
    }

    next.save = save;
    next.pathParamDefaults = pathParamDefaults;
    next.outputs = [...new Set([...(next.outputs || []), ...Object.keys(save)])];
    return applyBinaryFixture(next, config);
  });

  return {
    steps: mapped,
    mappings,
    unresolved
  };
}

module.exports = {
  autoMapFlow,
  candidateResponsePaths,
  collectResponseFields,
  normalizeName,
  stepPhase
};
