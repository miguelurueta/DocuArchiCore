# Clases y componentes implementados

Convención: todos los elementos llevan `CODE:` y deben resolverse mediante metadatos compilados; no hay actores externos ni conceptos.

```mermaid
classDiagram
  class InstrumentosArchivisticosController["CODE: InstrumentosArchivisticosController"]
  class IInstrumentoArchivisticoQueryService["CODE: IInstrumentoArchivisticoQueryService"]
  class InstrumentoArchivisticoQueryService["CODE: InstrumentoArchivisticoQueryService"]
  class IInstrumentoArchivisticoScopePolicy["CODE: IInstrumentoArchivisticoScopePolicy"]
  class InstrumentoArchivisticoScopePolicy["CODE: InstrumentoArchivisticoScopePolicy"]
  class IInstrumentoArchivisticoRepository["CODE: IInstrumentoArchivisticoRepository"]
  class InstrumentoArchivisticoRepository["CODE: InstrumentoArchivisticoRepository"]
  class IDapperCrudEngine["CODE: IDapperCrudEngine"]
  class ICurrentUserService["CODE: ICurrentUserService"]
  class InstrumentoArchivisticoDto["CODE: InstrumentoArchivisticoDto"]
  class InstrumentoArchivisticoDetalleDto["CODE: InstrumentoArchivisticoDetalleDto"]
  class InstrumentoArchivisticoErrorResponseFactory["CODE: InstrumentoArchivisticoErrorResponseFactory"]
  InstrumentosArchivisticosController --> IInstrumentoArchivisticoQueryService
  InstrumentosArchivisticosController --> ICurrentUserService
  InstrumentoArchivisticoQueryService ..|> IInstrumentoArchivisticoQueryService
  InstrumentoArchivisticoQueryService --> IInstrumentoArchivisticoScopePolicy
  InstrumentoArchivisticoQueryService --> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoQueryService --> InstrumentoArchivisticoDto
  InstrumentoArchivisticoQueryService --> InstrumentoArchivisticoDetalleDto
  InstrumentoArchivisticoQueryService --> InstrumentoArchivisticoErrorResponseFactory
  InstrumentoArchivisticoScopePolicy ..|> IInstrumentoArchivisticoScopePolicy
  InstrumentoArchivisticoScopePolicy --> ICurrentUserService
  InstrumentoArchivisticoScopePolicy --> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoRepository ..|> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoRepository --> IDapperCrudEngine
  InstrumentoArchivisticoDetalleDto --|> InstrumentoArchivisticoDto
```

Trazabilidad: `diagram-contract.json` enumera tipos y assemblies; las rutas exactas están en `../10-Inventario-Tecnico.md`.
