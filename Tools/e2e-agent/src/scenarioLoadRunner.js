const { login } = require('./auth');
const { configForAuthProfile } = require('./config');
const { runLoadSchedule } = require('./loadScheduler');
const { runScenarioWithToken } = require('./scenarioRunner');

function virtualUserIndex(virtualUserId) {
  const match = /-(\d+)$/.exec(String(virtualUserId));
  return match ? Number(match[1]) - 1 : -1;
}

function scenarioItems(evidence, virtualUserId, iteration, requestId) {
  const items = (evidence.steps || []).map((step) => ({
    method: step.method,
    path: step.path,
    statusCode: step.statusCode,
    durationMs: step.durationMs || 0,
    classification: step.passed === true
      ? 'passed'
      : (['blocked_by_policy', 'missing_input'].includes(step.classification) ? 'scenario_precondition_failed' : (step.classification || 'scenario_expectation_failed')),
    virtualUserId,
    iteration,
    requestId
  }));
  if (evidence.outcome === 'passed' || items.some((item) => item.classification === 'scenario_expectation_failed' || item.classification === 'scenario_precondition_failed')) {
    return items;
  }
  return [{
    method: 'SCENARIO',
    path: evidence.scenario,
    statusCode: null,
    durationMs: evidence.durationMs || 0,
    classification: 'scenario_precondition_failed',
    virtualUserId,
    iteration,
    requestId
  }];
}

async function runScenarioLoad({ scenario, config, httpClient, loadOptions, runtime = {}, loginFn = login }) {
  const credentialsByVirtualUser = new Map();
  let sharedCredentials = null;

  async function resolveCredentials(virtualUserId) {
    if (!loadOptions.authPerUser && sharedCredentials) return sharedCredentials;
    if (credentialsByVirtualUser.has(virtualUserId)) return credentialsByVirtualUser.get(virtualUserId);
    const profileAlias = loadOptions.authPerUser
      ? loadOptions.authProfiles[virtualUserIndex(virtualUserId)]
      : scenario.authProfile;
    const profileConfig = configForAuthProfile(config, profileAlias);
    const loginResult = await loginFn(profileConfig, httpClient);
    const resolved = { profileAlias, profileConfig, loginResult, token: loginResult.token };
    if (loadOptions.authPerUser) credentialsByVirtualUser.set(virtualUserId, resolved);
    else sharedCredentials = resolved;
    return resolved;
  }

  return runLoadSchedule({
    loadOptions,
    iterationFn: async ({ virtualUserId, iteration, requestId }) => {
      const credentials = await resolveCredentials(virtualUserId);
      const evidence = await runScenarioWithToken({
        scenario,
        config: credentials.profileConfig,
        httpClient,
        token: credentials.token,
        loginResult: credentials.loginResult,
        options: {
          allowMutations: loadOptions.allowMutations,
          allowDestructive: loadOptions.allowDestructiveMethods
        }
      });
      return {
        identity: { authProfile: credentials.profileAlias, isolated: loadOptions.authPerUser === true },
        items: scenarioItems(evidence, virtualUserId, iteration, requestId),
        evidence
      };
    }
  });
}

module.exports = {
  runScenarioLoad,
  scenarioItems
};
