# Secuencia

```text
POST /document-processing/jobs
  DocumentProcessingController
    IDocumentProcessingService
      IDocumentProcessingSourceResolver
      DocumentProcessingRepository.CreateJob
      OfficeDocumentProcessorAdapter
        OfficeJobQueueService
      DocumentProcessingRepository.AttachProcessor
```
