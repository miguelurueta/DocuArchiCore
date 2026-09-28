# Diagrama UML - Clases y componentes

## Convencion

- `interface` y `class` sin estereotipo externo/conceptual representan simbolos reales.
- `<<external>>` indica dependencias de framework/librerias o servicios existentes fuera del alcance de SCRUM-378.
- `<<conceptual>>` indica tablas o conceptos de persistencia; no se resuelven contra codigo.
- La prueba automatica valida los tipos y metodos listados en `Referencias verificables`; las relaciones UML se revisan contra codigo durante la revision arquitectonica.

```plantuml
@startuml
skinparam classAttributeIconSize 0

class WorkflowTaskTerminationsController {
  +CompleteAsync(idTarea: long, request: CompleteWorkflowTaskRequestDto, idempotencyKey: string?, cancellationToken: CancellationToken): Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>>
}

interface ICompleteWorkflowTaskService {
  +CompleteAsync(command: CompleteWorkflowTaskCommand, cancellationToken: CancellationToken): Task<CompleteWorkflowTaskServiceResult>
}

class CompleteWorkflowTaskService {
  +CompleteAsync(command: CompleteWorkflowTaskCommand, cancellationToken: CancellationToken): Task<CompleteWorkflowTaskServiceResult>
}

interface IWorkflowTerminationPreparationResolver {
  +ResolveAsync(command: CompleteWorkflowTaskCommand, cancellationToken: CancellationToken): Task<TrustedWorkflowTerminationPreparation>
}

class WorkflowTerminationPreparationResolver {
  +ResolveAsync(command: CompleteWorkflowTaskCommand, cancellationToken: CancellationToken): Task<TrustedWorkflowTerminationPreparation>
}

interface IWorkflowEventCatalog {
  +ResolveAsync(context: WorkflowEventContext, phase: WorkflowEventPhase, requiredCapability: WorkflowEventCapability, cancellationToken: CancellationToken): Task<WorkflowEventCatalogResolution>
}

class WorkflowEventCatalog {
  +ResolveAsync(context: WorkflowEventContext, phase: WorkflowEventPhase, requiredCapability: WorkflowEventCapability, cancellationToken: CancellationToken): Task<WorkflowEventCatalogResolution>
}

interface IWorkflowBeforeTransitionPipeline {
  +ValidateAsync(context: WorkflowEventContext, entries: IReadOnlyList<WorkflowEventCatalogEntry>, cancellationToken: CancellationToken): Task<BeforeTransitionResult>
}

class WorkflowBeforeTransitionPipeline {
  +ValidateAsync(context: WorkflowEventContext, entries: IReadOnlyList<WorkflowEventCatalogEntry>, cancellationToken: CancellationToken): Task<BeforeTransitionResult>
}

interface IWorkflowOutboxIntentFactory {
  +CreatePosteriorIntents(context: WorkflowEventContext, entries: IReadOnlyList<WorkflowEventCatalogEntry>, occurredAtUtc: DateTimeOffset): IReadOnlyList<WorkflowOutboxIntent>
}

class WorkflowOutboxIntentFactory {
  +CreatePosteriorIntents(context: WorkflowEventContext, entries: IReadOnlyList<WorkflowEventCatalogEntry>, occurredAtUtc: DateTimeOffset): IReadOnlyList<WorkflowOutboxIntent>
}

interface IWorkflowOutboxDispatcher {
  +DispatchNextAsync(leaseOwner: string, cancellationToken: CancellationToken): Task<WorkflowEventDispatchResult?>
}

class WorkflowOutboxDispatcher {
  +DispatchNextAsync(leaseOwner: string, cancellationToken: CancellationToken): Task<WorkflowEventDispatchResult?>
}

interface IWorkflowOutboxRepository {
  +PersistAsync(intents: IReadOnlyList<WorkflowOutboxIntent>, scope: WorkflowTransitionScope, cancellationToken: CancellationToken): Task
  +ClaimNextAsync(leaseOwner: string, leaseDuration: TimeSpan, cancellationToken: CancellationToken): Task<WorkflowOutboxClaim?>
  +MarkSucceededAsync(claim: WorkflowOutboxClaim, result: WorkflowEventDispatchResult, cancellationToken: CancellationToken): Task
  +MarkRetryAsync(claim: WorkflowOutboxClaim, result: WorkflowEventDispatchResult, nextAttemptAtUtc: DateTimeOffset, cancellationToken: CancellationToken): Task
  +MarkDeadLetterAsync(claim: WorkflowOutboxClaim, result: WorkflowEventDispatchResult, cancellationToken: CancellationToken): Task
}

class DisabledWorkflowOutboxRepository
class DapperWorkflowOutboxRepository

interface IWorkflowTaskTransitionRepository {
  +LockActiveAsync(taskId: long, expectedTokenVersion: long, scope: WorkflowTransitionScope, cancellationToken: CancellationToken): Task<WorkflowTaskLockResult>
  +CloseAsync(lockedTask: WorkflowTaskLockResult, scope: WorkflowTransitionScope, cancellationToken: CancellationToken): Task<WorkflowTaskCloseResolution>
}

interface IWorkflowSuccessorTaskRepository {
  +CreateAsync(workflowTaskId: long, instruction: TrustedWorkflowSuccessorInstruction, scope: WorkflowTransitionScope, cancellationToken: CancellationToken): Task<long>
}

interface IWorkflowIdempotencyRepository {
  +ReserveAsync(key: WorkflowIdempotencyKey, payloadHash: WorkflowPayloadHash, scope: WorkflowTransitionScope, cancellationToken: CancellationToken): Task<WorkflowIdempotencyReservation>
  +ReplayAsync(key: WorkflowIdempotencyKey, payloadHash: WorkflowPayloadHash, scope: WorkflowTransitionScope, cancellationToken: CancellationToken): Task<WorkflowIdempotencyReservation>
  +CompleteAsync(reservation: WorkflowIdempotencyReservation, payloadHash: WorkflowPayloadHash, closedStateId: long, canonicalResult: CompleteWorkflowTaskResult, scope: WorkflowTransitionScope, cancellationToken: CancellationToken): Task
}

class CompleteWorkflowTaskCommand
class CompleteWorkflowTaskResult
class WorkflowEventCatalogEntry
class WorkflowEventContext
class WorkflowOutboxIntent
class WorkflowOutboxMessage

WorkflowTaskTerminationsController --> ICompleteWorkflowTaskService
CompleteWorkflowTaskService ..|> ICompleteWorkflowTaskService
CompleteWorkflowTaskService --> IWorkflowTerminationPreparationResolver
CompleteWorkflowTaskService --> IWorkflowEventCatalog
CompleteWorkflowTaskService --> IWorkflowBeforeTransitionPipeline
CompleteWorkflowTaskService --> IWorkflowIdempotencyRepository
CompleteWorkflowTaskService --> IWorkflowTaskTransitionRepository
CompleteWorkflowTaskService --> IWorkflowSuccessorTaskRepository
CompleteWorkflowTaskService --> IWorkflowOutboxIntentFactory
CompleteWorkflowTaskService --> IWorkflowOutboxRepository
WorkflowTerminationPreparationResolver ..|> IWorkflowTerminationPreparationResolver
WorkflowEventCatalog ..|> IWorkflowEventCatalog
WorkflowBeforeTransitionPipeline ..|> IWorkflowBeforeTransitionPipeline
WorkflowOutboxIntentFactory ..|> IWorkflowOutboxIntentFactory
WorkflowOutboxDispatcher ..|> IWorkflowOutboxDispatcher
DisabledWorkflowOutboxRepository ..|> IWorkflowOutboxRepository
DapperWorkflowOutboxRepository ..|> IWorkflowOutboxRepository
CompleteWorkflowTaskCommand --> WorkflowEventContext
WorkflowEventCatalogEntry --> WorkflowOutboxIntent
WorkflowOutboxIntent --> WorkflowOutboxMessage
@enduml
```

## Reglas de negocio y seguridad por bloque

| Bloque | Clases/metodos reales | Validaciones y reglas | Seguridad/filtros | Resultado |
|---|---|---|---|---|
| Frontera HTTP | `WorkflowTaskTerminationsController.CompleteAsync` | Valida `idTarea > 0`, body no nulo, `tokenVersion > 0`, seleccion manual o gestionada exclusiva, `Idempotency-Key` no vacio | `[Authorize]`, claim `IdUsuarioWorkflow`, payload hash SHA-256 de campos permitidos, `JsonUnmappedMemberHandling.Disallow` | `AppResponses<CompleteWorkflowTaskResponseDto>` o error sanitizado |
| Preparacion | `WorkflowTerminationPreparationResolver.ResolveAsync` | Requiere `defaulaliaswf`, una tarea activa seleccionada, usuario/token coincidente, conector unico permitido, politica de destino resuelta, requisitos documentales permitidos | No usa datos de destino enviados por cliente; en SCRUM-378 bloqueaba destino virtual en flujo (`FlowId > 0`), habilitado despues por SCRUM-410 | `TrustedWorkflowTerminationPreparation` Ready o status funcional |
| Servicio | `CompleteWorkflowTaskService.CompleteAsync` | Valida comando server-bound, conector efectivo, reglas, successor plan, topologia, catalogo Before y veto | Before corre antes de UoW; errores no exponen excepciones crudas | Abre UoW solo si todo lo previo permite |
| Persistencia WF | `LockActiveAsync`, `CloseAsync`, `CreateAsync` | Exactamente un estado activo; token y usuario coinciden; close afecta una fila; successor devuelve id positivo | `FOR UPDATE`; filtros por tarea, estado activo y `FECHA_FIN IS NULL` | Estado anterior cerrado y nuevo estado activo bajo la misma tarea |
| Idempotencia | `ReserveAsync`, `ReplayAsync`, `CompleteAsync` | Mismo key + payload permite replay; payload distinto es conflicto; completed exige resultado canonico | Locks transaccionales; key compuesta por tarea, usuario, operacion y client request id | Evita doble mutacion y habilita replay |
| Eventos | `WorkflowEventCatalog.ResolveAsync`, `WorkflowBeforeTransitionPipeline.ValidateAsync`, `WorkflowOutboxIntentFactory.CreatePosteriorIntents` | Eventos deben estar aprobados, feature flag activo, fase/capacidad correcta, sin plugin; handler allowlist | Cliente no elige handlers; payload posterior minimo sin secretos | Before permite/veta; posterior queda como outbox |
| Dispatcher | `WorkflowOutboxDispatcher.DispatchNextAsync` | Claim lease 30s; fase posterior debe ser `AfterTransition` o `CompensableIntegration` | Handler se resuelve por registry interno; resultado sanitizado | `Succeeded`, `RetryScheduled`, `DeadLetter` o `null` |

## Referencias verificables

| Marcador | Repo | Clase o interfaz | Metodo | Parametros | Retorno |
|---|---|---|---|---|---|
| CODE | DocuArchi.Api | DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTaskTerminationsController | CompleteAsync | System.Int64;MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto;System.String;System.Threading.CancellationToken | System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskService | CompleteAsync | MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.WorkflowTerminationPreparationResolver | ResolveAsync | MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.TrustedWorkflowTerminationPreparation> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.WorkflowEventCatalog | ResolveAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowEventContext;MiApp.Models.Models.Workflow.Terminar.WorkflowEventPhase;MiApp.Models.Models.Workflow.Terminar.WorkflowEventCapability;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.WorkflowEventCatalogResolution> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.WorkflowBeforeTransitionPipeline | ValidateAsync | MiApp.Models.Models.Workflow.Terminar.WorkflowEventContext;System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowEventCatalogEntry>;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.BeforeTransitionResult> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.WorkflowOutboxIntentFactory | CreatePosteriorIntents | MiApp.Models.Models.Workflow.Terminar.WorkflowEventContext;System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowEventCatalogEntry>;System.DateTimeOffset | System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxIntent> |
| CODE | MiApp.Services | MiApp.Services.Service.Workflow.Terminar.WorkflowOutboxDispatcher | DispatchNextAsync | System.String;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.WorkflowEventDispatchResult> |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.DisabledWorkflowOutboxRepository | PersistAsync | System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxIntent>;MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope;System.Threading.CancellationToken | System.Threading.Tasks.Task |
| CODE | MiApp.Repository | MiApp.Repository.Repositorio.Workflow.Terminar.DapperWorkflowOutboxRepository | ClaimNextAsync | System.String;System.TimeSpan;System.Threading.CancellationToken | System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.WorkflowOutboxClaim> |
