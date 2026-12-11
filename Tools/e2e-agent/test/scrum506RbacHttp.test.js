const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { ejecutarRecorridoHttpRbac } = require('../run-scrum506-rbac-http.cjs');

for (const [name, override, code] of [
  ['base operativa', { database: 'docuarchi' }, 'SCRUM506_HTTP_FIXTURE_INVALIDO'],
  ['propietario ausente', { owner: '' }, 'SCRUM506_HTTP_FIXTURE_INVALIDO'],
  ['puerto productivo', { connection: 'Server=127.0.0.1;Port=3306;Database=scrum504_fixture_123456abcdef;' }, 'SCRUM506_HTTP_PUERTO_INVALIDO'],
  ['servidor remoto', { connection: 'Server=remote.example;Port=14351;Database=scrum504_fixture_123456abcdef;' }, 'SCRUM506_HTTP_SERVIDOR_NO_LOCAL'],
  ['codigo inyectado', { profileCode: "CODIGO';SQL" }, 'SCRUM506_HTTP_CODIGOS_INVALIDOS']
]) {
  test('el runner rechaza ' + name + ' antes de cargar login o arrancar API', async () => {
    const directory = fs.mkdtempSync(path.join(os.tmpdir(), 'scrum506-runner-'));
    const file = path.join(directory, 'fixture.json');
    fs.writeFileSync(file, JSON.stringify({
      database: 'scrum504_fixture_123456abcdef', owner: 'a'.repeat(32),
      connection: 'Server=127.0.0.1;Port=14351;Database=scrum504_fixture_123456abcdef;',
      profileCode: 'E2E506_PRUEBA', permissionCode: 'ADM_E2E506_PRUEBA', absentProfileCode: 'E2E506_AUSENTE',
      ...override
    }));
    try {
      await assert.rejects(ejecutarRecorridoHttpRbac(file, 'login-no-disponible.json', 'host-no-disponible.json'),
        error => error.message === code);
    } finally {
      fs.unlinkSync(file);
      fs.rmdirSync(directory);
    }
  });
}
