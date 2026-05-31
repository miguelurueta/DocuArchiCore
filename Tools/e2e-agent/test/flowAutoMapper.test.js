const test = require('node:test');
const assert = require('node:assert/strict');
const { autoMapFlow, candidateResponsePaths, normalizeName, stepPhase } = require('../src/flowAutoMapper');

test('normalizeName removes separators and casing', () => {
  assert.equal(normalizeName('Archivo_Temporal-Id'), 'archivotemporalid');
});

test('autoMapFlow maps response fields to later path params', () => {
  const steps = [
    {
      name: 'create',
      method: 'POST',
      path: '/api/resource/init',
      mutating: true,
      destructive: false,
      inputs: [],
      responses: {
        200: {
          content: {
            'application/json': {
              schema: {
                type: 'object',
                properties: {
                  data: {
                    type: 'object',
                    properties: {
                      resourceId: { type: 'string' }
                    }
                  }
                }
              }
            }
          }
        }
      }
    },
    {
      name: 'status',
      method: 'GET',
      path: '/api/resource/{resourceId}/status',
      mutating: false,
      destructive: false,
      inputs: [{ in: 'path', name: 'resourceId', required: true }],
      responses: {}
    }
  ];

  const result = autoMapFlow({ steps, openApi: {}, config: { defaults: {}, fixtures: { files: {} } } });
  assert.equal(result.mappings.length, 1);
  assert.equal(result.steps[0].save.resourceId, 'data.resourceId');
});

test('stepPhase orders init before status and delete last', () => {
  assert.ok(stepPhase({ method: 'POST', path: '/api/start', destructive: false }) < stepPhase({ method: 'GET', path: '/api/status', destructive: false }));
  assert.ok(stepPhase({ method: 'DELETE', path: '/api/resource', destructive: true }) > stepPhase({ method: 'POST', path: '/api/complete', destructive: false }));
});

test('stepPhase prioritizes concrete flow actions over upload prefixes', () => {
  const steps = [
    { method: 'POST', path: '/api/files/upload-temporal/init', operationId: 'Init', mutating: true, destructive: false },
    { method: 'GET', path: '/api/files/upload-temporal/{routeId}/{fileId}/status', operationId: 'Status', mutating: false, destructive: false },
    { method: 'POST', path: '/api/files/upload-temporal/{routeId}/{fileId}/complete', operationId: 'Complete', mutating: true, destructive: false },
    { method: 'PUT', path: '/api/files/upload-temporal/{routeId}/{fileId}/chunk/{chunkIndex}', operationId: 'UploadChunk', mutating: true, destructive: false },
    { method: 'POST', path: '/api/files', operationId: 'Store', mutating: true, destructive: false },
    { method: 'DELETE', path: '/api/files/upload-temporal/{routeId}/{fileId}', operationId: 'Delete', mutating: false, destructive: true }
  ];

  const ordered = [...steps].sort((a, b) => stepPhase(a) - stepPhase(b));

  assert.deepEqual(ordered.map((step) => step.operationId), [
    'Init',
    'UploadChunk',
    'Status',
    'Complete',
    'Store',
    'Delete'
  ]);
});

test('autoMapFlow creates speculative mappings when response schema is incomplete', () => {
  const result = autoMapFlow({
    steps: [
      {
        name: 'init',
        method: 'POST',
        path: '/api/files/init',
        mutating: true,
        destructive: false,
        inputs: [],
        responses: {}
      },
      {
        name: 'chunk',
        method: 'PUT',
        path: '/api/files/{fileId}/chunk/{chunkIndex}',
        mutating: true,
        destructive: false,
        inputs: [
          { in: 'path', name: 'fileId', required: true },
          { in: 'path', name: 'chunkIndex', required: true }
        ],
        responses: {}
      }
    ],
    openApi: {},
    config: { defaults: {}, fixtures: { files: {} } }
  });

  assert.deepEqual(result.steps[0].save.fileId, candidateResponsePaths('fileId'));
  assert.equal(result.steps[1].pathParamDefaults.chunkIndex, 0);
});
