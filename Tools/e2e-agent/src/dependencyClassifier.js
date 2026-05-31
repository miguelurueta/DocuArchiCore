const RULES = [
  { type: 'auth', patterns: ['accout', 'account', 'login', 'auth', 'token', 'validauser'] },
  { type: 'storage', patterns: ['almacenamiento', 'storage', 'upload', 'chunk', 'gabinete', 'documental'] },
  { type: 'workflow', patterns: ['workflow', 'tarea', 'flujo', 'estado'] },
  { type: 'correspondence', patterns: ['correspondencia', 'radicado', 'correspondence', 'produccion'] },
  { type: 'shared', patterns: ['compart', 'shared'] },
  { type: 'security', patterns: ['permiso', 'rol', 'usuario', 'seguridad'] },
  { type: 'admin', patterns: ['admin', 'catalogo', 'parametro', 'config'] }
];

function endpointText(endpoint = {}) {
  return [
    endpoint.path,
    endpoint.operationId,
    ...(endpoint.tags || [])
  ].filter(Boolean).join(' ').toLowerCase();
}

function classifyEndpointDependency(endpoint = {}) {
  const text = endpointText(endpoint);
  const match = RULES.find((rule) => rule.patterns.some((pattern) => text.includes(pattern)));
  return match ? match.type : 'unknown';
}

module.exports = {
  classifyEndpointDependency
};
