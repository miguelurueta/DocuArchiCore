# Secuencia

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant API as ListaDocumentosRadicadoController
    participant SVC as ListaDocumentosRadicadoService
    participant REP as ListaDocumentosRadicadosRepository
    participant DB as Gabinete + ra_anexos_respuesta

    UI->>API: POST /query
    API->>API: Valida claims
    API->>SVC: SolicitaListaDocumentosRadicadosTreeAsync
    SVC->>SVC: Valida request y scope
    SVC->>REP: SolicitaDocumentosRelacionadosAsync
    REP->>DB: QueryOptions con filtros y scope
    alt EnablePagination true
        REP->>DB: Consulta total real sin Limit/Offset
    end
    REP-->>SVC: Rows + TotalRecords
    SVC-->>API: AppResponses<object>
    API-->>UI: 200 OK o 400 validation
```
