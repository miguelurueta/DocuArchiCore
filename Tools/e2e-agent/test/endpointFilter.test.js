const test = require('node:test');
const assert = require('node:assert/strict');
const { filterEndpoints, hasEndpointFilters } = require('../src/endpointFilter');

const endpoints = [
  { method: 'GET', path: '/api/accout/login', tags: ['Auth'], dependencyType: 'auth' },
  { method: 'POST', path: '/api/gestor-documental/almacenamiento', tags: ['GestorDocumental'], dependencyType: 'storage' }
];

test('endpoint filter matches by target text', () => {
  const result = filterEndpoints(endpoints, { target: 'almacenamiento' });
  assert.equal(result.length, 1);
  assert.equal(result[0].dependencyType, 'storage');
});

test('endpoint filter matches by dependency and method', () => {
  const result = filterEndpoints(endpoints, { dependency: 'storage', method: 'POST' });
  assert.equal(result.length, 1);
  assert.equal(result[0].path, '/api/gestor-documental/almacenamiento');
});

test('hasEndpointFilters detects empty filters', () => {
  assert.equal(hasEndpointFilters({}), false);
  assert.equal(hasEndpointFilters({ target: 'api' }), true);
});
