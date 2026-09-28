# Inventario tecnico

Alcance revisado contra codigo fuente:

- Repo `DocuArchi.Api`: controller HTTP y DI modular de `Workflow/Terminar`.
- Repo `MiApp.DTOs`: DTOs publicos del contrato de terminacion.
- Repo `MiApp.Models`: modelos internos de terminacion, idempotencia, eventos y outbox.
- Repo `MiApp.Services`: servicio de aplicacion, preparacion, catalogo/pipeline/dispatcher de eventos.
- Repo `MiApp.Repository`: repositorios de transicion, idempotencia, outbox, topologia y stores Dapper.
- Repo `DocuArchiCore`: documentacion, OpenSpec, tests y tooling E2E.

No se reviso ni se declara implementado envio SMTP, ejecucion de scripts legacy, plugins excepcionales, ni terminacion exitosa de flujo con `USUARIORESPONSABLE`/`USUARIORESPONSABLERADICADOR`.

## Endpoints

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parametros y tipos | Retorno | Descripcion | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint HTTP | `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs` | `WorkflowTaskTerminationsController` | `POST /api/workflow/tareas/{idTarea:long}/terminaciones` / `CompleteAsync` | `idTarea: long`; `request: CompleteWorkflowTaskRequestDto`; header `Idempotency-Key: string?`; `CancellationToken` | `Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>>` | Termina una tarea Workflow normal con contrato server-owned e idempotente | `[Authorize]`; `IClaimValidationService`; `IMapper`; `ICompleteWorkflowTaskService`; errores por `WorkflowTerminationErrorResponseFactory` |

Autorizacion requerida: JWT autenticado por `[Authorize]` y claim `IdUsuarioWorkflow` entero positivo. El alias WF se toma de claims por servicios internos, no del body.

## DTOs

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parametros y tipos | Retorno | Descripcion | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| DTO request | `MiApp.DTOs/DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs` | `CompleteWorkflowTaskRequestDto` | Constructor record | `TokenVersion: long`; `IdConector: long?`; `PolicyVersion: string?`; `ManagedDestinationPreviewToken: string?` | `CompleteWorkflowTaskRequestDto` | Body permitido para terminacion normal | `JsonUnmappedMemberHandling.Disallow`; controller exige `TokenVersion > 0` y una sola forma de seleccion |
| DTO response | `MiApp.DTOs/DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs` | `CompleteWorkflowTaskResponseDto` | Constructor record | `IdTareaCerrada: long`; `IdTareaSucesora: long?`; `RadicacionActualizada: bool`; `ModoConsistencia: WorkflowTransitionConsistencyDto`; `IdAuditoria: long?` | `CompleteWorkflowTaskResponseDto` | Resultado canonico devuelto al cliente y usado para replay | Mapeado desde `CompleteWorkflowTaskResult` |
| Constantes header | `MiApp.DTOs/DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs` | `WorkflowTerminationHeaders` | `IdempotencyKey` | No aplica | `string` | Nombre exacto del header requerido: `Idempotency-Key` | Usado por controller |

## Servicios y reglas

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parametros y tipos | Retorno | Descripcion | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Servicio | `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | `ICompleteWorkflowTaskService` | `CompleteAsync` | `CompleteWorkflowTaskCommand`; `CancellationToken` | `Task<CompleteWorkflowTaskServiceResult>` | Contrato principal de terminacion normal | Implementado por `CompleteWorkflowTaskService` |
| Servicio | `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | `CompleteWorkflowTaskService` | `CompleteAsync` | `CompleteWorkflowTaskCommand`; `CancellationToken` | `Task<CompleteWorkflowTaskServiceResult>` | Orquesta preparacion, reglas, Before, UoW, idempotencia, WF, auditoria y outbox | Depende de resolvers, repositories, catalogo, pipeline, factory y logger |
| Resolver | `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs` | `IWorkflowTerminationPreparationResolver` | `ResolveAsync` | `CompleteWorkflowTaskCommand`; `CancellationToken` | `Task<TrustedWorkflowTerminationPreparation>` | Construye plan confiable desde claims y persistencia | Implementado por `WorkflowTerminationPreparationResolver` |
| Resolver | `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs` | `WorkflowTerminationPreparationResolver` | `ResolveAsync` | `CompleteWorkflowTaskCommand`; `CancellationToken` | `Task<TrustedWorkflowTerminationPreparation>` | Valida alias WF, tarea activa, usuario, token, conector, destino, requisitos y destino virtual | En SCRUM-378 bloqueaba destino virtual con `FlowId > 0`; SCRUM-410 documenta la habilitacion posterior. |
| Catalogo eventos | `MiApp.Services/Service/Workflow/Terminar/WorkflowEventServices.cs` | `IWorkflowEventCatalog` | `ResolveAsync` | `WorkflowEventContext`; `WorkflowEventPhase`; `WorkflowEventCapability`; `CancellationToken` | `Task<WorkflowEventCatalogResolution>` | Resuelve eventos aprobados para una fase/capacidad | Implementado por `WorkflowEventCatalog` |
| Pipeline Before | `MiApp.Services/Service/Workflow/Terminar/WorkflowEventServices.cs` | `IWorkflowBeforeTransitionPipeline` | `ValidateAsync` | `WorkflowEventContext`; `IReadOnlyList<WorkflowEventCatalogEntry>`; `CancellationToken` | `Task<BeforeTransitionResult>` | Ejecuta handlers previos allowlist antes de mutacion | Implementado por `WorkflowBeforeTransitionPipeline` |
| Factory outbox | `MiApp.Services/Service/Workflow/Terminar/WorkflowEventServices.cs` | `IWorkflowOutboxIntentFactory` | `CreatePosteriorIntents` | `WorkflowEventContext`; `IReadOnlyList<WorkflowEventCatalogEntry>`; `DateTimeOffset` | `IReadOnlyList<WorkflowOutboxIntent>` | Crea payload minimo para eventos posteriores | Implementado por `WorkflowOutboxIntentFactory` |
| Dispatcher | `MiApp.Services/Service/Workflow/Terminar/WorkflowEventServices.cs` | `IWorkflowOutboxDispatcher` | `DispatchNextAsync` | `leaseOwner: string`; `CancellationToken` | `Task<WorkflowEventDispatchResult?>` | Reclama un mensaje, ejecuta handler y marca resultado | Implementado por `WorkflowOutboxDispatcher` |
| Registry handlers | `MiApp.Services/Service/Workflow/Terminar/WorkflowEventServices.cs` | `IWorkflowEventHandlerRegistry` | `ResolveBefore` / `ResolveAfter` / `ResolveCompensable` | `handlerKey: string` | Handler nullable | Allowlist de handlers registrados por DI | Implementado por `WorkflowEventHandlerRegistry` |

## Repositorios y persistencia

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parametros y tipos | Retorno | Descripcion | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowTaskTransitionRepository.cs` | `IWorkflowTaskTransitionRepository` | `LockActiveAsync` | `taskId: long`; `expectedTokenVersion: long`; `WorkflowTransitionScope`; `CancellationToken` | `Task<WorkflowTaskLockResult>` | Bloquea una unica fila activa de `estados_tarea_workflow` | Implementado por `WorkflowTaskTransitionRepository` |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowTaskTransitionRepository.cs` | `IWorkflowTaskTransitionRepository` | `CloseAsync` | `WorkflowTaskLockResult`; `WorkflowTransitionScope`; `CancellationToken` | `Task<WorkflowTaskCloseResolution>` | Cierra el estado activo con fecha fin y duraciones | Store `DapperCrudWorkflowTaskTransitionStore` |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowSuccessorTaskRepository.cs` | `IWorkflowSuccessorTaskRepository` | `CreateAsync` | `workflowTaskId: long`; `TrustedWorkflowSuccessorInstruction`; `WorkflowTransitionScope`; `CancellationToken` | `Task<long>` | Inserta estado sucesor activo bajo la misma tarea | Store `DapperCrudWorkflowSuccessorTaskStore` |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowIdempotencyRepository.cs` | `IWorkflowIdempotencyRepository` | `ReserveAsync` | `WorkflowIdempotencyKey`; `WorkflowPayloadHash`; `WorkflowTransitionScope`; `CancellationToken` | `Task<WorkflowIdempotencyReservation>` | Reserva o detecta replay/conflicto idempotente | Store `DapperCrudWorkflowIdempotencyStore` |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowIdempotencyRepository.cs` | `IWorkflowIdempotencyRepository` | `ReplayAsync` | `WorkflowIdempotencyKey`; `WorkflowPayloadHash`; `WorkflowTransitionScope`; `CancellationToken` | `Task<WorkflowIdempotencyReservation>` | Busca replay completado cuando la tarea ya no esta activa | Store lock reader por motor |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowIdempotencyRepository.cs` | `IWorkflowIdempotencyRepository` | `CompleteAsync` | `WorkflowIdempotencyReservation`; `WorkflowPayloadHash`; `closedStateId: long`; `CompleteWorkflowTaskResult`; `WorkflowTransitionScope`; `CancellationToken` | `Task` | Marca idempotencia como completada con resultado canonico | `workflow_terminaciones_idempotencia` |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowEventRepositories.cs` | `IWorkflowEventCatalogRepository` | `GetConfiguredEventsAsync` | `WorkflowEventContext`; `WorkflowEventPhase`; `CancellationToken` | `Task<IReadOnlyList<WorkflowEventCatalogEntry>>` | Lee configuracion de eventos por fase | Default actual: `DisabledWorkflowEventCatalogRepository` retorna lista vacia |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowEventRepositories.cs` | `IWorkflowOutboxRepository` | `PersistAsync` | `IReadOnlyList<WorkflowOutboxIntent>`; `WorkflowTransitionScope`; `CancellationToken` | `Task` | Persiste intents posteriores dentro de transaccion | Default actual: `DisabledWorkflowOutboxRepository`; alternativa `DapperWorkflowOutboxRepository` |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowEventRepositories.cs` | `IWorkflowOutboxRepository` | `ClaimNextAsync` | `leaseOwner: string`; `leaseDuration: TimeSpan`; `CancellationToken` | `Task<WorkflowOutboxClaim?>` | Reclama mensaje outbox con lease | `DapperWorkflowOutboxRepository` |
| Repositorio | `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowEventRepositories.cs` | `IWorkflowOutboxRepository` | `MarkSucceededAsync` / `MarkRetryAsync` / `MarkDeadLetterAsync` | `WorkflowOutboxClaim`; `WorkflowEventDispatchResult`; opcional `DateTimeOffset`; `CancellationToken` | `Task` | Marca resultado con compare-and-swap de lease | `DapperWorkflowOutboxRepository` |

## Modelos internos

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parametros y tipos | Retorno | Descripcion | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Modelo | `MiApp.Models/Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs` | `CompleteWorkflowTaskCommand` | Constructor record | `TaskId`; `WorkflowUserId`; `TokenVersion`; `ConnectorId`; `PolicyVersion`; `ManagedDestinationPreviewToken`; `WorkflowIdempotencyKey`; `WorkflowPayloadHash` | `CompleteWorkflowTaskCommand` | Comando server-bound | Usado por controller/service |
| Modelo | `MiApp.Models/Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs` | `CompleteWorkflowTaskResult` | Constructor record | `ClosedTaskId`; `SuccessorTaskId`; `RadicacionUpdated`; `ConsistencyMode`; `AuditLogId` | `CompleteWorkflowTaskResult` | Resultado canonico durable | Usado por response e idempotencia |
| Modelo | `MiApp.Models/Models/Workflow/Terminar/WorkflowEventModels.cs` | `WorkflowEventCatalogEntry` | Constructor record | `EventName`; `Version`; `Phase`; `ApprovalState`; `HandlerKey`; `Owner`; `Capabilities`; `FeatureFlagEnabled`; `IsPlugin`; `PluginSignatureHash` | `WorkflowEventCatalogEntry` | Configuracion tipada aprobable de evento | Validado por `WorkflowEventCatalog` |
| Modelo | `MiApp.Models/Models/Workflow/Terminar/WorkflowEventModels.cs` | `WorkflowEventContext` | Constructor record | `TransitionId`; `TaskId`; `SuccessorTaskId`; `ConnectorId`; `WorkflowUserId`; `WorkflowAlias`; `RadicacionAlias`; `WorkflowIdempotencyKey`; `RequestId`; `ContractVersion` | `WorkflowEventContext` | Contexto minimo para handlers | No incluye secretos ni documento completo |
| Modelo | `MiApp.Models/Models/Workflow/Terminar/WorkflowEventModels.cs` | `WorkflowOutboxIntent` | Constructor record | `Guid`; evento/version/fase/contexto/handler/payload/idempotency/correlation/timestamp | `WorkflowOutboxIntent` | Intencion posterior inmutable | Persistida por outbox |
