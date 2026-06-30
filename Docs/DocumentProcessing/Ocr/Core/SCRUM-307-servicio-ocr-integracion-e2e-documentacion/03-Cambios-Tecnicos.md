# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | `Models/DocumentProcessing/Core` | `DocumentProcessingPersistenceModels.cs` | Modelos de `ra_docproc_*` | Filas DB | Modelos internos | Persistencia comun |
| MiApp.Repository | `Repositorio/DocumentProcessing/Core` | `DocumentProcessingRepository.cs` | CRUD comun Document Processing | `DocumentProcessingJob`, alias, usuario | ids, filas, flags | DapperCrudEngine + QueryOptions |
| MiApp.Repository | `Repositorio/DocumentProcessing/Ocr/Configuration` | `OcrConfigurationRepository.cs` | Persistencia de artefactos OCR y chunks | `OcrArtifact`, `OcrTextChunk`, alias, usuario | ids y listas | DapperCrudEngine + QueryOptions |
| MiApp.Services | `Service/DocumentProcessing/Core` | `DocumentProcessingServices.cs` | Orquestacion, resolvers, adapter OCR | source, path, metadata | job accepted/status | Servicio interno |
| MiApp.Services | `Service/DocumentProcessing/Ocr/Artifacts` | `OcrArtifactServices.cs` | Storage configurable, manifest y segmentacion OCR | texto OCR, job OCR, configuracion | `plain_text.txt`, `manifest.json`, chunks | Servicio interno |
| MiApp.DTOs | `DTOs/DocumentProcessing/Core` | `DocumentProcessingDtos.cs` | Contratos API | JSON API | DTO response | API Document Processing |
| DocuArchi.Api | `Controllers/DocumentProcessing/Core` | `DocumentProcessingController.cs` | Frontera HTTP | request body, claim `defaulalias` | `AppResponses<T>` | No OCR API |
| DocuArchi.Api | `Infrastructure/HostedServices/OcrWorkerHostedService.cs` | Worker alojado opcional | Consume cola OCR y sincroniza Document Processing | `DocumentProcessing:OcrWorker` | jobs actualizados | Proceso background |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | `RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI OCR modular | `IServiceCollection` | registros scoped | Repositorios y servicios OCR |

## Persistencia

Tablas afectadas:

- `ra_docproc_job`
- `ra_docproc_artifact`
- `ra_docproc_event`
- `ra_ocr_job`
- `ra_ocr_artifact`
- `ra_ocr_text_chunk`

DDL actualizado:

- `Docs/Architecture/SevicioOCR/Sql/01-create-ra-ocr-mysql51.sql`
- `Docs/Architecture/SevicioOCR/Sql/02-alter-ra-ocr-artifacts-storage-chunks-mysql51.sql`

`ra_ocr_artifact` conserva `artifact_path` por compatibilidad, pero agrega identidad portable:

- `storage_provider`: proveedor logico, inicialmente `FileSystem`.
- `storage_root_key`: llave operativa del root, inicialmente `OCR_ARTIFACTS`.
- `relative_path`: ruta relativa para mover el root sin reescribir registros.

`ra_ocr_text_chunk` permite consultar el texto OCR por segmentos sin cargar el archivo completo:

- `ocr_job_id`: job OCR propietario.
- `artifact_id`: artefacto `plain_text` de origen.
- `chunk_index`: indice consecutivo desde 0.
- `chunk_text`: contenido del segmento.
- `chunk_hash`: SHA-256 del segmento.
- `char_start` / `char_end`: rango dentro del texto completo.
- `token_count`: estimado operativo para busqueda y paginacion.

## Storage OCR

Configuracion:

```json
"RespuestaHistoricalContext": {
  "DocumentExtraction": {
    "Ocr": {
      "ArtifactStorage": {
        "Provider": "FileSystem",
        "RootKey": "OCR_ARTIFACTS",
        "RootPath": "",
        "RelativeBasePath": "OCR",
        "CreateDirectories": true,
        "WriteManifest": true
      },
      "TextChunking": {
        "Enabled": true,
        "MaxCharsPerChunk": 4000,
        "OverlapChars": 0
      }
    }
  }
}
```

Estructura fisica:

```text
<RootPath>/OCR/yyyy/MM/dd/DOCUMENT_PROCESSING/0000000007/plain_text.txt
<RootPath>/OCR/yyyy/MM/dd/DOCUMENT_PROCESSING/0000000007/manifest.json
```

`RootPath` puede cambiar por ambiente. La recuperacion debe reconstruir la ruta usando `RootPath` actual + `relative_path`.

## Politica sync/async OCR

`executionMode=sync` ya no significa ejecutar siempre en la misma solicitud. La ejecucion sincronica queda protegida por configuracion:

```json
"SyncExecution": {
  "AllowSynchronousExecution": true,
  "MaxSyncFileBytes": 1048576,
  "MaxSyncDurationSeconds": 120
}
```

Reglas:

- Si `metadata.executionMode` no es `sync`, el job queda `queued`.
- Si `AllowSynchronousExecution=false`, el job queda `queued`.
- Si `InputFileSizeBytes > MaxSyncFileBytes`, el job queda `queued` aunque el consumidor haya pedido `sync`.
- Cuando se bloquea `sync`, se registra evento `docproc_ocr_sync_bypassed` con razon `file_too_large_for_sync` o `sync_disabled`.
- Los archivos grandes se procesan por cola/worker y el consumidor debe consultar estado por `jobId`.

## Runner OCR asincrono productivo

SCRUM-307 cierra el flujo `queued -> ready/failed` desde el host API sin exponer una API publica OCR separada.

Configuracion:

```json
"DocumentProcessing": {
  "OcrWorker": {
    "Enabled": false,
    "DefaultDbAlias": "DA",
    "WorkerUser": "ocr-worker",
    "PollIntervalSeconds": 10,
    "MaxBatchSize": 1
  }
}
```

Reglas:

- El hosted service se registra desde `AddDocumentProcessing`; cuando `Enabled=false` queda inerte y no consulta la cola.
- Cuando `Enabled=true`, `OcrWorkerHostedService` ejecuta `IDocumentProcessingOcrWorkerCoordinator` en scope.
- El coordinador invoca `IOcrJobWorker.ExecuteNextAsync`, ubica el `ra_docproc_job` por `processor_type='OCR'` y `processor_job_id=<ra_ocr_job.id>`.
- Si OCR termina `ready` o `low_quality`, refleja artefactos OCR a `ra_docproc_artifact`, completa el job comun y registra `docproc_ocr_worker_completed`.
- Si el motor retorna `CTX_HIST_OCR_LOW_CONFIDENCE` con texto recuperado, Document Processing conserva texto, manifest y chunks y cierra como `low_quality`; `CTX_HIST_OCR_NO_TEXT` sigue siendo `failed`.
- Si OCR termina fallido, marca `ra_docproc_job` como `failed` y registra `docproc_ocr_worker_failed`.
- El runner no escribe SQL ni llama repositorios desde `DocuArchi.Api`; la sincronizacion vive en servicio y repositorio con `DapperCrudEngine + QueryOptions`.
