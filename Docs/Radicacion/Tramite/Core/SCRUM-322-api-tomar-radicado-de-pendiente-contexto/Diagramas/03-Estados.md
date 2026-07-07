# Estados

```mermaid
stateDiagram-v2
  [*] --> Pendiente: estado=1
  Pendiente --> Activo: POST /tomar exitoso
  Activo --> Pendiente: POST /enviar-pendiente
  Pendiente --> Bloqueado: usuario ya tiene otro activo
  Pendiente --> ErrorWorkflow: no se obtiene id_tarea_workflow
  Pendiente --> ErrorConcurrencia: update afecta 0 filas
  Bloqueado --> Pendiente
  ErrorWorkflow --> Pendiente
  ErrorConcurrencia --> Pendiente
  Activo: estado=0\nDestino documentos
```
