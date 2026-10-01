# Clases

```mermaid
classDiagram
  WorkflowTaskTerminationsController --> CompleteWorkflowTaskService
  CompleteWorkflowTaskService --> WorkflowTerminationPreparationResolver
  CompleteWorkflowTaskService --> IWorkflowStateRepository
  CompleteWorkflowTaskService --> IWorkflowIdempotencyRepository
  CompleteWorkflowTaskService --> IWorkflowTerminationAuditRepository
  WorkflowTerminationPreparationResolver --> IWorkflowActivityMetadataRepository
```

