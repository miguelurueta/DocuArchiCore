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

function defaultValueForName(name, defaults = {}) {
  if (!name) return undefined;
  if (Object.prototype.hasOwnProperty.call(defaults, name)) return defaults[name];
  const lower = String(name).toLowerCase();
  const match = Object.entries(defaults).find(([key]) => String(key).toLowerCase() === lower);
  return match ? match[1] : undefined;
}

function generateValue(openApi, schema, name, required = true, depth = 0, defaults = {}) {
  const configured = defaultValueForName(name, defaults);
  if (configured !== undefined) return configured;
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
      return [generateValue(openApi, normalized.items || {}, name, true, depth + 1, defaults)];
    case 'object':
      return generateObject(openApi, normalized, depth + 1, defaults);
    case 'string':
    default:
      if (normalized.format === 'uuid') return guid();
      return 'probe';
  }
}

function shouldIncludeOptional(name, schema, defaults) {
  if (defaultValueForName(name, defaults) !== undefined) return true;
  const normalized = normalizeSchema(openApiPlaceholder(), schema);
  if (normalized.nullable) return false;
  return false;
}

function openApiPlaceholder() {
  return {};
}

function generateObject(openApi, schema, depth = 0, defaults = {}) {
  const normalized = normalizeSchema(openApi, schema);
  const properties = normalized.properties || {};
  const required = new Set(normalized.required || []);
  const result = {};

  for (const [name, childSchema] of Object.entries(properties)) {
    const include = required.has(name) || shouldIncludeOptional(name, childSchema, defaults);
    if (include) {
      result[name] = generateValue(openApi, childSchema, name, required.has(name), depth + 1, defaults);
    }
  }

  return result;
}

function generateJsonBody(openApi, requestBody, defaults = {}) {
  const content = requestBody?.content || {};
  const json = content['application/json'] || content['text/json'] || content['application/*+json'];
  if (!json) return undefined;
  return generateValue(openApi, json.schema || {}, undefined, true, 0, defaults);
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
