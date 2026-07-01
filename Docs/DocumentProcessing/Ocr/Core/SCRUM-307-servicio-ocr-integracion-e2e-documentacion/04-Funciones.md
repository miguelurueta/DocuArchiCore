# Funciones

## IDocumentProcessingService.CreateJobAsync

- Ruta: `MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingServices.cs`
- Parametros: `DocumentProcessingCreateRequest request`, `CancellationToken`.
- Retorno: `DocumentProcessingJobAccepted`.
- Responsabilidad: crear `ra_docproc_job`, seleccionar procesador y encolar OCR si aplica.
- Errores: fuente no soportada, alias faltante, fallo de repositorio, fallo de adapter OCR.
- Regla sync/async: `metadata.executionMode=sync` solo ejecuta worker inmediato si `SyncExecution.AllowSynchronousExecution=true` y `InputFileSizeBytes <= SyncExecution.MaxSyncFileBytes`; si no, retorna `queued` y registra `docproc_ocr_sync_bypassed`.

## IDocumentProcessingService.GetJobAsync

- Parametros: `long jobId`, `string defaultDbAlias`, `CancellationToken`.
- Retorno: `DocumentProcessingJobStatus?`.
- Responsabilidad: consultar estado comun y artefactos seguros.

## IDocumentProcessingRepository

- Metodos: `CreateJobAsync`, `GetJobAsync`, `AttachProcessorAsync`, `CompleteJobAsync`, `FailJobAsync`, `CreateArtifactAsync`, `ListArtifactsAsync`, `CreateEventAsync`.
- Retornos: ids, `DocumentProcessingJob?`, flags booleanos y listas.
- Estandar: todos usan `DapperCrudEngine + QueryOptions`.

## IOcrDocumentProcessorAdapter.ProcessAsync

- Parametros: `OcrProcessorAdapterRequest`.
- Retorno: `OcrProcessorAdapterResult`.
- Responsabilidad: resolver configuracion OCR existente y crear job OCR en cola.

## IOcrArtifactReflectionService.ReflectAsync

- Parametros: `docprocJobId`, `ocrJobId`, `defaultDbAlias`, `usuario`.
- Retorno: lista de `OcrArtifactReflectionResult`.
- Responsabilidad: reflejar `ra_ocr_artifact` en `ra_docproc_artifact`.

## IOcrArtifactStore.StoreAsync

- Ruta: `MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/OcrArtifactServices.cs`.
- Parametros: `OcrArtifactStoreRequest request`, `CancellationToken`.
- Retorno: `OcrArtifactStoreResult`.
- Responsabilidad: escribir/copiar el artefacto OCR al storage configurado, calcular SHA-256 y registrar `ra_ocr_artifact`.
- Entradas relevantes: `OcrJobId`, `ArtifactType`, `Content` o `SourceFilePath`, `FileName`, `Context`, `MimeType`, `DefaultDbAlias`, `Usuario`.
- Salida relevante: `ArtifactId`, `InternalPath`, `StorageProvider`, `StorageRootKey`, `RelativePath`, `ArtifactHash`, `SizeBytes`.
- Errores: `OCR_ARTIFACT_SOURCE_REQUIRED`, `OCR_ARTIFACT_TYPE_REQUIRED`, `OCR_ARTIFACT_STORE_FAILED`.

## IOcrArtifactStore.WriteManifestAsync

- Parametros: `ocrJobId`, `operationId`, `stableSourceId`, `defaultDbAlias`, `usuario`, `CancellationToken`.
- Retorno: `OcrArtifactStoreResult`.
- Responsabilidad: construir `manifest.json` con los artefactos OCR registrados y persistirlo como `artifact_manifest`.
- Regla: si `ArtifactStorage.WriteManifest=false`, retorna fallo operativo y el procesador no debe cerrar `ready`.

## IOcrTextChunkService.ChunkAsync

- Ruta: `MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/OcrArtifactServices.cs`.
- Parametros: `ocrJobId`, `artifactId`, `text`, `defaultDbAlias`, `usuario`, `CancellationToken`.
- Retorno: `OcrTextChunkResult`.
- Responsabilidad: dividir el texto OCR en segmentos persistibles en `ra_ocr_text_chunk`.
- Configuracion: `TextChunking.Enabled`, `MaxCharsPerChunk`, `OverlapChars`.
- Salida: `ChunkCount`, `CoveredCharacters`.
- Errores: `OCR_TEXT_CHUNK_FAILED`.

## IOcrTextChunkRepository

- Ruta: `MiApp.Repository/Repositorio/DocumentProcessing/Ocr/Configuration/OcrConfigurationRepository.cs`.
- Metodos: `CreateManyAsync`, `ListByOcrJobAsync`.
- Retorno: ids creados y lista de `OcrTextChunk`.
- Estandar: usa `DapperCrudEngine + QueryOptions`; no usa Entity Framework ni SQL directo desde controller.

## IDocumentProcessingOcrWorkerCoordinator.ExecuteNextAsync

- Ruta: `MiApp.Services/Service/DocumentProcessing/Core/DocumentProcessingServices.cs`.
- Parametros: `defaultDbAlias`, `usuario`, `CancellationToken`.
- Retorno: `DocumentProcessingOcrWorkerCoordinatorResult`.
- Responsabilidad: ejecutar un job OCR pendiente mediante `IOcrJobWorker`, localizar el job comun por `processor_type='OCR'` y `processor_job_id`, sincronizar estado comun y reflejar artefactos OCR.
- Estados de salida: `no_job`, `ready`, `low_quality`, `failed`.
- Eventos: `docproc_ocr_worker_completed`, `docproc_ocr_worker_failed`.
- Errores: `DOCPROC_OCR_WORKER_ORPHAN_RESULT` si OCR retorna un id sin job comun asociado; `DOCPROC_OCR_WORKER_FAILED` si el worker retorna fallo especializado.
- Regla de calidad: `CTX_HIST_OCR_LOW_CONFIDENCE` con texto no vacio se sincroniza como `low_quality`; sin texto util se mantiene como `failed`.

## OcrWorkerHostedService

- Ruta: `DocuArchi.Api/Infrastructure/HostedServices/OcrWorkerHostedService.cs`.
- Parametros de configuracion: `DocumentProcessing:OcrWorker:Enabled`, `DefaultDbAlias`, `WorkerUser`, `PollIntervalSeconds`, `MaxBatchSize`.
- Retorno: no aplica; es `BackgroundService`.
- Responsabilidad: disparar polling periodico de la cola OCR sin bloquear solicitudes HTTP.
- Regla disabled: si `Enabled=false`, registra `docproc_ocr_worker_hosted_disabled` y no procesa cola.
- Regla enabled: ejecuta hasta `MaxBatchSize` jobs por iteracion y registra `docproc_ocr_worker_hosted_iteration`.

## IDocumentProcessingRepository.GetJobByProcessorAsync

- Ruta: `MiApp.Repository/Repositorio/DocumentProcessing/Core/DocumentProcessingRepository.cs`.
- Parametros: `processorType`, `processorJobId`, `defaultDbAlias`.
- Retorno: `DocumentProcessingJob?`.
- Responsabilidad: localizar el job comun asociado al job especializado OCR.
- Estandar: consulta mediante `DapperCrudEngine + QueryOptions`; no SQL concatenado desde servicio ni controller.

## OcrSyncExecutionOptions

- Ruta: `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/RespuestaHistoricalOcrOptions.cs`.
- Parametros:
  - `AllowSynchronousExecution`: habilita/deshabilita ejecucion inmediata.
  - `MaxSyncFileBytes`: tamano maximo permitido para ejecutar OCR dentro de la solicitud.
  - `MaxSyncDurationSeconds`: limite operativo documentado para perfiles sincronicos.
- Retorno: no aplica; es configuracion enlazada desde `RespuestaHistoricalContext:DocumentExtraction:Ocr:SyncExecution`.
- Errores/eventos relacionados: `docproc_ocr_sync_bypassed`.
## Extension SCRUM-308

SCRUM-308 no modifica la creacion de jobs de SCRUM-307. Agrega un consumidor interno posterior al procesamiento:

- `IDocumentProcessingOcrTextReadService.GetFullTextAsync` recupera el `plain_text.txt` producido por SCRUM-307.
- `IDocumentProcessingOcrTextReadService.GetChunksAsync` pagina `ra_ocr_text_chunk`.
- `IDocumentProcessingOcrTextReadService.ReconstructTextFromChunksAsync` reconstruye texto como fallback sin `GROUP_CONCAT`.

Documentacion detallada: `Docs/DocumentProcessing/Ocr/Core/SCRUM-308-consumo-interno-texto-chunks-ocr/`.
