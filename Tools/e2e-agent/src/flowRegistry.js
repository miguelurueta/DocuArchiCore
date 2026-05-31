const { ConfigError } = require('./config');
const { planAutoFlow } = require('./flowPlanner');
const { filterEndpoints, hasEndpointFilters } = require('./endpointFilter');

function resolveFlow({ flowName, endpoints, openApi, config, filters = {} }) {
  const requested = flowName || config.flow.defaultMode || 'auto';
  const scopedEndpoints = hasEndpointFilters(filters) ? filterEndpoints(endpoints, filters) : endpoints;
  if (hasEndpointFilters(filters) && scopedEndpoints.length === 0) {
    throw new ConfigError('No endpoints matched the provided flow filters');
  }

  if (requested === 'auto') {
    return planAutoFlow({ endpoints: scopedEndpoints, openApi, config, flowName: requested, filters });
  }

  const declared = config.flows?.[requested];
  if (!declared) {
    throw new ConfigError(`Flow not found: ${requested}`);
  }
  if (declared.mode === 'inferred') {
    return planAutoFlow({ endpoints: scopedEndpoints, openApi, config, flowName: requested, filters });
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
