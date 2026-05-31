const test = require('node:test');
const assert = require('node:assert/strict');
const { createRateLimiter } = require('../src/rateLimiter');

test('rate limiter is no-op when disabled', async () => {
  const limiter = createRateLimiter({ rateLimit: { enabled: false } });
  await limiter.wait();
  assert.equal(limiter.metrics().throttledRequests, 0);
});

test('rate limiter records throttled requests when enabled', async () => {
  const limiter = createRateLimiter({ rateLimit: { enabled: true, requestsPerSecond: 1000, burst: 0 } });
  await limiter.wait();
  await limiter.wait();
  assert.ok(limiter.metrics().throttledRequests >= 2);
});
