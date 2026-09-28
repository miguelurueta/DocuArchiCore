# Clases

```plantuml
@startuml
class WorkflowTaskTerminationsController {
  +CompleteAsync(long idTarea, CompleteWorkflowTaskRequestDto request, CancellationToken)
}
class CompleteWorkflowTaskService {
  +CompleteAsync(CompleteWorkflowTaskCommand command, CancellationToken)
  -MatchesLockedTask(TransitionResolutionContext context, WorkflowLockedActiveTask task)
  -ResolveEffectiveWorkflowUserId(WorkflowLockedActiveTask task)
}
class WorkflowTerminationPreparationResolver {
  +ResolveAsync(CompleteWorkflowTaskCommand command, CancellationToken)
  -ResolveEffectiveWorkflowUserId(WorkflowTerminationPreparationTask task)
}
interface ITransitionConnectorResolver
interface IWorkflowVirtualDestinationRepository
interface IWorkflowTaskTransitionRepository
interface IWorkflowSuccessorTaskRepository

WorkflowTaskTerminationsController --> CompleteWorkflowTaskService
CompleteWorkflowTaskService --> WorkflowTerminationPreparationResolver
WorkflowTerminationPreparationResolver --> ITransitionConnectorResolver
WorkflowTerminationPreparationResolver --> IWorkflowVirtualDestinationRepository
CompleteWorkflowTaskService --> IWorkflowTaskTransitionRepository
CompleteWorkflowTaskService --> IWorkflowSuccessorTaskRepository
@enduml
```

Convencion:

- Clases sin estereotipo: codigo propio revisado.
- Interfaces: puertos existentes.
- No se representan tablas como clases.

