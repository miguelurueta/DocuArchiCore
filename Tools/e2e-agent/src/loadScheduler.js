const { sleep } = require('./utils');
const { isFailure } = require('./loadMetrics');

async function runLoadSchedule({ loadOptions, iterationFn }) {
  const startedAtMs = Date.now();
  const deadline = loadOptions.durationSeconds ? startedAtMs + loadOptions.durationSeconds * 1000 : null;
  const virtualUsers = [];
  const allItems = [];
  const errors = [];
  let sequence = 0;
  let stopped = false;

  async function runVirtualUser(index) {
    const virtualUserId = `vu-${String(index + 1).padStart(3, '0')}`;
    const userRecord = {
      virtualUserId,
      iterations: [],
      status: 'passed',
      durationMs: 0
    };
    virtualUsers.push(userRecord);
    const started = Date.now();
    let iteration = 1;

    while (!stopped && iteration <= loadOptions.iterations && (!deadline || Date.now() < deadline)) {
      sequence += 1;
      const iterationStarted = Date.now();
      const requestId = `e2e-load-${virtualUserId}-it-${String(iteration).padStart(3, '0')}-${sequence}`;
      const result = await iterationFn({ virtualUserId, iteration, sequence, requestId });
      if (result.identity && !userRecord.identity) userRecord.identity = result.identity;
      const items = result.items || [];
      allItems.push(...items);
      const failed = items.filter(isFailure);
      const status = failed.length ? 'failed' : (items.some((item) => item.classification !== 'passed') ? 'warning' : 'passed');
      userRecord.iterations.push({
        iteration,
        requestId,
        status,
        durationMs: Date.now() - iterationStarted,
        items: items.length
      });
      if (status === 'failed') userRecord.status = 'failed';
      errors.push(...failed.map((item) => ({ virtualUserId, iteration, requestId, ...item })));
      if (loadOptions.stopOnError && failed.length) stopped = true;
      if (loadOptions.maxFailures > 0 && errors.length >= loadOptions.maxFailures) stopped = true;
      if (loadOptions.requestDelayMs > 0) await sleep(loadOptions.requestDelayMs);
      iteration += 1;
    }

    userRecord.durationMs = Date.now() - started;
    return userRecord;
  }

  const workers = [];
  for (let index = 0; index < loadOptions.users; index += 1) {
    const delayMs = loadOptions.rampUpSeconds > 0
      ? Math.round((loadOptions.rampUpSeconds * 1000 * index) / Math.max(1, loadOptions.users - 1))
      : 0;
    workers.push((async () => {
      if (delayMs > 0) await sleep(delayMs);
      return runVirtualUser(index);
    })());
  }

  await Promise.all(workers);
  const finishedAtMs = Date.now();
  return {
    startedAtMs,
    finishedAtMs,
    stopped,
    virtualUsers,
    items: allItems,
    errors
  };
}

module.exports = {
  runLoadSchedule
};
