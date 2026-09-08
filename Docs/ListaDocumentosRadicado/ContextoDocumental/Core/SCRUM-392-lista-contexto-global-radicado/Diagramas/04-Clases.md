# Clases

```mermaid
classDiagram
  class ContextoDocumentalRadicadoController
  class ContextoDocumentalRadicadoQueryDto
  class ContextoDocumentalRadicadoDto
  class IContextoDocumentalRadicadoService
  class ContextoDocumentalRadicadoService
  class IContextoDocumentalResolver
  class RadicacionResolver
  class WorkflowResolver
  class IContextoDocumentalRepository
  class ContextoDocumentalRepository
  class ContextoDocumentalPolicyCatalog
  class ListaDocumentosRadicadoService
  ContextoDocumentalRadicadoController --> IContextoDocumentalRadicadoService
  ContextoDocumentalRadicadoController --> ContextoDocumentalRadicadoQueryDto
  ContextoDocumentalRadicadoService --> ContextoDocumentalRadicadoDto
  ContextoDocumentalRadicadoService --> IContextoDocumentalResolver
  IContextoDocumentalResolver <|.. RadicacionResolver
  IContextoDocumentalResolver <|.. WorkflowResolver
  RadicacionResolver --> IContextoDocumentalRepository
  WorkflowResolver --> IContextoDocumentalRepository
  IContextoDocumentalRepository <|.. ContextoDocumentalRepository
  ContextoDocumentalRepository --> ContextoDocumentalPolicyCatalog
  ListaDocumentosRadicadoService --> ContextoDocumentalPolicyCatalog
```
