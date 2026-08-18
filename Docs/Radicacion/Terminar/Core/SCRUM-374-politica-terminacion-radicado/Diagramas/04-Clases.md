# Clases y puertos

```mermaid
classDiagram
  class RadicationCompletionPolicyController
  class IRadicationCompletionPolicyService
  class RadicationCompletionPolicyService
  class IRadicationCompletionPolicyRepository
  class IWorkflowTerminationPolicyGateway
  class UnavailableWorkflowTerminationPolicyGateway
  class RadicationCompletionPolicyDto
  RadicationCompletionPolicyController --> IRadicationCompletionPolicyService
  IRadicationCompletionPolicyService <|.. RadicationCompletionPolicyService
  RadicationCompletionPolicyService --> IRadicationCompletionPolicyRepository
  RadicationCompletionPolicyService --> IWorkflowTerminationPolicyGateway
  IWorkflowTerminationPolicyGateway <|.. UnavailableWorkflowTerminationPolicyGateway
  RadicationCompletionPolicyService --> RadicationCompletionPolicyDto
```
