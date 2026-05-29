const assert = require('node:assert/strict');
const test = require('node:test');
const { generateJsonBody, generateParam, generateValue } = require('../src/payloadFactory');

const openApi = {
  components: {
    schemas: {
      InitRequest: {
        type: 'object',
        required: ['NombreOriginal', 'TamanoBytes', 'Extension', 'NumeroChunks'],
        properties: {
          NombreOriginal: { type: 'string' },
          TamanoBytes: { type: 'integer' },
          Extension: { type: 'string' },
          NumeroChunks: { type: 'integer' },
          Optional: { type: 'string', nullable: true }
        }
      }
    }
  }
};

test('generateJsonBody builds required object from schema ref', () => {
  const body = generateJsonBody(openApi, {
    content: {
      'application/json': {
        schema: { $ref: '#/components/schemas/InitRequest' }
      }
    }
  });

  assert.deepEqual(body, {
    NombreOriginal: 'probe.pdf',
    TamanoBytes: 1024,
    Extension: '.pdf',
    NumeroChunks: 1
  });
});

test('generateParam maps id-like params to 1', () => {
  assert.equal(generateParam(openApi, { name: 'idAlmacen', schema: { type: 'integer' } }), 1);
});

test('generateValue creates one item for arrays', () => {
  assert.deepEqual(generateValue(openApi, { type: 'array', items: { type: 'string' } }), ['probe']);
});
