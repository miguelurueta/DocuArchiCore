# Clases

```mermaid
classDiagram
  class IRespuestaHistoricalDocumentExtractionService {
    +RunBatchAsync(options)
  }
  class RespuestaHistoricalDocumentExtractionService
  class IRespuestaHistoricalOfficeTextExtractor {
    +ExtractAsync(request)
  }
  class RespuestaHistoricalOfficeTextExtractor
  class IRespuestaHistoricalLegacyDocConverter {
    +ConvertToDocxAsync(request)
  }
  class RespuestaHistoricalLibreOfficeDocConverter
  class RespuestaHistoricalOfficeExtractionOptions

  IRespuestaHistoricalDocumentExtractionService <|.. RespuestaHistoricalDocumentExtractionService
  IRespuestaHistoricalOfficeTextExtractor <|.. RespuestaHistoricalOfficeTextExtractor
  IRespuestaHistoricalLegacyDocConverter <|.. RespuestaHistoricalLibreOfficeDocConverter
  RespuestaHistoricalDocumentExtractionService --> IRespuestaHistoricalOfficeTextExtractor
  RespuestaHistoricalOfficeTextExtractor --> IRespuestaHistoricalLegacyDocConverter
  RespuestaHistoricalOfficeTextExtractor --> RespuestaHistoricalOfficeExtractionOptions
```
