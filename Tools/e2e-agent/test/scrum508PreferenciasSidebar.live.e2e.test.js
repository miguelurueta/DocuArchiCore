const { test } = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');
const { spawnSync } = require('node:child_process');

// preferencias sidebar SCRUM-508. Usa las cuentas y tablas existentes autorizadas.
// Las pruebas sintéticas se conservan por separado en e2e:scrum508:isolated.
test('preferencias sidebar SCRUM-508: datos existentes, login, SQL, concurrencia y reinicio', {
  skip: process.env.SCRUM508_E2E_LIVE !== '1' || process.env.SCRUM508_EXISTING_DATA_AUTHORIZED !== '1', timeout: 180000
}, async () => {
  const result = spawnSync(process.execPath, [path.join(__dirname, '../run-scrum508-existing-data.cjs'), '--live', '--existing-data-authorized'],
    { cwd: path.resolve(__dirname, '../../..'), windowsHide: true, encoding: 'utf8', timeout: 175000 });
  assert.equal(result.status, 0, result.stdout || 'El recorrido sobre datos existentes debe pasar completo');
});
