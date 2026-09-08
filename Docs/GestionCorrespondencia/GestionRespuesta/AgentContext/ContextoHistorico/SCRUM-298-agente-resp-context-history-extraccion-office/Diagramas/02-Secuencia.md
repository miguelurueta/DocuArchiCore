# Secuencia

```mermaid
sequenceDiagram
  participant API as Controller extraer-documentos
  participant Admin as DocumentExtractionAdminService
  participant Extractor as DocumentExtractionService
  participant Office as OfficeTextExtractor
  participant Converter as LibreOfficeDocConverter
  participant DB as ra_context_history_*

  API->>Admin: RunAsync(request, context)
  Admin->>Extractor: RunBatchAsync(options)
  Extractor->>DB: GetByStableSourceId
  Extractor->>Office: ExtractAsync(file, extension)
  alt DOC legacy
    Office->>Converter: ConvertToDocxAsync
    Converter-->>Office: converted.docx o error
  end
  Office-->>Extractor: text/error
  Extractor->>DB: UpdateExtractionAsync
  Extractor->>DB: InsertFragmentAsync si ready
  Extractor->>DB: Insert event
  Extractor-->>Admin: batch result
  Admin-->>API: AppResponses
```
