const { sleep } = require('./utils');

function createRateLimiter(config = {}) {
  const settings = config.rateLimit || {};
  const enabled = settings.enabled === true;
  const requestsPerSecond = Math.max(1, Number(settings.requestsPerSecond || 5));
  const burst = Math.max(0, Number(settings.burst || 0));
  const intervalMs = Math.ceil(1000 / requestsPerSecond);
  let lastRequestAt = 0;
  let burstRemaining = burst;
  const metrics = {
    enabled,
    requestsPerSecond,
    burst,
    throttledRequests: 0,
    delayedRequests: 0,
    totalDelayMs: 0
  };

  async function wait() {
    if (!enabled) return 0;
    if (burstRemaining > 0) {
      burstRemaining -= 1;
      lastRequestAt = Date.now();
      return 0;
    }

    const now = Date.now();
    const elapsed = now - lastRequestAt;
    const delayMs = Math.max(0, intervalMs - elapsed);
    metrics.throttledRequests += 1;
    if (delayMs > 0) {
      metrics.delayedRequests += 1;
      metrics.totalDelayMs += delayMs;
      await sleep(delayMs);
    }
    lastRequestAt = Date.now();
    return delayMs;
  }

  return {
    wait,
    metrics: () => ({ ...metrics })
  };
}

module.exports = {
  createRateLimiter
};
