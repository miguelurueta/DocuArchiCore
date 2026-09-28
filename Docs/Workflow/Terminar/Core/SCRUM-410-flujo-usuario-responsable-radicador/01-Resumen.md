# SCRUM-410 - Flujo con usuario responsable/radicador

## Objetivo

Habilitar la terminacion normal de una tarea de Workflow cuando la tarea pertenece a un flujo (`ID_FLUJO_TRABAJO > 0`) y el conector destino usa politica virtual `USUARIORESPONSABLE` o `USUARIORESPONSABLERADICADOR`.

## Cambio implementado

El cambio se concentra en `MiApp.Services`:

- `WorkflowTerminationPreparationResolver.ResolveAsync(...)` ahora calcula usuario efectivo de flujo usando `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO`.
- `CompleteWorkflowTaskService.CompleteAsync(...)` revalida el mismo usuario efectivo sobre la fila bloqueada dentro de la transaccion.
- Los destinos virtuales ya no son rechazados por el solo hecho de tener `FlowId > 0`.
- Para flujo, el sucesor conserva el destino del conector de flujo: `ID_ACTIVIDAD_DESTINO` y `IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO`.

## Repos impactados

| Repo | Alcance |
|---|---|
| `MiApp.Services` | Logica funcional de preparacion y revalidacion transaccional. |
| `DocuArchiCore` | Tests focales, OpenSpec y documentacion tecnica. |

## Fuera de alcance

- Balanceo.
- Reasignacion administrativa.
- Cambios de DTO, controller, repository, DI o tablas.
- Nuevos eventos configurables.
- E2E mutante real hasta tener fixture disponible y seguro.

