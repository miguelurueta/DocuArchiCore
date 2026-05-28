const JWT_REGEX = /\beyJ[A-Za-z0-9_-]+?\.[A-Za-z0-9_-]+?\.[A-Za-z0-9_-]+/g;
const CONNECTION_STRING_REGEX = /\b(Server|Data Source|Host)=([^;\r\n]+)(;[^ \r\n]*)?/gi;
const SENSITIVE_KEYS = new Set([
  'password',
  'authorization',
  'cookie',
  'set-cookie',
  'setcookie',
  'connectionstring',
  'connectionstrings',
  'token',
  'jwt'
]);

function maskToken(value) {
  if (typeof value !== 'string') return value;
  if (value.length <= 12) return '***masked';
  return `${value.slice(0, 8)}...masked`;
}

function isSensitiveKey(key) {
  return SENSITIVE_KEYS.has(String(key || '').toLowerCase().replace(/[_-]/g, ''));
}

function maskString(value) {
  return String(value)
    .replace(JWT_REGEX, (match) => maskToken(match))
    .replace(CONNECTION_STRING_REGEX, '$1=...masked');
}

function mask(value, keyHint) {
  if (isSensitiveKey(keyHint)) {
    return keyHint && String(keyHint).toLowerCase().includes('authorization')
      ? 'Bearer ...masked'
      : '***masked';
  }

  if (Array.isArray(value)) {
    return value.map((item) => mask(item));
  }

  if (value && typeof value === 'object') {
    return Object.fromEntries(
      Object.entries(value).map(([key, child]) => [key, mask(child, key)])
    );
  }

  if (typeof value === 'string') {
    return maskString(value);
  }

  return value;
}

module.exports = {
  mask,
  maskString,
  maskToken,
  isSensitiveKey
};
