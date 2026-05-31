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

test('planAutoFlow groups related endpoints and auto maps path inputs', () => {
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
  assert.equal(plan.status, 'planned');
  assert.equal(plan.missingInputs.length, 0);
  assert.ok(plan.autoMappings.length >= 1);
});

test('resolveFlow loads declared flow from config', () => {
  const plan = resolveFlow({ flowName: 'declared', endpoints: [], openApi: {}, config });
  assert.equal(plan.mode, 'declared');
  assert.equal(plan.steps[0].name, 'one');
});

test('resolveFlow filters inferred endpoints by target', () => {
  const plan = resolveFlow({
    flowName: 'auto',
    endpoints: [
      { method: 'GET', path: '/api/auth/info', tags: ['Auth'], pathParams: [], queryParams: [], responses: {} },
      { method: 'POST', path: '/api/files/init', tags: ['Files'], pathParams: [], queryParams: [], responses: {} }
    ],
    openApi: {},
    config,
    filters: { target: 'files' }
  });
  assert.equal(plan.steps.length, 1);
  assert.equal(plan.steps[0].path, '/api/files/init');
});

test('planAutoFlow reports required business body fields before execution', () => {
  const openApi = {
    components: {
      schemas: {
        StoreRequest: {
          type: 'object',
          required: ['businessCode', 'resourceId', 'requestId'],
          properties: {
            businessCode: { type: 'string' },
            resourceId: { type: 'string' },
            requestId: { type: 'string' },
            optionalItems: {
              type: 'array',
              items: {
                type: 'object',
                required: ['optionalName'],
                properties: {
                  optionalName: { type: 'string' }
                }
              }
            }
          }
        }
      }
    }
  };
  const plan = planAutoFlow({
    endpoints: [
      {
        method: 'POST',
        path: '/api/resources',
        operationId: 'Store',
        tags: ['Resources'],
        pathParams: [],
        queryParams: [],
        requestBody: {
          content: {
            'application/json': {
              schema: { $ref: '#/components/schemas/StoreRequest' }
            }
          }
        },
        responses: {}
      }
    ],
    openApi,
    config
  });

  assert.equal(plan.status, 'needs_input');
  assert.equal(plan.missingInputs.some((item) => item.field === 'businessCode' && item.source === 'body'), true);
  assert.equal(plan.missingInputs.some((item) => item.field === 'requestId'), false);
  assert.equal(plan.missingInputs.some((item) => item.field === 'optionalItems[].optionalName'), false);
});

test('planAutoFlow accepts required body fields produced by previous steps', () => {
  const openApi = {
    components: {
      schemas: {
        StoreRequest: {
          type: 'object',
          required: ['resourceId'],
          properties: {
            resourceId: { type: 'string' }
          }
        }
      }
    }
  };
  const plan = planAutoFlow({
    endpoints: [
      {
        method: 'POST',
        path: '/api/resources/init',
        operationId: 'Init',
        tags: ['Resources'],
        pathParams: [],
        queryParams: [],
        requestBody: null,
        responses: {}
      },
      {
        method: 'POST',
        path: '/api/resources',
        operationId: 'Store',
        tags: ['Resources'],
        pathParams: [],
        queryParams: [],
        requestBody: {
          content: {
            'application/json': {
              schema: { $ref: '#/components/schemas/StoreRequest' }
            }
          }
        },
        responses: {}
      }
    ],
    openApi,
    config
  });

  assert.equal(plan.status, 'planned');
  assert.equal(plan.missingInputs.length, 0);
});
