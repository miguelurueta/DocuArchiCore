# Casos de uso

Convención: `EXT:` actor externo; `CODE:` símbolo compilado; `CONCEPT:` regla o resultado no resoluble contra código.

```mermaid
flowchart LR
  EXT[EXT: Usuario autenticado] --> CTRL[CODE: InstrumentosArchivisticosController]
  CTRL --> SVC[CODE: IInstrumentoArchivisticoQueryService]
  SVC --> POL[CODE: IInstrumentoArchivisticoScopePolicy]
  POL --> MGR[CONCEPT: Manager todas las áreas]
  POL --> RES[CONCEPT: Restringido áreas backend]
  MGR --> OUT[CONCEPT: Series TRD o TVD]
  RES --> OUT
```

Respaldo: controller, interfaces de query/policy y decisiones D-01 a D-06 de OpenSpec.
