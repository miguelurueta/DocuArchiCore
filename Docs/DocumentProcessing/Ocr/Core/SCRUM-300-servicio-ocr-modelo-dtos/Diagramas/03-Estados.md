# Estados

```mermaid
stateDiagram-v2
  [*] --> resolved_db
  [*] --> resolved_fallback
  resolved_db --> prepared
  resolved_fallback --> prepared
  prepared --> queued: prompt posterior
  prepared --> cancelled: desactivacion operativa futura
```
