const test = require('node:test');
const assert = require('node:assert/strict');
const { loginDiagnostic, fingerprintLogin } = require('../src/loginDiagnostic');

test('account fingerprint identifies exact login context without depending on a password', () => {
  const identity = { company: 2, moduleId: 12, user: 'test.account' };
  assert.equal(fingerprintLogin({ ...identity, password: 'first-secret' }), fingerprintLogin({ ...identity, password: 'other-secret' }));
  assert.notEqual(fingerprintLogin(identity), fingerprintLogin({ ...identity, user: 'TEST.ACCOUNT' }));
  assert.notEqual(fingerprintLogin(identity), fingerprintLogin({ ...identity, company: 3 }));
  assert.match(fingerprintLogin(identity), /^[a-f0-9]{64}$/);
});

test('specific login failures expose only fixed categories, never sensitive suffixes', () => {
  const cases = [
    ['Usuario no encontrado. Verifica mayúsculas y minúsculas.', 'USER_CASE_MISMATCH'],
    ['Ups, esa contraseña no es válida.', 'PASSWORD_REJECTED'],
    ['Ups, usuario bloqueado.', 'USER_BLOCKED'],
    ['La desencriptación fue exitosa pero no devolvió datos.', 'DECRYPTED_PASSWORD_EMPTY'],
    ['Inconsistencia al intentar desencriptar: secret-key', 'PASSWORD_DECRYPTION_FAILED'],
    ['El usuario tiene acceso válido hasta secret-date', 'USER_ACCESS_EXPIRED'],
    ['Usuario no registrado (secret-user) secret-sql', 'USER_LOOKUP_FAILED'],
    ['Error consultando usuario gestión. secret-connection', 'USER_LOOKUP_ERROR'],
    ['Error al validar usuario. secret-detail', 'USER_VALIDATION_ERROR']
  ];
  for (const [message, reason] of cases) {
    const diagnostic = loginDiagnostic({ statusCode: 400, data: { message, errors: [{ Field: 'User/Password', Message: message }] } });
    assert.equal(diagnostic.reason, reason);
    assert.equal(JSON.stringify(diagnostic).includes('secret'), false);
  }
});

test('login diagnostics classify module and credential failures', () => {
  assert.equal(loginDiagnostic({ statusCode: 400, data: { message: 'El módulo no pertenece a la empresa seleccionada.' } }).reason, 'MODULE_COMPANY_MISMATCH');
  assert.deepEqual(loginDiagnostic({ statusCode: 400, data: { errors: [{ Field: 'User/Password' }] } }),
    { status: 400, reason: 'CREDENTIAL_VALIDATION_FAILED', fields: ['User/Password'] });
  assert.equal(loginDiagnostic({ statusCode: 200, data: { message: 'SECOND_FACTOR_REQUIRED' } }).reason, 'SECOND_FACTOR_REQUIRED');
});

test('login diagnostics discard tokens, raw exceptions and arbitrary field names', () => {
  const result = loginDiagnostic({ statusCode: 400, data: { message: 'secret-password', data: { token: 'secret-token' },
    errors: [{ Field: 'General', Message: 'secret-connection-string' }, { Field: 'secret-field-name' }] } });
  assert.deepEqual(result, { status: 400, reason: 'LOGIN_INTERNAL_ERROR', fields: ['General'] });
  assert.equal(JSON.stringify(result).includes('secret'), false);
});
