# Casos De Uso

```mermaid
flowchart LR
  A[Frontend/Modulo] --> B[Document Processing API]
  B --> C[IDocumentProcessingService]
  C --> D{Tipo archivo}
  D -->|PDF/Imagen| E[OCR Interno]
  D -->|Office| F[No OCR]
  E --> G[ra_ocr_job]
  C --> H[ra_docproc_job]
```
