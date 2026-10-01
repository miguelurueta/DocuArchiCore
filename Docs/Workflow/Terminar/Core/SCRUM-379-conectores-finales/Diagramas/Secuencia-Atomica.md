# Secuencia atómica Final

```mermaid
sequenceDiagram
    participant C as Cliente
    participant A as API
    participant S as Servicio
    participant DB as Workflow DB
    C->>A: POST tarea + token + conector + Idempotency-Key
    A->>S: comando sin tipo terminal
    S->>DB: resolver tarea, conector y final única
    S->>DB: abrir UoW y reservar intención Final
    S->>DB: lock/CAS y cerrar estado activo
    S->>DB: insertar estado final con el mismo id_Tarea
    S->>DB: DA aplicable, auditoría, outbox, resultado canónico
    S->>DB: commit
    S-->>A: Final + CreatedStateId + SuccessorTaskId null
    A-->>C: 200 completed/replayed
```

Ante una falla dentro de la UoW se ejecuta rollback y no debe persistir ninguna mutación parcial.

