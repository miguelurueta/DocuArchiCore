# Estados

```mermaid
stateDiagram-v2
  [*] --> Recibido
  Recibido --> ClaimsInvalidos: falta defaulalias o usuarioid
  Recibido --> ValidandoRequest: claims validos

  ClaimsInvalidos --> Error400: CONSULTA_PREVIA_QUERY_CLAIM_REQUIRED

  ValidandoRequest --> Error400: request null
  ValidandoRequest --> Error400: idPlantilla invalido
  ValidandoRequest --> Error400: tipo invalido
  ValidandoRequest --> Error400: page/pageSize invalido
  ValidandoRequest --> ResolviendoEstructura: request valido

  ResolviendoEstructura --> Error400: plantilla sin estructura
  ResolviendoEstructura --> ValidandoFiltros: estructura disponible

  ValidandoFiltros --> Error400: campo no permitido
  ValidandoFiltros --> Error400: campo invisible
  ValidandoFiltros --> Error400: operador invalido
  ValidandoFiltros --> Error400: fecha invalida
  ValidandoFiltros --> Consultando: filtros y sort validos

  Consultando --> Error500: repository error sanitizado
  Consultando --> SinResultados: total = 0
  Consultando --> ConResultados: rows > 0

  SinResultados --> RespuestaOK: DynamicUiTableDto con rows vacio
  ConResultados --> RespuestaOK: DynamicUiTableDto con rows
  RespuestaOK --> [*]
  Error400 --> [*]
  Error500 --> [*]
```

