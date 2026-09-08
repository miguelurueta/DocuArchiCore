```mermaid
stateDiagram-v2
  [*] --> Activo
  Activo: estado = 0
  Pendiente: estado = 1
  Rechazado: error funcional sin update

  Activo --> Pendiente: POST enviar-pendiente
  Pendiente --> Rechazado: llamada repetida
  Activo --> Rechazado: usuario/plantilla no autorizada
  Rechazado --> [*]
  Pendiente --> [*]
```
