# Funciones y responsabilidades verificadas

| Método exacto | Parámetros | Retorno | Responsabilidad y condiciones |
|---|---|---|---|
| `WorkflowTaskTerminationsController.CompleteAsync` | `long idTarea`, `CompleteWorkflowTaskRequestDto request`, `string? idempotencyKey`, `CancellationToken` | `Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>>` | Validar HTTP/claim, hash, mapping, ejecución y respuesta sanitizada. |
| `WorkflowTerminationPreparationResolver.ResolveAsync` | `CompleteWorkflowTaskCommand`, `CancellationToken` | `Task<TrustedWorkflowTerminationPreparation>` | Resolver datos confiables; rechaza selección gestionada; exige final única y clasifica operación. |
| `IWorkflowActivityMetadataRepository.ResolveFinalByRouteAsync` | `int routeId`, `string workflowAlias`, `CancellationToken` | `Task<WorkflowFinalActivityResolution>` | Retornar `Found`, `Missing` o `Ambiguous`; nunca escoge arbitrariamente. |
| `CompleteWorkflowTaskService.CompleteAsync` | `CompleteWorkflowTaskCommand`, `CancellationToken` | `Task<CompleteWorkflowTaskServiceResult>` | Orquestar preparación, replay, reglas/eventos, topología y UoW. |
| `IWorkflowTaskTransitionRepository.LockActiveAsync` | `long taskId`, `long expectedTokenVersion`, `WorkflowTransitionScope`, `CancellationToken` | `Task<WorkflowTaskLockResult>` | Bloquear y comprobar exactamente un estado activo y el token. |
| `IWorkflowTaskTransitionRepository.CloseAsync` | `WorkflowTaskLockResult`, `WorkflowTransitionScope`, `CancellationToken` | `Task<WorkflowTaskCloseResolution>` | Cerrar por actualización condicional/CAS. |
| `IWorkflowStateRepository.CreateStateAsync` | `long workflowTaskId`, `TrustedWorkflowStateInstruction`, `WorkflowTransitionScope`, `CancellationToken` | `Task<long>` | Crear estado Normal/Final bajo la tarea existente. |
| `IWorkflowSuccessorTaskRepository.CreateAsync` | `long workflowTaskId`, `TrustedWorkflowSuccessorInstruction`, `WorkflowTransitionScope`, `CancellationToken` | `Task<long>` | Adaptador compatible para el camino Normal. |
| `IWorkflowIdempotencyRepository.ReserveAsync` | `WorkflowIdempotencyKey`, `WorkflowPayloadHash`, `WorkflowTransitionScope`, `CancellationToken` | `Task<WorkflowIdempotencyReservation>` | Reservar o detectar replay/conflicto. |
| `IWorkflowTerminationAuditRepository.CreateAsync` | `TrustedWorkflowTerminationAudit`, `WorkflowTransitionScope`, `CancellationToken` | `Task<long>` | Persistir auditoría de terminación. |
| `WorkflowOutboxIntentFactory.CreatePosteriorIntents` | `WorkflowEventContext`, `IReadOnlyList<WorkflowEventCatalogEntry>`, `DateTimeOffset` | `IReadOnlyList<WorkflowOutboxIntent>` | Crear intents posteriores para la fase correspondiente. |
| `CompleteWorkflowTaskResult.Final` | `long closedTaskId`, `long finalStateId`, `bool radicacionUpdated`, `WorkflowTransitionConsistencyMode`, `long? auditLogId` | `CompleteWorkflowTaskResult` | Construir resultado Final con sucesora nula y estado creado. |

El detalle completo de interfaces/implementaciones está en `06-Inventario-Tecnico.md`; las firmas expuestas en diagramas se verifican por reflexión.
