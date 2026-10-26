# Estados de consulta

```mermaid
stateDiagram-v2
  [*] --> Solicitada
  Solicitada --> Rechazada: sin autoridad o contexto inválido
  Solicitada --> FalloLectura: error técnico
  Solicitada --> FormularioConBloqueos: consulta correcta
  FormularioConBloqueos --> Solicitada: recarga
  Rechazada --> [*]
  FalloLectura --> Solicitada: reintento de GET
  note right of FormularioConBloqueos
    Confirmación deshabilitada.
    No crea operación durable.
  end note
```
