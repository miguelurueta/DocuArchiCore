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
const RUN_LIVE = process.env.RUN_SCRUM324_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const ID_RESPUESTA_RADICADO = Number(process.env.SCRUM324_ID_RESPUESTA_RADICADO || process.env.SCRUM323_ID_RESPUESTA_RADICADO || 615);
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB_ENV = Boolean(process.env.SCRUM324_MYSQL_CONNECTION_STRING || process.env.SCRUM323_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING);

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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM324_MYSQL_CONNECTION_STRING || process.env.SCRUM323_MYSQL_CONNECTION_STRING || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM324_MYSQL_COMMAND_TIMEOUT_SECONDS || process.env.SCRUM323_MYSQL_COMMAND_TIMEOUT_SECONDS || '60'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function scalar(sql) {
  const output = query(sql);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function loadLiveConfig() {
  const config = loadConfig(process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json'));
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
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

function livePlan() {
  return {
    flow: 'scrum-324-context-history-docproc-persistence-live',
    steps: [
      {
        name: 'persistencia-estados-fragmentos-docproc-respuesta-real',
        method: 'POST',
        path: '/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos',
        mutating: true,
        requiresAuth: true,
        body: {
          idRespuestaRadicado: ID_RESPUESTA_RADICADO,
          estados: ['pending', 'failed', 'ready', 'unsupported', 'pending_ocr', 'low_quality', 'skipped_duplicate'],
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
          reason: `SCRUM-324 live E2E persistencia docproc id=${ID_RESPUESTA_RADICADO}`
        },
        save: {
          operationId: ['data.operationId', 'data.OperationId'],
          processed: ['data.processed', 'data.Processed']
        }
      }
    ],
    missingInputs: []
  };
}

test('SCRUM-324 E2E live exige API, DB, JWT y fixture real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM324_LIVE_E2E=1 para ejecutar contra API/DB reales' }, () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB_ENV) missing.push('SCRUM324_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
  assert.ok(ID_RESPUESTA_RADICADO > 0, 'SCRUM324_ID_RESPUESTA_RADICADO debe ser positivo');
});

test('SCRUM-324 E2E live valida persistencia e idempotencia de fragmentos', { skip: RUN_LIVE && HAS_DB_ENV ? false : 'set RUN_SCRUM324_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  const existingDocuments = Number(scalar(`SELECT COUNT(*) FROM ra_context_history_document_index WHERE id_respuesta_radicado = ${ID_RESPUESTA_RADICADO}`));
  assert.ok(existingDocuments > 0, `fixture real sin documentos para id_respuesta_radicado=${ID_RESPUESTA_RADICADO}`);

  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login debe retornar JWT real');

  const result = await runFlow({
    plan: livePlan(),
    openApi: {},
    config,
    httpClient,
    token: loginResult.token,
    options: { allowMutations: true, env: config.environment }
  });

  assert.equal(result.status, 'passed', JSON.stringify(result.failures, null, 2));
  assert.ok(Number(result.context.processed || 0) > 0, 'debe procesar documentos reales');

  const operationId = result.context.operationId;
  assert.ok(operationId, 'operationId requerido');

  assert.ok(Number(scalar(`SELECT COUNT(*) FROM ra_docproc_job WHERE operation_id = '${operationId}'`)) > 0, 'debe existir ra_docproc_job');
  assert.ok(Number(scalar(`SELECT COUNT(*) FROM ra_context_history_document_index WHERE id_respuesta_radicado = ${ID_RESPUESTA_RADICADO} AND metadata_json LIKE '%docproc_job_id%'`)) > 0, 'metadata_json debe tener docproc_job_id');
  assert.equal(Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_index d
    INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
    WHERE d.id_respuesta_radicado = ${ID_RESPUESTA_RADICADO}
      AND d.extraction_status <> 'ready'
  `)), 0, 'no deben existir fragmentos para documentos no ready');
  assert.equal(Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_index d
    INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
    WHERE d.id_respuesta_radicado = ${ID_RESPUESTA_RADICADO}
      AND (f.stable_source_hash IS NULL OR f.stable_source_hash = '' OR f.fragment_hash IS NULL OR f.fragment_hash = '')
  `)), 0, 'fragmentos ready deben tener stable_source_hash y fragment_hash');
  assert.equal(Number(scalar(`
    SELECT COUNT(*)
    FROM (
      SELECT f.fragment_hash, COUNT(*) total
      FROM ra_context_history_document_index d
      INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
      WHERE d.id_respuesta_radicado = ${ID_RESPUESTA_RADICADO}
      GROUP BY f.fragment_hash
      HAVING COUNT(*) > 1
    ) dup
  `)), 0, 'no debe haber fragment_hash duplicado');
});
