# Estados

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido
    RequestRecibido --> Rechazado: body/claim invalido
    RequestRecibido --> Autorizado: claims y permiso OK
    Autorizado --> Validado: origen/destino existen
    Validado --> PendienteConfirmacion: confirmar=false
    Validado --> Transaccion: confirmar=true
    Transaccion --> Aplicado: commit
    Transaccion --> DuplicadoEvitado: agrega duplicado
    Transaccion --> ErrorTecnico: rollback
    Rechazado --> [*]
    PendienteConfirmacion --> [*]
    Aplicado --> [*]
    DuplicadoEvitado --> [*]
    ErrorTecnico --> [*]
```

