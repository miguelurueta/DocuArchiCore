# Estados

```mermaid
stateDiagram-v2
    [*] --> Locked
    Locked --> Success: delete + update NUMERO_IMAGENES + log OK
    Locked --> ConcurrencyConflict: rowsAffected != 1 en mutacion real
    Locked --> InconsistentStateReal: snapshot/context invalido o folios reales invalidos
    Locked --> Success: NUMPAG_CARP insuficiente con warning
    Success --> [*]
    ConcurrencyConflict --> [*]
    InconsistentStateReal --> [*]
```

