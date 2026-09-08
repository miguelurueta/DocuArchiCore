const assert = require('node:assert/strict');
const childProcess = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const workspaceRoot = path.resolve(repoRoot, '..');

function read(relativePath) {
  return fs.readFileSync(path.join(repoRoot, relativePath), 'utf8');
}

function readWorkspace(relativePath) {
  return fs.readFileSync(path.join(workspaceRoot, relativePath), 'utf8');
}

test('SCRUM-306 OCR worker validates queue, transitions, reports, DI and docs', () => {
  const testOutput = childProcess.execFileSync(
    'dotnet',
    [
      'test',
      'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj',
      '--no-build',
      '--filter',
      'FullyQualifiedName~OcrWorkerServicesTests|FullyQualifiedName~OcrDependencyInjectionTests'
    ],
    {
      cwd: repoRoot,
      encoding: 'utf8',
      stdio: ['ignore', 'pipe', 'pipe']
    }
  );
  assert.match(testOutput, /Correct|Passed|passed|Aprob/);

  const workerModels = readWorkspace('MiApp.Services/Service/DocumentProcessing/Ocr/Workers/OcrWorkerModels.cs');
  for (const status of ['queued', 'processing', 'ready', 'failed', 'low_quality', 'retry_pending', 'cancelled']) {
    assert.match(workerModels, new RegExp(status));
  }
  for (const typeName of [
    'OcrQueuedJob',
    'CreateOcrQueueJobRequest',
    'OcrWorkerExecutionRequest',
    'OcrWorkerExecutionResult',
    'OcrRetryRequest',
    'OcrCancelRequest',
    'OcrOperationalReportRequest',
    'OcrOperationalReport',
    'OcrStatusSummary',
    'OcrErrorSummary'
  ]) {
    assert.match(workerModels, new RegExp(typeName));
  }

  const workerServices = readWorkspace('MiApp.Services/Service/DocumentProcessing/Ocr/Workers/OcrWorkerServices.cs');
  assert.match(workerServices, /IOcrJobQueueService/);
  assert.match(workerServices, /IOcrJobWorker/);
  assert.match(workerServices, /IOcrJobProcessor/);
  assert.match(workerServices, /IOcrOperationalReportService/);
  assert.match(workerServices, /ocr_job_queued/);
  assert.match(workerServices, /ocr_job_started/);
  assert.match(workerServices, /ocr_job_completed/);
  assert.match(workerServices, /ocr_job_failed/);
  assert.match(workerServices, /ocr_job_retry_scheduled/);
  assert.match(workerServices, /ocr_job_cancelled/);
  assert.doesNotMatch(workerServices, /Console\.WriteLine/);

  const repository = readWorkspace('MiApp.Repository/Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs');
  assert.match(repository, /DapperCrudEngine|IDapperCrudEngine/);
  assert.match(repository, /QueryOptions/);
  assert.match(repository, /ra_ocr_job/);
  assert.match(repository, /ListPendingAsync/);
  assert.match(repository, /TryStartAsync/);
  assert.match(repository, /QueryOperationalAsync/);

  const di = readWorkspace('DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs');
  assert.match(di, /AddScoped<IOcrJobQueueService,\s*OcrJobQueueService>/);
  assert.match(di, /AddScoped<IOcrJobWorker,\s*OcrJobWorker>/);
  assert.match(di, /AddScoped<IOcrJobProcessor,\s*OcrDeferredJobProcessor>/);
  assert.match(di, /AddScoped<IOcrOperationalReportService,\s*OcrOperationalReportService>/);

  const apiControllersRoot = path.join(workspaceRoot, 'DocuArchi.Api', 'Controllers');
  const publicOcrControllerExists = fs
    .readdirSync(apiControllersRoot, { recursive: true })
    .some((entry) => /Ocr.*Controller\.cs$/i.test(String(entry)));
  assert.equal(publicOcrControllerExists, false);

  const docsRoot = 'Docs/DocumentProcessing/Ocr/Core/SCRUM-306-servicio-ocr-worker-reporte-operativo';
  for (const doc of [
    '01-Resumen.md',
    '02-Modelo-De-Requerimientos.md',
    '03-Cambios-Tecnicos.md',
    '04-Funciones.md',
    '04-Contratos.md',
    '05-Contratos-Api.md',
    '06-Documento-Tecnico-Frontend.md',
    '07-Pruebas.md',
    '08-Observabilidad.md',
    '09-Riesgos-Y-Compatibilidad.md',
    'Diagramas/01-Casos-De-Uso.md',
    'Diagramas/02-Secuencia.md',
    'Diagramas/03-Estados.md',
    'Diagramas/04-Clases.md'
  ]) {
    assert.equal(fs.existsSync(path.join(repoRoot, docsRoot, doc)), true, doc);
  }

  const pruebas = read(`${docsRoot}/07-Pruebas.md`);
  assert.match(pruebas, /OcrWorkerServicesTests/);
  assert.match(pruebas, /scrum306OcrWorker\.e2e\.test\.js/);

  const contratosApi = read(`${docsRoot}/05-Contratos-Api.md`);
  assert.match(contratosApi, /No Aplica API Publica/);
});
