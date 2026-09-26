# Cambios técnicos

## Modelos

- `WorkflowEventCatalogEntry`: evento, versión, fase, estado de aprobación, owner, `handlerKey`, capacidades, feature flag y metadatos de plugin.
- `WorkflowEventContext`: identificadores mínimos de transición, tarea, conector, usuario lógico, idempotencia y requestId.
- `WorkflowOutboxIntent` / `WorkflowOutboxMessage`: intención inmutable, payload mínimo, estado, lease, intentos y resultado sanitizado.

## Servicios

- `IWorkflowEventCatalog`: filtra y rechaza configuración inválida.
- `IWorkflowBeforeTransitionPipeline`: ejecuta validaciones previas permitidas.
- `IWorkflowOutboxIntentFactory`: genera payload mínimo para eventos posteriores.
- `IWorkflowOutboxDispatcher`: reclama, ejecuta y marca éxito, retry o dead-letter.

## Persistencia

El flujo transaccional existente inserta los intents en `IWorkflowOutboxRepository.PersistAsync(...)` usando el `WorkflowTransitionScope` activo, antes de completar idempotencia y antes del commit.

La transición normal de Workflow conserva la identidad legacy de la tarea: no crea una nueva fila en `inicio_tareas_workflow`. El cierre actualiza el estado activo en `estados_tarea_workflow` con `FECHA_FIN`, `Duracion_Seleccion_Fin` y `TOTAL_DURACION_ACTIVIDAD`; luego inserta el estado sucesor en `estados_tarea_workflow` con el mismo `Inicio_Tareas_Workflow_id_Tarea`, copiando ruta, prioridad y contexto de flujo resuelto.

Las operaciones de lease, compare-and-swap y deduplicación requieren consultas Dapper especializadas porque no son CRUD simple: combinan estado, expiración de lease, selección atómica, actualización condicional e índice único lógico. Esas consultas deben permanecer parametrizadas y encapsuladas en repositorios.

La clase `DapperWorkflowOutboxRepository` implementa:

- `INSERT IGNORE` en MySQL o `IF NOT EXISTS` en SQL Server para no duplicar por evento, versión, transición e idempotency key;
- selección parametrizada de candidatos `Pending`/`RetryScheduled`;
- actualización compare-and-swap a `Leased`;
- actualización compare-and-swap desde `Leased` hacia `Succeeded`, `RetryScheduled` o `DeadLetter`.

Por compatibilidad de despliegue, la composición actual mantiene `DisabledWorkflowOutboxRepository` como default seguro hasta que exista migración física aprobada para `workflow_event_outbox`.

## Matriz legacy → política nueva

| Legacy | Política nueva |
|---|---|
| `PRETERMINARACTIVIDAD` | Migrar a `IBeforeTransitionHandler` tipado o regla declarativa. Si requiere efectos externos, se bloquea. |
| `TERMINARACTIVIDAD` | Migrar a `IAfterTransitionHandler` vía outbox. No revierte WF/DA si falla. |
| `FINALIZAR` | Bloqueado hasta política de finalización; no se habilita en SCRUM-378. |
| `VBCodeProvider` / `CodeDom` | Retirado. No se porta. |
| `Session`, `HttpContext.Current`, connection strings en script | Prohibido. El handler recibe sólo contexto mínimo. |
