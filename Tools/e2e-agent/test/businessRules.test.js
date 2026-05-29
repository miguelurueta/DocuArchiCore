const assert = require('node:assert/strict');
const test = require('node:test');
const { loadBusinessRules } = require('../src/businessRules');

test('loadBusinessRules marks configured rules as not_executed by default', () => {
  const result = loadBusinessRules({
    businessRules: [
      {
        endpoint: 'DELETE /api/doc/{id}',
        rules: [
          { code: 'DELETE_NOT_FOUND', expectedHttpStatus: 404 }
        ]
      }
    ]
  }, 'auto');

  assert.equal(result[0].flow, 'auto');
  assert.equal(result[0].rules[0].status, 'not_executed');
});
