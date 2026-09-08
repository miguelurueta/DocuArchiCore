# Secuencia

```mermaid
sequenceDiagram
  participant FE as Frontend Radicacion
  participant API as RadicacionPendientesController
  participant S as RadicacionPendienteEstadoActivoService
  participant U as RemitDestInternoR
  participant P as SystemPlantillaRadicadoR
  participant R as RadicacionPendienteEstadoActivoRepository
  participant DB as MySQL

  FE->>API: GET /api/radicacion/pendientes/estado-activo
  API->>API: Valida defaulalias y usuarioid
  API->>S: SolicitaEstadoActivo(usuarioid, alias, requestId)
  S->>U: Resuelve usuario radicador
  S->>P: Resuelve plantilla default
  S->>R: Consulta estado=0
  R->>DB: QueryOptions parametrizado
  DB-->>R: Activos maximo 2
  R-->>S: Rows
  S-->>API: AppResponses<Dto>
  API-->>FE: 200 OK
```
