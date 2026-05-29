const assert = require('node:assert/strict');
const test = require('node:test');
const { resolveFixture, metadataOnly } = require('../src/fixtureManager');

test('resolveFixture reads configured file metadata', () => {
  const fixture = resolveFixture({ fixtures: { files: { smallText: 'fixtures/files/small.txt' } } }, 'smallText');
  assert.equal(fixture.ok, true);
  assert.equal(fixture.fileName, 'small.txt');
  assert.equal(fixture.extension, '.txt');
  assert.ok(fixture.sizeBytes > 0);
  assert.equal(fixture.sha256.length, 64);
  assert.equal(metadataOnly(fixture).bytes, undefined);
});

test('resolveFixture classifies missing file', () => {
  const fixture = resolveFixture({ fixtures: { files: {} } }, 'fixtures/files/missing.txt');
  assert.equal(fixture.ok, false);
  assert.equal(fixture.classification, 'fixture_missing');
});
