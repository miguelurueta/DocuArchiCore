const { jsonSchemaFromRequestBody, validateSchema, isMissing } = require('./schemaValidator');

function validateParameter(openApi, param, value, errors) {
  if (param.required && isMissing(value)) {
    errors.push({
      field: param.name,
      in: param.in,
      rule: 'required',
      expected: 'present',
      actual: value === null ? 'null' : typeof value,
      message: `El parametro ${param.name} es requerido segun OpenAPI`
    });
    return;
  }
  if (isMissing(value)) return;
  const before = errors.length;
  validateSchema(openApi, param.schema || {}, value, param.name, errors);
  for (const error of errors.slice(before)) {
    error.in = param.in;
  }
}

function validateStepInput({ step, openApi, pathParamValues = {}, queryParamValues = {}, body }) {
  const errors = [];

  for (const param of step.pathParams || []) {
    validateParameter(openApi, { ...param, in: 'path', required: true }, pathParamValues[param.name], errors);
  }

  for (const param of step.queryParams || []) {
    validateParameter(openApi, { ...param, in: 'query' }, queryParamValues[param.name], errors);
  }

  const bodySchema = jsonSchemaFromRequestBody(step.requestBody);
  if (bodySchema && body !== undefined) {
    const before = errors.length;
    validateSchema(openApi, bodySchema, body, '$', errors);
    for (const error of errors.slice(before)) {
      error.in = 'body';
    }
  }

  return {
    valid: errors.length === 0,
    classification: errors.length ? 'client_validation_failed' : 'passed',
    errors
  };
}

module.exports = {
  validateStepInput
};
