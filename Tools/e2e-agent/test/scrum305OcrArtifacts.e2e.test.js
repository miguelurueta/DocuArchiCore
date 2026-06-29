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

function toolVersion(command, args) {
  try {
    return childProcess.execFileSync(command, args, {
      cwd: repoRoot,
      encoding: 'utf8',
      stdio: ['ignore', 'pipe', 'pipe']
    }).trim();
  } catch (error) {
    return null;
  }
}

function runOcrMyPdf(inputPath, outputPath) {
  return childProcess.spawnSync(
    'ocrmypdf',
    ['--output-type', 'pdfa', '--skip-text', inputPath, outputPath],
    {
      cwd: repoRoot,
      encoding: 'utf8'
    }
  );
}

test('SCRUM-305 OCR artifact services validate repository, policy, DI and PDF/A evidence', () => {
  const testOutput = childProcess.execFileSync(
    'dotnet',
    [
      'test',
      'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj',
      '--no-build',
      '--filter',
      'FullyQualifiedName~OcrArtifactServicesTests|FullyQualifiedName~OcrDependencyInjectionTests'
    ],
    {
      cwd: repoRoot,
      encoding: 'utf8',
      stdio: ['ignore', 'pipe', 'pipe']
    }
  );
  assert.match(testOutput, /Correct|Passed|passed|Aprob/);

  const serviceModels = readWorkspace('MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/OcrArtifactModels.cs');
  for (const artifactType of [
    'ocr_pdf',
    'pdfa_pdf',
    'plain_text',
    'quality_report',
    'artifact_manifest',
    'stdout_log',
    'stderr_log',
    'normalized_image',
    'pdfa_validation_report'
  ]) {
    assert.match(serviceModels, new RegExp(artifactType));
  }

  const services = readWorkspace('MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/OcrArtifactServices.cs');
  assert.match(services, /IOcrArtifactStore/);
  assert.match(services, /IOcrPdfDeliveryPolicy/);
  assert.match(services, /IOcrPdfaValidator/);
  assert.match(services, /IOcrRetentionPolicyResolver/);
  assert.match(services, /ocr_artifact_created/);
  assert.match(services, /ocr_pdfa_requested/);
  assert.match(services, /ocr_pdfa_ready/);
  assert.match(services, /ocr_pdfa_validation_failed/);
  assert.doesNotMatch(services, /Console\.WriteLine/);

  const repository = readWorkspace('MiApp.Repository/Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs');
  assert.match(repository, /IDapperCrudEngine/);
  assert.match(repository, /QueryOptions/);
  assert.match(repository, /ra_ocr_artifact/);
  assert.match(repository, /ListByJobAsync/);

  const di = readWorkspace('DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs');
  assert.match(di, /AddScoped<IOcrArtifactStore,\s*OcrArtifactStore>/);
  assert.match(di, /AddScoped<IOcrPdfDeliveryPolicy,\s*OcrPdfDeliveryPolicy>/);
  assert.match(di, /AddScoped<IOcrPdfaValidator,\s*OcrPdfaValidator>/);
  assert.match(di, /AddScoped<IOcrRetentionPolicyResolver,\s*OcrRetentionPolicyResolver>/);

  const apiControllersRoot = path.join(workspaceRoot, 'DocuArchi.Api', 'Controllers');
  const publicOcrControllerExists = fs
    .readdirSync(apiControllersRoot, { recursive: true })
    .some((entry) => /Ocr.*Controller\.cs$/i.test(String(entry)));
  assert.equal(publicOcrControllerExists, false);

  const docs = read('Docs/DocumentProcessing/Ocr/Core/SCRUM-305-servicio-ocr-artefactos/07-Pruebas.md');
  assert.match(docs, /dotnet test/);
  assert.match(docs, /ocrmypdf/);

  const ocrMyPdfVersion = toolVersion('ocrmypdf', ['--version']);
  if (ocrMyPdfVersion) {
    assert.match(ocrMyPdfVersion, /\d+\.\d+|\d+/);
    const tempRoot = fs.mkdtempSync(path.join(require('node:os').tmpdir(), 'scrum305-ocrmypdf-'));
    const outputPdfa = path.join(tempRoot, 'small.pdfa.pdf');
    const result = runOcrMyPdf(
      path.join(repoRoot, 'Tools/e2e-agent/fixtures/files/small.pdf'),
      outputPdfa
    );

    assert.equal(result.status, 0, `${result.stdout}\n${result.stderr}`);
    assert.equal(fs.existsSync(outputPdfa), true);
    assert.ok(fs.statSync(outputPdfa).size > 0);
    assert.match(`${result.stdout}\n${result.stderr}`, /PDF\/A/i);
  } else {
    assert.match(docs, /validacion PDF\/A completa no ejecutada/);
  }
});
