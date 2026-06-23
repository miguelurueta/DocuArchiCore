# Clases

```mermaid
classDiagram
  class IRespuestaHistoricalBackfillService {
    +RunBatchAsync(RespuestaHistoricalBackfillOptions options)
  }

  class RespuestaHistoricalBackfillService
  class IRespuestaHistoricalBackfillSourceRepository {
    +GetEffectiveBatchAsync(options)
    +ResolveDocumentsAsync(source, defaultDbAlias, requestId)
  }

  class RespuestaHistoricalBackfillOptions
  class RespuestaHistoricalBackfillSourceRow
  class RespuestaHistoricalBackfillDocumentCandidate
  class RespuestaHistoricalBackfillBatchResult

  IRespuestaHistoricalBackfillService <|.. RespuestaHistoricalBackfillService
  RespuestaHistoricalBackfillService --> IRespuestaHistoricalBackfillSourceRepository
  RespuestaHistoricalBackfillService --> RespuestaHistoricalBackfillOptions
  RespuestaHistoricalBackfillService --> RespuestaHistoricalBackfillBatchResult
  IRespuestaHistoricalBackfillSourceRepository --> RespuestaHistoricalBackfillSourceRow
  IRespuestaHistoricalBackfillSourceRepository --> RespuestaHistoricalBackfillDocumentCandidate
```

