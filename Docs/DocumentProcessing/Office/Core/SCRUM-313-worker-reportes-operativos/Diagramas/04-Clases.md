# Clases

```mermaid
classDiagram
    class OfficeWorkerHostedService
    class IDocumentProcessingOfficeWorkerCoordinator
    class IOfficeJobWorker
    class IOfficeJobQueueService
    class IOfficeOperationalReportService
    class IOfficeJobRepository

    OfficeWorkerHostedService --> IDocumentProcessingOfficeWorkerCoordinator
    IDocumentProcessingOfficeWorkerCoordinator --> IOfficeJobWorker
    IDocumentProcessingOfficeWorkerCoordinator --> IOfficeJobRepository
    IOfficeJobQueueService --> IOfficeJobRepository
    IOfficeOperationalReportService --> IOfficeJobRepository
```
