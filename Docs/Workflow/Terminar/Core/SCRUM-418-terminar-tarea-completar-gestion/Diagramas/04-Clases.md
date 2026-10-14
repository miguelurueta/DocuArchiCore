# Clases

```mermaid
classDiagram
  RadicationCompletionPolicyController --> WorkflowTerminationPolicyGateway
  WorkflowTaskTerminationsController --> CompleteWorkflowTaskService
  WorkflowTerminationPolicyGateway --> WorkflowManagedDestinationResolver
  WorkflowManagedDestinationResolver --> WorkflowManagedDestinationRepository
  WorkflowTerminationPreparationResolver --> WorkflowManagedDestinationResolver
  WorkflowTerminationPreparationResolver --> ManagedDestinationPreviewTokenService
  CompleteWorkflowTaskService --> WorkflowSuccessorTaskRepository
  CompleteWorkflowTaskService --> WorkflowRadicacionTransitionRepository
  WorkflowManagedDestinationResolver --> ManagedDestinationModels
```
