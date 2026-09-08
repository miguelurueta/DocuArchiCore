# Secuencia

```mermaid
sequenceDiagram
    participant DP as IDocumentProcessingService
    participant QA as OfficeDocumentProcessorAdapter
    participant Q as IOfficeJobQueueService
    participant H as OfficeWorkerHostedService
    participant C as IDocumentProcessingOfficeWorkerCoordinator
    participant W as IOfficeJobWorker
    participant R as IDocumentProcessingRepository

    DP->>QA: ProcessAsync(docprocJobId, archivo Office)
    QA->>Q: QueueAsync(...)
    Q-->>QA: OfficeJobId queued
    H->>C: ExecuteNextAsync(alias, usuario)
    C->>W: ExecuteNextAsync(...)
    W-->>C: ready/failed
    C->>R: CompleteJobAsync o FailJobAsync
```
