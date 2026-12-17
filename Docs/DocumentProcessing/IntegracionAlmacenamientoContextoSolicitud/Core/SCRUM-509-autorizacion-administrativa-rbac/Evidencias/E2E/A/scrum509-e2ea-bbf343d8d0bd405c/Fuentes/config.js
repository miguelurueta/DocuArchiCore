const fs = require('node:fs');
const path = require('node:path');
const dotenv = require('dotenv');

dotenv.config();
dotenv.config({ path: path.resolve(__dirname, '..', '.env') });

const VALID_METHODS = new Set(['GET', 'POST', 'PUT', 'DELETE', 'PATCH']);

class ConfigError extends Error {
  constructor(message) {
    super(message);
    this.name = 'ConfigError';
  }
}

function resolveEnvPlaceholders(value) {
  if (typeof value === 'string') {
    return value.replace(/\$\{([A-Z0-9_]+)\}/gi, (_, name) => {
      const resolved = process.env[name];
      if (resolved == null || resolved === '') {
        throw new ConfigError(`Missing required environment variable: ${name}`);
      }
      return resolved;
    });
  }

  if (Array.isArray(value)) {
    return value.map(resolveEnvPlaceholders);
  }

  if (value && typeof value === 'object') {
    return Object.fromEntries(
      Object.entries(value).map(([key, child]) => [key, resolveEnvPlaceholders(child)])
    );
  }

  return value;
}

function loadConfig(configPath) {
  if (!configPath) {
    throw new ConfigError('Missing --config path');
  }

  const absolutePath = path.resolve(process.cwd(), configPath);
  if (!fs.existsSync(absolutePath)) {
    throw new ConfigError(`Config file not found: ${absolutePath}`);
  }

  let parsed;
  try {
    parsed = JSON.parse(fs.readFileSync(absolutePath, 'utf8'));
  } catch (error) {
    throw new ConfigError(`Invalid config JSON: ${error.message}`);
  }

  const config = resolveEnvPlaceholders(parsed);
  validateConfig(config);
  return config;
}

function validateConfig(config) {
  if (!config || typeof config !== 'object') throw new ConfigError('Config is required');
  if (!config.baseUrl) throw new ConfigError('baseUrl is required');
  if (!config.openApiUrl) throw new ConfigError('openApiUrl is required');
  if (!config.auth || typeof config.auth !== 'object') throw new ConfigError('auth config is required');
  if (!config.auth.loginUrl) throw new ConfigError('auth.loginUrl is required');
  if (!config.auth.tokenPath) throw new ConfigError('auth.tokenPath is required');

  const method = String(config.auth.method || 'POST').toUpperCase();
  if (!VALID_METHODS.has(method)) throw new ConfigError(`Invalid auth.method: ${config.auth.method}`);
  config.auth.method = method;

  config.probe = config.probe || {};
  const includeMethods = config.probe.includeMethods;
  if (!Array.isArray(includeMethods) || includeMethods.length === 0) {
    throw new ConfigError('probe.includeMethods must include at least one HTTP method');
  }

  config.probe.includeMethods = includeMethods.map((item) => {
    const normalized = String(item).toUpperCase();
    if (!VALID_METHODS.has(normalized)) throw new ConfigError(`Invalid probe method: ${item}`);
    return normalized;
  });

  const timeoutMs = Number(config.probe.timeoutMs ?? 15000);
  if (!Number.isFinite(timeoutMs) || timeoutMs <= 0) {
    throw new ConfigError('probe.timeoutMs must be greater than zero');
  }
  config.probe.timeoutMs = timeoutMs;
  config.probe.maxEndpoints = Number(config.probe.maxEndpoints || 0);
  config.probe.requestDelayMs = Number(config.probe.requestDelayMs || 0);
  config.probe.allowDestructiveMethods = config.probe.allowDestructiveMethods === true;
  config.probe.defaultRequiresAuth = config.probe.defaultRequiresAuth !== false;
  config.probe.failOnUnexpected500 = config.probe.failOnUnexpected500 !== false;
  config.probe.denylistEndpoints = config.probe.denylistEndpoints || [];
  config.probe.allowlistEndpoints = config.probe.allowlistEndpoints || [];

  config.flow = config.flow || {};
  config.flow.allowMutations = config.flow.allowMutations === true;
  config.flow.allowDestructiveMethods = config.flow.allowDestructiveMethods === true;
  config.flow.defaultMode = config.flow.defaultMode || 'auto';
  config.flow.maxSteps = Number(config.flow.maxSteps || 25);
  config.flow.stopOnFailure = config.flow.stopOnFailure !== false;
  config.flow.requestDelayMs = Number(config.flow.requestDelayMs || 0);
  if (!Number.isFinite(config.flow.maxSteps) || config.flow.maxSteps <= 0) {
    throw new ConfigError('flow.maxSteps must be greater than zero');
  }
  if (!Number.isFinite(config.flow.requestDelayMs) || config.flow.requestDelayMs < 0) {
    throw new ConfigError('flow.requestDelayMs must be zero or greater');
  }
  config.flows = config.flows || {};
  config.authProfiles = config.authProfiles || {};
  if (!config.authProfiles || typeof config.authProfiles !== 'object' || Array.isArray(config.authProfiles)) {
    throw new ConfigError('authProfiles must be an object');
  }
  for (const [alias, profile] of Object.entries(config.authProfiles)) {
    if (!alias.trim() || !profile || typeof profile !== 'object' || Array.isArray(profile)) {
      throw new ConfigError('authProfiles entries must be objects with a non-empty alias');
    }
    if (profile.body != null && (typeof profile.body !== 'object' || Array.isArray(profile.body))) {
      throw new ConfigError(`authProfiles.${alias}.body must be an object`);
    }
  }
  config.fixtures = config.fixtures || { files: {} };
  config.fixtures.files = config.fixtures.files || {};
  config.defaults = config.defaults || {};
  config.requestDefaults = config.requestDefaults || {};
  config.businessRules = config.businessRules || [];
  if (!Array.isArray(config.businessRules)) {
    throw new ConfigError('businessRules must be an array');
  }

  config.contractValidation = config.contractValidation || {};
  config.contractValidation.enabled = config.contractValidation.enabled === true;
  config.contractValidation.requireMeta = config.contractValidation.requireMeta === true;
  config.contractValidation.requireErrors = config.contractValidation.requireErrors === true;
  config.contractValidation.appResponseShape = config.contractValidation.appResponseShape !== false;

  config.openApiCache = config.openApiCache || {};
  config.openApiCache.enabled = config.openApiCache.enabled === true;
  config.openApiCache.ttlMinutes = Number(config.openApiCache.ttlMinutes ?? 5);
  if (!Number.isFinite(config.openApiCache.ttlMinutes) || config.openApiCache.ttlMinutes <= 0) {
    throw new ConfigError('openApiCache.ttlMinutes must be greater than zero');
  }

  config.rateLimit = config.rateLimit || {};
  config.rateLimit.enabled = config.rateLimit.enabled === true;
  config.rateLimit.requestsPerSecond = Number(config.rateLimit.requestsPerSecond || 5);
  config.rateLimit.burst = Number(config.rateLimit.burst || 0);
  if (!Number.isFinite(config.rateLimit.requestsPerSecond) || config.rateLimit.requestsPerSecond <= 0) {
    throw new ConfigError('rateLimit.requestsPerSecond must be greater than zero');
  }
  if (!Number.isFinite(config.rateLimit.burst) || config.rateLimit.burst < 0) {
    throw new ConfigError('rateLimit.burst must be zero or greater');
  }

  config.circuitBreaker = config.circuitBreaker || {};
  config.circuitBreaker.enabled = config.circuitBreaker.enabled === true;
  config.circuitBreaker.maxConsecutiveFailures = Number(config.circuitBreaker.maxConsecutiveFailures || 5);
  if (!Number.isFinite(config.circuitBreaker.maxConsecutiveFailures) || config.circuitBreaker.maxConsecutiveFailures <= 0) {
    throw new ConfigError('circuitBreaker.maxConsecutiveFailures must be greater than zero');
  }

  config.load = config.load || {};
  config.load.defaultUsers = Number(config.load.defaultUsers ?? 3);
  config.load.defaultIterations = Number(config.load.defaultIterations ?? 5);
  config.load.maxUsersWithoutForce = Number(config.load.maxUsersWithoutForce ?? 20);
  config.load.maxIterationsWithoutForce = Number(config.load.maxIterationsWithoutForce ?? 100);
  config.load.defaultRampUpSeconds = Number(config.load.defaultRampUpSeconds ?? 0);
  config.load.defaultRequestDelayMs = Number(config.load.defaultRequestDelayMs ?? 0);
  config.load.authPerUser = config.load.authPerUser === true;
  config.load.authProfiles = config.load.authProfiles || [];
  if (!Array.isArray(config.load.authProfiles) || config.load.authProfiles.some((alias) => typeof alias !== 'string' || !alias.trim())) {
    throw new ConfigError('load.authProfiles must be an array of non-empty aliases');
  }
  for (const alias of config.load.authProfiles) {
    if (!config.authProfiles[alias]) {
      throw new ConfigError(`load.authProfiles references an unknown auth profile: ${alias}`);
    }
  }
  config.load.stopOnError = config.load.stopOnError === true;
  config.load.maxFailures = Number(config.load.maxFailures ?? 0);
  config.load.allowMutations = config.load.allowMutations === true;
  config.load.allowDestructiveMethods = config.load.allowDestructiveMethods === true;
  config.load.failOnUnexpected500 = config.load.failOnUnexpected500 !== false;
  config.load.failOnTimeout = config.load.failOnTimeout !== false;
  config.load.timeoutMs = Number(config.load.timeoutMs ?? 30000);
  if (!Number.isFinite(config.load.defaultUsers) || config.load.defaultUsers <= 0) throw new ConfigError('load.defaultUsers must be greater than zero');
  if (!Number.isFinite(config.load.defaultIterations) || config.load.defaultIterations <= 0) throw new ConfigError('load.defaultIterations must be greater than zero');
  if (!Number.isFinite(config.load.maxUsersWithoutForce) || config.load.maxUsersWithoutForce <= 0) throw new ConfigError('load.maxUsersWithoutForce must be greater than zero');
  if (!Number.isFinite(config.load.maxIterationsWithoutForce) || config.load.maxIterationsWithoutForce <= 0) throw new ConfigError('load.maxIterationsWithoutForce must be greater than zero');
  if (!Number.isFinite(config.load.defaultRampUpSeconds) || config.load.defaultRampUpSeconds < 0) throw new ConfigError('load.defaultRampUpSeconds must be zero or greater');
  if (!Number.isFinite(config.load.defaultRequestDelayMs) || config.load.defaultRequestDelayMs < 0) throw new ConfigError('load.defaultRequestDelayMs must be zero or greater');
  if (!Number.isFinite(config.load.maxFailures) || config.load.maxFailures < 0) throw new ConfigError('load.maxFailures must be zero or greater');
  if (!Number.isFinite(config.load.timeoutMs) || config.load.timeoutMs <= 0) throw new ConfigError('load.timeoutMs must be greater than zero');
}

function configForAuthProfile(config, alias) {
  if (!alias) return config;
  const profile = config.authProfiles?.[alias];
  if (!profile) throw new ConfigError(`auth profile not found: ${alias}`);
  return {
    ...config,
    auth: {
      ...config.auth,
      ...profile,
      body: {
        ...(config.auth?.body || {}),
        ...(profile.body || {})
      }
    }
  };
}

module.exports = {
  ConfigError,
  loadConfig,
  validateConfig,
  configForAuthProfile,
  resolveEnvPlaceholders,
  VALID_METHODS
};
