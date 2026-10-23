# Clases y límites

```mermaid
classDiagram
    CompleteWorkflowTaskCommand --> WorkflowIdempotencyKey : intención independiente
    CompleteWorkflowTaskCommand --> RequestCorrelationContext : RequestId server-only
    WorkflowTerminationPreparationResolver --> WorkflowDocumentRequirementEvaluator
    WorkflowTerminationPreparationResolver --> TrustedWorkflowTerminationPreparation
    CompleteWorkflowTaskService --> TrustedWorkflowTerminationPreparation
    CompleteWorkflowTaskService --> CompleteWorkflowTaskServiceResult
    CompleteWorkflowTaskServiceResult --> WorkflowTerminationDiagnostic
    WorkflowPersistenceFailureException --> WorkflowFailureOperation
    WorkflowTerminationDiagnostics --> WorkflowTerminationDiagnostic : proyección controlada
    WorkflowTerminationErrorResponseFactory --> AppResponses : primer error y Metadata
    WorkflowTerminationErrorResponseFactory --> WorkflowTerminationErrorCatalog
```

La causa del proveedor permanece interna; nunca se vincula un objeto Exception al contrato HTTP. La referencia al contexto representa el origen del RequestId, no una dependencia de Models hacia API.
