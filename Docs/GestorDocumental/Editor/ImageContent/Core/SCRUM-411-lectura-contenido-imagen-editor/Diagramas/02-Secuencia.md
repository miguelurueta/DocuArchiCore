# Secuencia

```mermaid
sequenceDiagram
    participant F as Frontend
    participant C as Controller
    participant S as Service
    participant R as Repository
    participant D as DB empresa
    F->>C: GET /images/{uid}/content + Bearer
    C->>C: validar JWT/defaulalias
    C->>S: GetAsync(uid, alias)
    S->>S: normalizar UID
    S->>R: GetActiveByUidAsync
    R->>D: QueryOptions UID + DeletedAt IS NULL
    D-->>R: 0..2 filas
    R-->>S: resultado tipado
    S-->>C: bytes/MIME o error
    C-->>F: 200 binario / 304 / AppResponses error
```
