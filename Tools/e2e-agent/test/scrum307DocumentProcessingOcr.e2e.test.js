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
const RUN_LIVE = process.env.RUN_SCRUM307_LIVE_E2E === '1';

function read(relativePath) {
  return fs.readFileSync(path.join(repoRoot, relativePath), 'utf8');
}

function query(sql) {
  if (!process.env.SCRUM307_MYSQL_BIN) {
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
        stdio: ['pipe', 'pipe', 'pipe']
      }
    ).trim();
  }

  const mysqlArgs = [
    `--host=${process.env.SCRUM307_MYSQL_HOST}`,
    `--user=${process.env.SCRUM307_MYSQL_USER}`,
    `--password=${process.env.SCRUM307_MYSQL_PASSWORD}`,
    '--batch',
    '--skip-column-names',
    process.env.SCRUM307_MYSQL_DATABASE
  ];

  return execFileSync(process.env.SCRUM307_MYSQL_BIN, [...mysqlArgs, '--execute', sql], {
    encoding: 'utf8',
    stdio: ['ignore', 'pipe', 'pipe']
  }).trim();
}

function queryRow(sql) {
  const output = query(sql);
  assert.ok(output, `query without rows: ${sql}`);
  return output.split(/\r?\n/)[0].split('\t');
}

test('SCRUM-307 E2E deterministico valida integracion compilada OCR Document Processing', () => {
  const output = execFileSync(
    'dotnet',
    [
      'test',
      'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj',
      '--no-build',
      '--filter',
      'FullyQualifiedName~DocumentProcessingOcrIntegrationTests|FullyQualifiedName~OcrDependencyInjectionTests'
    ],
    { cwd: repoRoot, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }
  );

  assert.match(output, /Correctas!/);

  const service = read('../MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingServices.cs');
  assert.match(service, /IDocumentProcessingService/);
  assert.match(service, /IOcrDocumentProcessorAdapter/);
  assert.match(service, /TemporaryUploadDocumentProcessingSourceResolver/);
  assert.match(service, /StoredDocumentProcessingSourceResolver/);
  assert.match(service, /PhysicalPathDocumentProcessingSourceResolver/);
  assert.match(service, /DocumentProcessingProcessors\.Ocr/);

  const repository = read('../MiApp.Repository/Repositorio/DocumentProcessing/Core/DocumentProcessingRepository.cs');
  assert.match(repository, /DapperCrudEngine|IDapperCrudEngine/);
  assert.match(repository, /QueryOptions/);
  assert.match(repository, /ra_docproc_job/);
  assert.match(repository, /ra_docproc_artifact/);
  assert.match(repository, /ra_docproc_event/);

  const controller = read('../DocuArchi.Api/Controllers/DocumentProcessing/Core/DocumentProcessingController.cs');
  assert.match(controller, /\[ApiController\]/);
  assert.match(controller, /\[Authorize\]/);
  assert.match(controller, /AppResponses<DocumentProcessingJobAcceptedDto\?>/);
  assert.doesNotMatch(controller, /IOcrJobRepository|IOcrConfigurationRepository/);

  const docsDir = path.join(repoRoot, 'Docs/DocumentProcessing/Ocr/Core/SCRUM-307-servicio-ocr-integracion-e2e-documentacion');
  assert.ok(fs.existsSync(docsDir), `documentation folder missing: ${docsDir}`);
});

test('SCRUM-307 E2E live exige evidencia real de ra_docproc_* y ra_ocr_*', { skip: RUN_LIVE ? false : 'set RUN_SCRUM307_LIVE_E2E=1 y variables SCRUM307_MYSQL_* para ejecutar contra DB/API reales' }, () => {
  const requiredEnv = [
    'SCRUM307_PHYSICAL_PATH',
    'SCRUM307_MYSQL_HOST',
    'SCRUM307_MYSQL_USER',
    'SCRUM307_MYSQL_PASSWORD',
    'SCRUM307_MYSQL_DATABASE'
  ];
  const missing = requiredEnv.filter((name) => !process.env[name]);
  assert.deepEqual(missing, [], `missing live E2E env vars: ${missing.join(', ')}`);
});

test('SCRUM-307 E2E live physical-path crea job y valida evidencia SQL real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM307_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const physicalPath = process.env.SCRUM307_PHYSICAL_PATH;
  assert.ok(fs.existsSync(physicalPath), `physical path fixture not found: ${physicalPath}`);

  await submitAndValidateDocumentProcessingJob({
    config,
    httpClient,
    token: loginResult.token,
    sourceName: 'physical-path',
    inputPath: physicalPath,
    summaryFileName: 'physical-path-summary.json',
    payload: {
      source: 'physical-path',
      filePath: physicalPath,
      stableSourceId: `scrum-307:physical:${path.basename(physicalPath)}`
    }
  });
});

test('SCRUM-307 E2E live temporary-upload sube chunk real y valida evidencia SQL real', { skip: RUN_LIVE ? false : 'set RUN_SCRUM307_LIVE_E2E=1 para ejecutar contra API y DB reales' }, async () => {
  const config = loadLiveConfig();
  const httpClient = createHttpClient(config);
  const loginResult = await login(config, httpClient);
  assert.ok(loginResult.token, 'login real debe retornar token');

  const uploadPath = process.env.SCRUM307_TEMPORARY_UPLOAD_PATH || process.env.SCRUM307_PHYSICAL_PATH;
  assert.ok(fs.existsSync(uploadPath), `temporary upload fixture not found: ${uploadPath}`);

  const file = fs.readFileSync(uploadPath);
  const init = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, '/api/gestor-documental/documentos/reemplazopdf/upload-temporal/init'),
    headers: {
      Authorization: `Bearer ${loginResult.token}`,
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
      Authorization: `Bearer ${loginResult.token}`,
      'Content-Type': 'application/octet-stream',
      'Content-Length': file.length,
      'X-Total-Chunks': '1',
      Accept: 'application/json'
    },
    data: file
  });

  assert.ok(chunk.ok, chunk.error || 'upload chunk HTTP client failed');
  assert.equal(chunk.data?.success, true, `upload chunk failed: ${JSON.stringify(chunk.data)}`);

  const status = await httpClient.request({
    method: 'GET',
    url: joinUrl(config.baseUrl, `/api/gestor-documental/documentos/reemplazopdf/upload-temporal/${encodeURIComponent(rutaTemporalId)}/${encodeURIComponent(archivoTemporalId)}/status`),
    headers: {
      Authorization: `Bearer ${loginResult.token}`,
      Accept: 'application/json'
    }
  });

  assert.ok(status.ok, status.error || 'upload status HTTP client failed');
  assert.equal(status.data?.success, true, `upload status failed: ${JSON.stringify(status.data)}`);
  assert.deepEqual(status.data?.data?.ChunksPendientes ?? status.data?.data?.chunksPendientes, []);

  const complete = await httpClient.request({
    method: 'POST',
    url: joinUrl(config.baseUrl, `/api/gestor-documental/documentos/reemplazopdf/upload-temporal/${encodeURIComponent(rutaTemporalId)}/${encodeURIComponent(archivoTemporalId)}/complete`),
    headers: {
      Authorization: `Bearer ${loginResult.token}`,
      Accept: 'application/json'
    }
  });

  assert.ok(complete.ok, complete.error || 'upload complete HTTP client failed');
  assert.equal(complete.data?.success, true, `upload complete failed: ${JSON.stringify(complete.data)}`);

  await submitAndValidateDocumentProcessingJob({
    config,
    httpClient,
    token: loginResult.token,
    sourceName: 'temporary-upload',
    inputPath: uploadPath,
    summaryFileName: 'temporary-upload-summary.json',
    payload: {
      source: 'temporary-upload',
      rutaTemporalId,
      archivoTemporalId,
      stableSourceId: `scrum-307:temporary-upload:${archivoTemporalId}`
    },
    extraSummary: {
      rutaTemporalId,
      archivoTemporalId
    }
  });
});

async function submitAndValidateDocumentProcessingJob({
  config,
  httpClient,
  token,
  sourceName,
  inputPath,
  summaryFileName,
  payload,
  extraSummary = {}
}) {
  const physicalSizeBytes = fs.statSync(inputPath).size;
  const maxSyncFileBytes = Number(process.env.SCRUM307_MAX_SYNC_FILE_BYTES || 1048576);
  const forceLiveSync = process.env.SCRUM307_FORCE_LIVE_SYNC === '1';
  const waitForWorker = process.env.SCRUM307_WAIT_FOR_WORKER === '1';
  const expectQueuedOnly = physicalSizeBytes > maxSyncFileBytes && !forceLiveSync && !waitForWorker;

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
      requestedOutput: ['plain_text', 'quality_report'],
      priority: 'normal',
      metadata: {
        operationId: `scrum-307-live-${sourceName}-${Date.now()}`,
        executionMode: process.env.SCRUM307_EXECUTION_MODE || 'sync'
      }
    }
  });

  assert.ok(response.ok, response.error || 'HTTP client failed');
  assert.ok(response.statusCode >= 200 && response.statusCode < 300, `unexpected HTTP ${response.statusCode}: ${JSON.stringify(response.data)}`);
  assert.equal(response.data?.success, true, `AppResponses success expected: ${JSON.stringify(response.data)}`);
  const responseBody = response.data?.data || {};
  const jobId = Number(responseBody.jobId ?? responseBody.JobId);
  assert.ok(jobId > 0, `jobId invalido: ${JSON.stringify(response.data)}`);

  const processorJobId = Number(query(`SELECT processor_job_id FROM ra_docproc_job WHERE id = ${jobId} AND processor_type = 'OCR'`));
  assert.ok(processorJobId > 0, 'processor_job_id debe referenciar ra_ocr_job');

  assert.equal(query(`SELECT COUNT(*) FROM ra_docproc_job WHERE id = ${jobId} AND processor_type = 'OCR' AND processor_job_id = ${processorJobId}`), '1');
  assert.equal(query(`SELECT COUNT(*) FROM ra_ocr_job WHERE id = ${processorJobId}`), '1');
  if (expectQueuedOnly) {
    assert.equal(query(`SELECT status FROM ra_docproc_job WHERE id = ${jobId}`), 'queued');
    assert.equal(query(`SELECT status FROM ra_ocr_job WHERE id = ${processorJobId}`), 'queued');
    assert.equal(query(`SELECT COUNT(*) FROM ra_docproc_event WHERE docproc_job_id = ${jobId} AND event_type = 'docproc_ocr_sync_bypassed'`), '1');
    assert.equal(query(`SELECT COUNT(*) FROM ra_ocr_artifact WHERE ocr_job_id = ${processorJobId}`), '0');
    assert.equal(query(`SELECT COUNT(*) FROM ra_docproc_artifact WHERE docproc_job_id = ${jobId} AND processor_type = 'OCR'`), '0');

    const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-307-document-processing-ocr-live');
    fs.mkdirSync(outDir, { recursive: true });
    fs.writeFileSync(path.join(outDir, summaryFileName), JSON.stringify({
      jobId,
      ocrJobId: processorJobId,
      source: sourceName,
      physicalPath: path.basename(inputPath),
      physicalSizeBytes,
      maxSyncFileBytes,
      status: 'queued',
      processorType: responseBody.processorType ?? responseBody.ProcessorType,
      syncBypassed: true,
      ...extraSummary
    }, null, 2));
    return;
  }

  if (waitForWorker) {
    await waitUntil(() => {
      const status = query(`SELECT status FROM ra_docproc_job WHERE id = ${jobId}`);
      return status === 'ready' || status === 'low_quality' || status === 'failed';
    }, Number(process.env.SCRUM307_WORKER_WAIT_MS || 180000), 2000);
    assert.match(query(`SELECT status FROM ra_docproc_job WHERE id = ${jobId}`), /^(ready|low_quality)$/);
    assert.match(query(`SELECT status FROM ra_ocr_job WHERE id = ${processorJobId}`), /^(ready|low_quality)$/);
    assert.equal(query(`SELECT COUNT(*) FROM ra_docproc_event WHERE docproc_job_id = ${jobId} AND event_type = 'docproc_ocr_worker_completed'`), '1');
  }

  assert.equal(query(`SELECT COUNT(*) FROM ra_ocr_artifact WHERE ocr_job_id = ${processorJobId}`), '2');
  assert.equal(query(`SELECT COUNT(*) FROM ra_ocr_artifact WHERE ocr_job_id = ${processorJobId} AND artifact_type = 'plain_text'`), '1');
  assert.equal(query(`SELECT COUNT(*) FROM ra_ocr_artifact WHERE ocr_job_id = ${processorJobId} AND artifact_type = 'artifact_manifest'`), '1');
  assert.equal(query(`SELECT COUNT(*) FROM ra_docproc_artifact WHERE docproc_job_id = ${jobId} AND processor_type = 'OCR'`), '2');

  const plainTextArtifact = queryRow(`
    SELECT id, artifact_path, storage_provider, storage_root_key, relative_path, size_bytes
    FROM ra_ocr_artifact
    WHERE ocr_job_id = ${processorJobId} AND artifact_type = 'plain_text'
    ORDER BY id DESC
    LIMIT 1
  `);
  const manifestArtifact = queryRow(`
    SELECT id, artifact_path, storage_provider, storage_root_key, relative_path, size_bytes
    FROM ra_ocr_artifact
    WHERE ocr_job_id = ${processorJobId} AND artifact_type = 'artifact_manifest'
    ORDER BY id DESC
    LIMIT 1
  `);
  const [plainArtifactId, plainPath, plainProvider, plainRootKey, plainRelativePath, plainSizeBytes] = plainTextArtifact;
  const [manifestArtifactId, manifestPath, manifestProvider, manifestRootKey, manifestRelativePath, manifestSizeBytes] = manifestArtifact;

  assert.equal(plainProvider, 'FileSystem');
  assert.equal(manifestProvider, 'FileSystem');
  assert.equal(plainRootKey, 'OCR_ARTIFACTS');
  assert.equal(manifestRootKey, 'OCR_ARTIFACTS');
  assert.match(plainRelativePath, /OCR\/\d{4}\/\d{2}\/\d{2}\/DOCUMENT_PROCESSING\/\d{10}\/plain_text\.txt/);
  assert.match(manifestRelativePath, /OCR\/\d{4}\/\d{2}\/\d{2}\/DOCUMENT_PROCESSING\/\d{10}\/manifest\.json/);
  assert.ok(Number(plainSizeBytes) > 0, 'plain_text debe tener bytes');
  assert.ok(Number(manifestSizeBytes) > 0, 'manifest debe tener bytes');
  assert.ok(fs.existsSync(path.normalize(plainPath)), `plain_text fisico no existe: ${plainPath}`);
  assert.ok(fs.existsSync(path.normalize(manifestPath)), `manifest fisico no existe: ${manifestPath}`);

  const chunkStats = queryRow(`
    SELECT COUNT(*), COALESCE(SUM(CHAR_LENGTH(chunk_text)), 0), MIN(chunk_index), MAX(chunk_index)
    FROM ra_ocr_text_chunk
    WHERE ocr_job_id = ${processorJobId} AND artifact_id = ${Number(plainArtifactId)}
  `);
  const chunkCount = Number(chunkStats[0]);
  const coveredChars = Number(chunkStats[1]);
  assert.ok(chunkCount > 0, 'ra_ocr_text_chunk debe tener segmentos reales');
  assert.ok(coveredChars > 0, 'chunks OCR deben contener texto consultable');
  assert.equal(Number(chunkStats[2]), 0, 'primer chunk_index debe ser 0');
  assert.equal(Number(chunkStats[3]), chunkCount - 1, 'chunk_index debe ser consecutivo');

  const outDir = path.resolve(__dirname, '..', 'reports', 'scrum-307-document-processing-ocr-live');
  fs.mkdirSync(outDir, { recursive: true });
  fs.writeFileSync(path.join(outDir, summaryFileName), JSON.stringify({
    jobId,
    ocrJobId: processorJobId,
    plainArtifactId: Number(plainArtifactId),
    manifestArtifactId: Number(manifestArtifactId),
    plainRelativePath,
    manifestRelativePath,
    chunkCount,
    coveredChars,
    source: sourceName,
    physicalPath: path.basename(inputPath),
    initialStatus: responseBody.status ?? responseBody.Status,
    finalDocprocStatus: query(`SELECT status FROM ra_docproc_job WHERE id = ${jobId}`),
    finalOcrStatus: query(`SELECT status FROM ra_ocr_job WHERE id = ${processorJobId}`),
    processorType: responseBody.processorType ?? responseBody.ProcessorType,
    ...extraSummary
  }, null, 2));
}

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG
    || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.SCRUM307_E2E_TIMEOUT_MS || process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 1800000)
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
