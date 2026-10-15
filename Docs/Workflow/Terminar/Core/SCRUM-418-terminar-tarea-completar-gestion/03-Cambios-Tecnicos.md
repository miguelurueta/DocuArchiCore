# Cambios técnicos y persistencia

## Arquitectura implementada

El controller sólo vincula HTTP y claims. La capa Services clasifica la política, resuelve el destino y compone un plan confiable. Repository ejecuta lecturas con cardinalidad máxima dos y concentra todas las mutaciones en una única `WorkflowTransitionScope`. Models y DTOs separan los datos internos de los datos aceptados desde el cliente.

La ruta gestionada sigue `Cliente → Controller → Service de política → Gateway → Resolver gestionado → Repository` para el preview y `Cliente → Controller → PreparationResolver → CompleteWorkflowTaskService → Repository/UoW → respuesta` para la confirmación.

## Fuente autoritativa del destino

`WorkflowManagedDestinationRepository.ResolveResponseAsync` obtiene por radicado un máximo de dos respuestas; el resolver exige cardinalidad uno y valida que los vínculos de tarea/ruta, cuando existen, coincidan. `WorkflowManagedDestinationResolver` toma `WorkflowManagedResponseRow.InternalResponsibleId`, originado en `ra_respuesta_radicado.ID_REMIT_DEST_INT`, y lo resuelve a Workflow mediante `remit_dest_interno.Relacion_Workflow`, `usuario_workflow`, grupo y actividad compatibles con la ruta. Las columnas físicas históricamente cruzadas de la plantilla de Radicación no se usan para decidir el destino.

## Mutaciones de UC-02

| Orden | Tabla | Operación | Componente | Condición |
|---:|---|---|---|---|
| 1 | `workflow_terminaciones_idempotencia` | `INSERT` reservado o lectura bloqueada | `DapperCrudWorkflowIdempotencyStore.TryReserveAsync` / `WorkflowIdempotencyRepository` | Clave e intención nuevas |
| 2 | `estados_tarea_workflow` | `UPDATE` | `DapperCrudWorkflowTaskTransitionStore.CloseAsync` | Estado activo, token y tarea coinciden; normaliza `ESTADO_ACTIVIDA_MODULO_RAD=0` |
| 3 | `estados_tarea_workflow` | `INSERT` | `DapperCrudWorkflowSuccessorTaskStore.InsertActiveStateAsync` | Plan destino válido y exactamente un usuario/grupo |
| 4 | `ra_rad_estados_modulo_radicacion` | `UPDATE` | `DapperCrudWorkflowRadicacionTransitionStore.UpdateAsync` | Fila única ligada a tarea, estado esperado `0`; cambia a `2` |
| 5 | `ra_respuesta_radicado` | `UPDATE` condicional | mismo store | Sólo si `BindLegacyResponse`; completa ruta/tarea técnica ausente, sin cambiar respuesta funcional |
| 6 | `wf_log_workflow` | `INSERT` | `DapperCrudWorkflowTerminationAuditStore.InsertAsync` | Auditoría `ManagedDestination`, conector nulo |
| 7 | `workflow_terminaciones_idempotencia` | `UPDATE` completado | `DapperCrudWorkflowIdempotencyStore.CompleteAsync` | Reserva propia; persiste resultado canónico |

No hay `DELETE`. Para `ManagedDestination`, `connector` es nulo y el bloque que crea `workflow_event_outbox` no se ejecuta. Cualquier cardinalidad o fila afectada distinta de la esperada provoca rollback.

## Alta inicial relacionada

El flujo existente de Radicación crea `INICIO_TAREAS_WORKFLOW`, la tabla dinámica `DAT_ADIC_TAR{NombreRuta}`, `ESTADOS_TAREA_WORKFLOW` y actualiza `ra_rad_estados_modulo_radicacion`/`ra_respuesta_radicado`. SCRUM-418 corrigió el adaptador físico de la plantilla, conservando el DTO semántico público. Esta documentación no presenta ese alta como parte de la transacción de terminación.

## Inyección y seguridad

Las interfaces se registran con lifetime scoped. El token usa ASP.NET Data Protection, propósito versionado y TTL configurado; `SharedKeyRingConfirmed` es un gate. Los alias proceden de claims y los identificadores dinámicos de catálogos persistidos pasan por allowlist. No se registran token, fingerprint completo, SQL ni cadenas de conexión.
