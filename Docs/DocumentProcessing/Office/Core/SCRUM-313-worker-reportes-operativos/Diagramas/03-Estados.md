# Estados

```mermaid
stateDiagram-v2
    [*] --> queued
    queued --> processing
    retry_pending --> processing
    processing --> ready
    processing --> failed
    processing --> low_quality
    processing --> converter_unavailable
    processing --> conversion_failed
    queued --> cancelled
    retry_pending --> cancelled
    failed --> retry_pending: retry explicito
    ready --> retry_pending: retry explicito forzado
```
