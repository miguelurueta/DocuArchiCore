# Secuencia

```mermaid
sequenceDiagram
  participant C as Controller
  participant S as Service
  participant R as Repository
  participant DB as Read Model
  C->>C: valida defaulalias, usuarioid, requestId
  C->>S: GetContextAsync(request, alias, usuarioId, requestId)
  S->>S: valida filtros y limites
  S->>R: SearchContextAsync(query)
  R->>DB: QueryOptions context_index
  S->>R: SearchDocumentsAsync(ids, query)
  R->>DB: QueryOptions document_index
  S->>S: build fuentes, coverage, warnings
  S-->>C: AppResponses<ResponseDto>
```
