# Responsabilidades implementadas

```mermaid
classDiagram
  class OcrWorkerHostedService
  class IStorageProcessingAdmissionService
  class IStorageProcessingDispatcher
  class IStorageProcessingDispatchRepository
  class IDocumentProcessingService
  class IStorageProcessingJobFactory
  class IStorageProcessingResultService
  class IStorageProcessingBackfillService
  class IStorageProcessingBackfillRepository
  OcrWorkerHostedService --> IStorageProcessingAdmissionService
  OcrWorkerHostedService --> IStorageProcessingDispatcher
  OcrWorkerHostedService --> IStorageProcessingBackfillService
  IStorageProcessingDispatcher --> IStorageProcessingDispatchRepository
  IStorageProcessingDispatcher --> IDocumentProcessingService
  IDocumentProcessingService --> IStorageProcessingJobFactory
  IStorageProcessingJobFactory --> IStorageProcessingDispatchRepository
  IStorageProcessingDispatcher --> IStorageProcessingResultService
  IStorageProcessingBackfillService --> IStorageProcessingBackfillRepository
```
