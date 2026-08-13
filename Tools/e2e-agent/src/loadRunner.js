const crypto = require('node:crypto');
const { runProbe } = require('./probeRunner');
const { runFlow } = require('./flowRunner');
const { mergeInputDefaults } = require('./flowInputFile');
const { runLoadSchedule } = require('./loadScheduler');

function clone(value) {
  return JSON.parse(JSON.stringify(value || {}));
}

function replacePlaceholders(value, context) {
  if (typeof value === 'string') {
    const fullRangeMatch = /^\{\{\s*range:(-?\d+):(-?\d+)\s*\}\}$/i.exec(value);
    if (fullRangeMatch) {
      return valueFromRange(Number(fullRangeMatch[1]), Number(fullRangeMatch[2]), context);
    }
    return value.replace(/\{\{([^}]+)\}\}/g, (_, name) => {
      const key = String(name).trim();
      if (key === 'uuid') return crypto.randomUUID();
      if (key === 'randomNumber') return String(Math.floor(Math.random() * 1000000));
      const rangeMatch = /^range:(-?\d+):(-?\d+)$/i.exec(key);
      if (rangeMatch) {
        return String(valueFromRange(Number(rangeMatch[1]), Number(rangeMatch[2]), context));
      }
      return context[key] == null ? `{{${key}}}` : String(context[key]);
    });
  }
  if (Array.isArray(value)) return value.map((item) => replacePlaceholders(item, context));
  if (value && typeof value === 'object') {
    return Object.fromEntries(Object.entries(value).map(([key, child]) => [key, replacePlaceholders(child, context)]));
  }
  return value;
}

function valueFromRange(start, end, context) {
  const min = Math.min(start, end);
  const max = Math.max(start, end);
  const size = max - min + 1;
  const sequence = Math.max(1, Number(context.sequence || 1));
  const offset = (sequence - 1) % size;
  return start <= end ? min + offset : max - offset;
}

function configForIteration(config, inputData, context) {
  const next = clone(config);
  if (inputData) mergeInputDefaults(next, replacePlaceholders(inputData, context));
  next.defaults = replacePlaceholders(next.defaults || {}, context);
  next.requestDefaults = replacePlaceholders(next.requestDefaults || {}, context);
  return next;
}

async function runFlowLoad({ plan, openApi, config, httpClient, token, tokenResolver, inputData, loadOptions, runtime = {} }) {
  return runLoadSchedule({
    loadOptions,
    iterationFn: async ({ virtualUserId, iteration, sequence, requestId }) => {
      const resolvedAuth = tokenResolver
        ? await tokenResolver({ virtualUserId })
        : { token, authProfile: null };
      const context = {
        runId: runtime.runId,
        timestamp: new Date().toISOString(),
        virtualUserId,
        iteration,
        sequence,
        requestId
      };
      const iterationConfig = configForIteration(config, inputData, context);
      iterationConfig.requestDefaults = {
        ...(iterationConfig.requestDefaults || {}),
        requestId,
        RequestId: requestId
      };
      const result = await runFlow({
        plan,
        openApi,
        config: iterationConfig,
        httpClient,
        token: resolvedAuth.token,
        options: {
          env: iterationConfig.environment,
          allowMutations: loadOptions.allowMutations,
          allowDestructive: loadOptions.allowDestructiveMethods,
          rateLimiter: runtime.rateLimiter,
          circuitBreaker: runtime.circuitBreaker
        }
      });
      return {
        identity: { authProfile: resolvedAuth.authProfile || null, isolated: Boolean(tokenResolver) },
        flowResult: result,
        items: (result.executedSteps || []).map((step) => ({
          ...step,
          virtualUserId,
          iteration,
          requestId
        }))
      };
    }
  });
}

async function runProbeLoad({ endpoints, openApi, config, httpClient, token, tokenResolver, loadOptions, runtime = {} }) {
  return runLoadSchedule({
    loadOptions,
    iterationFn: async ({ virtualUserId, iteration, requestId }) => {
      const resolvedAuth = tokenResolver
        ? await tokenResolver({ virtualUserId })
        : { token, authProfile: null };
      const results = await runProbe({
        endpoints,
        openApi,
        config,
        httpClient,
        token: resolvedAuth.token,
        dryRun: false,
        runtime: {
          rateLimiter: runtime.rateLimiter,
          circuitBreaker: runtime.circuitBreaker
        }
      });
      return {
        identity: { authProfile: resolvedAuth.authProfile || null, isolated: Boolean(tokenResolver) },
        items: results.map((item) => ({
          ...item,
          virtualUserId,
          iteration,
          requestId
        }))
      };
    }
  });
}

module.exports = {
  replacePlaceholders,
  configForIteration,
  runFlowLoad,
  runProbeLoad
};
