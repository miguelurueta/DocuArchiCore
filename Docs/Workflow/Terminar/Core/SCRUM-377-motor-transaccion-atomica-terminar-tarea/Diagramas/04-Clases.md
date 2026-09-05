# Clases y puertos de terminación atómica

La vista se divide por capa para evitar un diagrama único ilegible. Las flechas de
implementación (`..|>`) muestran adaptadores concretos; las de uso (`-->`) muestran
dependencias. Los puertos de persistencia sólo reciben el scope creado por la UoW.

| Vista | Rutas principales |
|---|---|
| 4.1 API y aplicación | `DocuArchi.Api/Controllers/Workflow/Terminar/`, `MiApp.Services/Service/Mapping/Workflow/Terminar/` |
| 4.2 Preparación y reglas | `MiApp.Services/Service/Workflow/Terminar/` |
| 4.3 Topología y UoW | `MiApp.Repository/Repositorio/Workflow/Terminar/Workflow{AtomicTopologyGate,TransitionUnitOfWork}.cs` |
| 4.4 Repositorios | `MiApp.Repository/Repositorio/Workflow/Terminar/Workflow*Repository.cs` |
| 4.5 Stores MySQL | Las mismas rutas de repositorio; clases `MySqlWorkflow*Store` |

## 4.1 API, mapeo y caso de uso

```mermaid
classDiagram
  class WorkflowTaskTerminationsController {
    +CompleteAsync(idTarea, request, idempotencyKey, cancellationToken) Task~ActionResult~
  }
  class IClaimValidationService {
    <<interface>>
    +ValidateClaim~T~(claimName)
  }
  class IMapper {
    <<interface>>
    +Map~TDestination~(source, options)
  }
  class ICompleteWorkflowTaskService {
    <<interface>>
    +CompleteAsync(command, cancellationToken) Task~Result~
  }
  class CompleteWorkflowTaskService {
    +CompleteAsync(command, cancellationToken) Task~Result~
  }
  class CompleteWorkflowTaskMapping {
    <<static>>
    +Register(profile) void
  }
  class CompleteWorkflowTaskRequestDto
  class CompleteWorkflowTaskCommand
  class CompleteWorkflowTaskResult
  class CompleteWorkflowTaskResponseDto
  class WorkflowIdempotencyKey
  class WorkflowPayloadHash

  WorkflowTaskTerminationsController --> IClaimValidationService : claim IdUsuarioWorkflow
  WorkflowTaskTerminationsController --> IMapper : request/command/result/response
  WorkflowTaskTerminationsController --> ICompleteWorkflowTaskService : delega
  ICompleteWorkflowTaskService <|.. CompleteWorkflowTaskService
  CompleteWorkflowTaskMapping --> CompleteWorkflowTaskRequestDto
  CompleteWorkflowTaskMapping --> CompleteWorkflowTaskCommand
  CompleteWorkflowTaskMapping --> CompleteWorkflowTaskResult
  CompleteWorkflowTaskMapping --> CompleteWorkflowTaskResponseDto
  CompleteWorkflowTaskCommand --> WorkflowIdempotencyKey
  CompleteWorkflowTaskCommand --> WorkflowPayloadHash
```

## 4.2 Preparación, conectores, reglas y errores

```mermaid
classDiagram
  class CompleteWorkflowTaskService
  class IWorkflowTerminationPreparationResolver {
    <<interface>>
    +ResolveAsync(command, cancellationToken) Task~Preparation~
  }
  class WorkflowTerminationPreparationResolver {
    +ResolveAsync(command, cancellationToken) Task~Preparation~
  }
  class TrustedWorkflowTerminationPreparation
  class ITransitionConnectorResolver {
    <<interface>>
    +ResolveAsync(context, cancellationToken) Task~Connectors~
  }
  class TransitionConnectorResolver
  class ITransitionConnectorRepository {
    <<interface>>
    +GetRouteConnectorsAsync(...)
    +GetFlowConnectorsAsync(...)
  }
  class ITransitionRuleValidator {
    <<interface>>
    +ValidateAsync(connector, requirements, cancellationToken) Task~RuleResult~
  }
  class TransitionRuleValidator
  class WorkflowTerminationErrorCatalog {
    <<static>>
    +Get(status) ErrorDescriptor
  }
  class WorkflowTerminationErrorResponseFactory {
    <<static>>
    +Create~T~(result, requestId, field) AppResponses
  }
  class WorkflowTaskTerminationsController

  CompleteWorkflowTaskService --> IWorkflowTerminationPreparationResolver
  IWorkflowTerminationPreparationResolver <|.. WorkflowTerminationPreparationResolver
  IWorkflowTerminationPreparationResolver --> TrustedWorkflowTerminationPreparation
  CompleteWorkflowTaskService --> ITransitionConnectorResolver
  ITransitionConnectorResolver <|.. TransitionConnectorResolver
  TransitionConnectorResolver --> ITransitionConnectorRepository : sólo lectura SCRUM-376
  CompleteWorkflowTaskService --> ITransitionRuleValidator
  ITransitionRuleValidator <|.. TransitionRuleValidator
  WorkflowTaskTerminationsController --> WorkflowTerminationErrorCatalog : estado tipado
  WorkflowTaskTerminationsController --> WorkflowTerminationErrorResponseFactory
  WorkflowTerminationErrorResponseFactory --> WorkflowTerminationErrorCatalog
```

## 4.3 Topología, sesión y unidad de trabajo

```mermaid
classDiagram
  class IWorkflowAtomicTopologyGate {
    <<interface>>
    +ResolveAsync(request, cancellationToken) Task~GateResult~
  }
  class WorkflowAtomicTopologyGate
  class IWorkflowTopologyMetadataReader {
    <<interface>>
    +ReadAsync(connectionString, topology, cancellationToken) Task~Metadata~
  }
  class MySqlWorkflowTopologyMetadataReader
  class WorkflowAtomicTopology
  class IWorkflowTransitionUnitOfWork {
    <<interface>>
    +ExecuteAsync~T~(topology, operation, cancellationToken) Task~T~
  }
  class MySqlWorkflowTransitionUnitOfWork
  class IWorkflowMySqlTransactionSessionFactory {
    <<interface>>
    +OpenAsync(alias, cancellationToken) Task~Session~
  }
  class MySqlWorkflowTransactionSessionFactory
  class IWorkflowMySqlTransactionSession {
    <<interface>>
    +CommitAsync(cancellationToken) Task
    +RollbackAsync(cancellationToken) Task
  }
  class WorkflowTransitionScope {
    +Connection IDbConnection
    +Transaction IDbTransaction
  }

  IWorkflowAtomicTopologyGate <|.. WorkflowAtomicTopologyGate
  WorkflowAtomicTopologyGate --> IWorkflowTopologyMetadataReader
  IWorkflowTopologyMetadataReader <|.. MySqlWorkflowTopologyMetadataReader
  WorkflowAtomicTopologyGate --> WorkflowAtomicTopology
  IWorkflowTransitionUnitOfWork <|.. MySqlWorkflowTransitionUnitOfWork
  MySqlWorkflowTransitionUnitOfWork --> IWorkflowMySqlTransactionSessionFactory
  IWorkflowMySqlTransactionSessionFactory <|.. MySqlWorkflowTransactionSessionFactory
  MySqlWorkflowTransitionUnitOfWork --> IWorkflowMySqlTransactionSession
  MySqlWorkflowTransitionUnitOfWork --> WorkflowTransitionScope : crea uno por ejecución
```

## 4.4 Repositorios que comparten el scope

```mermaid
classDiagram
  class CompleteWorkflowTaskService
  class IWorkflowTransitionUnitOfWork
  class WorkflowTransitionScope
  class IWorkflowIdempotencyRepository {
    <<interface>>
    +ReserveAsync(..., scope, token)
    +CompleteAsync(..., scope, token)
  }
  class WorkflowIdempotencyRepository
  class IWorkflowTaskTransitionRepository {
    <<interface>>
    +LockActiveAsync(..., scope, token)
    +CloseAsync(..., scope, token)
  }
  class WorkflowTaskTransitionRepository
  class IWorkflowSuccessorTaskRepository {
    <<interface>>
    +CreateAsync(instruction, scope, token)
  }
  class WorkflowSuccessorTaskRepository
  class IWorkflowRadicacionTransitionRepository {
    <<interface>>
    +UpdateIfRequiredAsync(topology, transition, scope, token)
  }
  class WorkflowRadicacionTransitionRepository
  class IWorkflowTerminationAuditRepository {
    <<interface>>
    +CreateAsync(audit, scope, token)
  }
  class WorkflowTerminationAuditRepository

  CompleteWorkflowTaskService --> IWorkflowTransitionUnitOfWork
  CompleteWorkflowTaskService --> IWorkflowIdempotencyRepository
  CompleteWorkflowTaskService --> IWorkflowTaskTransitionRepository
  CompleteWorkflowTaskService --> IWorkflowSuccessorTaskRepository
  CompleteWorkflowTaskService --> IWorkflowRadicacionTransitionRepository
  CompleteWorkflowTaskService --> IWorkflowTerminationAuditRepository
  IWorkflowIdempotencyRepository <|.. WorkflowIdempotencyRepository
  IWorkflowTaskTransitionRepository <|.. WorkflowTaskTransitionRepository
  IWorkflowSuccessorTaskRepository <|.. WorkflowSuccessorTaskRepository
  IWorkflowRadicacionTransitionRepository <|.. WorkflowRadicacionTransitionRepository
  IWorkflowTerminationAuditRepository <|.. WorkflowTerminationAuditRepository
  IWorkflowIdempotencyRepository --> WorkflowTransitionScope
  IWorkflowTaskTransitionRepository --> WorkflowTransitionScope
  IWorkflowSuccessorTaskRepository --> WorkflowTransitionScope
  IWorkflowRadicacionTransitionRepository --> WorkflowTransitionScope
  IWorkflowTerminationAuditRepository --> WorkflowTransitionScope
```

Cada repositorio anterior delega en su `Store` MySQL (`IWorkflow*Store`) para SQL
parametrizado. El store tampoco crea conexiones: recibe el mismo scope y devuelve conteos
o identificadores, que el repositorio valida antes de permitir el commit.

## 4.5 Stores MySQL y tablas modificadas

```mermaid
classDiagram
  class WorkflowTransitionScope {
    +Connection IDbConnection
    +Transaction IDbTransaction
  }
  class IWorkflowIdempotencyStore {
    <<interface>>
    +TryReserveAsync(..., scope, token)
    +ReadForUpdateAsync(..., scope, token)
    +CompleteAsync(..., scope, token)
  }
  class DapperCrudWorkflowIdempotencyStore
  class IWorkflowTaskTransitionStore {
    <<interface>>
    +LockActiveAsync(taskId, scope, token)
    +CloseAsync(task, scope, token)
  }
  class DapperCrudWorkflowTaskTransitionStore
  class IWorkflowSuccessorTaskStore {
    <<interface>>
    +InsertStartAsync(instruction, scope, token)
    +InsertActiveStateAsync(taskId, instruction, scope, token)
  }
  class DapperCrudWorkflowSuccessorTaskStore
  class IWorkflowRadicacionTransitionStore {
    <<interface>>
    +UpdateAsync(topology, transition, scope, token)
  }
  class DapperCrudWorkflowRadicacionTransitionStore
  class IWorkflowTerminationAuditStore {
    <<interface>>
    +InsertAsync(audit, scope, token)
  }
  class DapperCrudWorkflowTerminationAuditStore
  class WorkflowIdempotencyTable {
    workflow_terminaciones_idempotencia
  }
  class TaskStateTables {
    estados_tarea_workflow
    inicio_tareas_workflow
  }
  class RadicacionStateTable {
    ra_rad_estados_modulo_radicacion
  }
  class WorkflowAuditTable {
    wf_log_workflow
  }

  IWorkflowIdempotencyStore <|.. DapperCrudWorkflowIdempotencyStore
  IWorkflowTaskTransitionStore <|.. DapperCrudWorkflowTaskTransitionStore
  IWorkflowSuccessorTaskStore <|.. DapperCrudWorkflowSuccessorTaskStore
  IWorkflowRadicacionTransitionStore <|.. DapperCrudWorkflowRadicacionTransitionStore
  IWorkflowTerminationAuditStore <|.. DapperCrudWorkflowTerminationAuditStore
  DapperCrudWorkflowIdempotencyStore --> WorkflowTransitionScope
  DapperCrudWorkflowTaskTransitionStore --> WorkflowTransitionScope
  DapperCrudWorkflowSuccessorTaskStore --> WorkflowTransitionScope
  DapperCrudWorkflowRadicacionTransitionStore --> WorkflowTransitionScope
  DapperCrudWorkflowTerminationAuditStore --> WorkflowTransitionScope
  DapperCrudWorkflowIdempotencyStore --> WorkflowIdempotencyTable
  DapperCrudWorkflowTaskTransitionStore --> TaskStateTables
  DapperCrudWorkflowSuccessorTaskStore --> TaskStateTables
  DapperCrudWorkflowRadicacionTransitionStore --> RadicacionStateTable : namespace confiable por topology
  DapperCrudWorkflowTerminationAuditStore --> WorkflowAuditTable
```

La relación con `WorkflowTransitionScope` es la protección arquitectónica relevante: todos
los stores reciben exactamente los mismos objetos de conexión y transacción. Si cualquiera
retorna un conteo inesperado o lanza excepción, la UoW realiza `ROLLBACK`; ninguno de ellos
puede confirmar una parte del flujo por sí solo.
## Estrategias de terminación

```mermaid
classDiagram
  CompleteWorkflowTaskService --> IWorkflowTerminationStrategyResolver
  IWorkflowTerminationStrategyResolver --> IWorkflowTerminationStrategy
  IWorkflowTerminationStrategy <|.. NormalConnectorTerminationStrategy
  IWorkflowTerminationStrategy <|.. AutomaticTerminationStrategy
  IWorkflowTerminationStrategy <|.. ReassignmentTerminationStrategy
  IWorkflowTerminationStrategy <|.. FinalTerminationStrategy
  NormalConnectorTerminationStrategy --> WorkflowTransitionScope
```
