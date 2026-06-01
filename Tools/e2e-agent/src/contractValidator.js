function isPlainObject(value) {
  return value !== null && typeof value === 'object' && !Array.isArray(value) && !Buffer.isBuffer(value);
}

function getContractConfig(config) {
  return {
    enabled: config?.contractValidation?.enabled === true,
    requireMeta: config?.contractValidation?.requireMeta === true,
    requireErrors: config?.contractValidation?.requireErrors === true,
    appResponseShape: config?.contractValidation?.appResponseShape !== false
  };
}

function validateContract(data, config = {}) {
  const settings = getContractConfig(config);
  if (!settings.enabled) return { valid: true, classification: null, issues: [] };
  if (!isPlainObject(data)) return { valid: true, classification: null, issues: [] };

  const issues = [];
  if (settings.appResponseShape) {
    if (typeof data.success !== 'boolean') issues.push({ code: 'missing_success', field: 'success' });
    if (typeof data.message !== 'string') issues.push({ code: 'missing_message', field: 'message' });
  }

  if (settings.requireMeta && !isPlainObject(data.meta)) {
    issues.push({ code: 'metadata_missing', field: 'meta' });
  }

  if (settings.requireErrors && data.success === false && !Array.isArray(data.errors)) {
    issues.push({ code: 'errors_missing', field: 'errors' });
  }

  if (Array.isArray(data.errors)) {
    data.errors.forEach((error, index) => {
      if (!isPlainObject(error)) {
        issues.push({ code: 'error_item_invalid', field: `errors.${index}` });
        return;
      }
      if (!error.code && !error.Code) issues.push({ code: 'error_code_missing', field: `errors.${index}.code` });
      if (!error.message && !error.Message) issues.push({ code: 'error_message_missing', field: `errors.${index}.message` });
    });
  }

  if (!issues.length) return { valid: true, classification: null, issues: [] };
  const hasMetaIssue = issues.some((issue) => issue.code === 'metadata_missing');
  const hasIncompleteIssue = issues.some((issue) => issue.code.includes('missing') && issue.field !== 'success' && issue.field !== 'message');
  return {
    valid: false,
    classification: hasMetaIssue ? 'metadata_missing' : (hasIncompleteIssue ? 'response_incomplete' : 'contract_invalid'),
    issues
  };
}

module.exports = {
  validateContract,
  getContractConfig
};
