# Secuencia

```mermaid
sequenceDiagram
  participant UI
  participant API
  participant DB
  UI->>API: POST tarea/token/conector/clave
  API->>DB: resolver final y abrir UoW
  API->>DB: cerrar estado + insertar final + auditar
  API->>DB: completar idempotencia + commit
  API-->>UI: Final, idEstadoCreado, sucesora null
```

