const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { runFlow } = require('../src/flowRunner');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM323_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const ID_RESPUESTA_RADICADO = Number(process.env.SCRUM323_ID_RESPUESTA_RADICADO || 615);
const REQUIRED_PERMISSION = process.env.SCRUM323_REQUIRED_PERMISSION || 'gcor.ctxhist.index.operar';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB_ENV = Boolean(process.env.SCRUM323_MYSQL_CONNECTION_STRING || process.env.SCRUM314_MYSQL_CONNECTION_STRING || process.env.SCRUM307_MYSQL_CONNECTION_STRING)
  || ['SCRUM323_MYSQL_HOST', 'SCRUM323_MYSQL_USER', 'SCRUM323_MYSQL_PASSWORD', 'SCRUM323_MYSQL_DATABASE'].every((name) => Boolean(process.env[name]))
  || Boolean(APPSETTINGS_CONNECTION_STRING);

function loadAppSettingsConnectionString(alias) {
  for (const fileName of ['appsettings.Development.json', 'appsettings.json']) {
    const filePath = path.join(repoRoot, '..', 'DocuArchi.Api', fileName);
    if (!fs.existsSync(filePath)) {
      continue;
    }

    const parsed = JSON.parse(stripJsonComments(fs.readFileSync(filePath, 'utf8')));
    const value = parsed?.ConnectionStrings?.[`MySqlConnection_${alias}`];
    if (value) {
      return value;
    }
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
  const configPath = process.env.E2E_CONFIG
    || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.flow = {
    ...(config.flow || {}),
    allowMutations: true,
    allowDestructiveMethods: false,
    stopOnFailure: true
  };
  config.defaults = {
    ...(config.defaults || {}),
    defaultAlias: DEFAULT_ALIAS
  };
  return config;
}

function query(sql) {
  if (!process.env.SCRUM323_MYSQL_BIN) {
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
          SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM323_MYSQL_CONNECTION_STRING || process.env.SCRUM314_MYSQL_CONNECTION_STRING || process.env.SCRUM307_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
          SCRUM307_MYSQL_HOST: process.env.SCRUM323_MYSQL_HOST || process.env.SCRUM314_MYSQL_HOST || process.env.SCRUM307_MYSQL_HOST,
          SCRUM307_MYSQL_USER: process.env.SCRUM323_MYSQL_USER || process.env.SCRUM314_MYSQL_USER || process.env.SCRUM307_MYSQL_USER,
          SCRUM307_MYSQL_PASSWORD: process.env.SCRUM323_MYSQL_PASSWORD || process.env.SCRUM314_MYSQL_PASSWORD || process.env.SCRUM307_MYSQL_PASSWORD,
          SCRUM307_MYSQL_DATABASE: process.env.SCRUM323_MYSQL_DATABASE || process.env.SCRUM314_MYSQL_DATABASE || process.env.SCRUM307_MYSQL_DATABASE,
          SCRUM307_MYSQL_DATA_DLL: process.env.SCRUM323_MYSQL_DATA_DLL || process.env.SCRUM314_MYSQL_DATA_DLL || process.env.SCRUM307_MYSQL_DATA_DLL,
          SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM323_MYSQL_COMMAND_TIMEOUT_SECONDS || process.env.SCRUM314_MYSQL_COMMAND_TIMEOUT_SECONDS || process.env.SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS
        },
        stdio: ['pipe', 'pipe', 'pipe']
      }
    ).trim();
  }

  const mysqlArgs = [
    `--host=${process.env.SCRUM323_MYSQL_HOST}`,
    `--user=${process.env.SCRUM323_MYSQL_USER}`,
    '--batch',
    '--skip-column-names',
    process.env.SCRUM323_MYSQL_DATABASE
  ];

  return execFileSync(process.env.SCRUM323_MYSQL_BIN, [...mysqlArgs, '--execute', sql], {
    encoding: 'utf8',
    stdio: ['ignore', 'pipe', 'pipe'],
    env: {
      ...process.env,
      MYSQL_PWD: process.env.SCRUM323_MYSQL_PASSWORD || ''
    }
  }).trim();
}

function scalar(sql) {
  const output = query(sql);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function decodeJwtPayload(token) {
  const parts = String(token || '').split('.');
  if (parts.length < 2) {
    return {};
  }

  const payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
  return JSON.parse(Buffer.from(payload, 'base64').toString('utf8'));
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
  return {
    flow: 'scrum-323-context-history-docproc-live',
    steps: [
      {
        name: 'extraccion-documental-docproc-respuesta-real',
        method: 'POST',
        path: `${base}/extraer-documentos`,
        mutating: true,
        requiresAuth: true,
        body: {
          idRespuestaRadicado: ID_RESPUESTA_RADICADO,
          estados: ['pending', 'failed', 'ready', 'unsupported', 'pending_ocr', 'skipped_duplicate'],
          maxDocumentos: 20,
          batchSize: 20,
          maxFileBytes: 10485760,
          maxExtractedChars: 120000,
          fragmentMaxChars: 2000,
          maxFragments: 80,
          includeOcr: false,
          ocrProvider: null,
          dryRun: false,
          force: true,
          reason: `SCRUM-323 live E2E Document Processing id=${ID_RESPUESTA_RADICADO}`
        },
        save: {
          operationId: ['data.operationId', 'data.OperationId'],
          processed: ['data.processed', 'data.Processed'],
          ready: ['data.ready', 'data.Ready'],
          pendingOcr: ['data.pendingOcr', 'data.PendingOcr'],
          unsupported: ['data.unsupported', 'data.Unsupported'],
          failed: ['data.failed', 'data.Failed']
        }
      }
    ],
    missingInputs: []
  };
}

test('SCRUM-323 E2E live exige API, DB, JWT y fixture real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM323_LIVE_E2E=1 para ejecutar contra API/DB reales' }, () => {
  const requiredEnv = ['E2E_USER', 'E2E_PASSWORD'];
  const missing = requiredEnv.filter((name) => !process.env[name]);
  if (!HAS_DB_ENV) {
    missing.push('SCRUM323_MYSQL_CONNECTION_STRING or SCRUM323_MYSQL_HOST/USER/PASSWORD/DATABASE');
  }

  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
  assert.equal(fs.existsSync(path.join(repoRoot, 'Tools/e2e-agent/config.local.json')), true, 'config.local.json requerido');
  assert.ok(ID_RESPUESTA_RADICADO > 0, 'SCRUM323_ID_RESPUESTA_RADICADO debe ser positivo');
});

test('SCRUM-323 E2E live Contexto Historico consume Document Processing', { skip: RUN_LIVE && HAS_DB_ENV ? false : 'set RUN_SCRUM323_LIVE_E2E=1 y variables SCRUM323_MYSQL_* para ejecutar contra API/DB reales' }, async () => {
  const existingDocuments = Number(scalar(`SELECT COUNT(*) FROM ra_context_history_document_index WHERE id_respuesta_radicado = ${ID_RESPUESTA_RADICADO}`));
  assert.ok(existingDocuments > 0, `fixture real sin documentos en ra_context_history_document_index para id_respuesta_radicado=${ID_RESPUESTA_RADICADO}`);

  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login debe retornar JWT real');
  assert.ok(
    extractPermissions(loginResult.token).includes(REQUIRED_PERMISSION),
    `JWT real debe contener perm=${REQUIRED_PERMISSION}`
  );

  const result = await runFlow({
    plan: livePlan(),
    openApi: {},
    config,
    httpClient,
    token: loginResult.token,
    options: {
      allowMutations: true,
      env: config.environment
    }
  });

  assert.equal(result.status, 'passed', JSON.stringify(result.failures, null, 2));
  assert.ok(Number(result.context.processed || 0) > 0, 'debe procesar documentos reales');

  const operationId = result.context.operationId;
  const docprocJobs = Number(scalar(`SELECT COUNT(*) FROM ra_docproc_job WHERE operation_id = '${operationId}'`));
  assert.ok(docprocJobs > 0, `no se crearon jobs ra_docproc_job para operation_id=${operationId}`);

  const docprocEvents = Number(scalar(`SELECT COUNT(*) FROM ra_docproc_event e INNER JOIN ra_docproc_job j ON j.id = e.docproc_job_id WHERE j.operation_id = '${operationId}'`));
  assert.ok(docprocEvents > 0, `no se crearon eventos ra_docproc_event para operation_id=${operationId}`);

  const indexedWithTrace = Number(scalar(`SELECT COUNT(*) FROM ra_context_history_document_index WHERE id_respuesta_radicado = ${ID_RESPUESTA_RADICADO} AND metadata_json LIKE '%docproc_job_id%'`));
  assert.ok(indexedWithTrace > 0, 'metadata_json debe contener trazabilidad docproc_job_id');

  const falseFragments = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_index d
    INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
    WHERE d.id_respuesta_radicado = ${ID_RESPUESTA_RADICADO}
      AND d.extraction_status <> 'ready'
  `));
  assert.equal(falseFragments, 0, 'no deben existir fragmentos para documentos no ready');
});
