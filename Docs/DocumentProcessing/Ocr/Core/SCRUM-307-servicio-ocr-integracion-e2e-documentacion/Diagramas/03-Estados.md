# Estados

```mermaid
stateDiagram-v2
  [*] --> queued
  queued --> processing
  processing --> ready
  processing --> low_quality
  processing --> failed
  failed --> retry_pending
  low_quality --> retry_pending
  retry_pending --> processing
  queued --> cancelled
  retry_pending --> cancelled
  queued --> unsupported
```
