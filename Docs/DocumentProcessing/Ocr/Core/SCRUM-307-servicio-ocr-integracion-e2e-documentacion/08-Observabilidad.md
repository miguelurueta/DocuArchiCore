# Observabilidad

Eventos/logs:

- `docproc_processor_selected`
- `docproc_ocr_job_created`
- `ocr_artifact_created`
- `ocr_text_chunked`
- `docproc_ocr_completed`
- `docproc_ocr_failed`
- `docproc_ocr_sync_bypassed`
- `docproc_ocr_worker_hosted_disabled`
- `docproc_ocr_worker_hosted_started`
- `docproc_ocr_worker_hosted_iteration`
- `docproc_ocr_worker_completed`
- `docproc_ocr_worker_failed`
- `docproc_ocr_worker_synced`

Campos:

- `operationId`
- `stableSourceId`
- `docprocJobId`
- `ocrJobId`
- `artifactId`
- `manifestArtifactId`
- `chunkCount`
- `textLength`
- `storageProvider`
- `storageRootKey`
- `relativePath`
- `sourceType`
- `processorType`
- `status`
- `errorCode`
- `durationMs`
- `finalStatus`
- `success`
- `defaultDbAlias`
- `pollIntervalSeconds`
- `maxBatchSize`

No permitido en logs o respuestas publicas:

- tokens
- passwords
- connection strings
- contenido documental
- SQL sensible
- rutas internas de artefactos para cliente externo
