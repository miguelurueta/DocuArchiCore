const assert = require('node:assert/strict');
const test = require('node:test');
const { applyTemplate, allowedByPolicy, runFlow } = require('../src/flowRunner');

function config() {
  return {
    baseUrl: 'http://localhost',
    environment: 'local',
    defaults: {},
    flow: {
      allowMutations: false,
      allowDestructiveMethods: false,
      stopOnFailure: true,
      requestDelayMs: 0
    },
    fixtures: { files: {} }
  };
}

test('applyTemplate replaces context variables', () => {
  assert.equal(applyTemplate('/api/{{id}}/status', { id: 10 }), '/api/10/status');
});

test('allowedByPolicy blocks mutations by default', () => {
  const result = allowedByPolicy({ method: 'POST', mutating: true, destructive: false }, config(), {});
  assert.equal(result.ok, false);
  assert.equal(result.reason, 'mutating_method_disabled');
});

test('runFlow saves output values for later steps', async () => {
  const calls = [];
  const result = await runFlow({
    plan: {
      flow: 'declared',
      steps: [
        { name: 'create', method: 'GET', path: '/api/create', requiresAuth: true, save: { id: 'data.id' } },
        { name: 'read', method: 'GET', path: '/api/{{id}}', requiresAuth: true }
      ],
      missingInputs: []
    },
    openApi: {},
    config: config(),
    token: 'token',
    options: {},
    httpClient: {
      async request(options) {
        calls.push(options.url);
        return { ok: true, statusCode: 200, durationMs: 1, data: { data: { id: 7 } } };
      }
    }
  });

  assert.equal(result.status, 'passed');
  assert.equal(calls[1], 'http://localhost/api/7');
});

test('runFlow reports ownership and runtime contract validation', async () => {
  const cfg = config();
  cfg.flow.allowMutations = true;
  cfg.contractValidation = { enabled: true, appResponseShape: true };
  const result = await runFlow({
    plan: {
      flow: 'declared',
      steps: [
        { name: 'create', method: 'POST', path: '/api/create', mutating: true, requiresAuth: true, save: { id: 'data.id' } }
      ],
      missingInputs: []
    },
    openApi: {},
    config: cfg,
    token: 'token',
    options: { allowMutations: true },
    httpClient: {
      async request() {
        return { ok: true, statusCode: 200, durationMs: 1, data: { success: true, message: 'ok', data: { id: 9 } } };
      }
    }
  });

  assert.equal(result.executedSteps[0].contractValidation.valid, true);
  assert.equal(result.createdResources[0].ownership, 'agent_created');
  assert.equal(result.createdResources[0].cleanupEligible, false);
});

test('runFlow resolves save candidates and path param defaults', async () => {
  const calls = [];
  const result = await runFlow({
    plan: {
      flow: 'declared',
      steps: [
        {
          name: 'init',
          method: 'POST',
          path: '/api/init',
          mutating: true,
          requiresAuth: true,
          save: { fileId: ['data.missing', 'data.fileId'] }
        },
        {
          name: 'chunk',
          method: 'PUT',
          path: '/api/files/{fileId}/chunk/{chunkIndex}',
          mutating: true,
          requiresAuth: true,
          pathParams: [{ name: 'fileId' }, { name: 'chunkIndex' }],
          pathParamDefaults: { chunkIndex: 0 }
        }
      ],
      missingInputs: []
    },
    openApi: {},
    config: { ...config(), flow: { ...config().flow, allowMutations: true } },
    token: 'token',
    options: { allowMutations: true },
    httpClient: {
      async request(options) {
        calls.push(options.url);
        return { ok: true, statusCode: 200, durationMs: 1, data: { data: { fileId: 'abc' } } };
      }
    }
  });

  assert.equal(result.status, 'passed');
  assert.equal(calls[1], 'http://localhost/api/files/abc/chunk/0');
});

test('runFlow uses saved context values when generating schema body', async () => {
  const bodies = [];
  const openApi = {
    components: {
      schemas: {
        StoreRequest: {
          type: 'object',
          required: ['resourceId', 'requestId'],
          properties: {
            resourceId: { type: 'string' },
            requestId: { type: 'string' }
          }
        }
      }
    }
  };
  const result = await runFlow({
    plan: {
      flow: 'declared',
      steps: [
        {
          name: 'init',
          method: 'POST',
          path: '/api/init',
          mutating: true,
          requiresAuth: true,
          save: { resourceId: 'data.resourceId' }
        },
        {
          name: 'store',
          method: 'POST',
          path: '/api/store',
          mutating: true,
          requiresAuth: true,
          requestBody: {
            content: {
              'application/json': {
                schema: { $ref: '#/components/schemas/StoreRequest' }
              }
            }
          }
        }
      ],
      missingInputs: []
    },
    openApi,
    config: { ...config(), flow: { ...config().flow, allowMutations: true } },
    token: 'token',
    options: { allowMutations: true },
    httpClient: {
      async request(options) {
        bodies.push(options.data);
        return { ok: true, statusCode: 200, durationMs: 1, data: { success: true, message: 'ok', data: { resourceId: 'res-123' } } };
      }
    }
  });

  assert.equal(result.status, 'passed');
  assert.equal(bodies[1].resourceId, 'res-123');
});

test('runFlow blocks request when schema validation fails before sending', async () => {
  let called = false;
  const openApi = {
    components: {
      schemas: {
        StoreRequest: {
          type: 'object',
          required: ['nombreDocumento'],
          properties: {
            nombreDocumento: { type: 'string', maxLength: 5 },
            numeroPaginas: { type: 'integer' }
          }
        }
      }
    }
  };

  const result = await runFlow({
    plan: {
      flow: 'declared',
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
                schema: { $ref: '#/components/schemas/StoreRequest' }
              }
            }
          },
          body: {
            nombreDocumento: 'documento-largo',
            numeroPaginas: '2'
          }
        }
      ],
      missingInputs: []
    },
    openApi,
    config: { ...config(), flow: { ...config().flow, allowMutations: true } },
    token: 'token',
    options: { allowMutations: true },
    httpClient: {
      async request() {
        called = true;
        return { ok: true, statusCode: 200, durationMs: 1, data: { success: true } };
      }
    }
  });

  assert.equal(called, false);
  assert.equal(result.status, 'needs_input');
  assert.equal(result.executedSteps[0].classification, 'client_validation_failed');
  assert.equal(result.executedSteps[0].inputValidation.errors.length, 2);
});

test('runFlow validates path parameter type before sending', async () => {
  let called = false;
  const result = await runFlow({
    plan: {
      flow: 'declared',
      steps: [
        {
          name: 'read',
          method: 'GET',
          path: '/api/docs/{id}',
          requiresAuth: true,
          pathParams: [{ name: 'id', schema: { type: 'integer' } }],
          pathParamDefaults: { id: 'abc' }
        }
      ],
      missingInputs: []
    },
    openApi: {},
    config: config(),
    token: 'token',
    options: {},
    httpClient: {
      async request() {
        called = true;
        return { ok: true, statusCode: 200, durationMs: 1, data: { success: true } };
      }
    }
  });

  assert.equal(called, false);
  assert.equal(result.executedSteps[0].classification, 'client_validation_failed');
  assert.equal(result.executedSteps[0].inputValidation.errors[0].in, 'path');
});

test('runFlow splits binary fixture across chunkIndex path param', async () => {
  const calls = [];
  const result = await runFlow({
    plan: {
      flow: 'declared',
      steps: [
        {
          name: 'chunk',
          method: 'PUT',
          path: '/api/upload/chunk/{chunkIndex}',
          mutating: true,
          requiresAuth: true,
          pathParams: [{ name: 'chunkIndex', schema: { type: 'integer' } }],
          pathParamDefaults: { chunkIndex: 0 },
          requestBody: {
            content: {
              'application/octet-stream': {
                schema: { type: 'string', format: 'binary' }
              }
            }
          },
          fixture: 'smallPdf',
          contentType: 'application/octet-stream'
        }
      ],
      missingInputs: []
    },
    openApi: {},
    config: {
      ...config(),
      flow: { ...config().flow, allowMutations: true },
      fixtures: { files: { smallPdf: 'fixtures/files/small.pdf' } }
    },
    token: 'token',
    options: { allowMutations: true, chunkSizeBytes: 100 },
    httpClient: {
      async request(options) {
        calls.push({ url: options.url, size: options.data.length, total: options.headers['X-Total-Chunks'] });
        return { ok: true, statusCode: 200, durationMs: 1, data: { success: true } };
      }
    }
  });

  assert.equal(result.status, 'passed');
  assert.equal(calls.length, 3);
  assert.equal(calls[0].url, 'http://localhost/api/upload/chunk/0');
  assert.equal(calls[1].url, 'http://localhost/api/upload/chunk/1');
  assert.equal(calls[2].url, 'http://localhost/api/upload/chunk/2');
  assert.equal(calls[0].total, '3');
  assert.equal(result.executedSteps[0].chunked, true);
  assert.equal(result.executedSteps[0].totalChunks, 3);
});
