# Pruebas

## Build

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
```

Resultado: PASS.

## Unitarias/Focales

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~DocumentProcessingOcrIntegrationTests|FullyQualifiedName~OcrDependencyInjectionTests"
```

Resultado actualizado 2026-06-30: PASS, 33 pruebas focales OCR/Document Processing.

Casos sync/async cubiertos:

- `CreateJob_SyncPequeno_EjecutaWorker`: archivo dentro de `MaxSyncFileBytes`, ejecuta worker y retorna `ready`.
- `CreateJob_SyncGrande_QuedaEnColaYNoBloquea`: archivo mayor a `MaxSyncFileBytes`, ignora `sync`, retorna `queued`, no ejecuta worker y registra `docproc_ocr_sync_bypassed`.

## E2E Deterministico

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum307DocumentProcessingOcr.e2e.test.js
```

Valida compilacion focal, rutas de codigo, `DapperCrudEngine + QueryOptions`, controller autorizado y carpeta tecnica.

Resultado 2026-06-30: PASS.

## E2E Live Real Obligatorio Por Entorno

Requiere API/DB reales, motor/worker OCR y evidencia preconfigurada:

```powershell
$env:RUN_SCRUM307_LIVE_E2E='1'
$env:SCRUM307_PHYSICAL_PATH='C:\Users\maum_\Downloads\Handler_image_wf (50).pdf'
$env:SCRUM307_MYSQL_HOST='...'
$env:SCRUM307_MYSQL_USER='...'
$env:SCRUM307_MYSQL_PASSWORD='...'
$env:SCRUM307_MYSQL_DATABASE='...'
$env:SCRUM307_E2E_TIMEOUT_MS='1800000'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum307DocumentProcessingOcr.e2e.test.js
```

Consultas que valida:

- `ra_docproc_job`
- `ra_ocr_job`
- `ra_ocr_artifact`
- `ra_docproc_artifact`
- `ra_ocr_text_chunk`

Ejemplo de consumo API real:

```http
POST /api/document-processing/jobs HTTP/1.1
Authorization: Bearer <token>
Content-Type: application/json
Accept: application/json

{
  "source": "physical-path",
  "filePath": "C:\\Users\\maum_\\Downloads\\Handler_image_wf (50).pdf",
  "stableSourceId": "scrum-307:physical:Handler_image_wf (50).pdf",
  "requestedOutput": ["plain_text", "quality_report"],
  "priority": "normal",
  "metadata": {
    "operationId": "scrum-307-live-<ticks>",
    "executionMode": "sync"
  }
}
```

Retorno esperado resumido:

```json
{
  "success": true,
  "data": {
    "jobId": 7,
    "status": "ready",
    "processorType": "OCR"
  }
}
```

Consultas SQL de evidencia:

```sql
SELECT id, processor_job_id, status
FROM ra_docproc_job
WHERE id = <jobId> AND processor_type = 'OCR';

SELECT id, status, text_length
FROM ra_ocr_job
WHERE id = <ocrJobId>;

SELECT id, artifact_type, storage_provider, storage_root_key, relative_path, size_bytes
FROM ra_ocr_artifact
WHERE ocr_job_id = <ocrJobId>
ORDER BY id;

SELECT COUNT(*) AS chunk_count,
       SUM(CHAR_LENGTH(chunk_text)) AS covered_chars,
       MIN(chunk_index) AS first_chunk,
       MAX(chunk_index) AS last_chunk
FROM ra_ocr_text_chunk
WHERE ocr_job_id = <ocrJobId>;

SELECT id, processor_artifact_id, artifact_type, size_bytes
FROM ra_docproc_artifact
WHERE docproc_job_id = <jobId> AND processor_type = 'OCR'
ORDER BY id;
```

Salida minima esperada:

- `ra_ocr_artifact`: 2 filas, `plain_text` y `artifact_manifest`.
- `storage_provider`: `FileSystem`.
- `storage_root_key`: `OCR_ARTIFACTS`.
- `relative_path`: `OCR/yyyy/MM/dd/DOCUMENT_PROCESSING/<ocrJobId-10-digitos>/plain_text.txt` y `manifest.json`.
- `ra_ocr_text_chunk`: `chunk_count > 0`, `first_chunk = 0`, `last_chunk = chunk_count - 1`.
- `ra_docproc_artifact`: 2 filas reflejadas para OCR.

Nota: no se debe registrar PASS live si estas variables no apuntan a datos reales.

El E2E live crea el job por API con `source=physical-path` y metadata `executionMode=sync`; no depende de IDs precargados.

Nota de arquitectura: el PDF grande `Handler_image_wf (50).pdf` no debe usarse como fixture funcional sincronico de usuario. Con la politica `SyncExecution.MaxSyncFileBytes`, documentos grandes deben quedar `queued` y procesarse por worker. El E2E funcional debe usar un PDF/imagen real pequeno; el PDF grande queda como prueba manual/nightly de performance.

## E2E Live Asincrono Con Worker OCR

Comando ejecutado contra API y DB reales el 2026-06-30:

```powershell
$env:RUN_SCRUM307_LIVE_E2E='1'
$env:SCRUM307_PHYSICAL_PATH='D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\fixtures\files\ocr-sample.png'
$env:SCRUM307_TEMPORARY_UPLOAD_PATH=$env:SCRUM307_PHYSICAL_PATH
$env:SCRUM307_WAIT_FOR_WORKER='1'
$env:SCRUM307_EXECUTION_MODE='async'
$env:SCRUM307_WORKER_WAIT_MS='600000'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum307DocumentProcessingOcr.e2e.test.js
```

Resultado suite completa: PASS, 4/4 pruebas, 0 skipped. Duracion total: 346164.3849 ms.

Casos cubiertos en la misma corrida:

- Deterministico de integracion compilada.
- Validacion live de tablas `ra_docproc_*` y `ra_ocr_*`.
- `source=physical-path` con job real, worker real, artifacts reales y chunks reales.
- `source=temporary-upload` con carga temporal real por API, job real, worker real, artifacts reales y chunks reales.

### Evidencia Real `physical-path`

```json
{
  "jobId": 16,
  "ocrJobId": 15,
  "plainArtifactId": 11,
  "manifestArtifactId": 12,
  "plainRelativePath": "OCR/2026/06/30/DOCUMENT_PROCESSING/0000000015/plain_text.txt",
  "manifestRelativePath": "OCR/2026/06/30/DOCUMENT_PROCESSING/0000000015/manifest.json",
  "chunkCount": 1,
  "coveredChars": 55,
  "source": "physical-path",
  "physicalPath": "ocr-sample.png",
  "initialStatus": "queued",
  "finalDocprocStatus": "low_quality",
  "finalOcrStatus": "low_quality",
  "processorType": "OCR"
}
```

### Evidencia Real `temporary-upload`

Consumo previo de carga temporal real:

```http
POST /api/gestor-documental/documentos/reemplazopdf/upload-temporal/init
PUT  /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/0
GET  /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
POST /api/gestor-documental/documentos/reemplazopdf/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
```

Luego se consume Document Processing:

```http
POST /api/document-processing/jobs HTTP/1.1
Authorization: Bearer <token>
Content-Type: application/json

{
  "source": "temporary-upload",
  "rutaTemporalId": "usr_141_1ee3cb1c48db48e0bb04cfd63688222f",
  "archivoTemporalId": "af_924c4e2c80124f1c87f9588bb365b5b1.png",
  "stableSourceId": "scrum-307:temporary-upload:af_924c4e2c80124f1c87f9588bb365b5b1.png",
  "requestedOutput": ["plain_text", "quality_report"],
  "priority": "normal",
  "metadata": {
    "operationId": "scrum-307-live-temporary-upload-1782852187872",
    "executionMode": "async"
  }
}
```

Evidencia:

```json
{
  "jobId": 17,
  "ocrJobId": 16,
  "plainArtifactId": 13,
  "manifestArtifactId": 14,
  "plainRelativePath": "OCR/2026/06/30/DOCUMENT_PROCESSING/0000000016/plain_text.txt",
  "manifestRelativePath": "OCR/2026/06/30/DOCUMENT_PROCESSING/0000000016/manifest.json",
  "chunkCount": 1,
  "coveredChars": 55,
  "source": "temporary-upload",
  "physicalPath": "ocr-sample.png",
  "initialStatus": "queued",
  "finalDocprocStatus": "low_quality",
  "finalOcrStatus": "low_quality",
  "processorType": "OCR",
  "rutaTemporalId": "usr_141_1ee3cb1c48db48e0bb04cfd63688222f",
  "archivoTemporalId": "af_924c4e2c80124f1c87f9588bb365b5b1.png"
}
```

### Consultas Verificadas

```sql
SELECT status, processor_job_id
FROM ra_docproc_job
WHERE id = 16;
-- low_quality, 15

SELECT status, mean_confidence, text_length
FROM ra_ocr_job
WHERE id = 15;
-- low_quality, 80.84, 55

SELECT COUNT(*)
FROM ra_docproc_event
WHERE docproc_job_id = 16
  AND event_type = 'docproc_ocr_worker_completed';
-- 1

SELECT status, processor_job_id
FROM ra_docproc_job
WHERE id = 17;
-- low_quality, 16

SELECT status, text_length
FROM ra_ocr_job
WHERE id = 16;
-- low_quality, 55

SELECT COUNT(*) AS chunk_count,
       SUM(CHAR_LENGTH(chunk_text)) AS covered_chars
FROM ra_ocr_text_chunk
WHERE ocr_job_id = 16;
-- 1, 55
```

Interpretacion: `low_quality` es cierre funcional valido para OCR real con texto recuperado y confianza inferior al umbral del perfil. El flujo asincrono se considera exitoso porque genero artefactos, chunks, reflejo Document Processing y evento de finalizacion.

### PDF Grande En Cola

Resultado real 2026-06-30 para PDF grande con proteccion sync:

```json
{
  "jobId": 9,
  "ocrJobId": 8,
  "physicalPath": "Handler_image_wf (50).pdf",
  "physicalSizeBytes": 289737743,
  "maxSyncFileBytes": 1048576,
  "status": "queued",
  "processorType": "OCR",
  "syncBypassed": true
}
```

El OCR pesado no se ejecuta dentro de la solicitud de usuario. Debe quedar `queued` y ser procesado por worker/nightly segun capacidad operacional.
## Extension SCRUM-308

Las pruebas de SCRUM-308 validan el consumo interno de los artefactos y chunks producidos por SCRUM-307:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DocumentProcessingOcrTextReadServiceTests|FullyQualifiedName~OcrDependencyInjectionTests|FullyQualifiedName~OcrArtifactServicesTests"
```

Resultado registrado en SCRUM-308: 21 pruebas superadas, 0 fallidas, 0 omitidas.

E2E:

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum308DocumentProcessingOcrTextRead.e2e.test.js
```

La evidencia queda en `Tools/e2e-agent/reports/scrum-308-ocr-text-read/summary.json`.
