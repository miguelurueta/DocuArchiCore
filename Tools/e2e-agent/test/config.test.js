const assert = require('node:assert/strict');
const test = require('node:test');
const { validateConfig, configForAuthProfile, resolveEnvPlaceholders, ConfigError } = require('../src/config');

function validConfig() {
  return {
    baseUrl: 'http://localhost:5022',
    openApiUrl: '/swagger/v1/swagger.json',
    auth: {
      loginUrl: '/api/accout/ValidaUserAplicacion',
      method: 'POST',
      tokenPath: 'data.token',
      body: {
        User: 'user',
        Password: 'password'
      }
    },
    probe: {
      includeMethods: ['GET', 'POST'],
      timeoutMs: 1000
    }
  };
}

test('validateConfig accepts complete config and normalizes defaults', () => {
  const config = validConfig();
  validateConfig(config);
  assert.equal(config.auth.method, 'POST');
  assert.equal(config.probe.allowDestructiveMethods, false);
  assert.equal(config.probe.defaultRequiresAuth, true);
  assert.equal(config.contractValidation.enabled, false);
  assert.equal(config.openApiCache.ttlMinutes, 5);
  assert.equal(config.rateLimit.requestsPerSecond, 5);
  assert.equal(config.circuitBreaker.maxConsecutiveFailures, 5);
});

test('validateConfig fails on missing baseUrl', () => {
  const config = validConfig();
  delete config.baseUrl;
  assert.throws(() => validateConfig(config), ConfigError);
});

test('resolveEnvPlaceholders resolves environment variables', () => {
  process.env.E2E_AGENT_TEST_USER = 'qa-user';
  const resolved = resolveEnvPlaceholders({ user: '${E2E_AGENT_TEST_USER}' });
  assert.equal(resolved.user, 'qa-user');
  delete process.env.E2E_AGENT_TEST_USER;
});

test('resolveEnvPlaceholders fails when required env var is missing', () => {
  delete process.env.E2E_AGENT_TEST_MISSING;
  assert.throws(
    () => resolveEnvPlaceholders({ user: '${E2E_AGENT_TEST_MISSING}' }),
    ConfigError
  );
});

test('configForAuthProfile overlays local auth body without changing base config', () => {
  const config = validConfig();
  config.authProfiles = { readonly: { body: { User: 'readonly-user', Password: 'readonly-password' } } };
  const resolved = configForAuthProfile(config, 'readonly');
  assert.equal(resolved.auth.body.User, 'readonly-user');
  assert.equal(config.auth.body.User, 'user');
});

test('validateConfig rejects a load profile alias that is not declared locally', () => {
  const config = validConfig();
  config.authProfiles = { readonly: { body: { User: 'readonly-user' } } };
  config.load = { authProfiles: ['missing-profile'] };
  assert.throws(() => validateConfig(config), /unknown auth profile: missing-profile/);
});
