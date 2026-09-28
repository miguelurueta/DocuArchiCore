# Observabilidad

SCRUM-410 no agrega nuevos logs.

El flujo conserva la observabilidad existente de `CompleteWorkflowTaskService`:

- errores inesperados en service con `taskId` y `workflowUserId`;
- persistencia outbox con `requestId`, `taskId`, `successorTaskId`, `connectorId` e intents;
- codigos funcionales via catalogo de errores existente.

## Riesgo observado

El prompt solicitaba logs por fase (`ResolveEffectiveUser`, `ResolveFlowConnector`, `ResolveResponsibleDestination`, etc.). Esa granularidad aun no fue agregada en este corte y queda como mejora pendiente antes de cierre final si se exige observabilidad completa.

