# Observabilidad

Los eventos deben registrar sólo metadatos seguros:

- `stage`: `BeforeValidate`, `OutboxPersist`, `OutboxClaim`, `Dispatch`, `Retry`, `DeadLetter`, `Compensate`.
- `requestId` / correlación.
- identificadores no sensibles: tarea, transición, conector, usuario lógico.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No registrar tokens, passwords, connection strings, SQL sensible, stack traces hacia cliente, contenido documental ni payloads completos.

## Puntos instrumentados

- `WorkflowEventCatalog`: resolución de catálogo y conteo de eventos por fase/capacidad.
- `WorkflowBeforeTransitionPipeline`: handler previo ausente, veto y transición permitida.
- `CompleteWorkflowTaskService`: persistencia de intents posterior en `OutboxPersist`.
- `WorkflowOutboxDispatcher`: sin trabajo, claim, dispatch exitoso, retry y dead-letter.
