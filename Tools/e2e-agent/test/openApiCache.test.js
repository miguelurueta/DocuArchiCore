const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const { cachePath, readOpenApiCache, writeOpenApiCache } = require('../src/openApiCache');

test('openapi cache is disabled by default', () => {
  const result = readOpenApiCache({ baseUrl: 'http://local', openApiUrl: '/swagger.json' });
  assert.equal(result.status, 'disabled');
  assert.equal(result.hit, false);
});

test('openapi cache writes and reads valid document', () => {
  const config = {
    baseUrl: 'http://cache-test',
    openApiUrl: '/swagger/v1/swagger.json',
    openApiCache: { enabled: true, ttlMinutes: 5 }
  };
  const filePath = cachePath(config);
  if (fs.existsSync(filePath)) fs.unlinkSync(filePath);
  const write = writeOpenApiCache(config, { paths: { '/api/test': {} } });
  assert.equal(write.written, true);
  const read = readOpenApiCache(config);
  assert.equal(read.hit, true);
  assert.deepEqual(read.data.paths, { '/api/test': {} });
});

test('openapi cache returns expired when TTL is exceeded', () => {
  const config = {
    baseUrl: 'http://cache-expired-test',
    openApiUrl: '/swagger/v1/swagger.json',
    openApiCache: { enabled: true, ttlMinutes: 1 }
  };
  const filePath = cachePath(config);
  writeOpenApiCache(config, { paths: {} });
  const old = new Date(Date.now() - 5 * 60 * 1000).toISOString();
  fs.writeFileSync(filePath, JSON.stringify({ cachedAt: old, data: { paths: {} } }), 'utf8');
  const read = readOpenApiCache(config);
  assert.equal(read.hit, false);
  assert.equal(read.status, 'expired');
});
