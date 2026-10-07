# Clases

```mermaid
classDiagram
  InstrumentosArchivisticosController --> IInstrumentoArchivisticoQueryService
  InstrumentoArchivisticoQueryService --> IInstrumentoArchivisticoScopePolicy
  InstrumentoArchivisticoQueryService --> IInstrumentoArchivisticoRepository
  InstrumentoArchivisticoQueryService --> InstrumentoArchivisticoSubSerieDto
```
