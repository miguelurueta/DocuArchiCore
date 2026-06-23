# Clases

```mermaid
classDiagram
  class IRespuestaHistoricalDocumentExtractionService {
    +RunBatchAsync(options)
  }
  class RespuestaHistoricalDocumentExtractionOptions
  class RespuestaHistoricalDocumentExtractionBatchResult
  class IRespuestaHistoricalDocumentIndexRepository {
    +GetByStableSourceIdAsync()
    +UpdateExtractionAsync()
    +InsertFragmentAsync()
  }
  class IReemplazoPdfDocumentLocationRepository
  class IStorageRouteRepository
  class IStorageFolderLegacyPolicy
  class IStoragePathResolver

  IRespuestaHistoricalDocumentExtractionService --> RespuestaHistoricalDocumentExtractionOptions
  IRespuestaHistoricalDocumentExtractionService --> RespuestaHistoricalDocumentExtractionBatchResult
  IRespuestaHistoricalDocumentExtractionService --> IRespuestaHistoricalDocumentIndexRepository
  IRespuestaHistoricalDocumentExtractionService --> IReemplazoPdfDocumentLocationRepository
  IRespuestaHistoricalDocumentExtractionService --> IStorageRouteRepository
  IRespuestaHistoricalDocumentExtractionService --> IStorageFolderLegacyPolicy
  IRespuestaHistoricalDocumentExtractionService --> IStoragePathResolver
```

