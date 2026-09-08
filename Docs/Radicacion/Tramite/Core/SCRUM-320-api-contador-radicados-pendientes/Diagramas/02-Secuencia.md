# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as RadicacionPendientesController
    participant S as RadicacionPendientesContadorService
    participant R as RadicacionPendientesContadorRepository
    participant DB as Base de datos

    FE->>API: GET /api/radicacion/pendientes/contador
    API->>API: Validar defaulalias y usuarioid
    API->>S: SolicitaTotalPendientes(usuarioid, alias, requestId)
    S->>S: Resolver usuario radicador
    S->>S: Resolver plantilla default
    S->>R: SolicitaTotalPendientes(plantilla, usuarioRadicador, alias)
    R->>DB: SELECT COUNT(*) estado=1
    DB-->>R: TotalPendientes
    R-->>S: AppResponses<int>
    S-->>API: AppResponses<RadicacionPendientesContadorDto>
    API-->>FE: 200 OK
```
