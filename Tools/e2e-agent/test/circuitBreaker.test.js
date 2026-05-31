const test = require('node:test');
const assert = require('node:assert/strict');
const { createCircuitBreaker } = require('../src/circuitBreaker');

test('circuit breaker is open after consecutive critical failures', () => {
  const breaker = createCircuitBreaker({ circuitBreaker: { enabled: true, maxConsecutiveFailures: 2 } });
  assert.equal(breaker.canContinue(), true);
  breaker.record('unexpected_500');
  breaker.record('contract_invalid');
  assert.equal(breaker.metrics().opened, true);
  assert.equal(breaker.canContinue(), false);
});

test('circuit breaker resets failures on passed result', () => {
  const breaker = createCircuitBreaker({ circuitBreaker: { enabled: true, maxConsecutiveFailures: 2 } });
  breaker.record('unexpected_500');
  breaker.record('passed');
  breaker.record('unexpected_500');
  assert.equal(breaker.metrics().opened, false);
});
