# Clases y contratos implementados

La convención `CODE:` identifica tipos compilados. No hay actores externos ni conceptos en este diagrama.

```mermaid
classDiagram
  class ListaDocumentosRadicadosOperacionalController
  class IListaDocumentosRadicadosOperacionalService
  class ListaDocumentosRadicadosOperacionalService
  class IContextoDocumentalRadicadoService
  class ContextoDocumentalRadicadoService
  class IContextoDocumentalResolver
  class RadicacionContextResolver
  class WorkflowContextResolver
  class IContextoDocumentalRepository
  class ContextoDocumentalRepository
  class IListaDocumentosRadicadosRepository
  class ListaDocumentosRadicadosRepository
  class IStorageDeleteRestrictionPipeline
  class ListaDocumentosRadicadosTreeQueryRequestDto
  class OperationalDocumentListExecutionResult
  class ListaDocumentosRadicadosQueryResultDto
  ListaDocumentosRadicadosOperacionalController --> IListaDocumentosRadicadosOperacionalService
  ListaDocumentosRadicadosOperacionalService ..|> IListaDocumentosRadicadosOperacionalService
  ListaDocumentosRadicadosOperacionalService --> IContextoDocumentalRadicadoService
  ListaDocumentosRadicadosOperacionalService --> IListaDocumentosRadicadosRepository
  ListaDocumentosRadicadosOperacionalService --> IStorageDeleteRestrictionPipeline
  ListaDocumentosRadicadosOperacionalService --> OperationalDocumentListExecutionResult
  ListaDocumentosRadicadosOperacionalService --> ListaDocumentosRadicadosTreeQueryRequestDto
  ContextoDocumentalRadicadoService ..|> IContextoDocumentalRadicadoService
  ContextoDocumentalRadicadoService --> IContextoDocumentalResolver
  RadicacionContextResolver ..|> IContextoDocumentalResolver
  WorkflowContextResolver ..|> IContextoDocumentalResolver
  RadicacionContextResolver --> IContextoDocumentalRepository
  WorkflowContextResolver --> IContextoDocumentalRepository
  ContextoDocumentalRepository ..|> IContextoDocumentalRepository
  ListaDocumentosRadicadosRepository ..|> IListaDocumentosRadicadosRepository
  IListaDocumentosRadicadosRepository --> ListaDocumentosRadicadosQueryResultDto
```

Símbolos contractuales: `CODE:ListaDocumentosRadicadosTreeQueryRequestDto`, `CODE:OperationalDocumentListExecutionResult` y `CODE:ListaDocumentosRadicadosQueryResultDto` se validan propiedad por propiedad en `diagram-contract.json`.

## Trazabilidad

Las rutas fuente están inventariadas en `../04-Inventario-Tecnico.md`; `Scrum405DocumentationContractTests` comprueba estos tipos sobre los ensamblados compilados.
