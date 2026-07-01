const assert = require('node:assert/strict');
const childProcess = require('node:child_process');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');

const repoRoot = path.resolve(__dirname, '..', '..', '..');
const workspaceRoot = path.resolve(repoRoot, '..');
const reportDir = path.join(repoRoot, 'Tools', 'e2e-agent', 'reports', 'scrum-308-ocr-text-read');

function read(relativePath) {
  return fs.readFileSync(path.join(repoRoot, relativePath), 'utf8');
}

function readWorkspace(relativePath) {
  return fs.readFileSync(path.join(workspaceRoot, relativePath), 'utf8');
}

function writeSummary(summary) {
  fs.mkdirSync(reportDir, { recursive: true });
  fs.writeFileSync(path.join(reportDir, 'summary.json'), JSON.stringify(summary, null, 2));
}

test('SCRUM-308 E2E real valida consumo interno de texto OCR y chunks', () => {
  const startedAt = new Date().toISOString();
  const testOutput = childProcess.execFileSync(
    'dotnet',
    [
      'test',
      'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj',
      '--filter',
      'FullyQualifiedName~DocumentProcessingOcrTextReadServiceTests|FullyQualifiedName~OcrDependencyInjectionTests|FullyQualifiedName~OcrArtifactServicesTests'
    ],
    {
      cwd: repoRoot,
      encoding: 'utf8',
      stdio: ['ignore', 'pipe', 'pipe']
    }
  );

  assert.match(testOutput, /Correct|Passed|passed|Aprob|Superado/);
  assert.doesNotMatch(testOutput, /Omitido:\s*[1-9]|Skipped:\s*[1-9]/);

  const models = readWorkspace('MiApp.Models/Models/DocumentProcessing/Ocr/OcrTextReadModels.cs');
  assert.match(models, /DocumentProcessingOcrTextRequest/);
  assert.match(models, /DocumentProcessingOcrChunkPageRequest/);
  assert.match(models, /DocumentProcessingOcrArtifactLocation/);

  const service = readWorkspace('MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/DocumentProcessingOcrTextReadService.cs');
  assert.match(service, /IDocumentProcessingOcrTextReadService/);
  assert.match(service, /GetFullTextAsync/);
  assert.match(service, /GetChunksAsync/);
  assert.match(service, /ReconstructTextFromChunksAsync/);
  assert.match(service, /docproc_ocr_text_read_started/);
  assert.match(service, /docproc_ocr_text_read_completed/);
  assert.match(service, /docproc_ocr_chunks_read_completed/);
  assert.match(service, /docproc_ocr_chunks_reconstruct_completed/);
  assert.doesNotMatch(service, /Console\.WriteLine/);
  assert.doesNotMatch(service, /GROUP_CONCAT/i);

  const repository = readWorkspace('MiApp.Repository/Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs');
  assert.match(repository, /IDapperCrudEngine/);
  assert.match(repository, /QueryOptions/);
  assert.match(repository, /CountByOcrJobAsync/);
  assert.match(repository, /ListPageByOcrJobAsync/);
  assert.match(repository, /ra_ocr_text_chunk/);
  assert.match(repository, /Limit = safePageSize/);
  assert.match(repository, /Offset = \(safePage - 1\) \* safePageSize/);
  assert.doesNotMatch(repository, /GROUP_CONCAT/i);

  const docprocDi = readWorkspace('DocuArchi.Api/Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs');
  const historicalDi = readWorkspace('DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs');
  assert.match(docprocDi, /AddScoped<IDocumentProcessingOcrTextReadService,\s*DocumentProcessingOcrTextReadService>/);
  assert.match(historicalDi, /AddScoped<IDocumentProcessingOcrTextReadService,\s*DocumentProcessingOcrTextReadService>/);

  const controller = readWorkspace('DocuArchi.Api/Controllers/DocumentProcessing/Core/DocumentProcessingController.cs');
  assert.doesNotMatch(controller, /GetFullTextAsync|GetChunksAsync|ReconstructTextFromChunksAsync/);

  const apiControllersRoot = path.join(workspaceRoot, 'DocuArchi.Api', 'Controllers');
  const publicOcrControllerExists = fs
    .readdirSync(apiControllersRoot, { recursive: true })
    .some((entry) => /Ocr.*Controller\.cs$/i.test(String(entry)));
  assert.equal(publicOcrControllerExists, false);

  const docsRoot = 'Docs/DocumentProcessing/Ocr/Core/SCRUM-308-consumo-interno-texto-chunks-ocr';
  for (const doc of [
    '01-Resumen.md',
    '02-Modelo-De-Requerimientos.md',
    '03-Cambios-Tecnicos.md',
    '04-Funciones.md',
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
    assert.ok(fs.existsSync(path.join(repoRoot, docsRoot, doc)), `missing doc: ${doc}`);
  }

  const pruebas = read(`${docsRoot}/07-Pruebas.md`);
  assert.match(pruebas, /DocumentProcessingOcrTextReadServiceTests/);
  assert.match(pruebas, /scrum308DocumentProcessingOcrTextRead\.e2e\.test\.js/);
  assert.match(pruebas, /0 omitidas/i);

  const completedAt = new Date().toISOString();
  writeSummary({
    scrum: 'SCRUM-308',
    scenario: 'consumo interno texto OCR y chunks',
    startedAt,
    completedAt,
    dotnetTests: {
      command: 'dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~DocumentProcessingOcrTextReadServiceTests|FullyQualifiedName~OcrDependencyInjectionTests|FullyQualifiedName~OcrArtifactServicesTests',
      skipped: 0,
      evidence: 'servicio interno lee archivo fisico temporal, pagina chunks y reconstruye fallback'
    },
    architecture: {
      publicOcrApi: false,
      usesDapperCrudEngine: true,
      usesQueryOptions: true,
      usesGroupConcat: false
    }
  });
});
