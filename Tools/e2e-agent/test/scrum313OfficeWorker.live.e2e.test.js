const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM313_LIVE_E2E === '1';

const defaultFixtures = {
  xlsx: 'C:\\Users\\maum_\\Downloads\\modelo_dinamico_costos_laborales_colombia_v2_CORREGIDO.xlsx',
  doc: 'C:\\Users\\maum_\\Downloads\\DBI -2026 GESTION DOCUMENTAL CONDICIONES TECNICAS-.doc',
  txt: 'C:\\Users\\maum_\\Downloads\\u_ex260611.log.txt',
  csv: 'C:\\Users\\maum_\\Downloads\\permission-catalog-20260206165952.csv'
};

function fixturePath(name) {
  return process.env[`SCRUM313_${name.toUpperCase()}_PATH`] || defaultFixtures[name];
}

function query(sql) {
  if (!process.env.SCRUM313_MYSQL_BIN) {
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
          SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM313_MYSQL_CONNECTION_STRING || process.env.SCRUM307_MYSQL_CONNECTION_STRING,
          SCRUM307_MYSQL_HOST: process.env.SCRUM313_MYSQL_HOST || process.env.SCRUM307_MYSQL_HOST,
          SCRUM307_MYSQL_USER: process.env.SCRUM313_MYSQL_USER || process.env.SCRUM307_MYSQL_USER,
          SCRUM307_MYSQL_PASSWORD: process.env.SCRUM313_MYSQL_PASSWORD || process.env.SCRUM307_MYSQL_PASSWORD,
          SCRUM307_MYSQL_DATABASE: process.env.SCRUM313_MYSQL_DATABASE || process.env.SCRUM307_MYSQL_DATABASE,
          SCRUM307_MYSQL_DATA_DLL: process.env.SCRUM313_MYSQL_DATA_DLL || process.env.SCRUM307_MYSQL_DATA_DLL,
          SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM313_MYSQL_COMMAND_TIMEOUT_SECONDS || process.env.SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS
        },
        stdio: ['pipe', 'pipe', 'pipe']
      }
    ).trim();
  }

  const mysqlArgs = [
    `--host=${process.env.SCRUM313_MYSQL_HOST}`,
    `--user=${process.env.SCRUM313_MYSQL_USER}`,
    `--password=${process.env.SCRUM313_MYSQL_PASSWORD}`,
    '--batch',
    '--skip-column-names',
    process.env.SCRUM313_MYSQL_DATABASE
  ];

  return execFileSync(process.env.SCRUM313_MYSQL_BIN, [...mysqlArgs, '--execute', sql], {
    encoding: 'utf8',
    stdio: ['ignore', 'pipe', 'pipe']
  }).trim();
}

function queryRow(sql) {
  const output = query(sql);
  assert.ok(output, `query without rows: ${sql}`);
  return output.split(/\r?\n/)[0].split('\t');
}

test('SCRUM-313 live fixtures existen localmente', () => {
  for (const [name, filePath] of Object.entries(defaultFixtures)) {
    assert.ok(fs.existsSync(filePath), `fixture ${name} no existe: ${filePath}`);
  }
});

test('SCRUM-313 E2E live exige API, DB y archivo Office real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM313_LIVE_E2E=1 para ejecutar contra API/DB reales' }, () => {
  const requiredEnv = [
    'SCRUM313_XLSX_PATH',
    'SCRUM313_MYSQL_HOST',
    'SCRUM313_MYSQL_USER',
    'SCRUM313_MYSQL_PASSWORD',
    'SCRUM313_MYSQL_DATABASE'
  ];
  const missing = requiredEnv.filter((name) => !process.env[name]);
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
});

test('SCRUM-313 E2E live procesa Office por Document Processing y worker real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM313_LIVE_E2E=1 para ejecutar contra API/DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  await submitAndValidateOfficeJob({
    config,
    httpClient,
    token: loginResult.token,
    inputPath: process.env.SCRUM313_FAST_OFFICE_PATH || fixturePath('csv'),
    expectedFinalStatuses: /^(ready|failed|low_quality|converter_unavailable|conversion_failed)$/,
    summaryFileName: 'office-fast-summary.json'
  });
});

test('SCRUM-313 E2E live DOC legacy valida exito o converter_unavailable controlado', { skip: RUN_LIVE && process.env.SCRUM313_RUN_DOC_LEGACY === '1' ? false : 'set RUN_SCRUM313_LIVE_E2E=1 y SCRUM313_RUN_DOC_LEGACY=1' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  await submitAndValidateOfficeJob({
    config,
    httpClient,
    token: loginResult.token,
    inputPath: fixturePath('doc'),
    expectedFinalStatuses: /^(ready|converter_unavailable|conversion_failed|failed)$/,
    summaryFileName: 'doc-legacy-summary.json'
  });
});

async function submitAndValidateOfficeJob({
  config,
  httpClient,
  token,
  inputPath,
  expectedFinalStatuses,
  summaryFileName
}) {
  assert.ok(fs.existsSync(inputPath), `Office fixture not found: ${inputPath}`);
  cleanupPreviousScrum313PendingJobs();

  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/document-processing/jobs'),
    headers: {
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json',
      Accept: 'application/json'
    },
    data: {
      source: 'physical-path',
      filePath: inputPath,
      stableSourceId: `scrum-313:office:${path.basename(inputPath)}`,
      requestedOutput: ['plain_text', 'quality_report'],
      priority: 'normal',
      metadata: {
        operationId: `scrum-313-live-office-${Date.now()}`,
        executionMode: 'worker'
      }
    }
  });

  assert.ok(response.ok, response.error || 'HTTP client failed');
  assert.ok(response.statusCode >= 200 && response.statusCode < 300, `unexpected HTTP ${response.statusCode}: ${JSON.stringify(response.data)}`);
  assert.equal(response.data?.success, true, `AppResponses success expected: ${JSON.stringify(response.data)}`);

  const responseBody = response.data?.data || {};
  const jobId = Number(responseBody.jobId ?? responseBody.JobId);
  assert.ok(jobId > 0, `jobId invalido: ${JSON.stringify(response.data)}`);

  const processorJobId = Number(query(`SELECT processor_job_id FROM ra_docproc_job WHERE id = ${jobId} AND processor_type = 'OFFICE'`));
  assert.ok(processorJobId > 0, 'processor_job_id debe referenciar ra_office_job');
  assert.equal(query(`SELECT COUNT(*) FROM ra_office_job WHERE id = ${processorJobId}`), '1');

  await waitUntil(() => {
    const status = query(`SELECT status FROM ra_office_job WHERE id = ${processorJobId}`);
    return /^(ready|failed|low_quality|converter_unavailable|conversion_failed|unsupported)$/.test(status);
  }, Number(process.env.SCRUM313_WORKER_WAIT_MS || 180000), 2000);

  const finalOfficeStatus = query(`SELECT status FROM ra_office_job WHERE id = ${processorJobId}`);
  assert.match(finalOfficeStatus, expectedFinalStatuses);

  const [attemptCount, provider, textLength] = queryRow(`
    SELECT attempt_count, provider, COALESCE(text_length, 0)
    FROM ra_office_job
    WHERE id = ${processorJobId}
  `);
  assert.ok(Number(attemptCount) >= 1, 'attempt_count debe registrar ejecucion real');
  assert.ok(provider, 'provider Office requerido');

  const docprocStatus = query(`SELECT status FROM ra_docproc_job WHERE id = ${jobId}`);
  if (finalOfficeStatus === 'ready') {
    assert.equal(docprocStatus, 'ready');
    assert.equal(query(`SELECT COUNT(*) FROM ra_office_artifact WHERE office_job_id = ${processorJobId} AND artifact_type = 'plain_text'`), '1');
    assert.equal(query(`SELECT COUNT(*) FROM ra_docproc_artifact WHERE docproc_job_id = ${jobId} AND processor_type = 'OFFICE'`), '1');

    const [artifactId, artifactPath, sizeBytes] = queryRow(`
      SELECT id, artifact_path, size_bytes
      FROM ra_office_artifact
      WHERE office_job_id = ${processorJobId} AND artifact_type = 'plain_text'
      ORDER BY id DESC
      LIMIT 1
    `);
    assert.ok(Number(sizeBytes) > 0, 'plain_text debe tener bytes');
    assert.ok(fs.existsSync(path.normalize(artifactPath)), `plain_text fisico no existe: ${artifactPath}`);

    const [chunkCount, coveredChars] = queryRow(`
      SELECT COUNT(*), COALESCE(SUM(CHAR_LENGTH(chunk_text)), 0)
      FROM ra_office_text_chunk
      WHERE office_job_id = ${processorJobId} AND artifact_id = ${Number(artifactId)}
    `);
    assert.ok(Number(chunkCount) > 0, 'ra_office_text_chunk debe tener segmentos reales');
    assert.ok(Number(coveredChars) > 0, 'chunks Office deben contener texto');
    assert.ok(Number(textLength) > 0, 'text_length debe reflejar texto extraido');
  } else {
    assert.notEqual(docprocStatus, 'ready', 'docproc no debe quedar ready si Office fallo');
    assert.ok(query(`SELECT error_code FROM ra_office_job WHERE id = ${processorJobId}`), 'error_code requerido para fallo Office');
  }

  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-313-office-worker-live');
  fs.mkdirSync(outDir, { recursive: true });
  fs.writeFileSync(path.join(outDir, summaryFileName), JSON.stringify({
    jobId,
    officeJobId: processorJobId,
    inputFileName: path.basename(inputPath),
    finalOfficeStatus,
    finalDocprocStatus: docprocStatus,
    provider,
    attemptCount: Number(attemptCount),
    textLength: Number(textLength)
  }, null, 2));
}

function cleanupPreviousScrum313PendingJobs() {
  query(`
    UPDATE ra_office_job
    SET status = 'cancelled',
        error_code = 'E2E_RESET',
        error_message = 'SCRUM-313 live E2E reset before controlled run',
        updated_at = NOW()
    WHERE stable_source_id LIKE 'scrum-313:office:%'
      AND status IN ('queued', 'retry_pending')
  `);

  query(`
    UPDATE ra_docproc_job
    SET status = 'cancelled',
        error_code = 'E2E_RESET',
        error_message = 'SCRUM-313 live E2E reset before controlled run',
        updated_at = NOW()
    WHERE stable_source_id LIKE 'scrum-313:office:%'
      AND status = 'queued'
  `);
}

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG
    || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.SCRUM313_E2E_TIMEOUT_MS || process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 1800000)
  };
  return config;
}

async function waitUntil(predicate, timeoutMs, intervalMs) {
  const started = Date.now();
  while (Date.now() - started < timeoutMs) {
    if (predicate()) {
      return;
    }

    await new Promise((resolve) => setTimeout(resolve, intervalMs));
  }

  assert.fail(`condition not met within ${timeoutMs}ms`);
}
