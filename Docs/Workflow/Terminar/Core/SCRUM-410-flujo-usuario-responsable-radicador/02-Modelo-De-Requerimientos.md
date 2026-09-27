# Modelo de requerimientos

## Actores

| Actor | Descripcion |
|---|---|
| Cliente HTTP autenticado | Invoca `POST /api/workflow/tareas/{idTarea}/terminaciones`. |
| Backend Workflow | Resuelve tarea activa, conector, destino, usuario efectivo, reglas e idempotencia. |
| Persistencia WF/DA | Fuente confiable de tarea, flujo, conector y responsable. |

## Precondiciones

- El cliente envia solo `tokenVersion`, `idConector` e `Idempotency-Key`.
- La tarea activa esta seleccionada: `FECHA_SELECCION IS NOT NULL`, `FECHA_FIN IS NULL`, `ESTADO_TAREA = 0`.
- El estado puede tener `ID_FLUJO_TRABAJO > 0`.
- El usuario autenticado corresponde al usuario efectivo resuelto desde persistencia.

## Reglas de negocio

| Regla | Implementacion |
|---|---|
| Usuario efectivo | Si `FlowId > 0` y `FlowWorkflowUserId > 0`, ese valor autoriza la operacion. |
| Contradiccion | Si `WorkflowUserId > 0` y difiere de `FlowWorkflowUserId`, se rechaza con acceso denegado. |
| Destino virtual en flujo | `USUARIORESPONSABLE` y `USUARIORESPONSABLERADICADOR` pueden resolverse en flujo. |
| Actividad destino de flujo | En flujo se mantiene `connector.DestinationActivityId`; no se reemplaza por la actividad del grupo. |
| Flow activity destino | Se persiste `connector.DestinationFlowActivityId`. |
| Responsable destino | Se persiste como `WorkflowUserId` e `FlowWorkflowUserId` del sucesor. |

## Resultado esperado

La terminacion cierra exactamente el estado activo y crea un nuevo estado activo bajo la misma `Inicio_Tareas_Workflow_id_Tarea`, manteniendo contexto de flujo y responsable resuelto.

