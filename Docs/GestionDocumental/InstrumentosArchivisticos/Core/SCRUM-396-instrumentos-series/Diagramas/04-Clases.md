# Clases y dependencias

Convención: cada nodo `CODE:` corresponde a tipo compilado declarado en el contrato.

```mermaid
classDiagram
  class InstrumentosArchivisticosController[CODE: InstrumentosArchivisticosController]
  class IInstrumentoArchivisticoQueryService[CODE: IInstrumentoArchivisticoQueryService]
  class InstrumentoArchivisticoQueryService[CODE: InstrumentoArchivisticoQueryService]
  class IInstrumentoArchivisticoScopePolicy[CODE: IInstrumentoArchivisticoScopePolicy]
  class InstrumentoArchivisticoScopePolicy[CODE: InstrumentoArchivisticoScopePolicy]
  class IInstrumentoArchivisticoRepository[CODE: IInstrumentoArchivisticoRepository]
  class InstrumentoArchivisticoRepository[CODE: InstrumentoArchivisticoRepository]
  class IDapperCrudEngine[CODE: IDapperCrudEngine]
  class InstrumentoArchivisticoSerieDto[CODE: InstrumentoArchivisticoSerieDto]
  class InstrumentoArchivisticoSerieRow[CODE: InstrumentoArchivisticoSerieRow]
  class InstrumentoArchivisticoScope[CODE: InstrumentoArchivisticoScope]
  class ICurrentUserService[CODE: ICurrentUserService]
  InstrumentosArchivisticosController --> IInstrumentoArchivisticoQueryService
  InstrumentosArchivisticosController --> ICurrentUserService
  InstrumentoArchivisticoQueryService ..|> IInstrumentoArchivisticoQueryService
  InstrumentoArchivisticoQueryService --> IInstrumentoArchivisticoScopePolicy
  InstrumentoArchivisticoQueryService --> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoQueryService --> InstrumentoArchivisticoSerieDto
  InstrumentoArchivisticoScopePolicy ..|> IInstrumentoArchivisticoScopePolicy
  InstrumentoArchivisticoScopePolicy --> ICurrentUserService
  InstrumentoArchivisticoScopePolicy --> InstrumentoArchivisticoScope
  InstrumentoArchivisticoScopePolicy --> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoRepository ..|> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoRepository --> IDapperCrudEngine
  InstrumentoArchivisticoRepository --> InstrumentoArchivisticoSerieRow
```
