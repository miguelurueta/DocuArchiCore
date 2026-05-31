const assert = require('node:assert/strict');
const test = require('node:test');
const { buildNegativeCases, runNegativeCases } = require('../src/negativeRunner');

test('buildNegativeCases creates safe variants from input metadata', () => {
  const cases = buildNegativeCases({
    requestDefaults: { NombreGabinete: 'contabil', NumeroPaginas: 2 },
    allFields: [
      { name: 'NombreGabinete', type: 'string', required: true, editable: true, maxLength: 10 },
      { name: 'NumeroPaginas', type: 'integer', required: false, editable: true }
    ]
  });

  assert.ok(cases.some((item) => item.name === 'required_missing_NombreGabinete'));
  assert.ok(cases.some((item) => item.name === 'invalid_type_NombreGabinete'));
  assert.ok(cases.some((item) => item.name === 'max_length_NombreGabinete'));
});

test('runNegativeCases treats client validation as passed negative case', async () => {
  const result = await runNegativeCases({
    plan: {
      flow: 'auto',
      steps: [
        {
          name: 'store',
          method: 'POST',
          path: '/api/store',
          mutating: true,
          requiresAuth: true,
          requestBody: {
            content: {
              'application/json': {
                schema: {
                  type: 'object',
                  required: ['NombreGabinete'],
                  properties: {
                    NombreGabinete: { type: 'string', maxLength: 5 }
                  }
                }
              }
            }
          },
          body: { NombreGabinete: '{{NombreGabinete}}' }
        }
      ]
    },
    openApi: {},
    config: {
      baseUrl: 'http://localhost',
      environment: 'local',
      defaults: {},
      flow: {
        allowMutations: true,
        allowDestructiveMethods: false,
        stopOnFailure: true,
        requestDelayMs: 0
      },
      fixtures: { files: {} }
    },
    httpClient: {
      async request() {
        throw new Error('request should not be called for client validation failures');
      }
    },
    token: 'token',
    input: {
      requestDefaults: { NombreGabinete: 'abc' },
      allFields: [
        { name: 'NombreGabinete', type: 'string', required: true, editable: true, maxLength: 5 }
      ]
    },
    options: { allowMutations: true }
  });

  assert.equal(result.total, 3);
  assert.equal(result.passed, 3);
});
