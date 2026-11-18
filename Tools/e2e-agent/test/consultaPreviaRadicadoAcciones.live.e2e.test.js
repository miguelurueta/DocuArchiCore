const assert = require('node:assert/strict');
const path = require('node:path');
const { spawnSync } = require('node:child_process');
const test = require('node:test');

// Canonical SCRUM-493 runner: full Production API, real login and exact owned rows.
// No signed-token fallback and no historical-pair discovery/DELETE.
test('Consulta Previa acciones: E2E real con fixtures aprobados y limpieza delimitada', {
  skip: process.env.RUN_CONSULTA_PREVIA_ACCIONES_LIVE_E2E !== '1',
  timeout: 900000
}, () => {
  const result = spawnSync(process.execPath, [path.resolve(__dirname, '../run-scrum493-owned-live.cjs'), '--allow-owned-writes'], {
    cwd: path.resolve(__dirname, '../../..'), windowsHide: true,
    encoding: 'utf8', maxBuffer: 8 * 1024 * 1024, timeout: 840000,
    env: process.env
  });
  assert.equal(result.status, 0, 'E2E real fallida: revisar la evidencia sanitizada SCRUM-493; no sustituir autenticacion ni limpiar datos historicos.');
  const last = String(result.stdout || '').trim().split(/\r?\n/).map(line => {
    try { return JSON.parse(line); } catch { return null; }
  }).filter(value => value?.event === 'real_e2e_result').at(-1);
  assert.ok(last, 'Falta resultado del runner real');
  assert.equal(last.status, 'passed');
  assert.equal(last.ownedCleanup, 'cleaned');
  assert.equal(last.outsideScopeUnchanged, true);
  assert.equal(last.ownedHostStopped, true);
  assert.equal(last.ownedPortClosed, true);
});
