# Clases y responsabilidades

```mermaid
classDiagram
  class ListaDocumentosRadicadosTreeQueryRequestDto {
    +SourceModule string
  }
  class ListaDocumentosRadicadoService {
    +SolicitaListaDocumentosRadicadosTreeAsync()
    -MapRows()
  }
  class DeleteSourceModuleCatalog {
    +TryNormalize()
  }
  ListaDocumentosRadicadoService --> ListaDocumentosRadicadosTreeQueryRequestDto
  ListaDocumentosRadicadoService --> DeleteSourceModuleCatalog
```
