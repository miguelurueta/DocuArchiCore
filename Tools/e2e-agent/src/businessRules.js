function loadBusinessRules(config, flowName = 'auto') {
  return (config.businessRules || []).map((entry) => ({
    ...entry,
    flow: entry.flow || flowName,
    rules: (entry.rules || []).map((rule) => ({
      ...rule,
      status: rule.status || 'not_executed',
      reason: rule.reason || 'safe_data_not_provided'
    }))
  }));
}

module.exports = {
  loadBusinessRules
};
