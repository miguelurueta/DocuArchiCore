# Clases

```mermaid
classDiagram
  class IDocumentProcessingService
  class DocumentProcessingService
  class IDocumentProcessingRepository
  class DocumentProcessingRepository
  class IOcrDocumentProcessorAdapter
  class OcrDocumentProcessorAdapter
  class IOcrJobQueueService
  class DocumentProcessingController
  IDocumentProcessingService <|.. DocumentProcessingService
  IDocumentProcessingRepository <|.. DocumentProcessingRepository
  IOcrDocumentProcessorAdapter <|.. OcrDocumentProcessorAdapter
  DocumentProcessingController --> IDocumentProcessingService
  DocumentProcessingService --> IDocumentProcessingRepository
  DocumentProcessingService --> IOcrDocumentProcessorAdapter
  OcrDocumentProcessorAdapter --> IOcrJobQueueService
```
