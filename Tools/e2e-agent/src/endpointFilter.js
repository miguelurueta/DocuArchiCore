function normalizeList(value) {
  if (!value) return [];
  if (Array.isArray(value)) return value.flatMap(normalizeList);
  return String(value)
    .split(',')
    .map((item) => item.trim())
    .filter(Boolean);
}

function endpointMatches(endpoint, filters = {}) {
  const targets = normalizeList(filters.target);
  const tags = normalizeList(filters.tag).map((item) => item.toLowerCase());
  const dependencies = normalizeList(filters.dependency).map((item) => item.toLowerCase());
  const methods = normalizeList(filters.method).map((item) => item.toUpperCase());
  const paths = normalizeList(filters.path).map((item) => item.toLowerCase());
  const operationIds = normalizeList(filters.operationId).map((item) => item.toLowerCase());

  if (targets.length) {
    const text = `${endpoint.path} ${endpoint.operationId || ''}`.toLowerCase();
    if (!targets.some((target) => text.includes(target.toLowerCase()))) return false;
  }

  if (tags.length) {
    const endpointTags = (endpoint.tags || []).map((tag) => String(tag).toLowerCase());
    if (!tags.some((tag) => endpointTags.includes(tag))) return false;
  }

  if (dependencies.length && !dependencies.includes(String(endpoint.dependencyType || 'unknown').toLowerCase())) {
    return false;
  }

  if (methods.length && !methods.includes(endpoint.method)) return false;
  if (paths.length && !paths.some((item) => String(endpoint.path || '').toLowerCase().includes(item))) return false;
  if (operationIds.length && !operationIds.some((item) => String(endpoint.operationId || '').toLowerCase().includes(item))) return false;

  return true;
}

function filterEndpoints(endpoints = [], filters = {}) {
  return endpoints.filter((endpoint) => endpointMatches(endpoint, filters));
}

function hasEndpointFilters(filters = {}) {
  return ['target', 'tag', 'dependency', 'method', 'path', 'operationId'].some((key) => normalizeList(filters[key]).length > 0);
}

module.exports = {
  normalizeList,
  endpointMatches,
  filterEndpoints,
  hasEndpointFilters
};
