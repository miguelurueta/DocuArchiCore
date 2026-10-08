# Estados de la consulta de subseries

## Convención

- `[CODE]`: el estado representa una rama implementada por `InstrumentoArchivisticoQueryService`.
- `[EXTERNAL]`: actor o dependencia externa; no aparece en este diagrama.
- `[CONCEPT]`: resultado HTTP/conceptual, no símbolo compilado.

```mermaid
stateDiagram-v2
  [*] --> ValidarIds
  ValidarIds --> Error400: [CONCEPT] idInstrumento o idSerie no positivo
  ValidarIds --> ResolverScope: [CODE] identificadores validos
  ResolverScope --> Error403: [CONCEPT] UnauthorizedAccessException
  ResolverScope --> ValidarInstrumento: [CODE] scope resuelto
  ValidarInstrumento --> Error404Instrumento: [CONCEPT] ausente o fuera de organigrama
  ValidarInstrumento --> ValidarSerie: [CODE] instrumento visible
  ValidarSerie --> Error404Serie: [CONCEPT] ausente o fuera de areas
  ValidarSerie --> ConsultarSubseries: [CODE] serie visible
  ConsultarSubseries --> Error500: [CONCEPT] excepcion no autorizacion
  ConsultarSubseries --> Exito200: [CODE] mapeo y orden completados
  Error400 --> [*]
  Error403 --> [*]
  Error404Instrumento --> [*]
  Error404Serie --> [*]
  Error500 --> [*]
  Exito200 --> [*]
```

Las subseries inactivas o no públicas no producen error: permanecen en el resultado con `seleccionable=false`. Una relación válida sin filas produce `200` y una lista vacía.
