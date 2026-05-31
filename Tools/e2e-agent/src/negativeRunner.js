const { runFlow } = require('./flowRunner');

function clone(value) {
  return JSON.parse(JSON.stringify(value));
}

function firstField(input, predicate) {
  return fieldsFromInput(input).find((field) => field.editable !== false && predicate(field));
}

function inferType(value) {
  if (Array.isArray(value)) return 'array';
  if (value !== null && typeof value === 'object') return 'object';
  if (Number.isInteger(value)) return 'integer';
  return typeof value;
}

function fieldsFromInput(input) {
  if ((input.allFields || []).length) return input.allFields;
  return Object.entries(input.requestDefaults || {}).map(([name, value]) => ({
    name,
    path: name,
    type: inferType(value),
    required: true,
    editable: true,
    source: 'requestDefaults'
  }));
}

function setInputValue(input, field, value) {
  const next = clone(input);
  if (Object.prototype.hasOwnProperty.call(next.requestDefaults || {}, field.name)) {
    next.requestDefaults[field.name] = value;
    return next;
  }
  if (Object.prototype.hasOwnProperty.call(next.optionalRequestDefaults || {}, field.name)) {
    next.optionalRequestDefaults[field.name] = value;
    return next;
  }
  next.requestDefaults = { ...(next.requestDefaults || {}), [field.name]: value };
  return next;
}

function deleteInputValue(input, field) {
  const next = clone(input);
  if (next.requestDefaults) delete next.requestDefaults[field.name];
  if (next.optionalRequestDefaults) delete next.optionalRequestDefaults[field.name];
  return next;
}

function longValue(field) {
  const max = Number(field.maxLength || field.maximum || 256);
  return 'X'.repeat(Math.max(1, max + 10));
}

function invalidTypeValue(field) {
  if (field.type === 'integer' || field.type === 'number') return 'invalid-number';
  if (field.type === 'boolean') return 'invalid-boolean';
  if (field.type === 'array') return 'invalid-array';
  if (field.type === 'object') return 'invalid-object';
  return 12345;
}

function buildNegativeCases(input) {
  const cases = [];
  const required = firstField(input, (field) => field.required === true && Object.prototype.hasOwnProperty.call(input.requestDefaults || {}, field.name));
  if (required) {
    cases.push({
      name: `required_missing_${required.name}`,
      description: `Remueve requerido ${required.name}`,
      expectedClassifications: ['client_validation_failed', 'business_or_validation'],
      input: deleteInputValue(input, required)
    });
  }

  const typed = firstField(input, (field) => ['integer', 'number', 'boolean', 'array', 'object', 'string'].includes(field.type || ''));
  if (typed) {
    cases.push({
      name: `invalid_type_${typed.name}`,
      description: `Envia tipo invalido para ${typed.name}`,
      expectedClassifications: ['client_validation_failed', 'business_or_validation'],
      input: setInputValue(input, typed, invalidTypeValue(typed))
    });
  }

  const bounded = firstField(input, (field) => field.type === 'string' && (field.maxLength || field.maximum));
  if (bounded) {
    cases.push({
      name: `max_length_${bounded.name}`,
      description: `Supera limite de longitud para ${bounded.name}`,
      expectedClassifications: ['client_validation_failed', 'business_or_validation'],
      input: setInputValue(input, bounded, longValue(bounded))
    });
  }

  const fallbackText = cases.some((item) => item.name.startsWith('max_length_'))
    ? null
    : firstField(input, (field) => field.type === 'string');
  if (fallbackText) {
    cases.push({
      name: `long_text_${fallbackText.name}`,
      description: `Envia texto largo para ${fallbackText.name}`,
      expectedClassifications: ['client_validation_failed', 'business_or_validation'],
      input: setInputValue(input, fallbackText, 'X'.repeat(512))
    });
  }

  return cases;
}

function mergeCaseInput(config, input) {
  return {
    ...config,
    requestDefaults: {
      ...(config.requestDefaults || {}),
      ...(input.requestDefaults || {}),
      ...(input.optionalRequestDefaults || {}),
      ...(input.payloadOverrides || {})
    }
  };
}

function classifyNegativeResult(result) {
  const classifications = (result.executedSteps || []).map((step) => step.classification);
  if (classifications.includes('client_validation_failed')) return 'passed_negative';
  if (classifications.includes('business_or_validation')) return 'passed_negative';
  if (classifications.includes('unexpected_500')) return 'failed_negative_unexpected_500';
  if (result.status === 'failed') return 'failed_negative';
  return 'warning_negative_not_rejected';
}

async function runNegativeCases({ plan, openApi, config, httpClient, token, input, options = {} }) {
  const cases = buildNegativeCases(input);
  const results = [];
  for (const testCase of cases) {
    const caseConfig = mergeCaseInput(config, testCase.input);
    const flowResult = await runFlow({
      plan,
      openApi,
      config: caseConfig,
      httpClient,
      token,
      options
    });
    results.push({
      name: testCase.name,
      description: testCase.description,
      expectedClassifications: testCase.expectedClassifications,
      classification: classifyNegativeResult(flowResult),
      status: flowResult.status,
      executedSteps: flowResult.executedSteps,
      failures: flowResult.failures,
      warnings: flowResult.warnings
    });
  }
  return {
    mode: 'negative',
    total: results.length,
    passed: results.filter((item) => item.classification === 'passed_negative').length,
    warnings: results.filter((item) => item.classification === 'warning_negative_not_rejected').length,
    failed: results.filter((item) => item.classification.startsWith('failed_negative')).length,
    cases: results
  };
}

module.exports = {
  buildNegativeCases,
  runNegativeCases
};
