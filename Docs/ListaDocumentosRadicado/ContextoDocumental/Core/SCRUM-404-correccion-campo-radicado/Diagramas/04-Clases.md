# Clases

```mermaid
classDiagram
  class ListaDocumentosRadicadoController {
    +Query(request, cancellationToken)
  }
  class ListaDocumentosRadicadoTreeQueryRequestDto {
    +string Radicado
    +string ResolutionSource
    +string Tipo
    +int? IdRutaWorkflow
    +int? IdTareaWorkflow
    +string SourceModule
    +string DocumentRelationScope
    +string? NombreGabinete legacy
    +string? CampoRadicado legacy
  }
  class ListaDocumentosRadicadoService {
    +SolicitaListaDocumentosRadicadosTreeAsync()
  }
  class ContextoDocumentalService {
    +ResolveAsync()
  }
  class IContextoDocumentalResolver {
    <<interface>>
    +Source
    +ResolveAsync()
  }
  class RadicacionContextoDocumentalResolver
  class WorkflowContextoDocumentalResolver
  class ContextoDocumentalPolicyCatalog {
    +DocumentRelationField policy
    +DocumentsOnlyScope = documentsOnly
  }
  class IContextoDocumentalRepository {
    <<interface>>
    +ResolveRadicacionAsync()
    +ResolveWorkflowAsync()
    +HasRelationFieldAsync()
  }
  class ContextoDocumentalRadicadoController {
    +Get(radicado, query, cancellationToken)
  }
  class IClaimValidationService {
    <<interface>>
    +ValidateClaim()
  }
  class IListaDocumentosRadicadosRepository {
    <<interface>>
    +QueryAsync()
  }
  class IDapperCrudEngine {
    <<interface>>
    +GetAllAsync QueryOptions
  }
  class ListaDocumentosRadicadosTreeActionRequestDto {
    +string ActionId
    +string RowId
    +object Payload
  }
  ListaDocumentosRadicadoController --> ListaDocumentosRadicadosTreeQueryRequestDto
  ListaDocumentosRadicadoController --> ListaDocumentosRadicadoService
  ContextoDocumentalRadicadoController --> IClaimValidationService
  ContextoDocumentalRadicadoController --> ContextoDocumentalService
  ListaDocumentosRadicadoService --> ContextoDocumentalService
  ContextoDocumentalService o--> IContextoDocumentalResolver
  RadicacionContextoDocumentalResolver ..|> IContextoDocumentalResolver
  WorkflowContextoDocumentalResolver ..|> IContextoDocumentalResolver
  ContextoDocumentalService --> IContextoDocumentalRepository
  ListaDocumentosRadicadoService --> IListaDocumentosRadicadosRepository
  IListaDocumentosRadicadosRepository --> IDapperCrudEngine
  ContextoDocumentalService --> ContextoDocumentalPolicyCatalog
  ListaDocumentosRadicadoService --> ContextoDocumentalPolicyCatalog
```
