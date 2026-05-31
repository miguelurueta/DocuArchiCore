const { normalizeSchema } = require('./payloadFactory');
const { resolveFixture } = require('./fixtureManager');

function jsonSchemaFromRequestBody(requestBody) {
  const content = requestBody?.content || {};
  return content['application/json']?.schema || content['text/json']?.schema || content['application/*+json']?.schema || null;
}

function topLevelFields(openApi, requestBody) {
  const schema = normalizeSchema(openApi, jsonSchemaFromRequestBody(requestBody));
  const properties = schema.properties || {};
  const required = new Set(schema.required || []);
  return Object.entries(properties).map(([name, child]) => ({
    name,
    required: required.has(name),
    ...fieldSchemaMetadata(openApi, child)
  }));
}

function fieldSchemaMetadata(openApi, schema) {
  const normalized = normalizeSchema(openApi, schema);
  return {
    type: normalized.type || (normalized.properties ? 'object' : 'object'),
    nullable: normalized.nullable === true,
    format: normalized.format,
    minLength: normalized.minLength,
    maxLength: normalized.maxLength,
    minimum: normalized.minimum,
    maximum: normalized.maximum,
    enum: normalized.enum
  };
}

function nestedFields(openApi, requestBody) {
  const schema = normalizeSchema(openApi, jsonSchemaFromRequestBody(requestBody));
  const fields = [];
  collectFields(openApi, schema, fields);
  return fields;
}

function collectFields(openApi, schema, fields, path = '', depth = 0, parentRequired = true) {
  if (!schema || depth > 8 || fields.length > 100) return;
  const normalized = normalizeSchema(openApi, schema);
  const properties = normalized.properties || {};
  const required = new Set(normalized.required || []);
  for (const [name, child] of Object.entries(properties)) {
    const childSchema = normalizeSchema(openApi, child);
    const fieldPath = path ? `${path}.${name}` : name;
    const isSchemaRequired = required.has(name);
    const isRequiredForPayload = parentRequired && isSchemaRequired;
    fields.push({
      name,
      path: fieldPath,
      required: isRequiredForPayload,
      schemaRequired: isSchemaRequired,
      ...fieldSchemaMetadata(openApi, child)
    });
    if (childSchema.type === 'array') {
      collectFields(openApi, childSchema.items || {}, fields, `${fieldPath}[]`, depth + 1, isRequiredForPayload);
    } else if (childSchema.properties) {
      collectFields(openApi, childSchema, fields, fieldPath, depth + 1, isRequiredForPayload);
    }
  }
}

function inferFixture(config) {
  const files = config.fixtures?.files || {};
  const name = files.smallPdf ? 'smallPdf' : Object.keys(files)[0];
  if (!name) return null;
  const fixture = resolveFixture(config, name);
  return fixture.ok ? fixture : null;
}

function valueForBusinessField(field, fixture) {
  const lower = field.name.toLowerCase();
  if (fixture) {
    if (lower.includes('nombre') || lower.includes('filename') || lower.includes('file') && lower.includes('name')) {
      return fixture.fileName;
    }
    if (lower === 'extension' || lower.includes('extension')) return fixture.extension;
    if (lower.includes('tamano') || lower.includes('size') || lower.includes('bytes')) return fixture.sizeBytes;
    if (lower.includes('hash') && lower.includes('sha')) return fixture.sha256;
  }
  if (lower.includes('numerochunks') || lower.includes('totalchunks') || lower.includes('chunks')) return 1;
  if (lower.includes('chunkindex')) return 0;
  if (lower === 'iddocumento' || (lower.startsWith('id') && lower.includes('documento'))) return 'DOC-1';
  if (lower === 'idempresa') return 1;
  if (lower === 'idmodulo') return 1;
  return undefined;
}

function buildRequestDefaults({ plan, openApi, config }) {
  const fixture = inferFixture(config);
  const defaults = {};
  const fields = [];

  for (const step of plan.steps || []) {
    const requestFields = nestedFields(openApi, step.requestBody);
    for (const field of requestFields) {
      fields.push({ ...field, step: step.name });
      if (!field.required) continue;
      if (Object.prototype.hasOwnProperty.call(config.requestDefaults || {}, field.name)) continue;
      const value = valueForBusinessField(field, fixture);
      if (value !== undefined) defaults[field.name] = value;
    }
  }

  return {
    defaults,
    fields,
    fixture: fixture ? {
      fileName: fixture.fileName,
      extension: fixture.extension,
      sizeBytes: fixture.sizeBytes,
      sha256: fixture.sha256,
      contentType: fixture.contentType
    } : null
  };
}

module.exports = {
  buildRequestDefaults,
  topLevelFields,
  valueForBusinessField
};
