# Dependencias

```mermaid
classDiagram
  CloseRadicationController --> ICloseRadicationService
  CloseRadicationService ..|> ICloseRadicationService
  CloseRadicationService --> ICloseRadicationRepository
  CloseRadicationService --> RadicationCompletionPolicyRules
  RadicationCompletionPolicyService --> RadicationCompletionPolicyRules
  CloseRadicationRepository ..|> ICloseRadicationRepository
  CloseRadicationRepository --> CloseRadicationTopologyGate
  CloseRadicationRepository --> IDbConnectionFactory
  CloseRadicationRepository --> IDapperCrudTransactionalEngine
```

El comando de cierre no depende del gateway ni del motor de terminación Workflow.
