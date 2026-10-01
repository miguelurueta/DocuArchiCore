# Inventario técnico verificado

Alcance: archivos productivos introducidos/modificados por SCRUM-379 y contratos directos invocados por el flujo Normal/Final. Las rutas son relativas al repositorio indicado. “No aplica” significa que el campo no corresponde al tipo inventariado.

## API y DTOs

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint (`DocuArchi.Api`) | `Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs` | `WorkflowTaskTerminationsController` | `POST /api/workflow/tareas/{idTarea:long}/terminaciones` / `CompleteAsync` | ruta `long idTarea`; body `CompleteWorkflowTaskRequestDto`; header `string? Idempotency-Key`; `CancellationToken` | `Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>>` | `[Authorize]`; valida claim `IdUsuarioWorkflow`; HTTP 200/400/401/403/404/409/422/500/503 | `IClaimValidationService`, `IMapper`, `ICompleteWorkflowTaskService` |
| DTO (`MiApp.DTOs`) | `DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs` | `CompleteWorkflowTaskRequestDto` | Constructor/propiedades | `TokenVersion: long` obligatorio semántico `>0`; `IdConector: long?`; `PolicyVersion: string?`; `ManagedDestinationPreviewToken: string?` | DTO | JSON desconocido prohibido; selección exclusiva validada en controller | Mapping a `CompleteWorkflowTaskCommand` |
| DTO (`MiApp.DTOs`) | `DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs` | `CompleteWorkflowTaskResponseDto` | Constructor/propiedades | `IdTareaCerrada: long`; `IdTareaSucesora: long?`; `RadicacionActualizada: bool`; `ModoConsistencia: WorkflowTransitionConsistencyDto`; `IdAuditoria: long?`; `IdEstadoCreado: long?`; `Tipo: string` | DTO | Respuesta aditiva; `Tipo` por defecto `Normal` | Mapping desde `CompleteWorkflowTaskResult` |
| Constante (`MiApp.DTOs`) | `DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs` | `WorkflowTerminationHeaders` | `IdempotencyKey` | No aplica | `string` constante | Nombre `Idempotency-Key` | Controller |

## Servicios y mapping

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Interfaz (`MiApp.Services`) | `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | `ICompleteWorkflowTaskService` | `CompleteAsync` | `CompleteWorkflowTaskCommand`, `CancellationToken` | `Task<CompleteWorkflowTaskServiceResult>` | Contrato del caso de uso | Implementada por `CompleteWorkflowTaskService` |
| Servicio (`MiApp.Services`) | `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | `CompleteWorkflowTaskService` | `CompleteAsync` | `CompleteWorkflowTaskCommand`, `CancellationToken` | `Task<CompleteWorkflowTaskServiceResult>` | Preparación, replay, reglas, eventos, topología y UoW | Repositorios de tarea/estado/DA/auditoría/idempotencia/outbox |
| Método privado (`MiApp.Services`) | `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | `CompleteWorkflowTaskService` | `ExecuteInTransactionAsync` | comando, preparación, conector, topología, scope, `CancellationToken` | `Task<CompleteWorkflowTaskServiceResult>` | Secuencia atómica de mutaciones | Invocado dentro de `IWorkflowTransitionUnitOfWork.ExecuteAsync` |
| Interfaz (`MiApp.Services`) | `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | `IWorkflowTerminationPreparationResolver` | `ResolveAsync` | `CompleteWorkflowTaskCommand`, `CancellationToken` | `Task<TrustedWorkflowTerminationPreparation>` | Contrato de preparación confiable | Implementada por resolver concreto |
| Servicio (`MiApp.Services`) | `Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs` | `WorkflowTerminationPreparationResolver` | `ResolveAsync` | `CompleteWorkflowTaskCommand`, `CancellationToken` | `Task<TrustedWorkflowTerminationPreparation>` | Autoriza, resuelve conector/final y clasifica | claim service, metadata, conectores, requisitos, destinos |
| Servicio (`MiApp.Services`) | `Service/Workflow/Terminar/WorkflowEventServices.cs` | `WorkflowEventCatalog` | `ResolveAsync` | `WorkflowEventContext`, `WorkflowEventPhase`, `WorkflowEventCapability`, `CancellationToken` | `Task<WorkflowEventCatalogResolution>` | Resuelve eventos aprobados | `IWorkflowEventCatalogRepository` |
| Servicio (`MiApp.Services`) | `Service/Workflow/Terminar/WorkflowEventServices.cs` | `WorkflowBeforeTransitionPipeline` | `ValidateAsync` | contexto, eventos, `CancellationToken` | `Task<BeforeTransitionResult>` | Ejecuta validadores previos/veto | registry de handlers |
| Servicio (`MiApp.Services`) | `Service/Workflow/Terminar/WorkflowEventServices.cs` | `WorkflowOutboxIntentFactory` | `CreatePosteriorIntents` | contexto, eventos, `DateTimeOffset` | `IReadOnlyList<WorkflowOutboxIntent>` | Materializa intents posteriores | Eventos `After*` e integraciones compensables |
| Servicio (`MiApp.Services`) | `Service/Workflow/Terminar/WorkflowEventServices.cs` | `WorkflowOutboxDispatcher` | `DispatchNextAsync` | `string workerId`, `DateTimeOffset now`, `CancellationToken` | `Task<WorkflowEventDispatchResult?>` | Worker separado; no llamado por endpoint | repositorio outbox, registry |
| Mapping (`MiApp.Services`) | `Service/Mapping/Workflow/Terminar/CompleteWorkflowTaskMapping.cs` | `CompleteWorkflowTaskMapping` | `Register` | `Profile` | `void` | Request→comando con items servidor; resultado→DTO | AutoMapper |
| Errores (`MiApp.Services`) | `Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs` | `WorkflowTerminationErrorCatalog` | `Get` | `CompleteWorkflowTaskServiceStatus` | `WorkflowTerminationErrorDescriptor` | Traduce estado a contrato estable | Usado por controller/factory |

## Repositorios y persistencia

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Interfaz/implementación (`MiApp.Repository`) | `Repositorio/Workflow/Terminar/WorkflowActivityMetadataRepository.cs` | `IWorkflowActivityMetadataRepository` / `WorkflowActivityMetadataRepository` | `FindAsync` | `int activityId`, `string workflowAlias`, `CancellationToken` | `Task<IReadOnlyList<WorkflowActivityMetadata>>` | Metadata de actividad por id | Dapper CRUD y dialecto |
| Interfaz/implementación (`MiApp.Repository`) | misma | mismos | `ResolveFinalByRouteAsync` | `int routeId`, `string workflowAlias`, `CancellationToken` | `Task<WorkflowFinalActivityResolution>` | Final marcada por ruta; límite 2 | tablas de actividades |
| Interfaz/implementación (`MiApp.Repository`) | `Repositorio/Workflow/Terminar/WorkflowSuccessorTaskRepository.cs` | `IWorkflowStateRepository` / `WorkflowSuccessorTaskRepository` | `CreateStateAsync` | `long workflowTaskId`, `TrustedWorkflowStateInstruction`, scope, `CancellationToken` | `Task<long>` | Inserta estado validado bajo la misma tarea | `IWorkflowSuccessorTaskStore` |
| Interfaz/implementación (`MiApp.Repository`) | misma | `IWorkflowSuccessorTaskRepository` / implementación | `CreateAsync` | `long workflowTaskId`, `TrustedWorkflowSuccessorInstruction`, scope, `CancellationToken` | `Task<long>` | Adaptador Normal | delega a `CreateStateAsync` |
| Store (`MiApp.Repository`) | `Repositorio/Workflow/Terminar/DapperCrudWorkflowTransitionStores.cs` | `DapperCrudWorkflowSuccessorTaskStore` | `InsertActiveStateAsync` (2 sobrecargas) | instrucción de estado o sucesora, scope, cancelación | `Task<long>` | Inserta `estados_tarea_workflow` | CRUD transaccional, dialecto |
| Repositorio (`MiApp.Repository`) | `Repositorio/Workflow/Terminar/WorkflowTaskTransitionRepository.cs` | `IWorkflowTaskTransitionRepository` / `WorkflowTaskTransitionRepository` | `LockActiveAsync`, `CloseAsync` | task/token/scope; lock/scope | resultados tipados async | Lock y cierre CAS | store y lock reader por motor |
| Repositorio (`MiApp.Repository`) | `Repositorio/Workflow/Terminar/WorkflowIdempotencyRepository.cs` | `IWorkflowIdempotencyRepository` / `WorkflowIdempotencyRepository` | `ReserveAsync`, `ReplayAsync`, `CompleteAsync` | clave/hash/scope/resultado/cancelación | reserva o `Task` | Idempotencia durable | store/lock reader |
| Repositorio (`MiApp.Repository`) | `Repositorio/Workflow/Terminar/WorkflowTerminationAuditRepository.cs` | `IWorkflowTerminationAuditRepository` / `WorkflowTerminationAuditRepository` | `CreateAsync` | auditoría, scope, cancelación | `Task<long>` | Auditoría Normal/Final | audit store |
| Repositorio (`MiApp.Repository`) | `Repositorio/Workflow/Terminar/WorkflowEventRepositories.cs` | `IWorkflowEventCatalogRepository` | `GetConfiguredEventsAsync` | fase/capacidad/cancelación | `Task<IReadOnlyList<WorkflowEventCatalogEntry>>` | Catálogo de eventos | DI usa implementación deshabilitada |
| Repositorio (`MiApp.Repository`) | misma | `IWorkflowOutboxRepository` | `PersistAsync` y operaciones de despacho | intents/scope o claim | tareas tipadas | Persistencia/claim outbox | DI usa implementación deshabilitada |
| UoW (`MiApp.Repository`) | `Repositorio/Workflow/Terminar/WorkflowTransitionUnitOfWork.cs` y `SqlServerWorkflowTransitionUnitOfWork.cs` | `IWorkflowTransitionUnitOfWork`; implementaciones MySQL/SQL Server | `ExecuteAsync<T>` | topología, delegado, cancelación | `Task<T>` | Una transacción, commit/rollback | session factory por motor |

## Modelos de dominio relevantes

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Enum (`MiApp.Models`) | `Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs` | `WorkflowTransitionOperation` | `Normal=1`, `Final=2` | No aplica | enum | Separa intención idempotente y fases | comando/resultado/eventos |
| Modelo (`MiApp.Models`) | misma | `CompleteWorkflowTaskCommand` | Constructor/propiedades | tarea, usuario, token, selección, clave, hash | modelo | Entrada interna compuesta por servidor | service/preparation |
| Value object (`MiApp.Models`) | misma | `WorkflowIdempotencyKey` | constructor | `long`, `int`, operación, `string` | modelo | Clave compuesta validada | idempotencia |
| Value object (`MiApp.Models`) | misma | `WorkflowPayloadHash` | constructor | `string value` SHA-256 hexadecimal | modelo | Hash normalizado | idempotencia |
| Modelo (`MiApp.Models`) | misma | `CompleteWorkflowTaskResult` | constructor y `Final` | ids, DA, consistencia, auditoría | modelo | Resultado canónico; estado neutral | mapping/idempotencia/auditoría |
| Modelo (`MiApp.Models`) | `Models/Workflow/Terminar/WorkflowEventModels.cs` | `WorkflowEventContext` | Constructor/propiedades | operación, tarea, estado, conector y usuario | modelo | Contexto para fases/eventos | catálogo/pipelines/outbox |

Pendientes fuera del alcance revisado: frontend consumidor real, activación productiva del catálogo/outbox Dapper y recorrido exhaustivo de todas las clases históricas de `Workflow/Terminar` no tocadas por SCRUM-379.
