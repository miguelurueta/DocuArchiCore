# Casos de uso

```mermaid
flowchart LR
  O[Operador] --> R[publish -Resume]
  R --> G[GitHub]
  R --> S[orchestration-state.json]
  S --> Y[sync.md]
  O --> A[publish -Resume -AutoMerge]
  A --> G
```
