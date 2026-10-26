# Clases y responsabilidades

```mermaid
classDiagram
  PreparacionRespuestaController --> IPreparacionRespuestaService
  PreparacionRespuestaService ..|> IPreparacionRespuestaService
  PreparacionRespuestaService --> IPreparacionRespuestaRepository
  PreparacionRespuestaService --> IPoliticaPreparacionRespuesta
  PreparacionRespuestaService --> PreparacionRespuestaDto
  PreparacionRespuestaRepository ..|> IPreparacionRespuestaRepository
  PreparacionRespuestaRepository --> IDapperCrudEngine
  PoliticaPreparacionRespuesta ..|> IPoliticaPreparacionRespuesta
  PreparacionRespuestaService --> PreparacionRespuestaErrorResponseFactory
```
