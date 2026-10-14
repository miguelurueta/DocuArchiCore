# Secuencia

```mermaid
sequenceDiagram
  actor UI
  participant API
  participant Service
  participant Repo
  participant DA
  participant WF
  UI->>API: GET política
  API->>Service: ResolveAsync
  Service->>Repo: respuesta y destino
  Repo->>DA: ID_REMIT_DEST_INT
  Repo->>WF: usuario/grupo/actividad
  API-->>UI: etiqueta + token
  UI->>API: POST terminación + idempotency key
  API->>Service: validar/recalcular/commit
  Service->>WF: cerrar + sucesora + auditoría
  Service->>DA: estado 0 -> 2
  API-->>UI: AppResponses success
```
