const assert = require('node:assert/strict');
const test = require('node:test');
const { mask, maskString, maskToken } = require('../src/masking');

test('maskToken keeps only a short prefix', () => {
  assert.equal(maskToken('abcdefghijklmnopqrstuvwxyz'), 'abcdefgh...masked');
});

test('mask hides sensitive object keys', () => {
  const result = mask({
    Password: 'secret',
    Authorization: 'Bearer eyJabc.def.ghi',
    nested: { Cookie: 'session=value' }
  });
  assert.equal(result.Password, '***masked');
  assert.equal(result.Authorization, 'Bearer ...masked');
  assert.equal(result.nested.Cookie, '***masked');
});

test('maskString hides JWT-looking values and connection strings', () => {
  const result = maskString('token eyJabc.def.ghi Server=mydb;User Id=root;Password=x');
  assert.match(result, /masked/);
  assert.doesNotMatch(result, /mydb/);
});
