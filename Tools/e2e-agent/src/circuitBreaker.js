const CRITICAL_CLASSIFICATIONS = new Set([
  'unexpected_500',
  'auth_failed',
  'contract_invalid',
  'metadata_missing',
  'response_incomplete',
  'source_of_truth_inconsistent'
]);

function createCircuitBreaker(config = {}) {
  const settings = config.circuitBreaker || {};
  const enabled = settings.enabled === true;
  const maxConsecutiveFailures = Math.max(1, Number(settings.maxConsecutiveFailures || 5));
  let open = false;
  let consecutiveFailures = 0;
  let openedAt = null;
  const metrics = {
    enabled,
    maxConsecutiveFailures,
    opened: false,
    openedAt: null,
    consecutiveFailures: 0,
    criticalFailures: 0,
    blockedRequests: 0
  };

  function canContinue() {
    if (!enabled || !open) return true;
    metrics.blockedRequests += 1;
    return false;
  }

  function record(classification) {
    if (!enabled) return;
    if (CRITICAL_CLASSIFICATIONS.has(classification)) {
      consecutiveFailures += 1;
      metrics.criticalFailures += 1;
    } else if (classification === 'passed' || classification === 'business_or_validation') {
      consecutiveFailures = 0;
    }

    if (!open && consecutiveFailures >= maxConsecutiveFailures) {
      open = true;
      openedAt = new Date().toISOString();
      metrics.opened = true;
      metrics.openedAt = openedAt;
    }
    metrics.consecutiveFailures = consecutiveFailures;
  }

  return {
    canContinue,
    record,
    metrics: () => ({ ...metrics })
  };
}

module.exports = {
  createCircuitBreaker,
  CRITICAL_CLASSIFICATIONS
};
