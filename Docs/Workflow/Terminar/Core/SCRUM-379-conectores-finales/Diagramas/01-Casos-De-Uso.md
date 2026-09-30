# Casos de uso

```mermaid
flowchart LR
  U[Usuario Workflow] --> T[Terminar tarea]
  T --> R[Resolver conector y final única]
  R --> N[Transición Normal]
  R --> F[Finalizar sobre la misma tarea]
  F --> P[Replay idempotente]
```

