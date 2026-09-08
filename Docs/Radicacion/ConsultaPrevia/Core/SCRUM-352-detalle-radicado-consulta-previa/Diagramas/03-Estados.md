# Estados

```mermaid
stateDiagram-v2
  [*] --> RequestRecibido
  RequestRecibido --> RequestInvalido: radicado/idPlantilla/tipo invalido
  RequestRecibido --> ClaimsInvalidos: falta claim
  RequestRecibido --> EstructuraResuelta
  EstructuraResuelta --> RadicadoNoEncontrado: sin fila
  EstructuraResuelta --> DetalleConstruido: fila encontrada
  DetalleConstruido --> [*]
  RequestInvalido --> [*]
  ClaimsInvalidos --> [*]
  RadicadoNoEncontrado --> [*]
```

