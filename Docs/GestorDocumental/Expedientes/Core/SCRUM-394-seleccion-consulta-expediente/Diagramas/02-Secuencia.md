# Secuencia
```mermaid
sequenceDiagram
 participant UI
 participant API
 participant Service
 participant Repo
 participant DB
 UI->>API: JWT + solicitud
 API->>Service: DTO + alias + requestId
 Service->>Repo: consulta validada
 Repo->>DB: QueryOptions parametrizado
 DB-->>Repo: filas
 Repo-->>Service: DTO normalizado
 Service-->>API: AppResponses
 API-->>UI: HTTP JSON
```
