const assert = require('node:assert/strict');
const path = require('node:path');
const test = require('node:test');
const { ejecutarYReportarConsultasRbac } = require('../run-scrum504-rbac.cjs');

test('SCRUM-504 E2E live: login real, tres identidades, ocho consultas, menú y permisos efectivos',
  { skip: process.env.RUN_SCRUM504_RBAC_LIVE_E2E === '1' ? false : 'Requiere RUN_SCRUM504_RBAC_LIVE_E2E=1 y fixture/configuración local SCRUM-504.' },
  async () => {
    const { evidence, paths } = await ejecutarYReportarConsultasRbac(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
    console.log(JSON.stringify({ reports: paths, verifiedSteps: evidence.steps.length }));
    assert.equal(evidence.outcome, 'passed', JSON.stringify(evidence.failures));
    assert.equal(evidence.perfiles.length, 3);
    assert.equal(evidence.checks.unionExacta, true);
    assert.equal(evidence.checks.origenesCompletos, true);
    assert.equal(evidence.steps.filter(s => s.statusCode === 401).length, 16);
  });
