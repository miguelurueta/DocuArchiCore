# Funciones

## Tabla consolidada

| Función | Ruta | Objetivo | Parámetros |
|---|---|---|---|
| `RespuestaHistoricalDocumentProcessingRequestFactory.FromDocumentIndex` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Requests/RespuestaHistoricalDocumentProcessingRequestFactory.cs` | Construir la solicitud interna de DocumentProcessing desde el índice histórico, preservando identidad y metadatos de correlación. | `record`: registro indexado; `options`: alias, operación, requestId y usuario; `safePhysicalPath`: ruta segura opcional; `sourceKind`: tipo de fuente opcional. |
| `RespuestaHistoricalDocumentProcessingRequestFactory.ToDocumentProcessingRequest` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Requests/RespuestaHistoricalDocumentProcessingRequestFactory.cs` | Traducir la solicitud histórica al contrato canónico `DocumentProcessingCreateRequest`. | `request`: solicitud interna histórica validada. |
| `RespuestaHistoricalDocumentProcessingResultMapper.FromAccepted` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Mappers/RespuestaHistoricalDocumentProcessingResultMapper.cs` | Convertir la aceptación inicial del job en un resultado normalizado de Contexto Histórico. | `request`: solicitud histórica; `accepted`: aceptación devuelta por DocumentProcessing. |
| `RespuestaHistoricalDocumentProcessingResultMapper.FromStatus` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Mappers/RespuestaHistoricalDocumentProcessingResultMapper.cs` | Convertir el estado parcial o terminal del job, incluidos artefactos y error funcional. | `request`: solicitud histórica; `status`: estado de DocumentProcessing. |
| `RespuestaHistoricalDocumentProcessingResultMapper.MapStatus` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Mappers/RespuestaHistoricalDocumentProcessingResultMapper.cs` | Mapear estados de DocumentProcessing a los estados persistidos por Contexto Histórico. | `documentProcessingStatus`: estado original, opcional. |
| `IRespuestaHistoricalDocumentProcessingAdapter.ProcessAsync` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Adapters/IRespuestaHistoricalDocumentProcessingAdapter.cs` | Definir el contrato interno para enviar un documento histórico al procesador central. | `request`: solicitud histórica; `cancellationToken`: cancelación opcional. |
| `RespuestaHistoricalDocumentProcessingAdapter.ProcessAsync` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Adapters/RespuestaHistoricalDocumentProcessingAdapter.cs` | Crear el job, consultar su estado y devolver el resultado normalizado sin invocar OCR/Office directamente. | `request`: solicitud histórica; `cancellationToken`: cancelación opcional. |
| `RespuestaHistoricalDocumentExtractionService.ProcessDocumentAsync` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs` | Procesar un documento histórico y delegarlo al adapter cuando la integración está registrada. | `stableSourceId`: identidad estable del documento; `options`: configuración y contexto de extracción. |
| `RespuestaHistoricalDocumentExtractionService.PersistTerminalAsync` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs` | Persistir estado terminal/parcial, hash, fragmentos, OCR y diagnóstico de DocumentProcessing. | `record`, `options`, `status`, `error`, `hash`, `fragments`, `ocr`; `documentProcessing`: resultado opcional. |
| `RespuestaHistoricalDocumentExtractionAdminService.RunAsync` | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionAdminService.cs` | Seleccionar documentos, propagar el usuario validado y construir las opciones de ejecución de extracción. | `request`: solicitud administrativa; `context`: identidad y contexto administrativo validados. |

La tabla sirve como índice ejecutivo. Las fichas siguientes conservan firma, retorno, validaciones, dependencias, observabilidad, pruebas y compatibilidad de cada función.

## RespuestaHistoricalDocumentProcessingRequestFactory.FromDocumentIndex

- Nombre: `FromDocumentIndex`
- Ruta: `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/DocumentProcessing/Requests/RespuestaHistoricalDocumentProcessingRequestFactory.cs`
- Repo: `MiApp.Services`
- Namespace: `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Requests`
- Clase: `RespuestaHistoricalDocumentProcessingRequestFactory`
- Firma: `RespuestaHistoricalDocumentProcessingRequest FromDocumentIndex(RespuestaHistoricalDocumentIndexRecord record, RespuestaHistoricalDocumentExtractionOptions options, string? safePhysicalPath = null, string? sourceKind = null)`
- Responsabilidad: construir el request interno de Contexto Historico para DocProc preservando identidad funcional.
- Parametros:
  - `record`: registro de `ra_context_history_document_index`.
  - `options`: opciones de extraccion con alias, operacion, requestId y usuario.
  - `safePhysicalPath`: ruta interna validada, opcional.
  - `sourceKind`: tipo funcional de fuente, opcional.
- Retorno: `RespuestaHistoricalDocumentProcessingRequest`.
- Errores/excepciones: `ArgumentNullException` si `record` u `options` son null.
- Validaciones: elige `stored-document` si no hay ruta fisica; `physical-path` si hay ruta segura.
- Dependencias: modelos historicos y `DocumentProcessingSources`.
- Observabilidad: agrega metadata `operationId`, `operation_id`, `request_id`, `stable_source_id`.
- Pruebas que la cubren: `RequestFactory_FromDocumentIndex_CreaStoredDocumentConMetadataFuncional`.
- Notas de compatibilidad: no decide procesador OCR/Office.

## RespuestaHistoricalDocumentProcessingRequestFactory.ToDocumentProcessingRequest

- Nombre: `ToDocumentProcessingRequest`
- Ruta: `.../Requests/RespuestaHistoricalDocumentProcessingRequestFactory.cs`
- Repo: `MiApp.Services`
- Namespace: `...DocumentProcessing.Requests`
- Clase: `RespuestaHistoricalDocumentProcessingRequestFactory`
- Firma: `DocumentProcessingCreateRequest ToDocumentProcessingRequest(RespuestaHistoricalDocumentProcessingRequest request)`
- Responsabilidad: traducir el contrato interno historico al contrato `DocumentProcessingCreateRequest`.
- Parametros:
  - `request`: solicitud interna historica.
- Retorno: `DocumentProcessingCreateRequest`.
- Errores/excepciones: `ArgumentNullException` si `request` es null.
- Validaciones: propaga `UsuarioId`; configura `StoredDocumentReference` o `FilePath`.
- Dependencias: `StoredDocumentReference`, `DocumentProcessingCreateRequest`.
- Observabilidad: metadata permite correlacion por `operationId`.
- Pruebas que la cubren: `RequestFactory_FromDocumentIndex_CreaStoredDocumentConMetadataFuncional`.
- Notas de compatibilidad: mantiene `operationId` camelCase porque `DocumentProcessingCreateRequestExtensions.OperationId()` lo consume asi.

## RespuestaHistoricalDocumentProcessingResultMapper.FromAccepted

- Nombre: `FromAccepted`
- Ruta: `.../Mappers/RespuestaHistoricalDocumentProcessingResultMapper.cs`
- Repo: `MiApp.Services`
- Namespace: `...DocumentProcessing.Mappers`
- Clase: `RespuestaHistoricalDocumentProcessingResultMapper`
- Firma: `RespuestaHistoricalDocumentProcessingResult FromAccepted(RespuestaHistoricalDocumentProcessingRequest request, DocumentProcessingJobAccepted accepted)`
- Responsabilidad: mapear la respuesta inicial de DocProc a resultado historico.
- Parametros: request historico y accepted DocProc.
- Retorno: `RespuestaHistoricalDocumentProcessingResult`.
- Errores/excepciones: `ArgumentNullException`.
- Validaciones: `Accepted=false` genera error `CTX_HIST_DOCPROC_NOT_ACCEPTED`.
- Dependencias: `DocumentProcessingJobAccepted`.
- Observabilidad: expone `DocprocJobId`, `ProcessorType`, `NormalizedStatus`.
- Pruebas: cubierto por pruebas de mapper y E2E.

## RespuestaHistoricalDocumentProcessingResultMapper.FromStatus

- Nombre: `FromStatus`
- Ruta: `.../Mappers/RespuestaHistoricalDocumentProcessingResultMapper.cs`
- Repo: `MiApp.Services`
- Namespace: `...DocumentProcessing.Mappers`
- Clase: `RespuestaHistoricalDocumentProcessingResultMapper`
- Firma: `RespuestaHistoricalDocumentProcessingResult FromStatus(RespuestaHistoricalDocumentProcessingRequest request, DocumentProcessingJobStatus status)`
- Responsabilidad: mapear estado final/parcial de DocProc.
- Parametros: request historico y status DocProc.
- Retorno: resultado normalizado con artifacts y errores.
- Errores/excepciones: `ArgumentNullException`.
- Validaciones: preserva primer error funcional si existe.
- Dependencias: `DocumentProcessingJobStatus`.
- Observabilidad: alimenta logs del adapter y metadata persistida.
- Pruebas: E2E live valida metadata con `docproc_job_id`.

## RespuestaHistoricalDocumentProcessingResultMapper.MapStatus

- Nombre: `MapStatus`
- Ruta: `.../Mappers/RespuestaHistoricalDocumentProcessingResultMapper.cs`
- Repo: `MiApp.Services`
- Namespace: `...DocumentProcessing.Mappers`
- Clase: `RespuestaHistoricalDocumentProcessingResultMapper`
- Firma: `string MapStatus(string? documentProcessingStatus)`
- Responsabilidad: convertir estados DocProc a estados historicos existentes.
- Parametros: estado DocProc.
- Retorno: `ready`, `pending_ocr`, `unsupported`, `failed` o `skipped_duplicate`.
- Errores/excepciones: no lanza excepciones por estado desconocido; retorna `failed`.
- Validaciones: `low_quality` se mapea a `pending_ocr`.
- Dependencias: constantes de estados.
- Observabilidad: `OriginalStatus` conserva el estado DocProc real.
- Pruebas: `ResultMapper_MapStatus_RespetaEstadosHistoricosExistentes`.

## IRespuestaHistoricalDocumentProcessingAdapter.ProcessAsync

- Nombre: `ProcessAsync`
- Ruta: `.../Adapters/IRespuestaHistoricalDocumentProcessingAdapter.cs`
- Repo: `MiApp.Services`
- Namespace: `...DocumentProcessing.Adapters`
- Clase/interfaz: `IRespuestaHistoricalDocumentProcessingAdapter`
- Firma: `Task<RespuestaHistoricalDocumentProcessingResult> ProcessAsync(RespuestaHistoricalDocumentProcessingRequest request, CancellationToken cancellationToken = default)`
- Responsabilidad: contrato interno para enviar documentos historicos a DocProc.
- Parametros: request y cancellation token.
- Retorno: resultado normalizado.
- Errores/excepciones: implementacion captura y sanitiza errores.
- Validaciones: delegadas a implementacion.
- Dependencias: `RespuestaHistoricalDocumentProcessingRequest`.
- Observabilidad: requerida en implementacion.
- Pruebas: E2E live.

## RespuestaHistoricalDocumentProcessingAdapter.ProcessAsync

- Nombre: `ProcessAsync`
- Ruta: `.../Adapters/RespuestaHistoricalDocumentProcessingAdapter.cs`
- Repo: `MiApp.Services`
- Namespace: `...DocumentProcessing.Adapters`
- Clase: `RespuestaHistoricalDocumentProcessingAdapter`
- Firma: `Task<RespuestaHistoricalDocumentProcessingResult> ProcessAsync(RespuestaHistoricalDocumentProcessingRequest request, CancellationToken cancellationToken = default)`
- Responsabilidad: crear job DocProc, leer estado y mapear resultado.
- Parametros: request y cancellation token.
- Retorno: resultado normalizado con job, processor y errors.
- Errores/excepciones: devuelve `CTX_HIST_DOCPROC_FAILED` con mensaje truncado.
- Validaciones: `IdRespuestaRadicado`, `OperationId`, `StableSourceId`, `Gabinete`, `IdDocumento`, `SafePhysicalPath`.
- Dependencias: `IDocumentProcessingService`, factory, mapper, logger.
- Observabilidad: `ctx_hist_docproc_request_created`, `ctx_hist_docproc_submitted`, `ctx_hist_docproc_mapping_started`, `ctx_hist_docproc_completed`, `ctx_hist_docproc_failed`.
- Pruebas: E2E live SCRUM-323.

## RespuestaHistoricalDocumentExtractionService.ProcessDocumentAsync

- Nombre: `ProcessDocumentAsync`
- Ruta: `.../DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs`
- Repo: `MiApp.Services`
- Namespace: `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction`
- Clase: `RespuestaHistoricalDocumentExtractionService`
- Firma: `Task<RespuestaHistoricalDocumentExtractionItemResult> ProcessDocumentAsync(string stableSourceId, RespuestaHistoricalDocumentExtractionOptions options)`
- Responsabilidad: procesar un documento historico; ahora invoca DocProc si adapter/factory estan registrados.
- Parametros: `stableSourceId`, opciones de extraccion.
- Retorno: item result historico.
- Errores/excepciones: captura error por documento y persiste estado `failed`.
- Validaciones: metadata documental, resolucion fisica, tamano maximo, adapter disponible.
- Dependencias: repositories historicos, adapter DocProc opcional.
- Observabilidad: logs existentes y metadata DocProc.
- Pruebas: E2E live.

## RespuestaHistoricalDocumentExtractionService.PersistTerminalAsync

- Nombre: `PersistTerminalAsync`
- Ruta: `.../DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs`
- Repo: `MiApp.Services`
- Clase: `RespuestaHistoricalDocumentExtractionService`
- Firma: `Task<RespuestaHistoricalDocumentExtractionItemResult> PersistTerminalAsync(..., RespuestaHistoricalDocumentProcessingResult? documentProcessing = null)`
- Responsabilidad: persistir estado final/parcial y metadata diagnostica.
- Parametros relevantes: record, options, status, error, hash, fragments, ocr, documentProcessing.
- Retorno: item result historico.
- Errores/excepciones: reporta fallas de update/fragmentos como estado `failed`.
- Validaciones: borra fragmentos si estado no es `ready`; no crea fragmentos para no-ready.
- Dependencias: `IRespuestaHistoricalDocumentIndexRepository`.
- Observabilidad: `metadata_json.document_processing`.
- Pruebas: E2E valida cero fragmentos falsos.

## RespuestaHistoricalDocumentExtractionAdminService.RunAsync

- Nombre: `RunAsync`
- Ruta: `.../DocumentExtraction/IRespuestaHistoricalDocumentExtractionAdminService.cs`
- Repo: `MiApp.Services`
- Clase: `RespuestaHistoricalDocumentExtractionAdminService`
- Firma: `Task<AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>> RunAsync(RespuestaHistoricalDocumentExtractionRunRequestDto request, RespuestaHistoricalIndexacionAdminContext context)`
- Responsabilidad: seleccionar documentos y construir opciones de extraccion.
- Cambio SCRUM-323: asigna `UsuarioId = context.UsuarioId`.
- Parametros: request HTTP existente y contexto validado.
- Retorno: `AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>`.
- Errores/excepciones: usa validaciones existentes.
- Dependencias: document index repository, extraction service.
- Pruebas: E2E live detecto y valida propagacion de usuario.

