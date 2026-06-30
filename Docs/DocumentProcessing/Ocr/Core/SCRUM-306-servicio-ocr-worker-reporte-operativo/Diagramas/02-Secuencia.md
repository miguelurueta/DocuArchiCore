# Secuencia

```mermaid
sequenceDiagram
  participant DP as Document Processing
  participant Queue as IOcrJobQueueService
  participant Repo as IOcrJobRepository
  participant Worker as IOcrJobWorker
  participant Processor as IOcrJobProcessor

  DP->>Queue: CreateQueuedJobAsync(request)
  Queue->>Repo: CreateQueuedJobAsync(OcrJob)
  Worker->>Repo: ListPendingAsync(alias, 1)
  Worker->>Repo: TryStartAsync(job)
  Worker->>Processor: ProcessAsync(request)
  alt ready o low_quality
    Worker->>Repo: CompleteAsync(job)
  else failed
    Worker->>Repo: FailAsync(job)
  end
```

