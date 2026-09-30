# Estados

```mermaid
stateDiagram-v2
  [*] --> Activo
  Activo --> Cerrado: CAS
  Cerrado --> Final: mismo id_Tarea / estado nuevo
  Final --> Final: replay sin escritura
```

