'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const path = require('node:path');
const { leerConfiguracionHost, esConexionLocal } = require('../src/scrum495ConfiguracionHost');
const apiRoot = path.resolve('fixture-api'), privatePath = path.resolve('fixture-private.json');
const local = 'Server=localhost;Database=fixture;User=fixture;Password=synthetic;';
function escenario(files = {}, env = {}) {
  return { apiRoot, env, exists: file => Object.hasOwn(files, file), readFile: file => {
    if (!Object.hasOwn(files, file)) throw Error('PRIVATE_PATH_MUST_NOT_LEAK');
    return files[file];
  } };
}
test('conserva configuración heredada y precedencia Development', () => {
  const result = leerConfiguracionHost(escenario({
    [path.join(apiRoot, 'appsettings.json')]: JSON.stringify({ ConnectionStrings: { MySqlConnection_DA: local }, Jwt: { Issuer: 'base' } }),
    [path.join(apiRoot, 'appsettings.Development.json')]: JSON.stringify({ Jwt: { Issuer: 'development' } })
  }));
  assert.equal(result.connections.DA, local); assert.equal(result.jwt.Issuer, 'development');
});
test('lee perfil privado explícito con BOM y claves case insensitive', () => {
  const result = leerConfiguracionHost(escenario({ [privatePath]: '\ufeff' + JSON.stringify({ ConnectionStrings: { mysqlconnection_da: local }, Jwt: { issuer: 'private' } }) }, { SCRUM495_HOST_CONFIG_FILE: privatePath }));
  assert.equal(result.connections.DA, local); assert.equal(result.jwt.Issuer, 'private');
});
test('variables del proceso prevalecen sobre el perfil privado', () => {
  const result = leerConfiguracionHost(escenario({ [privatePath]: JSON.stringify({ ConnectionStrings: { MySqlConnection_DA: 'Server=remote;' }, Jwt: { Key: 'private' } }) }, { SCRUM495_HOST_CONFIG_FILE: privatePath, connectionstrings__mysqlconnection_da: local, JWT__KEY: 'environment' }));
  assert.equal(result.connections.DA, local); assert.equal(result.jwt.Key, 'environment');
});
test('admite perfil de configuración del host existente', () => {
  const result = leerConfiguracionHost(escenario({ [privatePath]: JSON.stringify({ ConnectionStrings: { MySqlConnection_WF: local } }) }, { DOCUARCHI_EMAIL_CONFIG_FILE: privatePath }));
  assert.equal(result.connections.WF, local);
});
test('perfil específico de la prueba tiene prioridad sobre el perfil de correo', () => {
  const result = leerConfiguracionHost(escenario({ [privatePath]: JSON.stringify({ Jwt: { Key: 'specific' } }) }, { SCRUM495_HOST_CONFIG_FILE: privatePath, DOCUARCHI_EMAIL_CONFIG_FILE: 'MUST_NOT_BE_READ' }));
  assert.equal(result.jwt.Key, 'specific');
});
test('perfil inválido no filtra contenido ni ruta del error', () => {
  assert.throws(() => leerConfiguracionHost(escenario({ [privatePath]: '{ SYNTHETIC_PRIVATE_VALUE' }, { SCRUM495_HOST_CONFIG_FILE: privatePath })), error => error.message === 'SCRUM495_HOST_CONFIGURATION_INVALID');
});
test('perfil ausente no filtra ruta del error de lectura', () => {
  assert.throws(() => leerConfiguracionHost(escenario({}, { SCRUM495_HOST_CONFIG_FILE: privatePath })), error => error.message === 'SCRUM495_HOST_CONFIGURATION_INVALID');
});
test('valor vacío explícito no cae silenciosamente en una conexión anterior', () => {
  const result = leerConfiguracionHost(escenario({ [privatePath]: JSON.stringify({ ConnectionStrings: { MySqlConnection_DA: local } }) }, { SCRUM495_HOST_CONFIG_FILE: privatePath, ConnectionStrings__MySqlConnection_DA: '' }));
  assert.equal(result.connections.DA, ''); assert.equal(esConexionLocal(result.connections.DA), false);
});
test('alias heredado vacío no se trata como conexión configurada', () => {
  const result = leerConfiguracionHost(escenario({
    [path.join(apiRoot, 'appsettings.json')]: JSON.stringify({ ConnectionStrings: { MySqlConnection_DA: local, MySqlConnection_WFR: '' } })
  }));
  assert.equal(result.connections.DA, local);
  assert.equal(Object.hasOwn(result.connections, 'WFR'), false);
});
test('solo admite servidores loopback explícitos', () => {
  for (const value of [local, 'Host=127.0.0.1;Port=3306;', 'Data Source=LOCALHOST;']) assert.equal(esConexionLocal(value), true);
  for (const value of ['', undefined, 'Server=remote;', 'Server=localhost.example;', 'Database=localhost;']) assert.equal(esConexionLocal(value), false);
});
test('rechaza servidores duplicados y selecciones ambiguas', () => {
  assert.equal(esConexionLocal('Server=remote;Server=localhost;'), false);
  assert.equal(esConexionLocal('Server=localhost;Server=127.0.0.1;'), false);
});
