# Clases

```mermaid
classDiagram
    class RespuestaHistoricalDocumentExtractionService
    class IRespuestaHistoricalDocumentProcessingAdapter
    class IDocumentProcessingService
    class RespuestaHistoricalDocumentProcessingRequestFactory
    class RespuestaHistoricalDocumentProcessingResultMapper
    class ra_docproc_job
    class ra_context_history_document_index
    class ra_context_history_document_fragment

    RespuestaHistoricalDocumentExtractionService --> IRespuestaHistoricalDocumentProcessingAdapter
    IRespuestaHistoricalDocumentProcessingAdapter --> IDocumentProcessingService
    IRespuestaHistoricalDocumentProcessingAdapter --> RespuestaHistoricalDocumentProcessingRequestFactory
    IRespuestaHistoricalDocumentProcessingAdapter --> RespuestaHistoricalDocumentProcessingResultMapper
    IDocumentProcessingService --> ra_docproc_job
    RespuestaHistoricalDocumentExtractionService --> ra_context_history_document_index
    RespuestaHistoricalDocumentExtractionService --> ra_context_history_document_fragment
```
