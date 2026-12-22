const { joinUrl, getByPath } = require('./utils');

class AuthError extends Error {
  constructor(message, details = {}) {
    super(message);
    this.name = 'AuthError';
    this.details = details;
  }
}

async function login(config, httpClient) {
  const auth = config.auth;
  const maxAttempts = auth.transportRetryAttempts || 3;
  let response;

  for (let attempt = 1; attempt <= maxAttempts; attempt += 1) {
    response = await httpClient.request({
      method: auth.method || 'POST',
      url: joinUrl(config.baseUrl, auth.loginUrl),
      headers: { 'Content-Type': 'application/json' },
      data: auth.body || {}
    });

    if (response.ok || response.statusCode !== 0 || attempt === maxAttempts) {
      break;
    }

    await new Promise((resolve) => setTimeout(resolve, 500 * attempt));
  }

  if (!response.ok || response.statusCode >= 400) {
    throw new AuthError(`Login failed with HTTP ${response.statusCode}`, { response });
  }

  const token = getByPath(response.data, auth.tokenPath);
  if (!token || typeof token !== 'string') {
    throw new AuthError(`Token not found at path '${auth.tokenPath}'`, { response });
  }

  return {
    token,
    statusCode: response.statusCode,
    durationMs: response.durationMs
  };
}

module.exports = {
  AuthError,
  login
};
