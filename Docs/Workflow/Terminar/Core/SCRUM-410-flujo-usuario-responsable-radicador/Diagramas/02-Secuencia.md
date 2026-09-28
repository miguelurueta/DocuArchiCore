# Secuencia

```plantuml
@startuml
actor Cliente
participant "WorkflowTaskTerminationsController\nCompleteAsync(long, CompleteWorkflowTaskRequestDto, CancellationToken)" as Controller
participant "CompleteWorkflowTaskService\nCompleteAsync(CompleteWorkflowTaskCommand, CancellationToken)" as Service
participant "WorkflowTerminationPreparationResolver\nResolveAsync(CompleteWorkflowTaskCommand, CancellationToken)" as Prep
participant "ITransitionConnectorResolver\nResolveAsync(TransitionResolutionContext, CancellationToken)" as Connectors
participant "IWorkflowVirtualDestinationRepository\nResolveAsync(kind, taskId, routeId, wfAlias, daAlias, token)" as Virtual
participant "IWorkflowTaskTransitionRepository\nLockActiveAsync(...)" as Lock
participant "IWorkflowSuccessorTaskRepository\nCreateAsync(...)" as Successor

Cliente -> Controller: POST /api/workflow/tareas/{idTarea}/terminaciones
Controller -> Service: CompleteAsync(command, token)
Service -> Prep: ResolveAsync(command, token)
Prep -> Prep: ResolveEffectiveWorkflowUserId(task)
alt usuario efectivo invalido
  Prep --> Service: AccessDenied
  Service --> Controller: 403
else usuario valido
  Prep -> Connectors: ResolveAsync(context, token)
  Prep -> Virtual: ResolveAsync(kind, taskId, routeId, wfAlias, daAlias, token)
  alt responsable no resoluble
    Prep --> Service: ManagedDestinationUnavailable
    Service --> Controller: 409
  else responsable listo
    Prep --> Service: Ready(successor)
    Service -> Lock: LockActiveAsync(taskId, tokenVersion, scope, token)
    Service -> Service: ResolveEffectiveWorkflowUserId(lockedTask)
    Service -> Successor: CreateAsync(taskId, successor, scope, token)
    Service --> Controller: Completed
  end
end
@enduml
```

