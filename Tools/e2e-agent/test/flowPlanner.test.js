const assert = require('node:assert/strict');
const test = require('node:test');
const { planAutoFlow } = require('../src/flowPlanner');
const { resolveFlow } = require('../src/flowRegistry');

const config = {
  flow: { maxSteps: 25 },
  flows: {
    declared: {
      mode: 'declared',
      steps: [
        { name: 'one', method: 'GET', path: '/api/test' }
      ]
    }
  }
};

test('planAutoFlow groups related endpoints and reports missing path inputs', () => {
  const plan = planAutoFlow({
    endpoints: [
      {
        method: 'POST',
        path: '/api/files/init',
        operationId: 'Init',
        tags: ['Files'],
        pathParams: [],
        queryParams: [],
        requestBody: null,
        responses: {}
      },
      {
        method: 'GET',
        path: '/api/files/{fileId}/status',
        operationId: 'Status',
        tags: ['Files'],
        pathParams: [{ name: 'fileId', required: true, schema: { type: 'string' } }],
        queryParams: [],
        requestBody: null,
        responses: {}
      }
    ],
    openApi: {},
    config
  });

  assert.equal(plan.flow, 'auto');
  assert.equal(plan.steps.length, 2);
  assert.equal(plan.status, 'needs_input');
  assert.equal(plan.missingInputs[0].field, 'fileId');
});

test('resolveFlow loads declared flow from config', () => {
  const plan = resolveFlow({ flowName: 'declared', endpoints: [], openApi: {}, config });
  assert.equal(plan.mode, 'declared');
  assert.equal(plan.steps[0].name, 'one');
});
