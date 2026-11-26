# Clases y contratos implementados

Alcance base SCRUM-405/SCRUM-407, conservado como antecedente. Para los cinco resolutores y menú ampliado ver [diagrama vigente SCRUM-503](../../SCRUM-503-listado-documental-permisos-acciones/Diagramas/04-Clases.md), [inventario actual](../../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md) y [contrato](../05-Contratos-Api.md). Esta actualización no atribuye los resultados históricos a la ampliación.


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
