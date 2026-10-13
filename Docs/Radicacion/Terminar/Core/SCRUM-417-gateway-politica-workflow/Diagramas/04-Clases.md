# Clases

```mermaid
classDiagram
    class RadicationCompletionPolicyController
    class RadicationCompletionPolicyService
    class IWorkflowTerminationPolicyGateway
    class WorkflowTerminationPolicyGateway
    class IWorkflowPreviewAuthorizationService
    class IWorkflowTaskPreviewRepository
    class IWorkflowRadicacionPreparationRepository
    class IWorkflowManagedDestinationResolver
    RadicationCompletionPolicyController --> RadicationCompletionPolicyService
    RadicationCompletionPolicyService --> IWorkflowTerminationPolicyGateway
    IWorkflowTerminationPolicyGateway <|.. WorkflowTerminationPolicyGateway
    WorkflowTerminationPolicyGateway --> IWorkflowPreviewAuthorizationService
    WorkflowTerminationPolicyGateway --> IWorkflowTaskPreviewRepository
    WorkflowTerminationPolicyGateway --> IWorkflowRadicacionPreparationRepository
    WorkflowTerminationPolicyGateway --> IWorkflowManagedDestinationResolver
```
