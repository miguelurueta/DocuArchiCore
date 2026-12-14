const { test } = require('node:test');
const assert = require('node:assert/strict');
const { ejecutar } = require('../run-scrum508-sidebar.cjs');

// preferencias sidebar SCRUM-508. Provisiona únicamente el fixture MySQL local autorizado.
// Entrada de inventario; el comando npm e2e:scrum508 ejecuta directamente el mismo recorrido.
test('preferencias sidebar SCRUM-508: login real, persistencia, concurrencia, aislamiento y reinicio', {
  skip: process.env.SCRUM508_E2E_LIVE !== '1', timeout: 180000
}, async () => {
  process.argv.push('--live');
  try { await ejecutar(); assert.equal(process.exitCode, 0, 'El recorrido backend E2E debe pasar completo'); }
  finally { process.argv.pop(); }
});
