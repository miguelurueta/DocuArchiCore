const { ConfigError } = require('./config');

function normalizeLoadOptions(config, options = {}) {
  const defaults = config.load || {};
  const users = Number(options.users ?? defaults.defaultUsers ?? 3);
  const iterations = Number(options.iterations ?? defaults.defaultIterations ?? 5);
  const durationSeconds = options.duration ? Number(options.durationSeconds || options.duration) : null;
  const rampUpSeconds = Number(options.rampUp ?? defaults.defaultRampUpSeconds ?? 0);
  const requestDelayMs = Number(options.requestDelayMs ?? defaults.defaultRequestDelayMs ?? 0);
  const timeoutMs = Number(options.timeoutMs ?? defaults.timeoutMs ?? 30000);
  const maxFailures = Number(options.maxFailures ?? defaults.maxFailures ?? 0);
  const maxUsersWithoutForce = Number(defaults.maxUsersWithoutForce ?? 20);
  const maxIterationsWithoutForce = Number(defaults.maxIterationsWithoutForce ?? 100);

  if (!Number.isFinite(users) || users <= 0) throw new ConfigError('load users must be greater than zero');
  if (!Number.isFinite(iterations) || iterations <= 0) throw new ConfigError('load iterations must be greater than zero');
  if (durationSeconds != null && (!Number.isFinite(durationSeconds) || durationSeconds <= 0)) {
    throw new ConfigError('load duration must be greater than zero');
  }
  if (!Number.isFinite(rampUpSeconds) || rampUpSeconds < 0) throw new ConfigError('load ramp-up must be zero or greater');
  if (!Number.isFinite(requestDelayMs) || requestDelayMs < 0) throw new ConfigError('load request-delay-ms must be zero or greater');
  if (!Number.isFinite(timeoutMs) || timeoutMs <= 0) throw new ConfigError('load timeout-ms must be greater than zero');
  if (!Number.isFinite(maxFailures) || maxFailures < 0) throw new ConfigError('load max-failures must be zero or greater');

  return {
    users,
    iterations,
    durationSeconds,
    rampUpSeconds,
    requestDelayMs,
    timeoutMs,
    maxFailures,
    stopOnError: options.stopOnError === true || defaults.stopOnError === true,
    authPerUser: options.authPerUser === true || defaults.authPerUser === true,
    authProfiles: [...new Set((options.authProfiles || defaults.authProfiles || []).map((item) => String(item).trim()).filter(Boolean))],
    allowMutations: options.allowMutations === true || defaults.allowMutations === true,
    allowDestructiveMethods: options.allowDestructiveMethods === true || defaults.allowDestructiveMethods === true,
    force: options.force === true,
    maxUsersWithoutForce,
    maxIterationsWithoutForce
  };
}

function validateLoadGuards(loadOptions) {
  const failures = [];
  if (!loadOptions.force && loadOptions.users > loadOptions.maxUsersWithoutForce) {
    failures.push({
      classification: 'load_guard_blocked',
      reason: `users_exceeds_limit:${loadOptions.users}>${loadOptions.maxUsersWithoutForce}`,
      suggestion: 'Use --force only after validating the risk.'
    });
  }
  if (!loadOptions.force && loadOptions.iterations > loadOptions.maxIterationsWithoutForce) {
    failures.push({
      classification: 'load_guard_blocked',
      reason: `iterations_exceeds_limit:${loadOptions.iterations}>${loadOptions.maxIterationsWithoutForce}`,
      suggestion: 'Use --force only after validating the risk.'
    });
  }
  if (loadOptions.authPerUser && loadOptions.authProfiles.length < loadOptions.users) {
    failures.push({
      classification: 'load_guard_blocked',
      reason: `auth_profiles_insufficient:${loadOptions.authProfiles.length}<${loadOptions.users}`,
      suggestion: 'Configure load.authProfiles with one distinct local profile alias per virtual user.'
    });
  }
  return {
    ok: failures.length === 0,
    failures
  };
}

module.exports = {
  normalizeLoadOptions,
  validateLoadGuards
};
