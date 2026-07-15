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
const RUN_LIVE = process.env.RUN_SCRUM325_LIVE_E2E === '1';
const DEFAULT_ALIAS = process.env.E2E_DEFAULT_ALIAS || 'DA';
const REQUIRED_PERMISSION = process.env.SCRUM325_REQUIRED_PERMISSION || 'gcor.ctxhist.index.operar';
const INCLUDE_OCR = process.env.SCRUM325_INCLUDE_OCR === '1';
const MIN_FIXTURES = Number(process.env.SCRUM325_MIN_FIXTURES || 2);
const MAX_FIXTURES = Number(process.env.SCRUM325_MAX_FIXTURES || 3);
const WORKER_WAIT_MS = Number(process.env.SCRUM325_WORKER_WAIT_MS || 300000);
const WORKER_POLL_MS = Number(process.env.SCRUM325_WORKER_POLL_MS || 5000);
const CONCURRENCY = Number(process.env.SCRUM325_CONCURRENCY || 2);
const REQUIRE_READY = process.env.SCRUM325_REQUIRE_READY !== '0';
const APPSETTINGS_CONNECTION_STRING = loadAppSettingsConnectionString(DEFAULT_ALIAS);
const HAS_DB_ENV = Boolean(
  process.env.SCRUM325_MYSQL_CONNECTION_STRING
    || process.env.SCRUM324_MYSQL_CONNECTION_STRING
    || process.env.SCRUM323_MYSQL_CONNECTION_STRING
    || process.env.SCRUM314_MYSQL_CONNECTION_STRING
    || process.env.SCRUM307_MYSQL_CONNECTION_STRING
    || APPSETTINGS_CONNECTION_STRING
);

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
    timeoutMs: Number(process.env.SCRUM325_HTTP_TIMEOUT_MS || process.env.E2E_TIMEOUT_MS || 180000)
  };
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
        SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM325_MYSQL_CONNECTION_STRING
          || process.env.SCRUM324_MYSQL_CONNECTION_STRING
          || process.env.SCRUM323_MYSQL_CONNECTION_STRING
          || process.env.SCRUM314_MYSQL_CONNECTION_STRING
          || process.env.SCRUM307_MYSQL_CONNECTION_STRING
          || APPSETTINGS_CONNECTION_STRING,
        SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM325_MYSQL_COMMAND_TIMEOUT_SECONDS
          || process.env.SCRUM324_MYSQL_COMMAND_TIMEOUT_SECONDS
          || process.env.SCRUM323_MYSQL_COMMAND_TIMEOUT_SECONDS
          || '180'
      },
      stdio: ['pipe', 'pipe', 'pipe']
    }
  ).trim();
}

function scalar(sql) {
  const output = query(sql);
  return output.split(/\r?\n/)[0]?.split('\t')[0] || '';
}

function rows(sql) {
  const output = query(sql);
  return output ? output.split(/\r?\n/).filter(Boolean).map((row) => row.split('\t')) : [];
}

function escapeSql(value) {
  return String(value).replace(/\\/g, '\\\\').replace(/'/g, "''");
}

function tableExists(tableName) {
  return Number(scalar(`SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = '${escapeSql(tableName)}'`)) === 1;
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

function extractUsuarioId(token) {
  const payload = decodeJwtPayload(token);
  return payload.nameid || payload.sub || payload.usuarioId || payload.UsuarioId || '';
}

function resolveFixtureIds(limit = MAX_FIXTURES) {
  const configured = process.env.SCRUM325_ID_RESPUESTA_RADICADOS
    || process.env.SCRUM325_ID_RESPUESTA_RADICADO
    || process.env.SCRUM324_ID_RESPUESTA_RADICADO
    || process.env.SCRUM323_ID_RESPUESTA_RADICADO;
  if (configured) {
    return configured
      .split(',')
      .map((value) => Number(value.trim()))
      .filter((value) => value > 0)
      .slice(0, Math.max(1, limit));
  }

  return rows(`
    SELECT id_respuesta_radicado
    FROM ra_context_history_document_index
    WHERE id_respuesta_radicado IS NOT NULL
    GROUP BY id_respuesta_radicado
    HAVING COUNT(*) > 0
    ORDER BY MAX(CASE WHEN extension IN ('.DOCX', '.docx', '.PDF', '.pdf') THEN 1 ELSE 0 END) DESC,
             COUNT(*) DESC,
             id_respuesta_radicado DESC
    LIMIT ${Math.max(1, limit)}
  `).map((row) => Number(row[0])).filter((value) => value > 0);
}

function livePlan(idRespuestaRadicado, suffix = '') {
  return {
    flow: `scrum-325-context-history-docproc-closeout-live${suffix}`,
    steps: [
      {
        name: `cierre-e2e-contexto-historico-document-processing-${idRespuestaRadicado}`,
        method: 'POST',
        path: '/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos',
        mutating: true,
        requiresAuth: true,
        body: {
          idRespuestaRadicado,
          estados: ['pending', 'failed', 'ready', 'unsupported', 'pending_ocr', 'low_quality', 'skipped_duplicate'],
          maxDocumentos: Number(process.env.SCRUM325_MAX_DOCUMENTOS || 20),
          batchSize: Number(process.env.SCRUM325_BATCH_SIZE || 20),
          maxFileBytes: Number(process.env.SCRUM325_MAX_FILE_BYTES || 10485760),
          maxExtractedChars: Number(process.env.SCRUM325_MAX_EXTRACTED_CHARS || 120000),
          fragmentMaxChars: Number(process.env.SCRUM325_FRAGMENT_MAX_CHARS || 2000),
          maxFragments: Number(process.env.SCRUM325_MAX_FRAGMENTS || 80),
          includeOcr: INCLUDE_OCR,
          ocrProvider: process.env.SCRUM325_OCR_PROVIDER || null,
          dryRun: false,
          force: true,
          reason: `SCRUM-325 live E2E completo docproc id=${idRespuestaRadicado}${suffix}`
        },
        save: {
          operationId: ['data.operationId', 'data.OperationId', 'Data.operationId', 'Data.OperationId'],
          requestId: ['data.requestId', 'data.RequestId', 'Data.requestId', 'Data.RequestId', 'requestId', 'RequestId'],
          processed: ['data.processed', 'data.Processed', 'Data.processed', 'Data.Processed'],
          ready: ['data.ready', 'data.Ready', 'Data.ready', 'Data.Ready'],
          pendingOcr: ['data.pendingOcr', 'data.PendingOcr', 'Data.pendingOcr', 'Data.PendingOcr'],
          unsupported: ['data.unsupported', 'data.Unsupported', 'Data.unsupported', 'Data.Unsupported'],
          failed: ['data.failed', 'data.Failed', 'Data.failed', 'Data.Failed']
        }
      }
    ],
    missingInputs: []
  };
}

async function runExtraction({ config, httpClient, token, idRespuestaRadicado, suffix = '' }) {
  const result = await runFlow({
    plan: livePlan(idRespuestaRadicado, suffix),
    openApi: {},
    config,
    httpClient,
    token,
    options: { allowMutations: true, env: config.environment }
  });

  assert.equal(result.status, 'passed', JSON.stringify(result.failures, null, 2));
  assert.ok(result.context.operationId, 'operationId requerido');
  assert.ok(Number(result.context.processed || 0) > 0, `debe procesar documentos reales para idRespuestaRadicado=${idRespuestaRadicado}`);
  return result.context;
}

async function waitForOperationTerminal(operationId) {
  const escapedOperationId = escapeSql(operationId);
  await waitUntil(() => {
    const pending = Number(scalar(`
      SELECT COUNT(*)
      FROM ra_docproc_job
      WHERE operation_id = '${escapedOperationId}'
        AND status IN ('queued', 'running', 'retry_pending')
    `));
    return pending === 0;
  }, WORKER_WAIT_MS, WORKER_POLL_MS, () => summarizeDocprocStatuses(operationId));

  const nonTerminal = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_docproc_job
    WHERE operation_id = '${escapedOperationId}'
      AND status IN ('queued', 'running', 'retry_pending')
  `));
  assert.equal(nonTerminal, 0, `operationId=${operationId} dejo jobs sin terminar: ${summarizeDocprocStatuses(operationId)}`);
}

function summarizeDocprocStatuses(operationId) {
  const escapedOperationId = escapeSql(operationId);
  const output = rows(`
    SELECT processor_type, status, COUNT(*)
    FROM ra_docproc_job
    WHERE operation_id = '${escapedOperationId}'
    GROUP BY processor_type, status
    ORDER BY processor_type, status
  `);
  return output.map(([processor, status, total]) => `${processor}:${status}=${total}`).join(', ');
}

async function waitUntil(predicate, timeoutMs, intervalMs, describe = () => '') {
  const started = Date.now();
  let lastError;
  while (Date.now() - started < timeoutMs) {
    try {
      if (predicate()) return;
    } catch (error) {
      lastError = error;
    }
    await new Promise((resolve) => setTimeout(resolve, intervalMs));
  }

  const details = describe();
  throw lastError || new Error(`Timed out after ${timeoutMs}ms waiting for condition. ${details}`);
}

function validateOperationSql({ operationId, idRespuestaRadicado, requireReady = REQUIRE_READY }) {
  const escapedOperationId = escapeSql(operationId);
  const docprocJobs = Number(scalar(`SELECT COUNT(*) FROM ra_docproc_job WHERE operation_id = '${escapedOperationId}'`));
  assert.ok(docprocJobs > 0, `no se crearon jobs ra_docproc_job para operation_id=${operationId}`);

  const docprocEvents = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_docproc_event e
    INNER JOIN ra_docproc_job j ON j.id = e.docproc_job_id
    WHERE j.operation_id = '${escapedOperationId}'
  `));
  assert.ok(docprocEvents > 0, `no se crearon eventos ra_docproc_event para operation_id=${operationId}`);

  const contextEvents = Number(scalar(`SELECT COUNT(*) FROM ra_context_history_context_events WHERE operation_id = '${escapedOperationId}'`));
  assert.ok(contextEvents > 0, `no se crearon eventos ra_context_history_context_events para operation_id=${operationId}`);

  const docprocArtifacts = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_docproc_artifact a
    INNER JOIN ra_docproc_job j ON j.id = a.docproc_job_id
    WHERE j.operation_id = '${escapedOperationId}'
  `));

  const indexedWithTrace = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_index
    WHERE id_respuesta_radicado = ${idRespuestaRadicado}
      AND (metadata_json LIKE '%docproc_job_id%' OR metadata_json LIKE '%docprocJobId%')
  `));
  assert.ok(indexedWithTrace > 0, 'metadata_json debe contener trazabilidad docproc_job_id/docprocJobId');

  const falseFragments = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_index d
    INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
    WHERE d.id_respuesta_radicado = ${idRespuestaRadicado}
      AND d.extraction_status <> 'ready'
  `));
  assert.equal(falseFragments, 0, 'no deben existir fragmentos para documentos no ready');

  const fragmentsWithoutHash = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_index d
    INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
    WHERE d.id_respuesta_radicado = ${idRespuestaRadicado}
      AND d.extraction_status = 'ready'
      AND (f.stable_source_hash IS NULL OR f.stable_source_hash = '' OR f.fragment_hash IS NULL OR f.fragment_hash = '')
  `));
  assert.equal(fragmentsWithoutHash, 0, 'fragmentos ready deben tener stable_source_hash y fragment_hash');

  const duplicateFragmentHash = Number(scalar(`
    SELECT COUNT(*)
    FROM (
      SELECT f.fragment_hash, COUNT(*) total
      FROM ra_context_history_document_index d
      INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
      WHERE d.id_respuesta_radicado = ${idRespuestaRadicado}
      GROUP BY f.fragment_hash
      HAVING COUNT(*) > 1
    ) dup
  `));
  assert.equal(duplicateFragmentHash, 0, 'no debe haber fragment_hash duplicado');

  const duplicateDocumentSequence = Number(scalar(`
    SELECT COUNT(*)
    FROM (
      SELECT f.document_context_id, f.sequence, COUNT(*) total
      FROM ra_context_history_document_index d
      INNER JOIN ra_context_history_document_fragment f ON f.document_context_id = d.id
      WHERE d.id_respuesta_radicado = ${idRespuestaRadicado}
      GROUP BY f.document_context_id, f.sequence
      HAVING COUNT(*) > 1
    ) dup
  `));
  assert.equal(duplicateDocumentSequence, 0, 'no debe haber sequence duplicado por documento');

  const readyDocuments = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_index
    WHERE id_respuesta_radicado = ${idRespuestaRadicado}
      AND extraction_status = 'ready'
  `));
  const readyFragments = Number(scalar(`
    SELECT COUNT(*)
    FROM ra_context_history_document_fragment f
    INNER JOIN ra_context_history_document_index d ON d.id = f.document_context_id
    WHERE d.id_respuesta_radicado = ${idRespuestaRadicado}
      AND d.extraction_status = 'ready'
  `));
  if (requireReady) {
    assert.ok(readyDocuments > 0, `fixture ${idRespuestaRadicado} debe producir al menos un documento ready`);
    assert.ok(readyFragments > 0, `fixture ${idRespuestaRadicado} debe producir fragmentos/chunks de contexto`);
    assert.ok(docprocArtifacts > 0, `operationId=${operationId} debe reflejar artefactos Document Processing`);
  }

  validateSpecializedReferences(escapedOperationId);

  return {
    docprocJobs,
    docprocArtifacts,
    docprocEvents,
    contextEvents,
    readyDocuments,
    readyFragments,
    statusSummary: summarizeDocprocStatuses(operationId)
  };
}

function validateSpecializedReferences(escapedOperationId) {
  if (tableExists('ra_ocr_job')) {
    const orphanOcrDocproc = Number(scalar(`
      SELECT COUNT(*)
      FROM ra_docproc_job j
      LEFT JOIN ra_ocr_job o ON o.id = j.processor_job_id
      WHERE j.operation_id = '${escapedOperationId}'
        AND j.processor_type = 'OCR'
        AND o.id IS NULL
    `));
    assert.equal(orphanOcrDocproc, 0, 'todo docproc OCR debe referenciar ra_ocr_job');
  }

  if (tableExists('ra_office_job')) {
    const orphanOfficeDocproc = Number(scalar(`
      SELECT COUNT(*)
      FROM ra_docproc_job j
      LEFT JOIN ra_office_job o ON o.id = j.processor_job_id
      WHERE j.operation_id = '${escapedOperationId}'
        AND j.processor_type = 'OFFICE'
        AND o.id IS NULL
    `));
    assert.equal(orphanOfficeDocproc, 0, 'todo docproc OFFICE debe referenciar ra_office_job');
  }
}

function validateRequiredTables() {
  for (const tableName of [
    'ra_docproc_job',
    'ra_docproc_artifact',
    'ra_docproc_event',
    'ra_context_history_document_index',
    'ra_context_history_document_fragment',
    'ra_context_history_context_events',
    'ra_context_history_index_operation'
  ]) {
    assert.equal(tableExists(tableName), true, `${tableName} requerido`);
  }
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
  return {
    config,
    httpClient,
    token: loginResult.token,
    usuarioId: extractUsuarioId(loginResult.token)
  };
}

test('SCRUM-325 E2E live exige API, DB, JWT, workers y varios fixtures reales', { skip: RUN_LIVE ? false : 'set RUN_SCRUM325_LIVE_E2E=1 para ejecutar contra API/DB reales' }, () => {
  const missing = ['E2E_USER', 'E2E_PASSWORD'].filter((name) => !process.env[name]);
  if (!HAS_DB_ENV) missing.push('SCRUM325_MYSQL_CONNECTION_STRING or appsettings MySqlConnection_DA');
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);

  validateRequiredTables();
  const fixtureIds = resolveFixtureIds();
  assert.ok(
    fixtureIds.length >= MIN_FIXTURES,
    `SCRUM-325 requiere varios fixtures reales. Encontrados=${fixtureIds.join(', ')}; minimo=${MIN_FIXTURES}`
  );
});

test('SCRUM-325 E2E live completo procesa varios radicados hasta terminal y genera fragmentos', { skip: RUN_LIVE && HAS_DB_ENV ? false : 'set RUN_SCRUM325_LIVE_E2E=1 y DB real para ejecutar' }, async () => {
  validateRequiredTables();
  const context = await buildAuthenticatedContext();
  const fixtureIds = resolveFixtureIds();
  assert.ok(fixtureIds.length >= MIN_FIXTURES, `fixtures insuficientes: ${fixtureIds.join(', ')}`);

  const evidence = [];
  for (const idRespuestaRadicado of fixtureIds) {
    const existingDocuments = Number(scalar(`SELECT COUNT(*) FROM ra_context_history_document_index WHERE id_respuesta_radicado = ${idRespuestaRadicado}`));
    assert.ok(existingDocuments > 0, `fixture real sin documentos para id_respuesta_radicado=${idRespuestaRadicado}`);

    const run = await runExtraction({ ...context, idRespuestaRadicado });
    await waitForOperationTerminal(run.operationId);
    const sqlEvidence = validateOperationSql({ operationId: run.operationId, idRespuestaRadicado });
    evidence.push({
      idRespuestaRadicado,
      operationId: run.operationId,
      requestId: run.requestId || null,
      processed: Number(run.processed || 0),
      ready: Number(run.ready || 0),
      pendingOcr: Number(run.pendingOcr || 0),
      ...sqlEvidence
    });
  }

  console.log(JSON.stringify({
    scrum: 'SCRUM-325',
    mode: 'multi-fixture-terminal',
    usuarioId: context.usuarioId,
    includeOcr: INCLUDE_OCR,
    requireReady: REQUIRE_READY,
    evidence
  }, null, 2));
});

test('SCRUM-325 E2E live concurrencia controlada no duplica fragmentos ni deja jobs colgados', { skip: RUN_LIVE && HAS_DB_ENV ? false : 'set RUN_SCRUM325_LIVE_E2E=1 y DB real para ejecutar concurrencia' }, async () => {
  validateRequiredTables();
  assert.ok(CONCURRENCY >= 2, 'SCRUM325_CONCURRENCY debe ser >= 2');
  const context = await buildAuthenticatedContext();
  const fixtureIds = resolveFixtureIds(Math.max(CONCURRENCY, MIN_FIXTURES));
  assert.ok(fixtureIds.length > 0, 'se requiere al menos un fixture real');

  const selected = Array.from({ length: CONCURRENCY }, (_, index) => fixtureIds[index % fixtureIds.length]);
  const runs = await Promise.all(selected.map((idRespuestaRadicado, index) =>
    runExtraction({ ...context, idRespuestaRadicado, suffix: `-concurrent-${index + 1}` })
      .then((run) => ({ ...run, idRespuestaRadicado, index: index + 1 }))
  ));

  assert.equal(new Set(runs.map((run) => run.operationId)).size, runs.length, 'cada corrida concurrente debe tener operationId unico');

  const evidence = [];
  for (const run of runs) {
    await waitForOperationTerminal(run.operationId);
    const sqlEvidence = validateOperationSql({
      operationId: run.operationId,
      idRespuestaRadicado: run.idRespuestaRadicado,
      requireReady: false
    });
    evidence.push({
      idRespuestaRadicado: run.idRespuestaRadicado,
      operationId: run.operationId,
      index: run.index,
      processed: Number(run.processed || 0),
      ...sqlEvidence
    });
  }

  const duplicateFragments = Number(scalar(`
    SELECT COUNT(*)
    FROM (
      SELECT fragment_id, COUNT(*) total
      FROM ra_context_history_document_fragment
      GROUP BY fragment_id
      HAVING COUNT(*) > 1
    ) dup
  `));
  assert.equal(duplicateFragments, 0, 'concurrencia no debe duplicar fragment_id global');

  console.log(JSON.stringify({
    scrum: 'SCRUM-325',
    mode: 'concurrency',
    concurrency: CONCURRENCY,
    usuarioId: context.usuarioId,
    evidence
  }, null, 2));
});
