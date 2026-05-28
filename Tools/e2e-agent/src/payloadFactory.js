const { guid } = require('./utils');

function resolveRef(openApi, ref) {
  if (!ref || !ref.startsWith('#/')) return null;
  return ref
    .slice(2)
    .split('/')
    .reduce((acc, part) => (acc == null ? undefined : acc[part]), openApi);
}

function normalizeSchema(openApi, schema) {
  if (!schema) return {};
  if (schema.$ref) return normalizeSchema(openApi, resolveRef(openApi, schema.$ref));
  if (schema.allOf && schema.allOf.length > 0) {
    return schema.allOf.reduce((merged, child) => {
      const resolved = normalizeSchema(openApi, child);
      return {
        ...merged,
        ...resolved,
        properties: { ...(merged.properties || {}), ...(resolved.properties || {}) },
        required: [...new Set([...(merged.required || []), ...(resolved.required || [])])]
      };
    }, {});
  }
  return schema;
}

function valueForName(name) {
  const lower = String(name || '').toLowerCase();
  if (lower === 'nombreoriginal') return 'probe.pdf';
  if (lower === 'extension') return '.pdf';
  if (lower === 'tamanobytes') return 1024;
  if (lower === 'numerochunks') return 1;
  if (lower === 'idempresa' || lower === 'idmodulo' || lower === 'usuarioid') return 1;
  if (lower === 'requestid' || lower.includes('guid')) return guid();
  if (lower === 'idalmacen' || lower === 'id' || lower.endsWith('id')) return 1;
  return undefined;
}

function generateValue(openApi, schema, name, required = true, depth = 0) {
  const hinted = valueForName(name);
  if (hinted !== undefined) return hinted;
  if (depth > 8) return null;

  const normalized = normalizeSchema(openApi, schema);
  if (!required && normalized.nullable) return null;

  const type = normalized.type || (normalized.properties ? 'object' : undefined);
  if (normalized.enum && normalized.enum.length > 0) return normalized.enum[0];

  switch (type) {
    case 'integer':
      return 1;
    case 'number':
      return 1;
    case 'boolean':
      return true;
    case 'array':
      return [generateValue(openApi, normalized.items || {}, name, true, depth + 1)];
    case 'object':
      return generateObject(openApi, normalized, depth + 1);
    case 'string':
    default:
      if (normalized.format === 'uuid') return guid();
      return 'probe';
  }
}

function generateObject(openApi, schema, depth = 0) {
  const normalized = normalizeSchema(openApi, schema);
  const properties = normalized.properties || {};
  const required = new Set(normalized.required || Object.keys(properties));
  const result = {};

  for (const [name, childSchema] of Object.entries(properties)) {
    if (required.has(name)) {
      result[name] = generateValue(openApi, childSchema, name, true, depth + 1);
    }
  }

  return result;
}

function generateJsonBody(openApi, requestBody) {
  const content = requestBody?.content || {};
  const json = content['application/json'] || content['text/json'] || content['application/*+json'];
  if (!json) return undefined;
  return generateValue(openApi, json.schema || {}, undefined, true);
}

function generateParam(openApi, parameter) {
  return generateValue(openApi, parameter.schema || {}, parameter.name, parameter.required !== false);
}

module.exports = {
  resolveRef,
  normalizeSchema,
  generateValue,
  generateObject,
  generateJsonBody,
  generateParam
};
