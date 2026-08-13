const assert = require('node:assert/strict');
const test = require('node:test');
const { ScenarioError, validateScenario } = require('../src/scenarioSchema');

function validScenario() {
  return {
    schemaVersion: 1,
    id: 'lectura-rbac',
    objective: 'Consulta permitida y operación denegada.',
    authProfile: 'soloLectura',
    claims: { required: ['permiso.lectura'], forbidden: ['permiso.operar'] },
    steps: [{
      id: 'lectura',
      method: 'GET',
      path: '/api/lectura',
      expect: { statuses: [200], appResponseSuccess: true }
    }]
  };
}

test('scenario schema accepts claim preconditions and explicit expectations', () => {
  const result = validateScenario(validScenario());
  assert.deepEqual(result.claims.required, ['permiso.lectura']);
  assert.equal(result.steps[0].expect.statuses[0], 200);
});

test('scenario schema blocks authorization headers supplied by a scenario', () => {
  const scenario = validScenario();
  scenario.steps[0].headers = { Authorization: 'Bearer leaked' };
  assert.throws(() => validateScenario(scenario), ScenarioError);
});

test('scenario schema blocks a POST without explicit safe operation metadata', () => {
  const scenario = validScenario();
  scenario.steps[0].method = 'POST';
  assert.throws(() => validateScenario(scenario), /operation is required/);
});

test('scenario schema requires review metadata for DELETE', () => {
  const scenario = validScenario();
  scenario.steps[0] = {
    id: 'delete',
    method: 'DELETE',
    path: '/api/recurso',
    operation: { classification: 'destructive', safe: true, reason: 'Caso controlado' },
    expect: { statuses: [403] }
  };
  assert.throws(() => validateScenario(scenario), /reviewed/);
});
