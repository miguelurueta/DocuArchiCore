# Estados

```mermaid
stateDiagram-v2
  [*] --> Activa
  Activa --> Inactiva
  Inactiva --> Activa
  Activa: concede solo con todas las relaciones activas
  Inactiva: no concede
```
