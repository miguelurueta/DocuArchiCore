const { normalizeSchema } = require('./payloadFactory');

function actualType(value) {
  if (value === null) return 'null';
  if (Array.isArray(value)) return 'array';
  if (Number.isInteger(value)) return 'integer';
  return typeof value;
}

function isMissing(value) {
  return value === undefined || value === null || (typeof value === 'string' && value.trim() === '');
}

function pushError(errors, path, rule, expected, value, message) {
  errors.push({
    field: path || '$',
    rule,
    expected,
    actual: actualType(value),
    message
  });
}

function validateFormat(value, format) {
  if (typeof value !== 'string' || !format) return true;
  if (format === 'date' || format === 'date-time') return !Number.isNaN(Date.parse(value));
  if (format === 'uuid') return /^[0-9a-f]{8}-[0-9a-f]{4}-[1-5][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/i.test(value);
  if (format === 'email') return /^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(value);
  return true;
}

function validateType(openApi, schema, value, path, errors) {
  const normalized = normalizeSchema(openApi, schema);
  if (value === null && normalized.nullable === true) return;
  const type = normalized.type || (normalized.properties ? 'object' : undefined);
  if (!type) return;

  const valid =
    (type === 'integer' && Number.isInteger(value)) ||
    (type === 'number' && typeof value === 'number' && Number.isFinite(value)) ||
    (type === 'boolean' && typeof value === 'boolean') ||
    (type === 'string' && typeof value === 'string') ||
    (type === 'array' && Array.isArray(value)) ||
    (type === 'object' && value !== null && !Array.isArray(value) && typeof value === 'object');

  if (!valid) {
    pushError(errors, path, 'type', type, value, `El campo ${path || '$'} debe ser ${type} segun OpenAPI`);
  }
}

function validateSchema(openApi, schema, value, path = '$', errors = []) {
  const normalized = normalizeSchema(openApi, schema);
  if (!normalized || Object.keys(normalized).length === 0) return errors;

  if (value === null && normalized.nullable === true) return errors;
  validateType(openApi, normalized, value, path, errors);
  if (errors.some((error) => error.field === path && error.rule === 'type')) return errors;

  if (normalized.enum && !normalized.enum.includes(value)) {
    pushError(errors, path, 'enum', normalized.enum.join('|'), value, `El campo ${path} debe estar dentro del enum permitido`);
  }

  if (typeof value === 'string') {
    if (Number.isInteger(normalized.minLength) && value.length < normalized.minLength) {
      pushError(errors, path, 'minLength', normalized.minLength, value, `El campo ${path} no cumple minLength`);
    }
    if (Number.isInteger(normalized.maxLength) && value.length > normalized.maxLength) {
      pushError(errors, path, 'maxLength', normalized.maxLength, value, `El campo ${path} supera maxLength`);
    }
    if (normalized.format && !validateFormat(value, normalized.format)) {
      pushError(errors, path, 'format', normalized.format, value, `El campo ${path} no cumple format ${normalized.format}`);
    }
  }

  if (typeof value === 'number') {
    if (typeof normalized.minimum === 'number' && value < normalized.minimum) {
      pushError(errors, path, 'minimum', normalized.minimum, value, `El campo ${path} no cumple minimum`);
    }
    if (typeof normalized.maximum === 'number' && value > normalized.maximum) {
      pushError(errors, path, 'maximum', normalized.maximum, value, `El campo ${path} supera maximum`);
    }
  }

  if (Array.isArray(value)) {
    if (Number.isInteger(normalized.minItems) && value.length < normalized.minItems) {
      pushError(errors, path, 'minItems', normalized.minItems, value, `El campo ${path} no cumple minItems`);
    }
    value.forEach((item, index) => validateSchema(openApi, normalized.items || {}, item, `${path}[${index}]`, errors));
  }

  if (value && !Array.isArray(value) && typeof value === 'object') {
    const properties = normalized.properties || {};
    for (const requiredName of normalized.required || []) {
      if (isMissing(value[requiredName])) {
        pushError(errors, path === '$' ? requiredName : `${path}.${requiredName}`, 'required', 'present', value[requiredName], `El campo ${requiredName} es requerido segun OpenAPI`);
      }
    }
    for (const [name, childSchema] of Object.entries(properties)) {
      if (value[name] === undefined) continue;
      validateSchema(openApi, childSchema, value[name], path === '$' ? name : `${path}.${name}`, errors);
    }
  }

  return errors;
}

function jsonSchemaFromRequestBody(requestBody) {
  const content = requestBody?.content || {};
  return content['application/json']?.schema ||
    content['text/json']?.schema ||
    content['application/*+json']?.schema ||
    null;
}

module.exports = {
  actualType,
  isMissing,
  jsonSchemaFromRequestBody,
  validateSchema
};
