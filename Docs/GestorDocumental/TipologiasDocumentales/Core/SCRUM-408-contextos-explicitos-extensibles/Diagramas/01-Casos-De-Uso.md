# Casos de uso

```mermaid
flowchart LR
  C[Consumidor] --> V1[GET V1]
  C --> V2[GET V2]
  V1 --> X[Coordinador]
  V2 --> X
  X --> R[Radicacion]
  X --> W[Workflow]
  X --> G[Gestion Respuesta]
  X --> O[Produccion / TRD / Migracion]
```
