# Secuencia

```mermaid
sequenceDiagram
  participant C as Cliente
  participant API as DocumentProcessingController
  participant S as IDocumentProcessingService
  participant R as IDocumentProcessingRepository
  participant OCR as IOcrDocumentProcessorAdapter
  participant Q as IOcrJobQueueService
  C->>API: POST /api/document-processing/jobs
  API->>S: CreateJobAsync
  S->>R: Create ra_docproc_job
  S->>OCR: ProcessAsync
  OCR->>Q: CreateQueuedJobAsync
  Q-->>OCR: ocrJobId
  S->>R: AttachProcessorAsync
  API-->>C: 202 jobId/statusUrl
```
