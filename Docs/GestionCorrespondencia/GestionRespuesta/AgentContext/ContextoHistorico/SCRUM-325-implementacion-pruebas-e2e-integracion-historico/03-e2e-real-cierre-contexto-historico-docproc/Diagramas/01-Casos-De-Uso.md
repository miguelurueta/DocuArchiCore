# Casos de uso

```mermaid
flowchart LR
    Operador[Operador autorizado] --> API[API indexacion Contexto Historico]
    API --> Servicio[RespuestaHistoricalDocumentExtractionService]
    Servicio --> Adapter[IRespuestaHistoricalDocumentProcessingAdapter]
    Adapter --> Docproc[IDocumentProcessingService]
    Docproc --> Persistencia[(ra_docproc_*)]
    Servicio --> Contexto[(ra_context_history_*)]
    Docproc --> OCR[(ra_ocr_*)]
    Docproc --> Office[(ra_office_*)]
```
