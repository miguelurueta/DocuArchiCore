// Never retain raw authentication responses: they can contain tokens or exceptions.
const { createHash } = require('node:crypto');

function fingerprintLogin({ company, moduleId, user }) {
  return createHash('sha256').update(JSON.stringify([company, moduleId, user])).digest('hex');
}
function loginDiagnostic(response) {
  const body = response?.data;
  const errors = body?.errors ?? body?.Errors;
  const allowedFields = new Set(['IdEmpresa', 'IdModulo', 'User', 'Password', 'User/Password', 'System', 'InicioSesion', 'General']);
  const fields = Array.isArray(errors)
    ? errors.map(e => e?.Field ?? e?.field).filter(f => allowedFields.has(f))
    : Object.keys(errors || {}).filter(f => allowedFields.has(f));
  const message = body?.message ?? body?.Message;
  const reasons = new Map([
    ['El módulo no existe o no se pudo obtener.', 'MODULE_UNAVAILABLE'],
    ['El módulo no pertenece a la empresa seleccionada.', 'MODULE_COMPANY_MISMATCH'],
    ['El módulo se encuentra deshabilitado.', 'MODULE_DISABLED'],
    ['Error de validación', 'INPUT_VALIDATION'],
    ['SECOND_FACTOR_REQUIRED', 'SECOND_FACTOR_REQUIRED']
    ,['Usuario no encontrado. Verifica mayúsculas y minúsculas.', 'USER_CASE_MISMATCH']
    ,['Ups, esa contraseña no es válida.', 'PASSWORD_REJECTED']
    ,['Ups, usuario bloqueado.', 'USER_BLOCKED']
    ,['La desencriptación fue exitosa pero no devolvió datos.', 'DECRYPTED_PASSWORD_EMPTY']
  ]);
  let reason = reasons.get(message);
  if (!reason && fields.includes('User/Password') && typeof message === 'string') {
    // Classify only; never retain the suffix, which can contain usernames or raw exceptions.
    if (message.startsWith('Inconsistencia al intentar desencriptar:')) reason = 'PASSWORD_DECRYPTION_FAILED';
    else if (message.startsWith('El usuario tiene acceso válido hasta ')) reason = 'USER_ACCESS_EXPIRED';
    else if (message.startsWith('Usuario no registrado (')) reason = 'USER_LOOKUP_FAILED';
    else if (message.startsWith('Error consultando usuario gestión.')) reason = 'USER_LOOKUP_ERROR';
    else if (message.startsWith('Error al validar usuario.')) reason = 'USER_VALIDATION_ERROR';
  }
  if (!reason) {
    if (fields.includes('User/Password')) reason = 'CREDENTIAL_VALIDATION_FAILED';
    else if (fields.includes('System')) reason = 'WORKFLOW_CONFIGURATION_FAILED';
    else if (fields.includes('InicioSesion')) reason = 'SESSION_INITIALIZATION_FAILED';
    else if (fields.includes('General')) reason = 'LOGIN_INTERNAL_ERROR';
    else if (fields.length) reason = 'INPUT_VALIDATION';
    else reason = 'LOGIN_REJECTED_OR_TOKEN_MISSING';
  }
  return { status: response?.statusCode ?? 0, reason, fields: [...new Set(fields)] };
}

module.exports = { loginDiagnostic, fingerprintLogin };
