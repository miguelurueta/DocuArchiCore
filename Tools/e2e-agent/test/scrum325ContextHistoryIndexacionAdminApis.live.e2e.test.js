const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
loadDotEnv(path.resolve(__dirname, '..', '.env'));

const RUN_LIVE = process.env.RUN_SCRUM325_ADMIN_APIS_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const ID_RESPUESTA_RADICADO = Number(process.env.SCRUM325_ID_RESPUESTA_RADICADO || 615);
const REQUIRED_PERMISSION = process.env.SCRUM325_REQUIRED_PERMISSION || 'gcor.ctxhist.index.operar';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB_ENV = Boolean(process.env.SCRUM325_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);
const API_BASE_PATH = '/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion';

function loadDotEnv(filePath) {
  if (!fs.existsSync(filePath)) return;
  for (const line of fs.readFileSync(filePath, 'utf8').split(/\r?\n/)) {
    if (!line || line.trim().startsWith('#') || !line.includes('=')) continue;
    const [name, ...rest] = line.split('=');
    const key = name.trim();
    if (!key || process.env[key]) continue;
    process.env[key] = rest.join('=');
  }
}

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(filePath)) continue;
    const parsed = JSON.parse(stripJsonComments(fs.readFileSync(filePath, 'utf8')));
    const value = parsed?.ConnectionStrings?.[`MySqlConnection_${alias}`];
    if (value) return value;
  }
  return '';
}

function stripJsonComments(text) {
  return text
    .split(/\r?\n/)
    .map((line) => line.replace(/\s+\/\/.*$/, ''))
    .join('\n');
}

function loadLiveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.SCRUM325_ADMIN_HTTP_TIMEOUT_MS || process.env.E2E_TIMEOUT_MS || 180000)
  };
  return config;
}

function query(sql) {
  return execFileSync(
    'powershell.exe',
    [
      '-NoProfile',
      '-ExecutionPolicy',
      'Bypass',
      '-File',
      path.join(repoRoot, 'Tools/e2e-agent/src/mysqlQuery.ps1')
    ],
    {
      input: sql,
      encoding: 'utf8',
      env: {
        ...process.env,
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM325_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM325_MYSQL_COMMAND_TIMEOUT_SECONDS || '180'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function scalar(sql) {
  const output = query(sql);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function escapeSql(value) {
  return String(value).replace(/\\/g, '\\\\').replace(/'/g, "''");
}

function decodeJwtPayload(token) {
  const parts = String(token || '').split('.');
  if (parts.length < 2) return {};
  const payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
  return JSON.parse(Buffer.from(payload, 'base64').toString('utf8'));
}

function extractPermissions(token) {
  const payload = decodeJwtPayload(token);
  const permissions = [];
  for (const [key, value] of Object.entries(payload)) {
    if (String(key).toLowerCase() !== 'perm') continue;
    if (Array.isArray(value)) permissions.push(...value.map(String));
    else if (value != null) permissions.push(String(value));
  }
  return permissions;
}

function dataOf(response) {
  return response?.data?.data || response?.data?.Data || {};
}

async function buildAuthenticatedContext() {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login debe retornar JWT real');
  assert.ok(
    extractPermissions(loginResult.token).includes(REQUIRED_PERMISSION),
    `JWT real debe contener perm=${REQUIRED_PERMISSION}`
  );
  return { config, httpClient, token: loginResult.token };
}

async function requestJson(context, method, relativePath, body = undefined) {
  const response = await context.httpClient.request({
    method,
    url: `${context.config.baseUrl}${relativePath}`,
    headers: {
      Authorization: `Bearer ${context.token}`,
      ...(body === undefined ? {} : { 'Content-Type': 'application/json' })
    },
    data: body
  });
  assert.equal(response.statusCode, 200, JSON.stringify(response.data, null, 2));
  assert.equal(response.data?.success, true, JSON.stringify(response.data, null, 2));
  return response;
}

function assertOperationEvidence(operationId, mode) {
  const escapedOperationId = escapeSql(operationId);
  const operations = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_index_operation
    WHERE operation_id = '${escapedOperationId}'
  `));
  const events = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_context_events
    WHERE operation_id = '${escapedOperationId}'
  `));
  assert.ok(operations > 0 || events > 0, `${mode} debe dejar evidencia por operationId=${operationId}`);
}

test('SCRUM-325 admin APIs live exige API, DB, JWT y fixture real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM325_ADMIN_APIS_LIVE_E2E=1 para ejecutar contra API/DB reales' }, () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB_ENV) missing.push('SCRUM325_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
  assert.ok(ID_RESPUESTA_RADICADO > 0, 'SCRUM325_ID_RESPUESTA_RADICADO debe ser positivo');

  const documents = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_index
    WHERE id_respuesta_radicado = ${ID_RESPUESTA_RADICADO}
  `));
  assert.ok(documents > 0, `fixture real sin documentos para id_respuesta_radicado=${ID_RESPUESTA_RADICADO}`);
});

test('SCRUM-325 admin APIs live valida estado, backfill dry-run, reconciliacion dry-run, reindex y retry acotado', { skip: RUN_LIVE && HAS_DB_ENV ? false : 'set RUN_SCRUM325_ADMIN_APIS_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const context = await buildAuthenticatedContext();
  const evidence = [];

  const estado = await requestJson(
    context,
    'GET',
    `${API_BASE_PATH}/estado?idRespuestaRadicado=${ID_RESPUESTA_RADICADO}&maxDocumentos=20`
  );
  const estadoData = dataOf(estado);
  assert.ok(Number(estadoData.Documentos ?? estadoData.documentos ?? 0) > 0, 'estado debe reportar documentos del fixture');
  evidence.push({
    endpoint: 'estado',
    documentos: Number(estadoData.Documentos ?? estadoData.documentos ?? 0),
    fragmentos: Number(estadoData.FragmentosPersistidos ?? estadoData.fragmentosPersistidos ?? 0)
  });

  const backfill = await requestJson(context, 'POST', `${API_BASE_PATH}/backfill`, {
    desdeIdRespuestaRadicado: ID_RESPUESTA_RADICADO - 1,
    hastaIdRespuestaRadicado: ID_RESPUESTA_RADICADO,
    batchSize: 1,
    dryRun: true,
    force: true,
    reason: `SCRUM-325 admin APIs E2E backfill dry-run id=${ID_RESPUESTA_RADICADO}`
  });
  const backfillData = dataOf(backfill);
  assert.ok(backfillData.OperationId || backfillData.operationId, 'backfill debe retornar operationId');
  assert.equal(Boolean(backfillData.DryRun ?? backfillData.dryRun), true, 'backfill debe ejecutarse en dryRun');
  evidence.push({
    endpoint: 'backfill',
    operationId: backfillData.OperationId || backfillData.operationId,
    dryRun: true,
    processed: Number(backfillData.Processed ?? backfillData.processed ?? 0)
  });

  const reconciliar = await requestJson(context, 'POST', `${API_BASE_PATH}/reconciliar`, {
    desdeIdRespuestaRadicado: ID_RESPUESTA_RADICADO - 1,
    hastaIdRespuestaRadicado: ID_RESPUESTA_RADICADO,
    maxRegistros: 1,
    dryRun: true,
    force: true,
    reason: `SCRUM-325 admin APIs E2E reconciliacion dry-run id=${ID_RESPUESTA_RADICADO}`
  });
  const reconciliarData = dataOf(reconciliar);
  assert.ok(reconciliarData.OperationId || reconciliarData.operationId, 'reconciliar debe retornar operationId');
  assert.equal(Boolean(reconciliarData.DryRun ?? reconciliarData.dryRun), true, 'reconciliar debe ejecutarse en dryRun');
  evidence.push({
    endpoint: 'reconciliar',
    operationId: reconciliarData.OperationId || reconciliarData.operationId,
    dryRun: true,
    processed: Number(reconciliarData.Processed ?? reconciliarData.processed ?? 0)
  });

  const reindexar = await requestJson(context, 'POST', `${API_BASE_PATH}/reindexar`, {
    idRespuestaRadicado: ID_RESPUESTA_RADICADO,
    includeDocuments: true,
    includeAttachments: true,
    force: true,
    reason: `SCRUM-325 admin APIs E2E reindex id=${ID_RESPUESTA_RADICADO}`
  });
  const reindexarData = dataOf(reindexar);
  const reindexOperationId = reindexarData.OperationId || reindexarData.operationId;
  assert.ok(reindexOperationId, 'reindexar debe retornar operationId');
  assertOperationEvidence(reindexOperationId, 'reindexar');
  evidence.push({
    endpoint: 'reindexar',
    operationId: reindexOperationId,
    processed: Number(reindexarData.Processed ?? reindexarData.processed ?? 0),
    failed: Number(reindexarData.Failed ?? reindexarData.failed ?? 0)
  });

  const retry = await requestJson(context, 'POST', `${API_BASE_PATH}/reintentar-fallidos`, {
    maxRegistros: 1,
    errorCode: 'SCRUM325_E2E_NO_MATCH',
    force: true,
    reason: 'SCRUM-325 admin APIs E2E retry no-match controlado'
  });
  const retryData = dataOf(retry);
  const retryOperationId = retryData.OperationId || retryData.operationId;
  assert.ok(retryOperationId, 'reintentar-fallidos debe retornar operationId');
  assert.equal(Number(retryData.Failed ?? retryData.failed ?? 0), 0, 'retry no-match no debe fallar');
  evidence.push({
    endpoint: 'reintentar-fallidos',
    operationId: retryOperationId,
    processed: Number(retryData.Processed ?? retryData.processed ?? 0),
    failed: Number(retryData.Failed ?? retryData.failed ?? 0)
  });

  console.log(JSON.stringify({
    scrum: 'SCRUM-325',
    mode: 'admin-indexacion-apis',
    idRespuestaRadicado: ID_RESPUESTA_RADICADO,
    evidence
  }, null, 2));
});
