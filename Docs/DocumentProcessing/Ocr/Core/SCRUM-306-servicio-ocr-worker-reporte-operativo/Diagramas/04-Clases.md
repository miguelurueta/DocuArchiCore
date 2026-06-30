# Clases

```mermaid
classDiagram
  class IOcrJobQueueService {
    +CreateQueuedJobAsync(request)
    +GetPendingAsync(alias, maxBatchSize)
    +RetryAsync(request)
    +CancelAsync(request)
  }

  class IOcrJobWorker {
    +ExecuteNextAsync(alias, usuario)
  }

  class IOcrJobProcessor {
    +ProcessAsync(request)
  }

  class IOcrOperationalReportService {
    +GetReportAsync(request)
  }

  class IOcrJobRepository {
    +CreateQueuedJobAsync(job)
    +ListPendingAsync(alias, maxBatchSize)
    +TryStartAsync(job)
    +CompleteAsync(job)
    +FailAsync(job)
    +ScheduleRetryAsync(id, reason, force)
    +CancelAsync(id, reason)
    +QueryOperationalAsync(filters)
  }

  IOcrJobQueueService --> IOcrJobRepository
  IOcrJobWorker --> IOcrJobRepository
  IOcrJobWorker --> IOcrJobProcessor
  IOcrOperationalReportService --> IOcrJobRepository
```

