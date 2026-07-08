# Cambios Tecnicos

## Tabla general

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Services` | `.../DocumentExtraction/DocumentProcessing/Requests` | Factory/modelos internos | Construir request DocProc desde documento historico | `RespuestaHistoricalDocumentIndexRecord`, `RespuestaHistoricalDocumentExtractionOptions` | `DocumentProcessingCreateRequest` | Nuevo codigo |
| `MiApp.Services` | `.../DocumentExtraction/DocumentProcessing/Mappers` | Mapper | Normalizar estado DocProc a estado historico | `DocumentProcessingJobAccepted`, `DocumentProcessingJobStatus` | `RespuestaHistoricalDocumentProcessingResult` | Nuevo codigo |
| `MiApp.Services` | `.../DocumentExtraction/DocumentProcessing/Adapters` | Adapter | Invocar `IDocumentProcessingService` | `RespuestaHistoricalDocumentProcessingRequest` | `RespuestaHistoricalDocumentProcessingResult` | Nuevo codigo |
| `MiApp.Services` | `IRespuestaHistoricalDocumentExtractionService.cs` | Integracion | Usar adapter si esta registrado y persistir trazabilidad | `stableSourceId`, opciones | Estado historico y metadata | Modificado |
| `MiApp.Services` | `IRespuestaHistoricalDocumentExtractionAdminService.cs` | Propagacion usuario | Pasar `UsuarioId` del contexto API a opciones internas | `RespuestaHistoricalIndexacionAdminContext.UsuarioId` | `RespuestaHistoricalDocumentExtractionOptions.UsuarioId` | Modificado |
| `MiApp.Models` | `RespuestaHistoricalDocumentExtractionModels.cs` | Modelo interno | Agregar usuario al contrato interno | `UsuarioId` | Opciones completas para DocProc | Modificado |
| `DocuArchi.Api` | `RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI | Registrar adapter/factory/mapper | `IServiceCollection` | Servicios scoped | Modificado |
| `DocuArchiCore` | `tests/...` | Tests focales | Validar factory/mapper/DI | xUnit | 12 pruebas OK | Nuevo/modificado |
| `DocuArchiCore` | `Tools/e2e-agent/test/...` | E2E live | Validar flujo real API/DB/DocProc | JWT, API local, DB real, `615` | 2 pruebas OK | Nuevo |
| `DocuArchiCore` | `Docs/DocumentProcessing/...` | Documentacion | Evidencia tecnica SKILL | Cambios y pruebas | Carpeta tecnica completa | Nuevo |

## Detalle por pieza tecnica

### RespuestaHistoricalDocumentProcessingRequestFactory

- Repo: `MiApp.Services`
- Namespace: `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.AgentContext.ContextoHistorico.DocumentExtraction.DocumentProcessing.Requests`
- Clase/interfaz: `RespuestaHistoricalDocumentProcessingRequestFactory`
- Metodos: `FromDocumentIndex`, `ToDocumentProcessingRequest`
- Responsabilidad: traducir un documento funcional de Contexto Historico a solicitud DocProc.
- Parametros: record historico, opciones internas, ruta fisica segura opcional y `sourceKind`.
- Retorno: `RespuestaHistoricalDocumentProcessingRequest` o `DocumentProcessingCreateRequest`.
- Errores/excepciones: `ArgumentNullException` si faltan objetos base.
- Validaciones: `stored-document` requiere gabinete/idDocumento; `physical-path` requiere ruta.
- Dependencias: `DocumentProcessingSources`, `StoredDocumentReference`.
- Observabilidad: deja metadata `operationId`, `request_id`, `stable_source_id`.
- Pruebas: `RequestFactory_FromDocumentIndex_CreaStoredDocumentConMetadataFuncional`.

### RespuestaHistoricalDocumentProcessingResultMapper

- Repo: `MiApp.Services`
- Namespace: `...DocumentProcessing.Mappers`
- Clase/interfaz: `RespuestaHistoricalDocumentProcessingResultMapper`
- Metodos: `FromAccepted`, `FromStatus`, `MapStatus`
- Responsabilidad: normalizar estados DocProc sin ampliar contrato historico.
- Parametros: request historico, `DocumentProcessingJobAccepted`, `DocumentProcessingJobStatus`.
- Retorno: `RespuestaHistoricalDocumentProcessingResult`.
- Errores/excepciones: `ArgumentNullException` si faltan objetos base.
- Validaciones: preserva `OriginalStatus`, `ErrorCode`, `UserMessage`, artifacts.
- Dependencias: `DocumentProcessingStatuses`, `RespuestaHistoricalDocumentExtractionStatuses`.
- Observabilidad: datos usados por adapter para logs.
- Pruebas: `ResultMapper_MapStatus_RespetaEstadosHistoricosExistentes`.

### RespuestaHistoricalDocumentProcessingAdapter

- Repo: `MiApp.Services`
- Namespace: `...DocumentProcessing.Adapters`
- Clase/interfaz: `IRespuestaHistoricalDocumentProcessingAdapter`, `RespuestaHistoricalDocumentProcessingAdapter`
- Metodo principal: `ProcessAsync`
- Firma: `Task<RespuestaHistoricalDocumentProcessingResult> ProcessAsync(RespuestaHistoricalDocumentProcessingRequest request, CancellationToken cancellationToken = default)`
- Responsabilidad: enviar documento a DocProc y devolver resultado normalizado.
- Parametros: request historico y cancellation token.
- Retorno: resultado normalizado para persistencia historica.
- Errores/excepciones: convierte excepciones en `CTX_HIST_DOCPROC_FAILED`.
- Validaciones: request completo, fuente valida, ids obligatorios.
- Dependencias: `IDocumentProcessingService`, factory, mapper, logger.
- Observabilidad: `ctx_hist_docproc_request_created`, `submitted`, `mapping_started`, `completed`, `failed`.
- Pruebas: cubierto indirectamente por factory/mapper y E2E live.

### RespuestaHistoricalDocumentExtractionService

- Repo: `MiApp.Services`
- Ubicacion: `.../DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs`
- Metodo modificado: `ProcessDocumentAsync`, `PersistTerminalAsync`
- Responsabilidad: integrar adapter DocProc y persistir trazabilidad.
- Parametros relevantes: `stableSourceId`, `RespuestaHistoricalDocumentExtractionOptions`.
- Retorno: `RespuestaHistoricalDocumentExtractionItemResult`.
- Errores/excepciones: mantiene manejo existente de fallas por documento.
- Validaciones: no crea fragmentos si estado no es `ready`.
- Dependencias: adapter/factory opcionales para compatibilidad.
- Observabilidad: conserva logs existentes y metadata nueva.
- Pruebas: E2E live SCRUM-323.

### RespuestaHistoricalDocumentExtractionAdminService

- Repo: `MiApp.Services`
- Ubicacion: `.../DocumentExtraction/IRespuestaHistoricalDocumentExtractionAdminService.cs`
- Metodo modificado: `RunAsync`
- Responsabilidad: propagar `UsuarioId` desde contexto API hacia opciones de extraccion.
- Parametros: request DTO y `RespuestaHistoricalIndexacionAdminContext`.
- Retorno: `AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>`.
- Errores/excepciones: validacion existente `UsuarioId requerido`.
- Dependencias: extraction service.
- Pruebas: E2E live detecto y valido la correccion.

### RespuestaHistoricalDocumentExtractionOptions

- Repo: `MiApp.Models`
- Ubicacion: `Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentExtractionModels.cs`
- Cambio: agrega `int UsuarioId`.
- Responsabilidad: transportar usuario real hacia resolucion `stored-document`.
- Compatibilidad: propiedad nueva no rompe consumidores existentes; default `0` conserva validacion/fallback.

### RespuestaHistoricalContextServiceCollectionExtensions

- Repo: `DocuArchi.Api`
- Ubicacion: `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs`
- Funcion: `AddRespuestaHistoricalContext`
- Responsabilidad: registrar `RespuestaHistoricalDocumentProcessingRequestFactory`, `RespuestaHistoricalDocumentProcessingResultMapper`, `IRespuestaHistoricalDocumentProcessingAdapter`.
- Lifetime: `Scoped`.
- Program.cs: sin cambios.
- Pruebas: `RespuestaHistoricalContextDependencyInjectionTests`.

## Persistencia

No se crea repository ni DDL. Se reutilizan:

| Tabla | Uso |
|---|---|
| `ra_docproc_job` | Jobs creados por Document Processing. |
| `ra_docproc_event` | Eventos del procesamiento documental. |
| `ra_docproc_artifact` | Artefactos cuando el procesador produce salida. |
| `ra_context_history_document_index` | Estado historico y metadata de trazabilidad. |
| `ra_context_history_document_fragment` | Validacion negativa: cero fragmentos si estado no `ready`. |

Metadata nueva en `ra_context_history_document_index.metadata_json.document_processing`:

- `id_respuesta_radicado`
- `id_anexo_respuesta`
- `stable_source_id`
- `docproc_job_id`
- `processor_type`
- `processor_job_id`
- `operation_id`
- `normalized_status`
- `original_status`
- `error_code`
- `success`
- `artifacts`
