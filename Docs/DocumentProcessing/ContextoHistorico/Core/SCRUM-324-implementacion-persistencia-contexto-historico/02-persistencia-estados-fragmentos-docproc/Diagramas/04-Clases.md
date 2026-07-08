# Clases

```mermaid
classDiagram
    class IRespuestaHistoricalDocumentProcessingPersistenceService {
        +PersistAsync(request, cancellationToken)
    }
    class RespuestaHistoricalDocumentProcessingPersistenceService
    class RespuestaHistoricalDocumentProcessingPersistenceRequest
    class RespuestaHistoricalDocumentProcessingPersistenceResult
    class RespuestaHistoricalDocumentFragmentQualityGuard {
        +Evaluate(text)
    }
    class RespuestaHistoricalDocumentProcessingResultMapper {
        +MapStatus(status)
    }
    class IRespuestaHistoricalDocumentIndexRepository {
        +UpdateExtractionAsync(record, alias, requestId)
        +ExistsFragmentHashAsync(hash, alias, requestId)
        +InsertFragmentAsync(record, alias, requestId)
    }
    class IRespuestaHistoricalContextEventRepository {
        +InsertAsync(record, alias, requestId)
    }

    IRespuestaHistoricalDocumentProcessingPersistenceService <|.. RespuestaHistoricalDocumentProcessingPersistenceService
    RespuestaHistoricalDocumentProcessingPersistenceService --> RespuestaHistoricalDocumentProcessingResultMapper
    RespuestaHistoricalDocumentProcessingPersistenceService --> RespuestaHistoricalDocumentFragmentQualityGuard
    RespuestaHistoricalDocumentProcessingPersistenceService --> IRespuestaHistoricalDocumentIndexRepository
    RespuestaHistoricalDocumentProcessingPersistenceService --> IRespuestaHistoricalContextEventRepository
    RespuestaHistoricalDocumentProcessingPersistenceService --> RespuestaHistoricalDocumentProcessingPersistenceRequest
    RespuestaHistoricalDocumentProcessingPersistenceService --> RespuestaHistoricalDocumentProcessingPersistenceResult
```
