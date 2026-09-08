# Secuencia

```mermaid
sequenceDiagram
  participant C as Servicio interno
  participant S as IDocumentProcessingOcrTextReadService
  participant D as IDocumentProcessingRepository
  participant A as IOcrArtifactRepository
  participant R as IOcrTextChunkRepository
  participant F as FileSystem OCR

  C->>S: GetFullTextAsync(docprocJobId, alias)
  S->>D: GetJobAsync(docprocJobId, alias)
  D-->>S: processor_type OCR, processor_job_id
  S->>A: ListByJobAsync(ocrJobId, alias)
  A-->>S: plain_text relative_path
  S->>F: ReadAllText(root + relative_path)
  F-->>S: texto OCR
  S-->>C: DocumentProcessingOcrTextResult

  C->>S: GetChunksAsync(ocrJobId, page, pageSize, alias)
  S->>D: GetJobByProcessorAsync(OCR, ocrJobId, alias)
  S->>R: CountByOcrJobAsync(ocrJobId, alias)
  S->>R: ListPageByOcrJobAsync(ocrJobId, page, pageSize, alias)
  R-->>S: chunks ordenados
  S-->>C: DocumentProcessingOcrChunkPageResult
```

