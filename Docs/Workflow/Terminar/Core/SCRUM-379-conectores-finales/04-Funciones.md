# Funciones y responsabilidades

| Componente | Responsabilidad |
|---|---|
| `WorkflowActivityMetadataRepository.ResolveFinalByRouteAsync` | Resolver final única, ausente o ambigua por ruta. |
| `WorkflowTerminationPreparationResolver.ResolveAsync` | Autorizar la tarea, resolver el conector y clasificar Normal/Final. |
| `WorkflowSuccessorTaskRepository.CreateStateAsync` | Crear un estado bajo la misma tarea; el adaptador Normal se conserva. |
| `CompleteWorkflowTaskService.CompleteAsync` | Coordinar idempotencia, CAS, estado, DA, auditoría, outbox y commit/rollback. |
| `WorkflowOutboxIntentFactory.CreatePosteriorIntents` | Crear intents `AfterFinalization` con `CreatedStateId`. |
| `WorkflowTaskTerminationsController.CompleteAsync` | Mantener la ruta y request existentes y exponer respuesta aditiva. |

El cliente solo aporta `tokenVersion`, `idConector` e `Idempotency-Key`. Todos los datos terminales son resueltos en servidor.

## Detalle de funciones relevantes

### `ResolveFinalByRouteAsync`

- Firma: `Task<WorkflowFinalActivityResolution> ResolveFinalByRouteAsync(int routeId, string workflowAlias, CancellationToken)`.
- Parametros: ruta y alias confiables; cancelación cooperativa.
- Retorno: `Found`, `Missing` o `Ambiguous`, con metadata solo cuando existe una coincidencia.
- Errores: argumentos inválidos o consulta persistente fallida; nunca selecciona arbitrariamente.
- Dependencias: `IDapperCrudEngine` y dialecto Workflow.
- Observabilidad: el servicio transforma ausencia/ambigüedad en códigos sanitizados.
- Pruebas: única, ausente, ambigua y fuera de ruta.

### `CompleteAsync`

- Firma: `Task<CompleteWorkflowTaskServiceResult> CompleteAsync(CompleteWorkflowTaskCommand, CancellationToken)`.
- Parametros: comando construido por servidor con identidad, token, conector e intención idempotente.
- Retorno: completed, replayed o fallo funcional tipado.
- Errores: conflicto, acceso, configuración, reglas, topología o fallo inesperado sanitizado.
- Dependencias: preparación, UoW, repositorios de tarea/estado/DA/auditoría/idempotencia/eventos.
- Observabilidad: etapa, requestId, tarea, usuario y código funcional sin excepción cruda.
- Pruebas: happy path Normal/Final, replay, conflicto, veto y matriz de rollback por etapa.
