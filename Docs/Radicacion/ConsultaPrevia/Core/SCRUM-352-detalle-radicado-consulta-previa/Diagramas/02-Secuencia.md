# Secuencia

```mermaid
sequenceDiagram
  participant FE as React
  participant API as ConsultaPreviaRadicadoController
  participant S as ConsultaPreviaRadicadoDetalleService
  participant E as EstructuraService
  participant R as ConsultaPreviaRadicadoRepository
  participant DB as MySQL
  FE->>API: GET /{radicado}/detalle?idPlantilla&tipo
  API->>API: valida JWT claims
  API->>S: GetDetalleAsync
  S->>E: GetEstructuraAsync
  E-->>S: campos visibles
  S->>R: GetDetalleRadicadoAsync
  R->>DB: QueryOptions parametrizado
  DB-->>R: fila rad_gestion
  R-->>S: DetalleResult
  S-->>API: AppResponses detalle
  API-->>FE: 200/400/404/500
```

