# Servicio Document Processing

## Integración OCR con almacenamiento y solicitud

Nueva secuencia propuesta: [política por gabinete, procesamiento asíncrono, consulta y contexto de solicitud](IntegracionAlmacenamientoContextoSolicitud/README.md). Amplía lo existente; no declara la integración implementada. Incluye reconciliación, identidad versionada y pruebas por SCRUM.

## Proposito

Definir la arquitectura aprobada para una API unica de consumo de procesamiento documental. Esta API debe integrar internamente OCR y Office Extraction sin exponer al cliente la responsabilidad de decidir que motor invocar.

El servicio debe reutilizar la API de almacenamiento temporal por chunks ya existente en la plataforma. No se debe implementar una segunda subida chunk para OCR ni para Office.

## Decision aprobada

La estrategia aprobada es:

```text
API Document Processing
        |
        v
Document Processing Orchestrator
        |
        +--> OCR Service
        |    - PDF escaneado
        |    - PDF con capa textual corrupta
        |    - imagenes
        |
        +--> Office Extraction Service
             - docx/xlsx/doc
             - office legacy
             - conversion Office opcional
```

Regla central:

- Integrados por API y orquestador.
- Separados por implementacion, configuracion, tablas y responsabilidades.

## Implementacion SCRUM-307

SCRUM-307 agrega la primera integracion ejecutable entre Document Processing y OCR interno:

- API comun: `POST /api/document-processing/jobs` y `GET /api/document-processing/jobs/{jobId}`.
- Servicio comun: `IDocumentProcessingService`.
- Persistencia comun: `ra_docproc_job`, `ra_docproc_artifact`, `ra_docproc_event`.
- Procesador OCR interno: `IOcrDocumentProcessorAdapter`.
- Cola OCR reutilizada: `IOcrJobQueueService` sobre `ra_ocr_job`.
- Artefactos OCR: `plain_text` y `artifact_manifest` registrados en `ra_ocr_artifact` y reflejados en `ra_docproc_artifact`.
- Chunks OCR: texto segmentado en `ra_ocr_text_chunk` para consultas reales por job sin cargar el archivo completo.
- Documentacion tecnica: `Docs/DocumentProcessing/Ocr/Core/SCRUM-307-servicio-ocr-integracion-e2e-documentacion/`.

La API no expone OCR como recurso independiente. El cliente crea jobs Document Processing; el servicio decide si el archivo requiere OCR.

Los clientes tampoco deben consumir rutas fisicas. El contrato comun expone estado y artefactos; la recuperacion interna usa `storage_provider`, `storage_root_key` y `relative_path` de `ra_ocr_artifact`.

## Implementacion SCRUM-308

SCRUM-308 agrega consumo interno de texto OCR ya producido por Document Processing:

- Servicio: `IDocumentProcessingOcrTextReadService`.
- Implementacion: `DocumentProcessingOcrTextReadService`.
- Modelos internos: `DocumentProcessingOcrTextRequest`, `DocumentProcessingOcrTextResult`, `DocumentProcessingOcrChunkPageRequest`, `DocumentProcessingOcrChunkPageResult`, `DocumentProcessingOcrChunkView`.
- Persistencia reutilizada: `ra_docproc_job`, `ra_ocr_artifact`, `ra_ocr_text_chunk`.
- Consulta de chunks: `IOcrTextChunkRepository.CountByOcrJobAsync` y `ListPageByOcrJobAsync` con `DapperCrudEngine + QueryOptions`.
- Documentacion tecnica: `Docs/DocumentProcessing/Ocr/Core/SCRUM-308-consumo-interno-texto-chunks-ocr/`.

Este cambio no crea endpoint publico. Los consumidores backend deben inyectar `IDocumentProcessingOcrTextReadService`. Frontend debe continuar usando los endpoints existentes de jobs y estado; si en el futuro requiere texto OCR visible, debe diseñarse un contrato HTTP especifico con permisos, limites y `AppResponses`.

## Implementacion SCRUM-314

SCRUM-314 cierra la integracion Office como procesador interno de Document Processing:

- Routing Office para `.docx`, `.docm`, `.dotx`, `.dotm`, `.xlsx`, `.xlsm`, `.txt`, `.csv`, `.tsv`, `.doc`, `.rtf`, `.xls` y `.ppt`.
- PDF e imagenes permanecen fuera de Office y se enrutan al flujo OCR/PDF.
- `temporary-upload` reutiliza el upload temporal existente.
- `stored-document` resuelve documentos ya almacenados mediante metadata de gabinete, rutas activas y `IStoragePathResolver`.
- `physical-path` queda como fuente interna con ruta absoluta, archivo existente y raiz segura.
- Office sigue sin API publica separada; el consumo entra por `POST /api/document-processing/jobs` o por `IDocumentProcessingService`.

Documentacion tecnica: `Docs/Architecture/ServicioOfficeExtraction/SCRUM-314-integracion-document-processing-e2e-documentacion/`.

## Implementacion SCRUM-323

SCRUM-323 agrega el primer consumidor interno de Contexto Historico sobre `IDocumentProcessingService`:

- Adaptador: `IRespuestaHistoricalDocumentProcessingAdapter`.
- Factory: `RespuestaHistoricalDocumentProcessingRequestFactory`.
- Mapper: `RespuestaHistoricalDocumentProcessingResultMapper`.
- Consumidor: `RespuestaHistoricalDocumentExtractionService`.
- DI: `AddRespuestaHistoricalContext`.
- Trazabilidad: `ra_context_history_document_index.metadata_json.document_processing`.

Contexto Historico conserva sus contratos existentes y no expone API publica nueva. Los servicios OCR/Office historicos no se eliminan; el nuevo flujo entra por Document Processing y deja OCR/Office como procesadores internos o compatibilidad operativa.

Documentacion tecnica: `Docs/DocumentProcessing/ContextoHistorico/Core/SCRUM-323-contexto-historico-consumo-document-processing/01-integracion-contexto-historico-docproc/`.

## Implementacion SCRUM-325

SCRUM-325 cierra la integracion Contexto Historico -> Document Processing con una prueba E2E real y evidencia SQL:

- E2E live: `Tools/e2e-agent/test/scrum325ContextHistoryDocumentProcessingCloseout.live.e2e.test.js`.
- Validacion de JWT real y permiso `gcor.ctxhist.index.operar`.
- Correlacion por `operationId` contra `ra_docproc_job`, `ra_docproc_artifact`, `ra_docproc_event`, `ra_context_history_context_events` y `ra_context_history_index_operation` cuando aplique.
- Matriz documental por `id_respuesta_radicado`, `stable_source_id`, estado y fragmentos.
- Integridad de fragmentos: sin fragmentos en documentos no `ready`, sin hashes vacios y sin duplicados.
- Validacion de referencias a `ra_ocr_job` y `ra_office_job` cuando Document Processing enruta a esos procesadores.

Documentacion tecnica: `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-325-implementacion-pruebas-e2e-integracion-historico/03-e2e-real-cierre-contexto-historico-docproc/`.

## Relacion con documentos de arquitectura existentes

Este documento queda como capa superior sobre:

- `Docs/Architecture/SevicioOCR/README.md`
- `Docs/Architecture/ServicioOfficeExtraction/README.md`

OCR y Office conservan sus modelos especializados:

- `ra_ocr_*`
- `ra_office_*`

Document Processing agrega el modelo comun de orquestacion:

- `ra_docproc_*`

## Reutilizacion de subida por chunks existente

La plataforma ya tiene API temporal por chunks en:

```text
POST   /api/gestor-documental/almacenamiento/upload-temporal/init
PUT    /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
GET    /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
POST   /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
DELETE /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}
```

Servicios existentes relevantes:

- `IStorageLargeUploadService`
- `StorageLargeUploadService`
- `IStorageUploadPathResolver`
- `StorageUploadOptions`

La nueva API no recibe binarios grandes directamente. Debe recibir referencia al archivo temporal completado o a un documento ya almacenado.

Entrada esperada para archivo temporal:

```json
{
  "source": "temporary-upload",
  "rutaTemporalId": "usr_141_xxx",
  "archivoTemporalId": "af_xxx.pdf",
  "requestedOutput": ["plain_text", "quality_report", "ocr_pdf"],
  "metadata": {
    "businessContext": "contexto-historico"
  }
}
```

El orquestador debe:

1. Resolver la fuente de entrada: `temporary-upload`, `stored-document` o `physical-path` interno.
2. Validar permisos y ownership segun la fuente.
3. Resolver ruta fisica segura.
4. Detectar extension, tipo, tamano y perfil.
5. Crear job comun `ra_docproc_job`.
6. Encolar o ejecutar el procesador especializado.

Para OCR asincrono, SCRUM-306 define que el procesador especializado conserva detalle operativo en `ra_ocr_job` y no crea una cola paralela. Document Processing mantiene la orquestacion comun en `ra_docproc_job`; OCR solo toma y reporta sus jobs especializados mediante servicios internos.

SCRUM-307 concreta este contrato: cuando el archivo es PDF o imagen, Document Processing crea `ra_docproc_job`, encola `ra_ocr_job` y guarda la referencia en `ra_docproc_job.processor_job_id`.

La ejecucion sincronica OCR esta protegida por `RespuestaHistoricalContext:DocumentExtraction:Ocr:SyncExecution`. Si un consumidor interno envia `metadata.executionMode=sync` para un documento que supera `MaxSyncFileBytes`, Document Processing conserva el job en `queued`, registra `docproc_ocr_sync_bypassed` y retorna `jobId` para consulta posterior. Los documentos grandes no deben bloquear la solicitud de usuario.

El procesamiento asincrono productivo queda controlado por `DocumentProcessing:OcrWorker`. El host registra `OcrWorkerHostedService` desde `AddDocumentProcessing`; si `Enabled=false`, el servicio queda inerte. Si `Enabled=true`, el runner consume `ra_ocr_job`, sincroniza el estado comun por `ra_docproc_job.processor_job_id`, refleja artefactos OCR en `ra_docproc_artifact` y registra eventos `docproc_ocr_worker_completed` o `docproc_ocr_worker_failed`.

## API propuesta

Endpoints minimos:

```text
POST /api/document-processing/jobs
GET  /api/document-processing/jobs/{jobId}
GET  /api/document-processing/jobs/{jobId}/artifacts
POST /api/document-processing/jobs/{jobId}/retry
POST /api/document-processing/jobs/{jobId}/cancel
```

Comportamiento esperado:

- Para archivos pequenos y perfiles sincronicos puede responder `200 OK` con resultado.
- Para archivos grandes o perfiles costosos debe responder `202 Accepted` con `jobId`.
- El cliente consulta estado por `GET /jobs/{jobId}`.
- Los artefactos se consultan por endpoint controlado, no por ruta fisica directa.

## Fuentes de entrada obligatorias

El servicio debe soportar desde el alcance inicial tres fuentes de entrada:

```text
temporary-upload
stored-document
physical-path
```

### `temporary-upload`

Uso: archivos cargados por cliente mediante la API chunk existente.

Identificadores requeridos:

- `rutaTemporalId`
- `archivoTemporalId`

Resolucion:

- Validar que el upload pertenece al usuario autenticado.
- Validar estado `Completed`.
- Resolver ruta con `IStorageUploadPathResolver.GetFinalFilePath(...)`.

### `stored-document`

Uso: documentos ya almacenados en gabinetes o repositorios documentales existentes.

Este modo no es futuro; es obligatorio para el alcance inicial porque Contexto Historico y otros modulos ya operan sobre documentos existentes como `CORRESPO`, `IMP03GESTIONTMP` u otros gabinetes.

Identificadores requeridos:

- `gabinete`
- `idDocumento`
- `alias` cuando aplique.
- Metadata funcional opcional, por ejemplo `idRespuestaRadicado`.

Resolucion:

- Validar permisos del usuario o del proceso consumidor.
- Resolver ruta fisica usando servicios/repositorios existentes de almacenamiento documental.
- No exigir que el documento sea subido nuevamente por chunks.

### `physical-path`

Uso: consumo interno controlado cuando un modulo ya resolvio una ruta fisica segura.

Reglas:

- No debe exponerse como entrada abierta en API publica sin validacion fuerte.
- Debe usarse para integraciones internas como pruebas E2E, procesos batch o modulos que ya resuelven rutas desde el dominio.
## Contrato de entrada

Ejemplo para `temporary-upload`:

```json
{
  "source": "temporary-upload",
  "rutaTemporalId": "usr_141_xxx",
  "archivoTemporalId": "af_xxx.pdf",
  "requestedProfileKey": null,
  "requestedOutput": ["plain_text", "quality_report", "artifact_manifest"],
  "priority": "normal",
  "metadata": {
    "consumer": "CargaManual"
  }
}
```

Ejemplo para `stored-document`:

```json
{
  "source": "stored-document",
  "storedDocument": {
    "gabinete": "CORRESPO",
    "idDocumento": 9706,
    "alias": "DA",
    "stableSourceId": "historico:principal:615:CORRESPO:9706"
  },
  "requestedProfileKey": null,
  "requestedOutput": ["plain_text", "quality_report", "artifact_manifest"],
  "priority": "normal",
  "metadata": {
    "idRespuestaRadicado": 615,
    "consumer": "ContextoHistorico"
  }
}
```

Ejemplo para `physical-path` interno:

```json
{
  "source": "physical-path",
  "filePath": "D:/ruta/controlada/documento.pdf",
  "stableSourceId": "batch:documento:9706",
  "requestedOutput": ["plain_text", "quality_report"],
  "priority": "normal",
  "metadata": {
    "consumer": "BatchInterno"
  }
}
```

Campos:

- `source`: `temporary-upload`, `stored-document` o `physical-path`.
- `rutaTemporalId`: identificador de sesion temporal de almacenamiento cuando `source=temporary-upload`.
- `archivoTemporalId`: identificador de archivo temporal completado cuando `source=temporary-upload`.
- `storedDocument`: referencia a gabinete/idDocumento/alias cuando `source=stored-document`.
- `filePath`: ruta fisica solo para consumo interno controlado cuando `source=physical-path`.
- `requestedProfileKey`: perfil opcional. Si viene nulo, el orquestador resuelve perfil.
- `requestedOutput`: entregas solicitadas.
- `priority`: prioridad operativa.
- `metadata`: datos del consumidor funcional.

## Contrato de salida

Respuesta asincrona esperada:

```json
{
  "jobId": 1001,
  "status": "queued",
  "processorType": "OCR",
  "accepted": true,
  "statusUrl": "/api/document-processing/jobs/1001"
}
```

Respuesta final esperada:

```json
{
  "jobId": 1001,
  "status": "ready",
  "processorType": "OCR",
  "stableSourceId": "temporary-upload:usr_141_xxx:af_xxx.pdf",
  "deliveryTypes": ["plain_text", "quality_report", "artifact_manifest"],
  "quality": {
    "textLength": 2400,
    "meanConfidence": 88.5,
    "requiresReview": false
  },
  "artifacts": [
    {
      "type": "plain_text",
      "artifactId": 9001
    }
  ],
  "errors": []
}
```

## Decision de enrutamiento

El orquestador debe decidir por extension, MIME detectado, contenido y perfil.

Reglas iniciales:

```text
.pdf con texto valido          -> extractor PDF normal o no OCR, segun perfil
.pdf escaneado/corrupto        -> OCR Service
.tif/.tiff/.jpg/.jpeg/.png/.bmp -> OCR Service
.docx/.xlsx/.doc               -> Office Extraction Service
.docm/.xlsm/.pptx/.rtf/etc.    -> Office Extraction Service si perfil habilitado
otro                         -> unsupported
```

El cliente no debe decidir `OCR` vs `Office`.

## Modelo propuesto `ra_docproc_`

`ra_docproc_*` es el modelo comun visible para la API de consumo. Los detalles especializados quedan en `ra_ocr_*` o `ra_office_*`.

Tablas base:

- `ra_docproc_job`
- `ra_docproc_artifact`
- `ra_docproc_event`

### `ra_docproc_job`

Responsabilidad: representar el job padre visible para la API.

Campos sugeridos:

- `id`
- `operation_id`
- `source_type`
- `ruta_temporal_id`
- `archivo_temporal_id`
- `stable_source_id`
- `input_file_path`
- `input_file_hash`
- `input_file_size_bytes`
- `file_extension`
- `detected_mime_type`
- `processor_type`: `OCR`, `OFFICE`, `PDF_TEXT`, `UNSUPPORTED`
- `processor_job_id`: id de `ra_ocr_job` o `ra_office_job`
- `status`
- `priority`
- `requested_output_json`
- `metadata_json`
- `error_code`
- `error_message`
- `created_by_usuario_id`
- `started_at`
- `finished_at`
- `created_at`
- `updated_at`

### `ra_docproc_artifact`

Responsabilidad: exponer artefactos de manera comun.

Campos sugeridos:

- `id`
- `docproc_job_id`
- `processor_type`
- `processor_artifact_id`
- `artifact_type`
- `artifact_path`
- `artifact_hash`
- `size_bytes`
- `mime_type`
- `access_policy`
- `created_at`

### `ra_docproc_event`

Responsabilidad: observabilidad comun.

Campos sugeridos:

- `id`
- `docproc_job_id`
- `event_type`
- `event_status`
- `message`
- `error_code`
- `metadata_json`
- `created_at`

## DDL preliminar

```sql
CREATE TABLE ra_docproc_job (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_id VARCHAR(120) NOT NULL,
  source_type VARCHAR(40) NOT NULL,
  ruta_temporal_id VARCHAR(160) NULL,
  archivo_temporal_id VARCHAR(200) NULL,
  stored_gabinete VARCHAR(80) NULL,
  stored_id_documento BIGINT NULL,
  stored_alias VARCHAR(40) NULL,
  stable_source_id VARCHAR(360) NOT NULL,
  input_file_path VARCHAR(1000) NOT NULL,
  input_file_hash CHAR(64) NULL,
  input_file_size_bytes BIGINT UNSIGNED NULL,
  file_extension VARCHAR(30) NOT NULL,
  detected_mime_type VARCHAR(120) NULL,
  processor_type VARCHAR(40) NOT NULL,
  processor_job_id BIGINT UNSIGNED NULL,
  status VARCHAR(40) NOT NULL,
  priority VARCHAR(20) NOT NULL DEFAULT 'normal',
  requested_output_json LONGTEXT NULL,
  metadata_json LONGTEXT NULL,
  error_code VARCHAR(100) NULL,
  error_message LONGTEXT NULL,
  created_by_usuario_id INT NULL,
  started_at DATETIME NULL,
  finished_at DATETIME NULL,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  KEY ix_ra_docproc_job_operation (operation_id),
  KEY ix_ra_docproc_job_source (stable_source_id),
  KEY ix_ra_docproc_job_status (status),
  KEY ix_ra_docproc_job_processor (processor_type, processor_job_id),
  KEY ix_ra_docproc_job_upload (ruta_temporal_id, archivo_temporal_id),
  KEY ix_ra_docproc_job_stored (stored_gabinete, stored_id_documento),
  KEY ix_ra_docproc_job_created (created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_docproc_artifact (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  docproc_job_id BIGINT UNSIGNED NOT NULL,
  processor_type VARCHAR(40) NOT NULL,
  processor_artifact_id BIGINT UNSIGNED NULL,
  artifact_type VARCHAR(60) NOT NULL,
  artifact_path VARCHAR(1000) NOT NULL,
  artifact_hash CHAR(64) NULL,
  size_bytes BIGINT UNSIGNED NULL,
  mime_type VARCHAR(120) NULL,
  access_policy VARCHAR(60) NOT NULL DEFAULT 'owner',
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_docproc_artifact_job (docproc_job_id),
  KEY ix_ra_docproc_artifact_type (artifact_type),
  KEY ix_ra_docproc_artifact_hash (artifact_hash),
  CONSTRAINT fk_ra_docproc_artifact_job FOREIGN KEY (docproc_job_id)
    REFERENCES ra_docproc_job (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_docproc_event (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  docproc_job_id BIGINT UNSIGNED NOT NULL,
  event_type VARCHAR(80) NOT NULL,
  event_status VARCHAR(40) NOT NULL,
  message VARCHAR(500) NULL,
  error_code VARCHAR(100) NULL,
  metadata_json LONGTEXT NULL,
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_docproc_event_job (docproc_job_id),
  KEY ix_ra_docproc_event_type (event_type),
  CONSTRAINT fk_ra_docproc_event_job FOREIGN KEY (docproc_job_id)
    REFERENCES ra_docproc_job (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
```

## Extension de StorageUpload

Actualmente `StorageUpload.AllowedExtensions` esta orientado a OCR:

```text
.pdf, .tif, .tiff, .jpg, .jpeg, .png, .bmp
```

Para que la API comun soporte Office, se debe ampliar la configuracion o crear un perfil de upload para procesamiento documental.

Extensiones minimas a habilitar:

```text
.doc, .docx, .docm, .xls, .xlsx, .xlsm, .ppt, .pptx, .rtf, .txt, .csv, .tsv, .odt, .ods, .odp
```

Decision recomendada:

- No cambiar indiscriminadamente el upload global si otros flujos dependen de restricciones actuales.
- Crear configuracion por contexto o perfil de upload, por ejemplo `StorageUploadProfiles:DocumentProcessing`.
- Si la plataforma no soporta perfiles, ampliar `AllowedExtensions` con validacion adicional en Document Processing.

## Estados comunes

Estados de `ra_docproc_job`:

- `queued`
- `processing`
- `ready`
- `failed`
- `unsupported`
- `low_quality`
- `too_large`
- `retry_pending`
- `cancelled`
- `expired`

Estados especializados se conservan en `ra_ocr_job` o `ra_office_job`.

## Seguridad y permisos

Permisos sugeridos:

- `RA_DOCPROC_CONSUME`: crear jobs de procesamiento documental.
- `RA_DOCPROC_STATUS`: consultar estado de jobs propios.
- `RA_DOCPROC_ARTIFACT_READ`: descargar/ver artefactos permitidos.
- `RA_DOCPROC_OPERADOR`: reintentar, cancelar o priorizar jobs.
- `RA_DOCPROC_ADMIN`: administrar perfiles comunes de orquestacion.

Reglas:

- La API debe validar ownership del upload temporal usando el usuario autenticado.
- Los artefactos no deben exponerse por ruta fisica directa.
- Toda descarga debe pasar por endpoint autorizado.
- Los snapshots de configuracion especializada deben quedar en `ra_ocr_job` o `ra_office_job`.

## Observabilidad obligatoria

Cada job debe registrar eventos:

- `job_created`
- `upload_resolved`
- `processor_selected`
- `processor_job_created`
- `processing_started`
- `artifact_registered`
- `processing_completed`
- `processing_failed`
- `retry_requested`
- `cancel_requested`

Los eventos comunes van en `ra_docproc_event`; los detalles tecnicos quedan en las tablas especializadas.

## Flujo oficial

```text
1. Consumidor define fuente: `temporary-upload`, `stored-document` o `physical-path` interno.
2. Si es `temporary-upload`, el cliente primero inicia upload, sube chunks y completa la carga con StorageUpload existente.
3. Si es `stored-document`, el consumidor envia gabinete/idDocumento/alias sin volver a subir el archivo.
4. Cliente o modulo interno crea job en Document Processing API/servicio.
5. API/servicio valida permisos, ownership y estado de la fuente.
6. Orquestador resuelve ruta fisica final.
7. Orquestador detecta extension/MIME/tamano.
8. Orquestador selecciona procesador.
9. Crea `ra_docproc_job`.
10. Crea `ra_ocr_job` o `ra_office_job`.
11. Worker procesa.
12. Artefactos se registran en tabla especializada y se reflejan en `ra_docproc_artifact`.
13. Consumidor consulta estado y artefactos por API o servicio interno.
```

## Pendientes de diseno

- Definir si `ra_docproc_job.processor_job_id` se mantiene polimorfico o si se agregan columnas separadas `ocr_job_id` y `office_job_id`.
- Para SCRUM-307 el worker concreto opcional es `OcrWorkerHostedService`; tambien se permite scheduler externo dejando `DocumentProcessing:OcrWorker:Enabled=false`.
- Definir perfiles de upload para no ampliar globalmente `StorageUpload.AllowedExtensions` sin control.
- SCRUM-314 ya cuenta con E2E real DB/JWT/documentos reales y PDF/A: `physical-path` jobId `74`, `stored-document` jobId `75`, `temporary-upload` jobId `76`, todos `ready/ready` con `converted_pdfa`, mas rechazo controlado de ruta insegura.
- Definir si el resultado `plain_text` se guarda como artefacto, campo en DB, o ambos.
- Definir estrategia de limpieza de uploads temporales ya procesados.
- Definir contrato de descarga segura de artefactos.

