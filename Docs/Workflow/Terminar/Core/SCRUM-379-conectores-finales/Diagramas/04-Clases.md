# Clases y contratos principales

```mermaid
classDiagram
  class WorkflowTaskTerminationsController
  class CompleteWorkflowTaskRequestDto
  class CompleteWorkflowTaskResponseDto
  class CompleteWorkflowTaskService
  class WorkflowTerminationPreparationResolver
  class IWorkflowActivityMetadataRepository
  class IWorkflowStateRepository
  class WorkflowSuccessorTaskRepository
  class IWorkflowIdempotencyRepository
  class IWorkflowTerminationAuditRepository
  WorkflowTaskTerminationsController --> CompleteWorkflowTaskRequestDto
  WorkflowTaskTerminationsController --> CompleteWorkflowTaskResponseDto
  WorkflowTaskTerminationsController --> CompleteWorkflowTaskService
  CompleteWorkflowTaskService --> WorkflowTerminationPreparationResolver
  WorkflowTerminationPreparationResolver --> IWorkflowActivityMetadataRepository
  CompleteWorkflowTaskService --> IWorkflowStateRepository
  WorkflowSuccessorTaskRepository ..|> IWorkflowStateRepository
  CompleteWorkflowTaskService --> IWorkflowIdempotencyRepository
  CompleteWorkflowTaskService --> IWorkflowTerminationAuditRepository
```

Símbolos verificados por contrato: `CODE:CompleteWorkflowTaskRequestDto`, `CODE:CompleteWorkflowTaskResponseDto` y `CODE:WorkflowSuccessorTaskRepository`.

<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowSuccessorTaskRepository.CreateAsync(System.Int64,MiApp.Repository.Repositorio.Workflow.Terminar.TrustedWorkflowSuccessorInstruction,MiApp.Repository.Repositorio.Workflow.Terminar.WorkflowTransitionScope,System.Threading.CancellationToken) : System.Threading.Tasks.Task<System.Int64> -->

Las relaciones muestran dependencias de ejecución. `WorkflowSuccessorTaskRepository` implementa tanto el contrato histórico Normal como `IWorkflowStateRepository`; Final usa `CreateStateAsync`, no `CreateAsync`.
