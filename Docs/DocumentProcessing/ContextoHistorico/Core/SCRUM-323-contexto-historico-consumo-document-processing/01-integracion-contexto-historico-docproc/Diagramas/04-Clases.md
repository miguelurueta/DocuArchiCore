# Clases

```mermaid
classDiagram
    class IRespuestaHistoricalDocumentExtractionService {
        +ProcessDocumentAsync(document, options, cancellationToken)
        -PersistTerminalAsync(document, result, cancellationToken)
    }

    class IRespuestaHistoricalDocumentExtractionAdminService {
        +RunAsync(context, options, cancellationToken)
    }

    class RespuestaHistoricalDocumentProcessingRequestFactory {
        +FromDocumentIndex(index, options)
        +ToDocumentProcessingRequest(request)
    }

    class IRespuestaHistoricalDocumentProcessingAdapter {
        <<interface>>
        +ProcessAsync(request, cancellationToken)
    }

    class RespuestaHistoricalDocumentProcessingAdapter {
        +ProcessAsync(request, cancellationToken)
    }

    class RespuestaHistoricalDocumentProcessingResultMapper {
        +FromAccepted(accepted, request)
        +FromStatus(status, request)
        -MapStatus(status)
    }

    class IDocumentProcessingService {
        <<interface>>
        +CreateJobAsync(request, cancellationToken)
        +GetJobAsync(jobId, cancellationToken)
    }

    class RespuestaHistoricalDocumentExtractionOptions {
        +int UsuarioId
        +bool Force
        +string OperationId
    }

    class RespuestaHistoricalDocumentProcessingRequest {
        +string StableSourceId
        +int UsuarioId
        +string OperationId
        +string Gabinete
        +string IdDocumento
    }

    class RespuestaHistoricalDocumentProcessingResult {
        +bool Success
        +string Status
        +long? DocProcJobId
        +string ErrorCode
        +object Metadata
    }

    IRespuestaHistoricalDocumentExtractionAdminService --> IRespuestaHistoricalDocumentExtractionService
    IRespuestaHistoricalDocumentExtractionService --> RespuestaHistoricalDocumentProcessingRequestFactory
    IRespuestaHistoricalDocumentExtractionService --> IRespuestaHistoricalDocumentProcessingAdapter
    IRespuestaHistoricalDocumentExtractionService --> RespuestaHistoricalDocumentExtractionOptions
    RespuestaHistoricalDocumentProcessingRequestFactory --> RespuestaHistoricalDocumentProcessingRequest
    IRespuestaHistoricalDocumentProcessingAdapter <|.. RespuestaHistoricalDocumentProcessingAdapter
    RespuestaHistoricalDocumentProcessingAdapter --> IDocumentProcessingService
    RespuestaHistoricalDocumentProcessingAdapter --> RespuestaHistoricalDocumentProcessingResultMapper
    RespuestaHistoricalDocumentProcessingResultMapper --> RespuestaHistoricalDocumentProcessingResult
```
