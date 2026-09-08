const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const fs = require('node:fs');
const path = require('node:path');
const { execFileSync } = require('node:child_process');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');
const { joinUrl } = require('../src/utils');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const RUN_LIVE = process.env.RUN_SCRUM314_LIVE_E2E === '1';
const RUN_STORED_ONLY = process.env.SCRUM314_STORED_ONLY === '1';

function query(sql) {
  if (!process.env.SCRUM314_MYSQL_BIN) {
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
          SCRUM307_MYSQL_CONNECTION_STRING: process.env.SCRUM314_MYSQL_CONNECTION_STRING || process.env.SCRUM307_MYSQL_CONNECTION_STRING,
          SCRUM307_MYSQL_HOST: process.env.SCRUM314_MYSQL_HOST || process.env.SCRUM307_MYSQL_HOST,
          SCRUM307_MYSQL_USER: process.env.SCRUM314_MYSQL_USER || process.env.SCRUM307_MYSQL_USER,
          SCRUM307_MYSQL_PASSWORD: process.env.SCRUM314_MYSQL_PASSWORD || process.env.SCRUM307_MYSQL_PASSWORD,
          SCRUM307_MYSQL_DATABASE: process.env.SCRUM314_MYSQL_DATABASE || process.env.SCRUM307_MYSQL_DATABASE,
          SCRUM307_MYSQL_DATA_DLL: process.env.SCRUM314_MYSQL_DATA_DLL || process.env.SCRUM307_MYSQL_DATA_DLL,
          SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS: process.env.SCRUM314_MYSQL_COMMAND_TIMEOUT_SECONDS || process.env.SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS
        },
        stdio: ['pipe', 'pipe', 'pipe']
      }
    ).trim();
  }

  const mysqlArgs = [
    `--host=${process.env.SCRUM314_MYSQL_HOST}`,
    `--user=${process.env.SCRUM314_MYSQL_USER}`,
    `--password=${process.env.SCRUM314_MYSQL_PASSWORD}`,
    '--batch',
    '--skip-column-names',
    process.env.SCRUM314_MYSQL_DATABASE
  ];

  return execFileSync(process.env.SCRUM314_MYSQL_BIN, [...mysqlArgs, '--execute', sql], {
    encoding: 'utf8',
    stdio: ['ignore', 'pipe', 'pipe']
  }).trim();
}

function queryRow(sql) {
  const output = query(sql);
  assert.ok(output, `query without rows: ${sql}`);
  return output.split(/\r?\n/)[0].split('\t');
}

test('SCRUM-314 E2E live exige API, DB, JWT y archivos reales', { skip: RUN_LIVE ? false : 'set RUN_SCRUM314_LIVE_E2E=1 para ejecutar contra API/DB reales' }, () => {
  const requiredEnv = [
    'E2E_USER',
    'E2E_PASSWORD'
  ];
  if (!RUN_STORED_ONLY) {
    requiredEnv.push('SCRUM314_OFFICE_PATH', 'SCRUM314_ALLOWED_ROOT');
  }
  const missing = requiredEnv.filter((name) => !process.env[name]);
  const hasConnectionString = Boolean(process.env.SCRUM314_MYSQL_CONNECTION_STRING);
  const hasDiscreteMysql = ['SCRUM314_MYSQL_HOST', 'SCRUM314_MYSQL_USER', 'SCRUM314_MYSQL_PASSWORD', 'SCRUM314_MYSQL_DATABASE']
    .every((name) => Boolean(process.env[name]));
  if (!hasConnectionString && !hasDiscreteMysql) {
    missing.push('SCRUM314_MYSQL_CONNECTION_STRING or SCRUM314_MYSQL_HOST/USER/PASSWORD/DATABASE');
  }
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
});

test('SCRUM-314 E2E live physical-path Office por Document Processing', { skip: RUN_LIVE && !RUN_STORED_ONLY ? false : 'set RUN_SCRUM314_LIVE_E2E=1 sin SCRUM314_STORED_ONLY=1' }, async () => {
  const context = await loginContext();
  const inputPath = process.env.SCRUM314_OFFICE_PATH;
  assert.ok(fs.existsSync(inputPath), `Office fixture not found: ${inputPath}`);

  await submitAndValidateOfficeJob({
    ...context,
    payload: {
      source: 'physical-path',
      filePath: inputPath,
      stableSourceId: `scrum-314:physical:${path.basename(inputPath)}`,
      metadata: {
        allowedPhysicalPathRoot: process.env.SCRUM314_ALLOWED_ROOT,
        operationId: `scrum-314-live-physical-${Date.now()}`,
        executionMode: 'worker'
      }
    },
    summaryFileName: 'physical-path-summary.json'
  });
});

test('SCRUM-314 E2E live stored-document Office sin re-upload', { skip: RUN_LIVE && process.env.SCRUM314_STORED_GABINETE && process.env.SCRUM314_STORED_ID_DOCUMENTO ? false : 'set RUN_SCRUM314_LIVE_E2E=1, SCRUM314_STORED_GABINETE y SCRUM314_STORED_ID_DOCUMENTO' }, async () => {
  const context = await loginContext();
  await submitAndValidateOfficeJob({
    ...context,
    payload: {
      source: 'stored-document',
      storedDocument: {
        gabinete: process.env.SCRUM314_STORED_GABINETE,
        idDocumento: Number(process.env.SCRUM314_STORED_ID_DOCUMENTO),
        alias: process.env.SCRUM314_STORED_ALIAS || process.env.SCRUM314_MYSQL_DATABASE,
        stableSourceId: `scrum-314:stored:${process.env.SCRUM314_STORED_GABINETE}:${process.env.SCRUM314_STORED_ID_DOCUMENTO}`
      },
      metadata: {
        operationId: `scrum-314-live-stored-${Date.now()}`,
        executionMode: 'worker'
      }
    },
    summaryFileName: 'stored-document-summary.json'
  });
});

test('SCRUM-314 E2E live temporary-upload Office reutiliza chunks existentes', { skip: RUN_LIVE && !RUN_STORED_ONLY ? false : 'set RUN_SCRUM314_LIVE_E2E=1 sin SCRUM314_STORED_ONLY=1' }, async () => {
  const context = await loginContext();
  const uploadPath = process.env.SCRUM314_TEMPORARY_UPLOAD_PATH || process.env.SCRUM314_OFFICE_PATH;
  assert.ok(fs.existsSync(uploadPath), `temporary upload fixture not found: ${uploadPath}`);

  const { rutaTemporalId, archivoTemporalId } = await uploadOneChunk(context, uploadPath);
  await submitAndValidateOfficeJob({
    ...context,
    payload: {
      source: 'temporary-upload',
      rutaTemporalId,
      archivoTemporalId,
      stableSourceId: `scrum-314:temporary-upload:${archivoTemporalId}`,
      metadata: {
        operationId: `scrum-314-live-upload-${Date.now()}`,
        executionMode: 'worker'
      }
    },
    summaryFileName: 'temporary-upload-summary.json',
    extraSummary: {
      rutaTemporalId,
      archivoTemporalId
    }
  });
});

test('SCRUM-314 E2E live physical-path inseguro rechaza controlado', { skip: RUN_LIVE && !RUN_STORED_ONLY ? false : 'set RUN_SCRUM314_LIVE_E2E=1 sin SCRUM314_STORED_ONLY=1' }, async () => {
  const { config, httpClient, token } = await loginContext();
  const inputPath = process.env.SCRUM314_OFFICE_PATH;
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
      stableSourceId: `scrum-314:negative:${Date.now()}`,
      requestedOutput: ['plain_text'],
      metadata: {
        allowedPhysicalPathRoot: process.env.SCRUM314_UNSAFE_ALLOWED_ROOT || path.join(process.env.SCRUM314_ALLOWED_ROOT, 'outside-root')
      }
    }
  });

  assert.ok(response.ok, response.error || 'HTTP client failed');
  assert.equal(response.data?.success, true, `Document Processing should create controlled unsupported job: ${JSON.stringify(response.data)}`);
  const jobId = Number(response.data?.data?.jobId ?? response.data?.data?.JobId);
  assert.ok(jobId > 0, `jobId invalido: ${JSON.stringify(response.data)}`);
  assert.equal(query(`SELECT status FROM ra_docproc_job WHERE id = ${jobId}`), 'unsupported');
  assert.equal(query(`SELECT error_code FROM ra_docproc_job WHERE id = ${jobId}`), 'DOCPROC_PHYSICAL_PATH_OUTSIDE_ROOT');
});

async function loginContext() {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');
  return { config, httpClient, token: loginResult.token };
}

async function uploadOneChunk({ config, httpClient, token }, uploadPath) {
  const file = fs.readFileSync(uploadPath);
  const init = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/gestor-documental/documentos/reemplazopdf/upload-temporal/init'),
    headers: {
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json',
      Accept: 'application/json'
    },
    data: {
      NombreOriginal: path.basename(uploadPath),
      TamanoBytes: file.length,
      Extension: path.extname(uploadPath),
      HashSha256Esperado: crypto.createHash('sha256').update(file).digest('hex'),
      NumeroChunks: 1
    }
  });

  assert.ok(init.ok, init.error || 'upload init HTTP client failed');
  assert.equal(init.data?.success, true, `upload init failed: ${JSON.stringify(init.data)}`);
  const rutaTemporalId = init.data?.data?.RutaTemporalId ?? init.data?.data?.rutaTemporalId;
  const archivoTemporalId = init.data?.data?.ArchivoTemporalId ?? init.data?.data?.archivoTemporalId;
  assert.ok(rutaTemporalId, `rutaTemporalId faltante: ${JSON.stringify(init.data)}`);
  assert.ok(archivoTemporalId, `archivoTemporalId faltante: ${JSON.stringify(init.data)}`);

  const chunk = await httpClient.request({
    method: 'PUT',
    url: joinUrl(config.baseUrl, `/api/gestor-documental/documentos/reemplazopdf/upload-temporal/${encodeURIComponent(rutaTemporalId)}/${encodeURIComponent(archivoTemporalId)}/chunk/0`),
    headers: {
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/octet-stream',
      'Content-Length': file.length,
      'X-Total-Chunks': '1',
      Accept: 'application/json'
    },
    data: file
  });
  assert.ok(chunk.ok, chunk.error || 'upload chunk HTTP client failed');
  assert.equal(chunk.data?.success, true, `upload chunk failed: ${JSON.stringify(chunk.data)}`);

  const complete = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, `/api/gestor-documental/documentos/reemplazopdf/upload-temporal/${encodeURIComponent(rutaTemporalId)}/${encodeURIComponent(archivoTemporalId)}/complete`),
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: 'application/json'
    }
  });
  assert.ok(complete.ok, complete.error || 'upload complete HTTP client failed');
  assert.equal(complete.data?.success, true, `upload complete failed: ${JSON.stringify(complete.data)}`);

  return { rutaTemporalId, archivoTemporalId };
}

async function submitAndValidateOfficeJob({
  config,
  httpClient,
  token,
  payload,
  summaryFileName,
  extraSummary = {}
}) {
  cleanupPreviousScrum314PendingJobs();

  const response = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/document-processing/jobs'),
    headers: {
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json',
      Accept: 'application/json'
    },
    data: {
      ...payload,
      requestedProfileKey: process.env.SCRUM314_REQUESTED_PROFILE_KEY || undefined,
      requestedOutput: ['plain_text', 'quality_report'],
      priority: 'normal'
    }
  });

  assert.ok(response.ok, response.error || 'HTTP client failed');
  assert.ok(response.statusCode >= 200 && response.statusCode < 300, `unexpected HTTP ${response.statusCode}: ${JSON.stringify(response.data)}`);
  assert.equal(response.data?.success, true, `AppResponses success expected: ${JSON.stringify(response.data)}`);

  const responseBody = response.data?.data || {};
  const jobId = Number(responseBody.jobId ?? responseBody.JobId);
  assert.ok(jobId > 0, `jobId invalido: ${JSON.stringify(response.data)}`);
  assert.equal(query(`SELECT processor_type FROM ra_docproc_job WHERE id = ${jobId}`), 'OFFICE');

  const processorJobId = Number(query(`SELECT processor_job_id FROM ra_docproc_job WHERE id = ${jobId}`));
  assert.ok(processorJobId > 0, 'processor_job_id debe referenciar ra_office_job');
  assert.equal(query(`SELECT COUNT(*) FROM ra_office_job WHERE id = ${processorJobId}`), '1');

  await waitUntil(() => {
    const status = query(`SELECT status FROM ra_office_job WHERE id = ${processorJobId}`);
    return /^(ready|failed|low_quality|converter_unavailable|conversion_failed|unsupported)$/.test(status);
  }, Number(process.env.SCRUM314_WORKER_WAIT_MS || 180000), 2000);

  const finalOfficeStatus = query(`SELECT status FROM ra_office_job WHERE id = ${processorJobId}`);
  const docprocStatus = query(`SELECT status FROM ra_docproc_job WHERE id = ${jobId}`);
  assert.equal(finalOfficeStatus, 'ready', `Office debe finalizar ready en prueba positiva. Estado real: ${finalOfficeStatus}`);
  assert.equal(docprocStatus, 'ready');
  assert.equal(query(`SELECT COUNT(*) FROM ra_office_artifact WHERE office_job_id = ${processorJobId} AND artifact_type = 'plain_text'`), '1');
  const reflectedArtifactCount = Number(query(`SELECT COUNT(*) FROM ra_docproc_artifact WHERE docproc_job_id = ${jobId} AND processor_type = 'OFFICE'`));
  if (process.env.SCRUM314_EXPECT_OFFICE_ARTIFACT) {
    assert.ok(reflectedArtifactCount >= 2, `ra_docproc_artifact debe reflejar texto y artefactos Office; real=${reflectedArtifactCount}`);
  } else {
    assert.ok(reflectedArtifactCount >= 1, `ra_docproc_artifact debe reflejar al menos texto Office; real=${reflectedArtifactCount}`);
  }
  assert.ok(Number(query(`SELECT COUNT(*) FROM ra_office_text_chunk WHERE office_job_id = ${processorJobId}`)) > 0, 'ra_office_text_chunk debe tener segmentos reales');
  if (process.env.SCRUM314_EXPECT_OFFICE_ARTIFACT) {
    assert.equal(
      query(`SELECT COUNT(*) FROM ra_office_artifact WHERE office_job_id = ${processorJobId} AND artifact_type = '${process.env.SCRUM314_EXPECT_OFFICE_ARTIFACT}'`),
      '1',
      `ra_office_artifact debe incluir ${process.env.SCRUM314_EXPECT_OFFICE_ARTIFACT}`
    );
    assert.equal(
      query(`SELECT COUNT(*) FROM ra_docproc_artifact WHERE docproc_job_id = ${jobId} AND processor_type = 'OFFICE' AND artifact_type = '${process.env.SCRUM314_EXPECT_OFFICE_ARTIFACT}'`),
      '1',
      `ra_docproc_artifact debe reflejar ${process.env.SCRUM314_EXPECT_OFFICE_ARTIFACT}`
    );
  }

  const [provider, textLength] = queryRow(`
    SELECT provider, COALESCE(text_length, 0)
    FROM ra_office_job
    WHERE id = ${processorJobId}
  `);
  assert.ok(Number(textLength) > 0, `Office debe entregar texto; text_length real=${textLength}`);

  const artifactChecks = validateOfficeArtifactFiles(processorJobId);
  const textEvidence = validatePlainTextAndChunks(processorJobId, Number(textLength));
  const pdfaEvidence = getOptionalConvertedPdfaArtifact(processorJobId);

  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-314-office-document-processing-live');
  fs.mkdirSync(outDir, { recursive: true });
  fs.writeFileSync(path.join(outDir, summaryFileName), JSON.stringify({
    jobId,
    officeJobId: processorJobId,
    finalOfficeStatus,
    finalDocprocStatus: docprocStatus,
    provider,
    textLength: Number(textLength),
    artifacts: artifactChecks,
    plainText: textEvidence,
    convertedPdfa: pdfaEvidence,
    ...extraSummary
  }, null, 2));
}

function validatePlainTextAndChunks(officeJobId, expectedTextLength) {
  const [artifactPath, relativePath, sizeBytes] = queryRow(`
    SELECT artifact_path, relative_path, COALESCE(size_bytes, 0)
    FROM ra_office_artifact
    WHERE office_job_id = ${officeJobId}
      AND artifact_type = 'plain_text'
    LIMIT 1
  `);
  assert.ok(fs.existsSync(artifactPath), `plain_text fisico no existe para officeJobId=${officeJobId}: ${artifactPath}`);
  const content = fs.readFileSync(artifactPath, 'utf8');
  assert.ok(content.trim().length > 0, `plain_text fisico vacio para officeJobId=${officeJobId}: ${artifactPath}`);
  assert.ok(content.length >= expectedTextLength, `plain_text.txt no cubre text_length para officeJobId=${officeJobId}`);

  const [chunkCount, minStart, maxEnd, coveredCharacters] = queryRow(`
    SELECT COUNT(*), COALESCE(MIN(char_start), 0), COALESCE(MAX(char_end), 0), COALESCE(SUM(char_end - char_start), 0)
    FROM ra_office_text_chunk
    WHERE office_job_id = ${officeJobId}
  `).map(Number);
  assert.ok(chunkCount > 0, `ra_office_text_chunk debe tener chunks para officeJobId=${officeJobId}`);
  assert.equal(minStart, 0, `primer chunk debe iniciar en 0 para officeJobId=${officeJobId}`);
  assert.equal(maxEnd, expectedTextLength, `chunks deben cubrir exactamente text_length para officeJobId=${officeJobId}`);
  assert.ok(coveredCharacters >= expectedTextLength, `chunks no cubren el texto para officeJobId=${officeJobId}`);

  return {
    artifactPath,
    relativePath,
    sizeBytes: Number(sizeBytes),
    charLength: content.length,
    expectedTextLength,
    chunkCount,
    coveredCharacters
  };
}

function getOptionalConvertedPdfaArtifact(officeJobId) {
  const rows = query(`
    SELECT artifact_path, relative_path, COALESCE(size_bytes, 0), artifact_hash
    FROM ra_office_artifact
    WHERE office_job_id = ${officeJobId}
      AND artifact_type = 'converted_pdfa'
    LIMIT 1
  `);
  if (!rows) {
    return null;
  }

  const [artifactPath, relativePath, sizeBytes, artifactHash] = rows.split(/\r?\n/)[0].split('\t');
  assert.ok(fs.existsSync(artifactPath), `converted_pdfa fisico no existe para officeJobId=${officeJobId}: ${artifactPath}`);
  const stat = fs.statSync(artifactPath);
  assert.ok(stat.size > 0, `converted_pdfa fisico vacio para officeJobId=${officeJobId}: ${artifactPath}`);
  assert.equal(stat.size, Number(sizeBytes), `size_bytes no coincide para converted_pdfa officeJobId=${officeJobId}`);

  return {
    artifactPath,
    relativePath,
    sizeBytes: stat.size,
    artifactHash
  };
}

function validateOfficeArtifactFiles(officeJobId) {
  const rows = query(`
    SELECT artifact_type, artifact_path, relative_path, COALESCE(size_bytes, 0)
    FROM ra_office_artifact
    WHERE office_job_id = ${officeJobId}
    ORDER BY id
  `);
  assert.ok(rows, `ra_office_artifact sin filas para officeJobId=${officeJobId}`);

  return rows.split(/\r?\n/)
    .filter(Boolean)
    .map((row) => {
      const [artifactType, artifactPath, relativePath, sizeBytes] = row.split('\t');
      assert.ok(artifactPath, `artifact_path vacio para officeJobId=${officeJobId}, artifactType=${artifactType}`);
      assert.ok(fs.existsSync(artifactPath), `artifact_path no existe para officeJobId=${officeJobId}, artifactType=${artifactType}: ${artifactPath}`);
      const stat = fs.statSync(artifactPath);
      assert.ok(stat.isFile(), `artifact_path no es archivo para officeJobId=${officeJobId}, artifactType=${artifactType}: ${artifactPath}`);
      assert.equal(stat.size, Number(sizeBytes), `size_bytes no coincide para officeJobId=${officeJobId}, artifactType=${artifactType}: ${artifactPath}`);
      return {
        artifactType,
        relativePath,
        exists: true,
        sizeBytes: stat.size
      };
    });
}

function cleanupPreviousScrum314PendingJobs() {
  query(`
    UPDATE ra_office_job
    SET status = 'cancelled',
        error_code = 'E2E_RESET',
        error_message = 'SCRUM-314 live E2E reset before controlled run',
        updated_at = NOW()
    WHERE stable_source_id LIKE 'scrum-314:%'
      AND status IN ('queued', 'retry_pending')
  `);

  query(`
    UPDATE ra_docproc_job
    SET status = 'cancelled',
        error_code = 'E2E_RESET',
        error_message = 'SCRUM-314 live E2E reset before controlled run',
        updated_at = NOW()
    WHERE stable_source_id LIKE 'scrum-314:%'
      AND status = 'queued'
  `);
}

async function waitUntil(predicate, timeoutMs, intervalMs) {
  const started = Date.now();
  let lastError;
  while (Date.now() - started < timeoutMs) {
    try {
      if (predicate()) {
        return;
      }
    } catch (error) {
      lastError = error;
    }
    await new Promise((resolve) => setTimeout(resolve, intervalMs));
  }
  if (lastError) {
    throw lastError;
  }
  throw new Error(`condition not met within ${timeoutMs}ms`);
}

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.SCRUM314_E2E_TIMEOUT_MS || process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 1800000)
  };
  return config;
}
