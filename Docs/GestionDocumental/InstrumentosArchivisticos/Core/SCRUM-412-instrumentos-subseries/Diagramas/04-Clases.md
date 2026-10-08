# Clases y dependencias

## Convención

- `[CODE]`: tipo compilado y resuelto por nombre completo desde su assembly.
- `[EXTERNAL]`: actor/sistema externo, excluido de resolución; no aparece aquí.
- `[CONCEPT]`: elemento explicativo sin tipo; no aparece aquí.
- `..|>`: implementación de interfaz; `-->`: dependencia; `--|>`: herencia.

```mermaid
classDiagram
  class Controller[CODE: InstrumentosArchivisticosController]
  class QueryInterface[CODE: IInstrumentoArchivisticoQueryService]
  class QueryService[CODE: InstrumentoArchivisticoQueryService]
  class ScopeInterface[CODE: IInstrumentoArchivisticoScopePolicy]
  class ScopePolicy[CODE: InstrumentoArchivisticoScopePolicy]
  class RepositoryInterface[CODE: IInstrumentoArchivisticoRepository]
  class Repository[CODE: InstrumentoArchivisticoRepository]
  class SubSerieRow[CODE: InstrumentoArchivisticoSubSerieRow]
  class SubSerieDto[CODE: InstrumentoArchivisticoSubSerieDto]
  QueryService ..|> QueryInterface
  ScopePolicy ..|> ScopeInterface
  Repository ..|> RepositoryInterface
  Controller --> QueryInterface
  QueryService --> ScopeInterface
  QueryService --> RepositoryInterface
  RepositoryInterface --> SubSerieRow
  QueryService --> SubSerieDto
```

Las firmas operativas se fijan en el diagrama de secuencia. Este diagrama no afirma herencia entre row models y DTOs: el servicio realiza un mapeo explícito.
