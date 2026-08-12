const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');

// Esta prueba llama una API real: no levanta doubles ni habilita mutaciones.
const RUN_LIVE = process.env.RUN_SCRUM364_RBAC_CONTEXT_LIVE_E2E === '1';
const READ_CONFIG = process.env.SCRUM364_CONTEXT_READ_CONFIG || process.env.E2E_CONFIG;
const NO_ADMIN_CONFIG = process.env.SCRUM364_NO_ADMIN_CONFIG;
// Mismos datos de prueba que SCRUM-293; no se inventan radicados para SCRUM-364.
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const FROM_ID = Number(process.env.SCRUM293_FROM_ID || 1);
const TO_ID = Number(process.env.SCRUM293_TO_ID || 14);
const READ_PERMISSION = process.env.SCRUM364_CONTEXT_READ_PERMISSION || 'gcor.ctxhist.index.estado';
const OPERATION_PERMISSION = process.env.SCRUM364_CONTEXT_OPERATION_PERMISSION || 'gcor.ctxhist.index.operar';
const MENU_PATH = process.env.SCRUM364_MENU_PATH || '/api/Menu/inicioMenu';
const CONTEXT_MENU_MARKER = (process.env.SCRUM364_CONTEXT_MENU_MARKER || 'contexto historico').toLowerCase();
const ADMIN_MENU_MARKER = (process.env.SCRUM364_ADMIN_MENU_MARKER || 'administrador').toLowerCase();
const CONTEXT_BASE_PATH = process.env.SCRUM364_CONTEXT_BASE_PATH
  || '/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion';

function loadLiveConfig(configPath) {
  const resolvedPath = configPath || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(resolvedPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 30000)
  };
  return config;
}

function endpoint(baseUrl, route) {
  return `${String(baseUrl).replace(/\/+$/, '')}${route}`;
}

function decodeJwtPayload(token) {
  const parts = String(token || '').split('.');
  assert.ok(parts.length >= 2, 'el login debe retornar un JWT con payload');
  const payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
  return JSON.parse(Buffer.from(payload, 'base64').toString('utf8'));
}

function extractPermissions(payload) {
  const permissions = [];
  for (const [key, value] of Object.entries(payload)) {
    if (String(key).toLowerCase() !== 'perm') continue;
    if (Array.isArray(value)) permissions.push(...value.map(String));
    else if (value != null) permissions.push(String(value));
  }
  return permissions;
}

function summarizePermissions(permissions) {
  const administrative = permissions.filter((permission) => permission.startsWith('ADM_'));
  return {
    totalPermissionCount: permissions.length,
    administrativePermissionCount: administrative.length,
    hasContextReadPermission: permissions.includes(READ_PERMISSION),
    hasContextOperationPermission: permissions.includes(OPERATION_PERMISSION)
  };
}

function appResponseSuccess(data) {
  return data?.success ?? data?.Success;
}

function requestId() {
  return `scrum364-${Date.now()}-${Math.random().toString(16).slice(2, 10)}`;
}

function sanitizedResponse(response) {
  return {
    statusCode: response.statusCode,
    durationMs: response.durationMs,
    appResponseSuccess: appResponseSuccess(response.data),
    hasBody: response.data != null,
    hasRequestId: Boolean(response.headers?.['x-request-id'] || response.headers?.['x-correlation-id'])
  };
}

function payloadContains(payload, marker) {
  return JSON.stringify(payload || {}).toLocaleLowerCase('es-CO').includes(marker);
}

function sanitizeError(error) {
  return String(error?.message || error || 'unknown error')
    .replace(/bearer\s+[^\s]+/gi, 'bearer [redacted]')
    .replace(/password[^\s,;]*/gi, 'password=[redacted]')
    .slice(0, 500);
}

function writeEvidence(scenario, evidence) {
  const outputDirectory = path.resolve(__dirname, '..', 'reports', 'scrum-364-rbac-context-history-live');
  fs.mkdirSync(outputDirectory, { recursive: true });
  const outputPath = path.join(outputDirectory, `${scenario}.json`);
  fs.writeFileSync(outputPath, JSON.stringify(evidence, null, 2));
  return outputPath;
}

function authorization(token) {
  return { Authorization: `Bearer ${token}` };
}

function contextStatusPath() {
  return `${CONTEXT_BASE_PATH}/estado?desdeIdRespuestaRadicado=${FROM_ID}`
    + `&hastaIdRespuestaRadicado=${TO_ID}&maxDocumentos=20`;
}

function deniedBackfillPayload() {
  return {
    // El contrato y el rango son los usados por scrum293ContextHistoryIndexacion.live.e2e.test.js.
    desdeIdRespuestaRadicado: FROM_ID - 1,
    hastaIdRespuestaRadicado: TO_ID,
    batchSize: Math.max(1, TO_ID - FROM_ID + 1),
    tramiteDocumento: null,
    force: false,
    dryRun: true,
    requestedPermission: OPERATION_PERMISSION,
    reason: `SCRUM-364 RBAC negative E2E alias=${DEFAULT_ALIAS} rango=${FROM_ID}-${TO_ID}`
  };
}

async function assertOperationDenied(httpClient, config, token, evidence) {
  const permissions = evidence.claims;
  assert.equal(
    permissions.hasContextOperationPermission,
    false,
    `la identidad de esta prueba no puede contener ${OPERATION_PERMISSION}; no se enviara una operacion live`
  );

  const response = await httpClient.request({
    method: 'POST',
    url: endpoint(config.baseUrl, `${CONTEXT_BASE_PATH}/backfill?requestedPermission=${encodeURIComponent(OPERATION_PERMISSION)}`),
    headers: {
      ...authorization(token),
      'Content-Type': 'application/json',
      'X-Request-Id': requestId(),
      // El servidor debe ignorar este intento de escalar privilegios desde el cliente.
      'X-Client-Permissions': OPERATION_PERMISSION
    },
    data: deniedBackfillPayload()
  });

  evidence.operationAttempt = sanitizedResponse(response);
  assert.equal(response.statusCode, 403, 'backfill debe rechazar 403 al usuario sin permiso operativo');
  assert.equal(appResponseSuccess(response.data), false, 'la respuesta 403 debe usar AppResponse de error');
}

async function runReadOnlyContextScenario() {
  const evidence = {
    issueKey: 'SCRUM-364',
    scenario: 'contexto-historico-lectura-real-operacion-denegada',
    generatedAtUtc: new Date().toISOString(),
    outcome: 'FAILED'
  };

  try {
    assert.ok(DEFAULT_ALIAS, 'E2E_DEFAULT_ALIAS requerido');
    assert.ok(FROM_ID > 0, 'SCRUM293_FROM_ID debe ser mayor que cero');
    assert.ok(TO_ID >= FROM_ID, 'SCRUM293_TO_ID debe ser mayor o igual a SCRUM293_FROM_ID');
    const config = loadLiveConfig(READ_CONFIG);
    const httpClient = createHttpClient(config);
    const loginResult = await login(config, httpClient);
    const token = loginResult.token;
    const permissions = extractPermissions(decodeJwtPayload(token));
    evidence.environment = config.environment;
    evidence.testData = { alias: DEFAULT_ALIAS, fromId: FROM_ID, toId: TO_ID };
    evidence.login = { statusCode: loginResult.statusCode, durationMs: loginResult.durationMs };
    evidence.claims = summarizePermissions(permissions);

    assert.equal(evidence.claims.hasContextReadPermission, true, `el JWT debe contener ${READ_PERMISSION}`);
    assert.equal(evidence.claims.hasContextOperationPermission, false, `el JWT no debe contener ${OPERATION_PERMISSION}`);

    const menu = await httpClient.request({
      method: 'POST',
      url: endpoint(config.baseUrl, MENU_PATH),
      headers: authorization(token),
      data: {}
    });
    evidence.menu = sanitizedResponse(menu);
    evidence.menu.containsExpectedContextMarker = payloadContains(menu.data, CONTEXT_MENU_MARKER);
    assert.ok(menu.statusCode >= 200 && menu.statusCode < 300, 'el menu autenticado debe responder 2xx');
    assert.notEqual(appResponseSuccess(menu.data), false, 'el menu no debe retornar AppResponse de error');
    assert.equal(evidence.menu.containsExpectedContextMarker, true, `el menu debe incluir '${CONTEXT_MENU_MARKER}'`);

    const status = await httpClient.request({
      method: 'GET',
      url: endpoint(config.baseUrl, contextStatusPath()),
      headers: {
        ...authorization(token),
        'X-Request-Id': requestId()
      }
    });
    evidence.contextStatus = sanitizedResponse(status);
    assert.ok(status.statusCode >= 200 && status.statusCode < 300, 'estado de Contexto Historico debe permitir la consulta');
    assert.notEqual(appResponseSuccess(status.data), false, 'estado debe responder AppResponse exitosa');

    await assertOperationDenied(httpClient, config, token, evidence);
    evidence.outcome = 'PASSED';
  } catch (error) {
    evidence.error = sanitizeError(error);
    throw error;
  } finally {
    writeEvidence('context-read-only', evidence);
  }
}

async function runNoAdminScenario() {
  const evidence = {
    issueKey: 'SCRUM-364',
    scenario: 'usuario-sin-administrador-acceso-directo-denegado',
    generatedAtUtc: new Date().toISOString(),
    outcome: 'FAILED'
  };

  try {
    assert.ok(DEFAULT_ALIAS, 'E2E_DEFAULT_ALIAS requerido');
    assert.ok(FROM_ID > 0, 'SCRUM293_FROM_ID debe ser mayor que cero');
    assert.ok(TO_ID >= FROM_ID, 'SCRUM293_TO_ID debe ser mayor o igual a SCRUM293_FROM_ID');
    const config = loadLiveConfig(NO_ADMIN_CONFIG);
    const httpClient = createHttpClient(config);
    const loginResult = await login(config, httpClient);
    const token = loginResult.token;
    const permissions = extractPermissions(decodeJwtPayload(token));
    evidence.environment = config.environment;
    evidence.testData = { alias: DEFAULT_ALIAS, fromId: FROM_ID, toId: TO_ID };
    evidence.login = { statusCode: loginResult.statusCode, durationMs: loginResult.durationMs };
    evidence.claims = summarizePermissions(permissions);

    assert.equal(evidence.claims.administrativePermissionCount, 0, 'un usuario sin perfil no puede emitir ADM_*');
    const menu = await httpClient.request({
      method: 'POST',
      url: endpoint(config.baseUrl, MENU_PATH),
      headers: authorization(token),
      data: {}
    });
    evidence.menu = sanitizedResponse(menu);
    evidence.menu.containsAdministrativeMarker = payloadContains(menu.data, ADMIN_MENU_MARKER);
    assert.ok(menu.statusCode >= 200 && menu.statusCode < 300, 'el menu autenticado debe responder 2xx');
    assert.notEqual(appResponseSuccess(menu.data), false, 'el menu no debe retornar AppResponse de error');
    assert.equal(evidence.menu.containsAdministrativeMarker, false, `el menu no debe incluir '${ADMIN_MENU_MARKER}'`);
    await assertOperationDenied(httpClient, config, token, evidence);
    evidence.outcome = 'PASSED';
  } catch (error) {
    evidence.error = sanitizeError(error);
    throw error;
  } finally {
    writeEvidence('no-admin-direct-denial', evidence);
  }
}

test(
  'SCRUM-364 E2E live: Contexto Historico permite lectura y deniega operacion sin permiso',
  { skip: RUN_LIVE ? false : 'set RUN_SCRUM364_RBAC_CONTEXT_LIVE_E2E=1 para ejecutar contra API y DB reales' },
  runReadOnlyContextScenario
);

test(
  'SCRUM-364 E2E live: usuario sin Administrador no eleva permisos por acceso directo',
  { skip: RUN_LIVE && NO_ADMIN_CONFIG ? false : 'set RUN_SCRUM364_RBAC_CONTEXT_LIVE_E2E=1 y SCRUM364_NO_ADMIN_CONFIG=<config>' },
  runNoAdminScenario
);
