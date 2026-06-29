const assert = require('node:assert/strict');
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

test('SCRUM-300 OCR configuration artifacts validate real DDL, contracts and no public API', () => {
  const ddl = read('Docs/DocumentProcessing/Ocr/Core/SCRUM-300-servicio-ocr-modelo-dtos/Sql/001-ra-ocr-configuracion.sql');
  assert.match(ddl, /CREATE TABLE IF NOT EXISTS ra_ocr_engine_config/);
  assert.match(ddl, /CREATE TABLE IF NOT EXISTS ra_ocr_profile_config/);
  assert.match(ddl, /CREATE TABLE IF NOT EXISTS ra_ocr_job/);
  assert.match(ddl, /CREATE TABLE IF NOT EXISTS ra_ocr_artifact/);
  assert.match(ddl, /selected_config_json JSON/);
  assert.match(ddl, /output_pdf_mode/);
  assert.match(ddl, /pdfa_version/);
  assert.match(ddl, /validate_pdfa/);
  assert.match(ddl, /pdfa_failure_action/);
  assert.match(ddl, /ocrmypdf-local/);
  assert.match(ddl, /pdf-standard/);

  const resolver = readWorkspace('MiApp.Services/Service/DocumentProcessing/Ocr/Configuration/OcrConfigurationResolver.cs');
  assert.match(resolver, /IOcrConfigurationResolver/);
  assert.match(resolver, /RespuestaHistoricalOcrOptions/);
  assert.match(resolver, /selected_config_json|SelectedConfigJson/);
  assert.match(resolver, /UsedFallback/);

  const repository = readWorkspace('MiApp.Repository/Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs');
  assert.match(repository, /IDapperCrudEngine/);
  assert.match(repository, /QueryOptions/);
  assert.match(repository, /ra_ocr_profile_config/);
  assert.match(repository, /ra_ocr_job/);

  const dto = readWorkspace('MiApp.DTOs/DTOs/DocumentProcessing/Ocr/OcrConfigurationDtos.cs');
  assert.match(dto, /ResolveOcrConfigurationRequestDto/);
  assert.match(dto, /CreateOcrJobRequestDto/);
  assert.match(dto, /OcrConfigurationSnapshotDto/);

  const apiControllersRoot = path.join(workspaceRoot, 'DocuArchi.Api', 'Controllers');
  const publicOcrControllerExists = fs
    .readdirSync(apiControllersRoot, { recursive: true })
    .some((entry) => /Ocr.*Controller\.cs$/i.test(String(entry)));
  assert.equal(publicOcrControllerExists, false);
});
