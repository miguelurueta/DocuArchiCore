const test = require('node:test');
const assert = require('node:assert/strict');
const { classifyEndpointDependency } = require('../src/dependencyClassifier');

test('classifies almacenamiento endpoints as storage', () => {
  assert.equal(classifyEndpointDependency({ path: '/api/gestor/AlmacenamientoDocumental' }), 'storage');
});

test('classifies login endpoints as auth', () => {
  assert.equal(classifyEndpointDependency({ path: '/api/accout/ValidaUserAplicacion' }), 'auth');
});

test('classifies unknown endpoints as unknown', () => {
  assert.equal(classifyEndpointDependency({ path: '/api/health' }), 'unknown');
});
