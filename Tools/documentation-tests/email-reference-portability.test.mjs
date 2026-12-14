import { test } from 'node:test';
import assert from 'node:assert/strict';
import { hashFuente } from './validate-local.mjs';

test('LF opt-in permits only equivalent C# line endings; exact hashing remains the default', () => {
  const crlf = Buffer.from('class Documento { }\r\n');
  const lf = Buffer.from('class Documento { }\n');
  assert.equal(hashFuente(crlf, 'Documento.cs', 'lf'), hashFuente(lf, 'Documento.cs', 'lf'));
  assert.notEqual(hashFuente(crlf, 'Documento.cs'), hashFuente(lf, 'Documento.cs'));
  assert.notEqual(hashFuente(lf, 'Documento.cs', 'lf'), hashFuente(Buffer.from('class Otro { }\n'), 'Documento.cs', 'lf'));
});
test('Reference binaries never receive text normalization', () => {
  assert.notEqual(hashFuente(Buffer.from([13, 10]), 'Referencia.dll', 'lf'), hashFuente(Buffer.from([10]), 'Referencia.dll', 'lf'));
  assert.throws(() => hashFuente(Buffer.from('x'), 'Documento.cs', 'ignore'), /DOC_SOURCE_LINE_ENDINGS/);
});
