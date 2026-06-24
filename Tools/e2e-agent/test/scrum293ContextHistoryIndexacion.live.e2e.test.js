const assert = require('node:assert/strict');
const test = require('node:test');
const path = require('node:path');
const fs = require('node:fs');
const crypto = require('node:crypto');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { runFlow } = require('../src/flowRunner');

const RUN_LIVE = process.env.RUN_SCRUM293_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const FROM_ID = Number(process.env.SCRUM293_FROM_ID || 1);
const TO_ID = Number(process.env.SCRUM293_TO_ID || 14);
const REINDEX_ID = Number(process.env.SCRUM293_REINDEX_ID || TO_ID);
const RETRY_ERROR_CODE = process.env.SCRUM293_RETRY_ERROR_CODE || 'DOCUMENT_EXTRACTION_FAILED';
const REQUIRED_PERMISSION = process.env.SCRUM293_REQUIRED_PERMISSION || 'gcor.ctxhist.index.operar';
const EMULATE_PERMISSION = process.env.SCRUM293_EMULATE_PERMISSION === '1';
const EMULATED_LEGACY_PERMISSION = process.env.SCRUM293_EMULATED_PERMISSION || 'ctx-hist-index-admin';
const EMULATED_PERM = process.env.SCRUM293_EMULATED_PERM || REQUIRED_PERMISSION;

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG
    || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 30000)
  };
  config.contractValidation = {
    ...(config.contractValidation || {}),
    enabled: true,
    appResponseShape: true,
    requireMeta: false,
    requireErrors: false
  };
  config.flow = {
    ...(config.flow || {}),
    allowMutations: true,
    allowDestructiveMethods: false,
    stopOnFailure: true,
    requestDelayMs: Number(process.env.E2E_REQUEST_DELAY_MS || config.flow?.requestDelayMs || 0)
  };
  config.defaults = {
    ...(config.defaults || {}),
    defaultAlias: DEFAULT_ALIAS
  };
  return config;
}

function assertNoSensitivePayload(payload) {
  const text = JSON.stringify(payload).toLowerCase();
  for (const forbidden of [
    'c:\\',
    '\\\\',
    '/var/',
    'select ',
    'insert ',
    'update ',
    'delete ',
    'password',
    'connection string',
    'contenido documental completo',
    'bearer '
  ]) {
    assert.equal(text.includes(forbidden), false, `payload must not expose ${forbidden}`);
  }
}

function assertAppResponseStep(step) {
  assert.equal(step.classification, 'passed', `${step.name} debe pasar`);
  assert.ok(step.statusCode >= 200 && step.statusCode < 300, `${step.name} debe retornar 2xx`);
}

function decodeJwtPayload(token) {
  const parts = String(token || '').split('.');
  if (parts.length < 2) {
    return {};
  }

  const payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
  return JSON.parse(Buffer.from(payload, 'base64').toString('utf8'));
}

function base64UrlJson(value) {
  return Buffer.from(JSON.stringify(value), 'utf8').toString('base64url');
}

function stripJsonLineComments(text) {
  let result = '';
  let inString = false;
  let escaped = false;

  for (let i = 0; i < text.length; i += 1) {
    const current = text[i];
    const next = text[i + 1];

    if (!inString && current === '/' && next === '/') {
      while (i < text.length && text[i] !== '\n') {
        i += 1;
      }
      result += '\n';
      continue;
    }

    result += current;

    if (escaped) {
      escaped = false;
      continue;
    }

    if (current === '\\') {
      escaped = true;
      continue;
    }

    if (current === '"') {
      inString = !inString;
    }
  }

  return result;
}

function readJwtSettingsFromApi() {
  const appSettingsPath = process.env.SCRUM293_JWT_APPSETTINGS
    || path.resolve(__dirname, '..', '..', '..', '..', 'DocuArchi.Api', 'appsettings.json');

  if (!fs.existsSync(appSettingsPath)) {
    return {};
  }

  const rawSettings = stripJsonLineComments(fs.readFileSync(appSettingsPath, 'utf8'))
    .replace(/,\s*([}\]])/g, '$1');
  const appSettings = JSON.parse(rawSettings);
  return {
    key: appSettings?.Jwt?.Key,
    issuer: appSettings?.Jwt?.Issuer,
    audience: appSettings?.Jwt?.Audience
  };
}

function loadJwtSettings() {
  const fileSettings = readJwtSettingsFromApi();
  return {
    key: process.env.SCRUM293_JWT_KEY || fileSettings.key,
    issuer: process.env.SCRUM293_JWT_ISSUER || fileSettings.issuer,
    audience: process.env.SCRUM293_JWT_AUDIENCE || fileSettings.audience
  };
}

function normalizeArray(value) {
  if (Array.isArray(value)) {
    return value.map(String);
  }

  if (value == null) {
    return [];
  }

  return [String(value)];
}

function createEmulatedPermissionToken(originalToken) {
  const jwtSettings = loadJwtSettings();
  assert.ok(jwtSettings.key, 'SCRUM293_JWT_KEY requerido para emular permiso');

  const payload = decodeJwtPayload(originalToken);
  const now = Math.floor(Date.now() / 1000);
  const perms = new Set(normalizeArray(payload.perm));
  perms.add(EMULATED_PERM);

  const emulatedPayload = {
    ...payload,
    iss: jwtSettings.issuer || payload.iss,
    aud: jwtSettings.audience || payload.aud,
    iat: now,
    nbf: now - 5,
    exp: now + Number(process.env.SCRUM293_EMULATED_TOKEN_SECONDS || 3600),
    perm: [...perms],
    permission: EMULATED_LEGACY_PERMISSION
  };

  const header = { alg: 'HS256', typ: 'JWT' };
  const signingInput = `${base64UrlJson(header)}.${base64UrlJson(emulatedPayload)}`;
  const signature = crypto
    .createHmac('sha256', jwtSettings.key)
    .update(signingInput)
    .digest('base64url');

  return `${signingInput}.${signature}`;
}

function extractPermissions(token) {
  const payload = decodeJwtPayload(token);
  const permissions = [];
  for (const [key, value] of Object.entries(payload)) {
    if (String(key).toLowerCase() !== 'perm') {
      continue;
    }

    if (Array.isArray(value)) {
      permissions.push(...value.map(String));
    } else if (value != null) {
      permissions.push(String(value));
    }
  }

  return permissions;
}

function livePlan() {
  const base = '/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion';
  const reasonPrefix = `SCRUM-293 live E2E alias=${DEFAULT_ALIAS} rango=${FROM_ID}-${TO_ID}`;

  return {
    flow: 'scrum-293-context-history-indexacion-live',
    steps: [
      {
        name: 'estado-inicial',
        method: 'GET',
        path: `${base}/estado`,
        requiresAuth: true,
        save: {
          fallidosIniciales: ['data.fallidos', 'data.Fallidos'],
          checkpointInicial: ['data.ultimoCheckpoint.current', 'data.UltimoCheckpoint.Current']
        }
      },
      {
        name: 'backfill-rango-real-dry-run',
        method: 'POST',
        path: `${base}/backfill`,
        mutating: true,
        requiresAuth: true,
        body: {
          desdeIdRespuestaRadicado: FROM_ID - 1,
          hastaIdRespuestaRadicado: TO_ID,
          batchSize: Math.max(1, TO_ID - FROM_ID + 1),
          tramiteDocumento: null,
          force: false,
          dryRun: true,
          reason: `${reasonPrefix} backfill dryRun`
        },
        save: {
          backfillOperationId: ['data.operationId', 'data.OperationId'],
          backfillCheckpoint: ['data.checkpoint.current', 'data.Checkpoint.Current']
        }
      },
      {
        name: 'reindexacion-puntual-real',
        method: 'POST',
        path: `${base}/reindexar`,
        mutating: true,
        requiresAuth: true,
        body: {
          idRespuestaRadicado: REINDEX_ID,
          force: false,
          includeDocuments: true,
          includeAttachments: true,
          reason: `${reasonPrefix} reindex id=${REINDEX_ID}`
        },
        save: {
          reindexOperationId: ['data.operationId', 'data.OperationId']
        }
      },
      {
        name: 'reconciliacion-rango-real-dry-run',
        method: 'POST',
        path: `${base}/reconciliar`,
        mutating: true,
        requiresAuth: true,
        body: {
          desdeIdRespuestaRadicado: FROM_ID,
          hastaIdRespuestaRadicado: TO_ID,
          maxRegistros: Math.max(1, TO_ID - FROM_ID + 1),
          dryRun: true,
          force: false,
          reason: `${reasonPrefix} reconciliacion dryRun`
        },
        save: {
          reconcileDryRunOperationId: ['data.operationId', 'data.OperationId']
        }
      },
      {
        name: 'reconciliacion-rango-real-efectiva',
        method: 'POST',
        path: `${base}/reconciliar`,
        mutating: true,
        requiresAuth: true,
        body: {
          desdeIdRespuestaRadicado: FROM_ID,
          hastaIdRespuestaRadicado: TO_ID,
          maxRegistros: Math.max(1, TO_ID - FROM_ID + 1),
          dryRun: false,
          force: false,
          reason: `${reasonPrefix} reconciliacion efectiva`
        },
        save: {
          reconcileOperationId: ['data.operationId', 'data.OperationId']
        }
      },
      {
        name: 'estado-despues-operaciones',
        method: 'GET',
        path: `${base}/estado`,
        requiresAuth: true,
        save: {
          fallidosFinales: ['data.fallidos', 'data.Fallidos'],
          checkpointFinal: ['data.ultimoCheckpoint.current', 'data.UltimoCheckpoint.Current']
        }
      },
      {
        name: 'reintento-fallidos-real-limitado',
        method: 'POST',
        path: `${base}/reintentar-fallidos`,
        mutating: true,
        requiresAuth: true,
        body: {
          maxRegistros: 1,
          errorCode: RETRY_ERROR_CODE,
          force: false,
          reason: `${reasonPrefix} reintento fallido recuperable`
        },
        save: {
          retryOperationId: ['data.operationId', 'data.OperationId']
        }
      }
    ],
    missingInputs: []
  };
}

test('SCRUM-293 E2E live contra DocuArchi.Api y alias DA', { skip: RUN_LIVE ? false : 'set RUN_SCRUM293_LIVE_E2E=1 para ejecutar mutaciones reales' }, async () => {
  assert.ok(DEFAULT_ALIAS, 'E2E_DEFAULT_ALIAS requerido');
  assert.ok(FROM_ID > 0, 'SCRUM293_FROM_ID debe ser mayor que cero');
  assert.ok(TO_ID >= FROM_ID, 'SCRUM293_TO_ID debe ser mayor o igual a SCRUM293_FROM_ID');
  assert.ok(REINDEX_ID >= FROM_ID && REINDEX_ID <= TO_ID, 'SCRUM293_REINDEX_ID debe estar dentro del rango');

  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login debe retornar token');
  const token = EMULATE_PERMISSION
    ? createEmulatedPermissionToken(loginResult.token)
    : loginResult.token;
  const permissions = extractPermissions(token);
  assert.ok(
    permissions.includes(REQUIRED_PERMISSION),
    `JWT debe contener perm=${REQUIRED_PERMISSION}. Permisos actuales: ${permissions.length}.`
  );

  const result = await runFlow({
    plan: livePlan(),
    openApi: {},
    config,
    httpClient,
    token,
    options: {
      allowMutations: true,
      env: config.environment
    }
  });

  assert.equal(
    result.status,
    'passed',
    JSON.stringify({
      status: result.status,
      failures: result.failures,
      warnings: result.warnings,
      executedSteps: result.executedSteps
    }, null, 2)
  );
  assert.equal(result.executedSteps.length, 7);
  for (const step of result.executedSteps) {
    assertAppResponseStep(step);
    assertNoSensitivePayload(step);
  }

  assert.ok(result.context.backfillOperationId, 'backfill debe retornar operationId');
  assert.ok(result.context.reindexOperationId, 'reindexacion debe retornar operationId');
  assert.ok(result.context.reconcileDryRunOperationId, 'reconciliacion dryRun debe retornar operationId');
  assert.ok(result.context.reconcileOperationId, 'reconciliacion efectiva debe retornar operationId');
  assert.ok(result.context.retryOperationId, 'reintento debe retornar operationId');
});
