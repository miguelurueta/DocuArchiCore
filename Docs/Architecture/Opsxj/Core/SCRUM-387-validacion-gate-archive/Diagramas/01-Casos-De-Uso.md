# Casos de uso

```mermaid
flowchart LR
  M[Mantenedor] --> P[PR]
  P --> D[detect-plan]
  D --> G[validation-gate]
  G -->|éxito| F[Fusión]
  G -->|bloqueo| M
```
