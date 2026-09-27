# Documento tecnico frontend

SCRUM-410 no requiere cambio frontend.

## Regla para UI

La UI debe seguir enviando unicamente:

- `idTarea` por ruta.
- `tokenVersion` en body.
- `idConector` en body.
- `Idempotency-Key` en header.

## Lo que resuelve backend

| Dato | Fuente backend |
|---|---|
| Usuario efectivo | `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO` o `Id_Usuario`. |
| Responsable | Relaciones DA/WF existentes. |
| Actividad destino | Conector de flujo seleccionado. |
| Flow activity destino | `IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO`. |
| Usuario sucesor | Responsable resuelto por backend. |

## Manejo UI

- `200 completed`: mostrar terminacion exitosa y refrescar bandeja.
- `200 replayed`: tratar como exito idempotente.
- `403 WORKFLOW_TASK_ACCESS_DENIED`: informar que la tarea ya no pertenece al usuario.
- `409 WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`: informar que no se pudo resolver responsable destino y pedir soporte funcional.
- `409 WORKFLOW_TASK_CONCURRENCY_CONFLICT`: refrescar estado de tarea.

