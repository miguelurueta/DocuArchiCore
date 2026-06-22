# Secuencia

```mermaid
sequenceDiagram
    participant C as Consumer
    participant Api as RespuestaHistoricalContextController
    participant S as RespuestaHistoricalContextService
    participant R as RespuestaHistoricalContextReadRepository
    participant DB as Read Model

    C->>Api: POST contexto-historico
    Api->>Api: validar defaulalias y usuarioid
    Api->>S: GetContextAsync
    S->>S: validar filtros y limites
    S->>R: SearchContextAsync
    R->>DB: QueryOptions context index
    DB-->>R: respuestas historicas
    S->>R: SearchDocumentsAsync
    R->>DB: QueryOptions document index
    DB-->>R: documentos preparados
    S-->>Api: AppResponses
    Api-->>C: 200/400 AppResponses
```
