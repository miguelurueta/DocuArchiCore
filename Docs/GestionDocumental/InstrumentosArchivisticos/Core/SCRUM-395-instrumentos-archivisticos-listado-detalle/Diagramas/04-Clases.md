# Clases

```mermaid
classDiagram
  InstrumentosArchivisticosController --> IInstrumentoArchivisticoQueryService
  InstrumentoArchivisticoQueryService ..|> IInstrumentoArchivisticoQueryService
  InstrumentoArchivisticoQueryService --> IInstrumentoArchivisticoScopePolicy
  InstrumentoArchivisticoQueryService --> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoScopePolicy ..|> IInstrumentoArchivisticoScopePolicy
  InstrumentoArchivisticoScopePolicy --> ICurrentUserService
  InstrumentoArchivisticoScopePolicy --> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoRepository ..|> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoRepository --> IDapperCrudEngine
  InstrumentoArchivisticoQueryService --> InstrumentoArchivisticoErrorResponseFactory
```

