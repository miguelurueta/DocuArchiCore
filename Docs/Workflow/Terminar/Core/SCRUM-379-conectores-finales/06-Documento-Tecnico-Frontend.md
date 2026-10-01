# Consumo frontend

SCRUM-379 no introduce una pantalla. El cliente conserva Bearer JWT, envía `Idempotency-Key` estable en reintentos de la misma acción y no envía `tipo`, actividad final, usuario, grupo, alias, operación ni reapertura.

| Situación | Tratamiento |
|---|---|
| Envío manual | body con `tokenVersion` e `idConector`; bloquear doble envío |
| Final completado | retirar tarea; usar `idEstadoCreado`; esperar `idTareaSucesora=null` |
| Normal completado | `idTareaSucesora` e `idEstadoCreado` apuntan al estado creado |
| Replay | tratar HTTP 200 y `meta.status=replayed` como éxito |
| Error | mostrar `UserMessage`, conservar `requestId`, decidir reintento por `Code` |

Aunque el DTO incluye los campos de selección gestionada, el backend concreto revisado no la ejecuta. Un cliente no debe asumirla disponible sin una implementación posterior verificable.

