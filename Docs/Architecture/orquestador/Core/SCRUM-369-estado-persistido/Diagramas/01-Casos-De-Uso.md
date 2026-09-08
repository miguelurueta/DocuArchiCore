# Casos de uso

```mermaid
flowchart LR
  O[Operador] --> N[opsxj:orchestrate:new]
  N --> P[Lee PR Plan]
  P --> S[orchestration-state.json]
  S --> Y[sync.md compatible]
  S --> R[PR coordinador]
```
