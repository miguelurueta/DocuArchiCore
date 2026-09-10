# Estados

```mermaid
stateDiagram-v2
  [*] --> RequestReceived
  RequestReceived --> ClaimsValidated: Authorize and ValidateClaim
  RequestReceived --> Unauthorized: no token
  ClaimsValidated --> RequestValidated: Radicado and alias validos
  ClaimsValidated --> InvalidRequest: claims invalidos
  RequestValidated --> SourceValidated: source module valido
  RequestValidated --> InvalidSource: source invalido
  SourceValidated --> ResolveRadicacion: ResolutionSource RADICACION
  SourceValidated --> ResolveWorkflow: ResolutionSource WORKFLOW
  ResolveRadicacion --> ContextRepository: ResolveRadicacionAsync
  ResolveWorkflow --> ContextRepository: ResolveWorkflowAsync
  ContextRepository --> NotFound: no hay candidatos
  ContextRepository --> Ambiguous: candidatos multiples
  ContextRepository --> WorkflowMismatch: radicado y tarea no coinciden
  ContextRepository --> ValidateRelationMetadata: candidato unico
  ValidateRelationMetadata --> ConfigurationInvalid: falta campo relacional
  ValidateRelationMetadata --> ContextReady: metadata valida
  ContextReady --> ListRequestValidated: POST query
  ListRequestValidated --> ContextReadyAgain: RevalidateContextAsync
  ListRequestValidated --> InvalidRequest: scope o paginacion invalidos
  ContextReadyAgain --> QueryOptionsBuilt: repository y whitelist
  QueryOptionsBuilt --> DocumentsRead: DapperCrudEngine GetAllAsync
  DocumentsRead --> ResponseReady: MapRows y solo lectura
  Unauthorized --> [*]
  InvalidRequest --> [*]
  InvalidSource --> [*]
  NotFound --> [*]
  Ambiguous --> [*]
  WorkflowMismatch --> [*]
  ConfigurationInvalid --> [*]
  ResponseReady --> [*]
```
