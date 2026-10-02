# Estados de transición y notificación

```mermaid
stateDiagram-v2
  [*] --> Validando
  Validando --> Rechazada: precondición regla o topología inválida
  Validando --> Transaccion: preparación válida
  Transaccion --> Rechazada: rollback antes del commit
  Transaccion --> Confirmada: commit exitoso
  Confirmada --> NoSolicitada: correo deshabilitado
  Confirmada --> EvaluandoRollout: correo habilitado funcionalmente
  EvaluandoRollout --> NoSolicitada: rollout apagado sin I/O
  EvaluandoRollout --> Pendiente: rollout habilitado
  Pendiente --> Aceptada: outbox aceptado
  Pendiente --> Alarma: rechazo parcial excepción o publicación incierta
  Pendiente --> Aceptada: replay idempotente recupera identidad
  NoSolicitada --> [*]
  Aceptada --> [*]
  Alarma --> [*]
  Rechazada --> [*]
```

`Confirmada` no vuelve a `Rechazada` por un problema de correo. `NoSolicitada` por rollout apagado no representa un fallo. En operación final, el resultado confirmado tiene `SuccessorTaskId = null` y `CreatedStateId > 0`.
