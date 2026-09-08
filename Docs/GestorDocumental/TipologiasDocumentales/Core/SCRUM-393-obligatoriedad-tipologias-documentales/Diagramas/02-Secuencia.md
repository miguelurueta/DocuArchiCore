# Secuencia
```mermaid
sequenceDiagram
  actor UI
  participant API as Controller
  participant S as Service V2
  participant R as Resolver
  participant Repo as Repository
  participant DB as MySQL
  UI->>API: GET ?versionContrato=2 + JWT
  API->>S: request, aliases, requestId
  S->>R: ResolverAsync
  R-->>S: contexto + idTipoTramite
  S->>Repo: SolicitaDetallePorTramiteAsync
  Repo->>DB: QueryOptions parametrizado
  DB-->>Repo: ID, descripcion, banderas
  S->>Repo: SolicitaPoliticaGlobalAsync
  Repo->>DB: QueryOptions parametrizado
  DB-->>Repo: OBLIGA_LISTA_CHEQUEO
  S-->>API: AppResponses DTO V2 consolidado
  API-->>UI: 200 / 400 / 500
```
