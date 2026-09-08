# Casos De Uso

```mermaid
flowchart LR
  Backend[Servicio backend interno]
  Reader[IDocumentProcessingOcrTextReadService]
  Text[Leer texto canonico]
  Chunks[Leer chunks paginados]
  Rebuild[Reconstruir fallback]
  Storage[Storage OCR]
  Db[(ra_docproc_job / ra_ocr_artifact / ra_ocr_text_chunk)]

  Backend --> Reader
  Reader --> Text
  Reader --> Chunks
  Reader --> Rebuild
  Text --> Storage
  Text --> Db
  Chunks --> Db
  Rebuild --> Db
```

