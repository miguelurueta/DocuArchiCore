# Clases

```mermaid
classDiagram
  class IDocumentProcessingOcrTextReadService {
    +GetFullTextAsync(request)
    +GetChunksAsync(request)
    +ReconstructTextFromChunksAsync(request)
  }
  class DocumentProcessingOcrTextReadService
  class IDocumentProcessingRepository
  class IOcrArtifactRepository
  class IOcrTextChunkRepository {
    +CountByOcrJobAsync(ocrJobId, alias)
    +ListPageByOcrJobAsync(ocrJobId, page, pageSize, alias)
  }
  class DocumentProcessingOcrTextRequest
  class DocumentProcessingOcrTextResult
  class DocumentProcessingOcrChunkPageRequest
  class DocumentProcessingOcrChunkPageResult

  IDocumentProcessingOcrTextReadService <|.. DocumentProcessingOcrTextReadService
  DocumentProcessingOcrTextReadService --> IDocumentProcessingRepository
  DocumentProcessingOcrTextReadService --> IOcrArtifactRepository
  DocumentProcessingOcrTextReadService --> IOcrTextChunkRepository
  DocumentProcessingOcrTextReadService --> DocumentProcessingOcrTextRequest
  DocumentProcessingOcrTextReadService --> DocumentProcessingOcrTextResult
  DocumentProcessingOcrTextReadService --> DocumentProcessingOcrChunkPageRequest
  DocumentProcessingOcrTextReadService --> DocumentProcessingOcrChunkPageResult
```
