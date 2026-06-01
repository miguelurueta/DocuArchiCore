const test = require('node:test');
const assert = require('node:assert/strict');
const { validateContract } = require('../src/contractValidator');

test('contract validator is disabled by default', () => {
  const result = validateContract({ payload: true }, {});
  assert.equal(result.valid, true);
});

test('contract validator detects invalid AppResponses shape', () => {
  const result = validateContract({ data: {} }, { contractValidation: { enabled: true } });
  assert.equal(result.valid, false);
  assert.equal(result.classification, 'contract_invalid');
});

test('contract validator detects missing metadata when required', () => {
  const result = validateContract(
    { success: true, message: 'ok' },
    { contractValidation: { enabled: true, requireMeta: true } }
  );
  assert.equal(result.valid, false);
  assert.equal(result.classification, 'metadata_missing');
});

test('contract validator detects incomplete error payload', () => {
  const result = validateContract(
    { success: false, message: 'blocked' },
    { contractValidation: { enabled: true, requireErrors: true } }
  );
  assert.equal(result.valid, false);
  assert.equal(result.classification, 'response_incomplete');
});

test('contract validator accepts PascalCase AppError payloads', () => {
  const result = validateContract(
    {
      success: false,
      message: 'blocked',
      errors: [
        {
          Code: 'DELETE_RADICADO_INVENTORY_BLOCKED',
          Message: 'Documento relacionado a inventario con radicado.'
        }
      ]
    },
    { contractValidation: { enabled: true } }
  );

  assert.equal(result.valid, true);
});
