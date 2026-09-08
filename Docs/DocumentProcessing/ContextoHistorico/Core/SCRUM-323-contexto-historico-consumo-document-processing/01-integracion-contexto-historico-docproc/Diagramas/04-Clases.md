# Clases, contratos y dependencias

```mermaid
classDiagram
    direction LR
    class IndexacionController {
      +ExtraerDocumentos(request) ActionResult
      -ValidateContext(permissions, group)
      -ResolveRequestId() string
    }
    class IExtractionAdminService {
      <<interface>>
      +RunAsync(request, context) Task
    }
    class ExtractionAdminService {
      -MaxSynchronousDocuments int
      -MaxRangeWidth int
      +RunAsync(request, context) Task
      -SelectDocumentsAsync(request, context, statuses)
      -Deduplicate(documents, response)
      -ValidateRequest(request, context)
    }
    class IExtractionService {
      <<interface>>
      +RunBatchAsync(options) Task
      +ProcessDocumentAsync(stableSourceId, options) Task
    }
    class ExtractionService {
      +RunBatchAsync(options) Task
      +ProcessDocumentAsync(stableSourceId, options) Task
      -PersistTerminalAsync(record, status, processing)
    }
    class RequestFactory {
      +FromDocumentIndex(record, options, safePath, sourceKind) ProcessingRequest
      +ToDocumentProcessingRequest(request) CreateRequest
    }
    class IProcessingAdapter {
      <<interface>>
      +ProcessAsync(request, cancellationToken) Task
    }
    class ProcessingAdapter {
      +ProcessAsync(request, cancellationToken) Task
    }
    class ResultMapper {
      +FromAccepted(request, accepted) ProcessingResult
      +FromStatus(request, status) ProcessingResult
      +MapStatus(status) string
    }
    class IDocumentProcessingService {
      <<interface>>
      +CreateJobAsync(request, token) Task
      +GetJobAsync(jobId, token) Task
    }
    class IIndexRepository {
      <<interface>>
      +SearchByStableSourceIdsAsync(ids, alias, requestId)
      +SearchByRangeAsync(desde, hasta, statuses, max, alias, requestId)
      +UpdateExtractionAsync(record, alias, requestId)
    }
    class RunRequestDto {
      +long? IdRespuestaRadicado
      +long? DesdeIdRespuestaRadicado
      +long? HastaIdRespuestaRadicado
      +List StableSourceIds
      +List Estados
      +int MaxDocumentos
      +int BatchSize
      +bool IncludeOcr
      +string? OcrProvider
      +bool DryRun
      +bool Force
      +string? Reason
    }
    class RunResponseDto {
      +string RequestId
      +string OperationId
      +string Status
      +int Processed
      +int Ready
      +int PendingOcr
      +int Unsupported
      +int Failed
      +List Items
      +List Warnings
    }
    class ExtractionOptions {
      +string OperationId
      +string RequestId
      +string DefaultDbAlias
      +int UsuarioId
      +List Documents
      +bool IncludeOcr
      +bool DryRun
      +bool Force
    }
    class ProcessingRequest {
      +long IdRespuestaRadicado
      +long? IdAnexoRespuesta
      +string OperationId
      +string StableSourceId
      +string SourceType
      +string? Gabinete
      +long? IdDocumento
      +int UsuarioId
      +string RequestId
      +Dictionary Metadata
    }
    class ProcessingResult {
      +bool Success
      +long? DocprocJobId
      +string? ProcessorType
      +long? ProcessorJobId
      +string NormalizedStatus
      +string? OriginalStatus
      +string? ErrorCode
      +string? UserMessage
      +List Artifacts
    }

    IndexacionController --> IExtractionAdminService
    IndexacionController --> RunRequestDto
    IExtractionAdminService <|.. ExtractionAdminService
    ExtractionAdminService --> IIndexRepository
    ExtractionAdminService --> IExtractionService
    ExtractionAdminService --> RunResponseDto
    IExtractionService <|.. ExtractionService
    ExtractionService --> ExtractionOptions
    ExtractionService --> RequestFactory
    ExtractionService --> IProcessingAdapter
    ExtractionService --> IIndexRepository
    RequestFactory --> ProcessingRequest
    IProcessingAdapter <|.. ProcessingAdapter
    ProcessingAdapter --> IDocumentProcessingService
    ProcessingAdapter --> RequestFactory
    ProcessingAdapter --> ResultMapper
    ResultMapper --> ProcessingResult
```

## Responsabilidad por capa

| Capa | Piezas | Responsabilidad |
|---|---|---|
| API | Controller | autenticación, permiso, HTTP y requestId |
| Aplicación | AdminService | validar, seleccionar, limitar, deduplicar y resumir |
| Extracción | ExtractionService | ciclo por documento y persistencia terminal |
| Anticorrupción | Factory, Adapter, Mapper | aislar contratos y estados DocProc |
| Procesamiento | IDocumentProcessingService | elegir procesador y administrar jobs |
| Persistencia | IndexRepository | índice, metadata y fragmentos |

El adapter impide dependencias directas con OCR/Office; el mapper preserva el modelo histórico aunque Document Processing evolucione.
