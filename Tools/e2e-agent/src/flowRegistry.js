const { ConfigError } = require('./config');
const { planAutoFlow } = require('./flowPlanner');

function resolveFlow({ flowName, endpoints, openApi, config }) {
  const requested = flowName || config.flow.defaultMode || 'auto';
  if (requested === 'auto') {
    return planAutoFlow({ endpoints, openApi, config, flowName: requested });
  }

  const declared = config.flows?.[requested];
  if (!declared) {
    throw new ConfigError(`Flow not found: ${requested}`);
  }
  if (declared.mode === 'inferred') {
    return planAutoFlow({ endpoints, openApi, config, flowName: requested });
  }
  if (!Array.isArray(declared.steps) || declared.steps.length === 0) {
    throw new ConfigError(`Flow '${requested}' must define steps`);
  }

  const steps = declared.steps.map((step, index) => {
    if (!step.method || !step.path) {
      throw new ConfigError(`Flow '${requested}' step ${index + 1} must define method and path`);
    }
    const method = String(step.method).toUpperCase();
    return {
      ...step,
      name: step.name || `step-${index + 1}`,
      method,
      mutating: ['POST', 'PUT', 'PATCH'].includes(method),
      destructive: method === 'DELETE',
      requiresAuth: step.requiresAuth !== false,
      inputs: step.inputs || [],
      outputs: Object.keys(step.save || {})
    };
  });

  return {
    flow: requested,
    mode: 'declared',
    status: 'planned',
    confidence: 1,
    steps,
    missingInputs: [],
    warnings: [],
    recommendations: []
  };
}

module.exports = {
  resolveFlow
};
