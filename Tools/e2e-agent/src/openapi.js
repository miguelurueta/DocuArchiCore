const { joinUrl } = require('./utils');
const { resolveRef } = require('./payloadFactory');

const HTTP_METHODS = new Set(['get', 'post', 'put', 'delete', 'patch']);

class OpenApiError extends Error {
  constructor(message) {
    super(message);
    this.name = 'OpenApiError';
  }
}

async function fetchOpenApi(config, httpClient) {
  const response = await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, config.openApiUrl)
  });

  if (!response.ok || response.statusCode >= 400 || !response.data) {
    throw new OpenApiError(`Swagger fetch failed with HTTP ${response.statusCode}`);
  }

  if (!response.data.paths || typeof response.data.paths !== 'object') {
    throw new OpenApiError('OpenAPI document is missing paths');
  }

  return response.data;
}

function hasSecurity(openApi, operation) {
  if (Array.isArray(operation.security)) return operation.security.length > 0;
  return Array.isArray(openApi.security) && openApi.security.length > 0;
}

function isAuthOrSwagger(path) {
  const lower = path.toLowerCase();
  return lower.includes('/swagger') || lower.includes('/api/accout') || lower.includes('/api/account');
}

function mergeParameters(openApi, pathItem, operation) {
  const parameters = [...(pathItem.parameters || []), ...(operation.parameters || [])];
  return parameters.map((parameter) => parameter.$ref ? resolveRef(openApi, parameter.$ref) : parameter).filter(Boolean);
}

function discoverEndpoints(openApi, config) {
  const endpoints = [];
  const includeMethods = new Set(config.probe.includeMethods);
  const defaultRequiresAuth = config.probe.defaultRequiresAuth !== false;

  for (const [path, pathItem] of Object.entries(openApi.paths || {})) {
    for (const [method, operation] of Object.entries(pathItem || {})) {
      if (!HTTP_METHODS.has(method)) continue;
      const httpMethod = method.toUpperCase();
      if (!includeMethods.has(httpMethod)) continue;

      const requestBody = operation.requestBody?.$ref
        ? resolveRef(openApi, operation.requestBody.$ref)
        : operation.requestBody;
      const contentTypes = Object.keys(requestBody?.content || {});
      const parameters = mergeParameters(openApi, pathItem, operation);
      const requiresAuth = isAuthOrSwagger(path)
        ? false
        : (hasSecurity(openApi, operation) || defaultRequiresAuth);

      endpoints.push({
        path,
        method: httpMethod,
        operationId: operation.operationId || null,
        tags: operation.tags || [],
        requiresAuth,
        parameters,
        pathParams: parameters.filter((param) => param.in === 'path'),
        queryParams: parameters.filter((param) => param.in === 'query'),
        requestBody,
        contentTypes,
        responses: operation.responses || {}
      });
    }
  }

  return endpoints;
}

module.exports = {
  OpenApiError,
  fetchOpenApi,
  discoverEndpoints,
  isAuthOrSwagger
};
