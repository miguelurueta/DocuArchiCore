const test = require('node:test');
const assert = require('node:assert/strict');
const { buildRequestDefaults, valueForBusinessField } = require('../src/flowConfigurator');

const fixture = {
  fileName: 'small.pdf',
  extension: '.pdf',
  sizeBytes: 1024,
  sha256: 'abc123'
};

test('valueForBusinessField maps common file metadata fields', () => {
  assert.equal(valueForBusinessField({ name: 'NombreOriginal' }, fixture), 'small.pdf');
  assert.equal(valueForBusinessField({ name: 'Extension' }, fixture), '.pdf');
  assert.equal(valueForBusinessField({ name: 'TamanoBytes' }, fixture), 1024);
  assert.equal(valueForBusinessField({ name: 'HashSha256Esperado' }, fixture), 'abc123');
  assert.equal(valueForBusinessField({ name: 'NumeroChunks' }, fixture), 1);
  assert.equal(valueForBusinessField({ name: 'IdDocumento' }, fixture), 'DOC-1');
});

test('buildRequestDefaults maps nested required document fields', () => {
  const openApi = {
    components: {
      schemas: {
        StoreRequest: {
          required: ['Documentos'],
          type: 'object',
          properties: {
            Documentos: {
              type: 'array',
              items: { $ref: '#/components/schemas/DocumentoEntradaDto' }
            },
            NombreOriginal: {
              type: 'string',
              maxLength: 80
            }
          }
        },
        DocumentoEntradaDto: {
          type: 'object',
          required: ['IdDocumento', 'ArchivoTemporalId'],
          properties: {
            IdDocumento: { type: 'string', minLength: 1, maxLength: 20 },
            ArchivoTemporalId: { type: 'string' }
          }
        }
      }
    }
  };
  const result = buildRequestDefaults({
    openApi,
    plan: {
      steps: [
        {
          name: 'store',
          requestBody: {
            content: {
              'application/json': {
                schema: { $ref: '#/components/schemas/StoreRequest' }
              }
            }
          }
        }
      ]
    },
    config: { requestDefaults: {}, fixtures: { files: {} } }
  });

  assert.equal(result.defaults.IdDocumento, 'DOC-1');
  assert.equal(result.defaults.NombreOriginal, undefined);
  assert.equal(result.fields.find((field) => field.name === 'IdDocumento').minLength, 1);
  assert.equal(result.fields.find((field) => field.name === 'IdDocumento').maxLength, 20);
  assert.equal(result.fields.find((field) => field.name === 'NombreOriginal').maxLength, 80);
});
