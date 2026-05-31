const assert = require('node:assert/strict');
const test = require('node:test');
const { validateSchema } = require('../src/schemaValidator');

test('validateSchema detects missing required fields', () => {
  const errors = validateSchema({}, {
    type: 'object',
    required: ['requestId'],
    properties: {
      requestId: { type: 'string' }
    }
  }, {});

  assert.equal(errors.length, 1);
  assert.equal(errors[0].rule, 'required');
  assert.equal(errors[0].field, 'requestId');
});

test('validateSchema detects invalid type and maxLength', () => {
  const errors = validateSchema({}, {
    type: 'object',
    properties: {
      nombre: { type: 'string', maxLength: 5 },
      paginas: { type: 'integer' }
    }
  }, {
    nombre: 'documento',
    paginas: '2'
  });

  assert.equal(errors.length, 2);
  assert.deepEqual(errors.map((error) => error.rule).sort(), ['maxLength', 'type']);
});

test('validateSchema detects enum and format errors', () => {
  const errors = validateSchema({}, {
    type: 'object',
    properties: {
      estado: { type: 'string', enum: ['ACTIVO', 'INACTIVO'] },
      correo: { type: 'string', format: 'email' }
    }
  }, {
    estado: 'OTRO',
    correo: 'sin-correo'
  });

  assert.equal(errors.length, 2);
  assert.deepEqual(errors.map((error) => error.rule).sort(), ['enum', 'format']);
});
