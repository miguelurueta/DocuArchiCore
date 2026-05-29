const { percentile } = require('./utils');
const { runFlow } = require('./flowRunner');

async function runConcurrency({ plan, openApi, config, httpClient, token, options = {} }) {
  const vus = Math.max(1, Number(options.concurrency || 1));
  const durationSeconds = Math.max(1, Number(options.durationSeconds || 1));
  const maxIterationsPerWorker = Math.max(1, Number(options.maxIterationsPerWorker || 1000));
  const started = Date.now();
  const deadline = started + durationSeconds * 1000;
  const iterations = [];

  async function worker(workerId) {
    let index = 0;
    do {
      const iterationStarted = Date.now();
      const result = await runFlow({ plan, openApi, config, httpClient, token, options });
      iterations.push({
        workerId,
        index,
        durationMs: Date.now() - iterationStarted,
        status: result.status,
        steps: result.executedSteps
      });
      index += 1;
    } while (Date.now() < deadline && index < maxIterationsPerWorker);
  }

  await Promise.all(Array.from({ length: vus }, (_, index) => worker(index + 1)));
  const steps = iterations.flatMap((iteration) => iteration.steps || []);
  const durations = steps.map((step) => step.durationMs || 0);
  const failed = steps.filter((step) => ['unexpected_500', 'auth_failed', 'warning'].includes(step.classification));
  const status = {};
  const errorsByEndpoint = {};

  for (const step of steps) {
    const key = String(step.statusCode || 0);
    status[key] = (status[key] || 0) + 1;
    if (['unexpected_500', 'auth_failed', 'warning'].includes(step.classification)) {
      const endpoint = `${step.method} ${step.path}`;
      errorsByEndpoint[endpoint] = (errorsByEndpoint[endpoint] || 0) + 1;
    }
  }

  const elapsedSeconds = Math.max(1, (Date.now() - started) / 1000);
  const totalRequests = steps.length;
  const errorRate = totalRequests ? failed.length / totalRequests : 0;
  const p95 = percentile(durations, 95);

  return {
    enabled: true,
    scenario: plan.flow,
    vus,
    durationSeconds,
    iterations: iterations.length,
    totalRequests,
    successfulRequests: totalRequests - failed.length,
    failedRequests: failed.length,
    errorRate,
    requestsPerSecond: totalRequests / elapsedSeconds,
    avgDurationMs: durations.length ? durations.reduce((sum, item) => sum + item, 0) / durations.length : 0,
    p50DurationMs: percentile(durations, 50),
    p90DurationMs: percentile(durations, 90),
    p95DurationMs: p95,
    p99DurationMs: percentile(durations, 99),
    maxDurationMs: durations.length ? Math.max(...durations) : 0,
    httpStatus: status,
    errorsByEndpoint,
    thresholds: {
      errorRateBelow1Percent: { passed: errorRate < 0.01, actual: errorRate },
      p95Below1000Ms: { passed: p95 < 1000, actual: p95 },
      noUnexpected500: {
        passed: !steps.some((step) => step.classification === 'unexpected_500'),
        actual: steps.filter((step) => step.classification === 'unexpected_500').length
      }
    }
  };
}

module.exports = {
  runConcurrency
};
