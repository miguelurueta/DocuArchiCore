const { percentile } = require('./utils');

const CRITICAL_CLASSIFICATIONS = new Set([
  'unexpected_500',
  'auth_failed',
  'auth_expired',
  'timeout',
  'network_error',
  'contract_invalid',
  'metadata_missing',
  'response_incomplete',
  'client_validation_failed',
  'scenario_expectation_failed',
  'scenario_precondition_failed'
]);

function isFailure(item) {
  return CRITICAL_CLASSIFICATIONS.has(item.classification);
}

function calculateMetrics(items = [], startedAtMs = Date.now(), finishedAtMs = Date.now()) {
  const executable = items.filter((item) => !['not_executable', 'blocked_by_policy'].includes(item.classification));
  const durations = executable.map((item) => Number(item.durationMs || 0)).filter((item) => Number.isFinite(item));
  const total = executable.length;
  const failed = executable.filter(isFailure).length;
  const durationMs = Math.max(0, finishedAtMs - startedAtMs);
  const elapsedSeconds = Math.max(0.001, durationMs / 1000);
  const sum = durations.reduce((acc, item) => acc + item, 0);

  return {
    totalRequests: total,
    passed: executable.filter((item) => item.classification === 'passed').length,
    failed,
    warnings: executable.filter((item) => item.classification === 'warning').length,
    businessOrValidation: executable.filter((item) => item.classification === 'business_or_validation').length,
    unexpected500: executable.filter((item) => item.classification === 'unexpected_500').length,
    timeouts: executable.filter((item) => item.classification === 'timeout').length,
    networkErrors: executable.filter((item) => item.classification === 'network_error').length,
    rateLimited: executable.filter((item) => item.classification === 'rate_limited').length,
    durationMs,
    minMs: durations.length ? Math.min(...durations) : 0,
    maxMs: durations.length ? Math.max(...durations) : 0,
    avgMs: durations.length ? sum / durations.length : 0,
    p50Ms: percentile(durations, 50),
    p90Ms: percentile(durations, 90),
    p95Ms: percentile(durations, 95),
    p99Ms: percentile(durations, 99),
    throughputPerSecond: total / elapsedSeconds,
    errorRate: total ? failed / total : 0,
    successRate: total ? (total - failed) / total : 0
  };
}

function groupByEndpoint(items = []) {
  const groups = new Map();
  for (const item of items) {
    const key = `${item.method || ''} ${item.path || ''}`.trim();
    if (!key) continue;
    if (!groups.has(key)) {
      groups.set(key, {
        method: item.method,
        path: item.path,
        operationId: item.operationId,
        total: 0,
        passed: 0,
        failed: 0,
        statusCodes: {},
        items: []
      });
    }
    const group = groups.get(key);
    group.total += 1;
    if (item.classification === 'passed') group.passed += 1;
    if (isFailure(item)) group.failed += 1;
    const statusKey = String(item.statusCode || 0);
    group.statusCodes[statusKey] = (group.statusCodes[statusKey] || 0) + 1;
    group.items.push(item);
  }
  return [...groups.values()].map((group) => ({
    method: group.method,
    path: group.path,
    operationId: group.operationId,
    total: group.total,
    passed: group.passed,
    failed: group.failed,
    statusCodes: group.statusCodes,
    classification: group.failed ? 'failed' : (group.passed === group.total ? 'passed' : 'warning'),
    metrics: calculateMetrics(group.items, 0, group.items.reduce((sum, item) => sum + Number(item.durationMs || 0), 0))
  }));
}

module.exports = {
  CRITICAL_CLASSIFICATIONS,
  calculateMetrics,
  groupByEndpoint,
  isFailure
};
