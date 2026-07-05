# Clases

```mermaid
classDiagram
    class ListaDocumentosRadicadosTreeQueryRequestDto {
        string NombreGabinete
        string CampoRadicado
        string Radicado
        string DocumentRelationScope
        bool? EnablePagination
    }

    class ListaDocumentosRadicadosQueryResultDto {
        IReadOnlyList Rows
        int TotalRecords
    }

    class ListaDocumentosRadicadoService {
        SolicitaListaDocumentosRadicadosTreeAsync()
    }

    class ListaDocumentosRadicadosRepository {
        SolicitaDocumentosRelacionadosAsync()
    }

    class QueryOptions {
        Dictionary Filters
        List RawConditions
        Dictionary RawParameters
        int? Limit
        int? Offset
    }

    ListaDocumentosRadicadoService --> ListaDocumentosRadicadosRepository
    ListaDocumentosRadicadosRepository --> QueryOptions
    ListaDocumentosRadicadosRepository --> ListaDocumentosRadicadosQueryResultDto
    ListaDocumentosRadicadosTreeQueryRequestDto --> ListaDocumentosRadicadoService
```
