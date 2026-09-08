# Estados

```mermaid
stateDiagram-v2
  [*] --> queued
  queued --> processing
  retry_pending --> processing
  processing --> ready
  processing --> low_quality
  processing --> failed
  failed --> retry_pending: retry explicito
  low_quality --> retry_pending: retry explicito
  ready --> retry_pending: ForceRetryReady=true
  queued --> cancelled
  retry_pending --> cancelled
```

Transiciones prohibidas:

- `ready -> processing` automatico.
- `cancelled -> processing` automatico.
- `failed -> processing` sin pasar por `retry_pending`.

