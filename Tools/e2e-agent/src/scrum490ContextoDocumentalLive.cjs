'use strict';
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const cp = require('node:child_process');
const net = require('node:net');
const { once } = require('node:events');
const { configString, readBatch } = require('../run-scrum485-real.cjs');
const { loadConfig, configForAuthProfile } = require('./config');
const { createHttpClient } = require('./httpClient');
const { login } = require('./auth');
const root = path.resolve(__dirname, '../../..');
const own = path.join(root, '.tmp/scrum490-live');
const apiRoot = path.join(root, '.tmp/scrum490-workspaces/DocuArchi.Api');
const get = (object, key) => object?.[Object.keys(object || {}).find(k => k.toLowerCase() === key.toLowerCase())];
const hash = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
function ensure(ok, code) { if (!ok) throw new Error('SCRUM490_' + code); }
function positive(value) { const n = Number(value); ensure(Number.isSafeInteger(n) && n > 0, 'ID_INVALIDO'); return n; }
function sqlId(value) { ensure(/^[A-Za-z_][A-Za-z0-9_]*$/.test(value), 'IDENTIFICADOR_SQL_INVALIDO'); return '`' + value + '`'; }
function literal(value) { return 'CONVERT(0x' + Buffer.from(String(value), 'utf8').toString('hex') + ' USING utf8)'; }
function save(name, data) { fs.mkdirSync(own, { recursive: true }); fs.writeFileSync(path.join(own, name), JSON.stringify(data, null, 2) + '\n'); }
function configuration() {
  require('dotenv').config({ path: path.join(__dirname, '../.env'), quiet: true });
  process.env.SCRUM307_MYSQL_DATA_DLL = path.join(process.env.USERPROFILE, '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll');
  for (const prefix of ['E2E_INSTRUMENTOS_MANAGER', 'E2E_INSTRUMENTOS_ORGANIGRAMA']) {
    for (const key of ['USER', 'PASSWORD']) process.env[prefix + '_' + key] ||= process.env['E2E_' + key];
  }
  const connections = {}, jwt = {};
  for (const name of ['appsettings.json', 'appsettings.Development.json']) {
    const text = fs.readFileSync(path.resolve(root, '../DocuArchi.Api', name), 'utf8');
    for (const alias of ['DA', 'WF']) connections[alias] = configString(text, 'MySqlConnection_' + alias) || connections[alias];
    const section = text.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
    if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
  }
  ensure(connections.DA && connections.WF && jwt.Key, 'CONFIGURACION_LOCAL_REQUERIDA');
  return { connections, jwt };
}
async function start(configuration) {
  fs.mkdirSync(own, { recursive: true });
  const server = net.createServer().listen(0, '127.0.0.1');
  await once(server, 'listening');
  const port = server.address().port;
  await new Promise(resolve => server.close(resolve));
  const baseUrl = 'http://127.0.0.1:' + port;
  const overrides = {
    ConnectionStrings__MySqlConnection_DA: configuration.connections.DA,
    ConnectionStrings__MySqlConnection_WF: configuration.connections.WF,
    DbEngine: 'mysql', DOTNET_ENVIRONMENT: 'Production', ASPNETCORE_ENVIRONMENT: 'Production',
    Logging__LogLevel__Default: 'Critical', Logging__LogLevel__Microsoft: 'Critical',
    Logging__Console__FormatterName: 'json', DocumentProcessing__OcrWorker__Enabled: 'false',
    DocumentProcessing__OfficeWorker__Enabled: 'false', Radicacion__E2ERequestDump__Enabled: 'false',
    RuntimePaths__Root: path.join(own, 'runtime'), RuntimePaths__Logs: path.join(own, 'runtime/logs'),
    StoragePaths__Logs: path.join(own, 'runtime/logs')
  };
  for (const [key, value] of Object.entries(configuration.jwt)) overrides['Jwt__' + key] = value;
  const fd = fs.openSync(path.join(own, 'api-private.jsonl'), 'a');
  const child = cp.spawn('dotnet', [path.join(apiRoot, 'bin/Debug/net10.0/DocuArchi.Api.dll'), '--urls', baseUrl, '--environment', 'Production'],
    { cwd: apiRoot, windowsHide: true, stdio: ['ignore', fd, fd], env: { ...process.env, ...overrides } });
  fs.closeSync(fd);
  const probe = createHttpClient({ probe: { timeoutMs: 2000 } });
  try {
    for (let attempt = 0; attempt < 80; attempt++) {
      ensure(child.exitCode === null, 'API_FINALIZADA');
      const response = await probe.request({ method: 'GET', url: baseUrl + '/api/radicacion/pendientes/estado-activo' });
      if (response.statusCode === 401) return { child, baseUrl };
      await new Promise(resolve => setTimeout(resolve, 400));
    }
    throw new Error('SCRUM490_API_NO_DISPONIBLE');
  } catch (error) { child.kill(); throw error; }
}
async function authenticate(baseUrl) {
  const cfg = configForAuthProfile(loadConfig(path.join(__dirname, '../config.scrum402.local.json')), 'instrumentosManager');
  cfg.baseUrl = baseUrl;
  cfg.probe = { ...cfg.probe, disableKeepAlive: true, timeoutMs: 120000 };
  let auth;
  try { auth = await login(cfg, createHttpClient(cfg)); } catch { throw new Error('SCRUM490_LOGIN_REAL_FALLIDO'); }
  const claims = JSON.parse(Buffer.from(auth.token.split('.')[1], 'base64url').toString('utf8'));
  ensure(claims.defaulalias === 'DA' && claims.defaulaliaswf === 'WF', 'ALIAS_NO_ESPERADO');
  return { token: auth.token, actor: positive(claims.usuarioid), client: createHttpClient(cfg) };
}
module.exports = { root, own, apiRoot, get, hash, ensure, positive, sqlId, literal, save, configuration, start, authenticate, readBatch };
