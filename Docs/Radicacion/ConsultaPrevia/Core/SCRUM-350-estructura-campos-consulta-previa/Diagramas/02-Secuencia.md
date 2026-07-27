# Secuencia

```mermaid
sequenceDiagram
  participant FE as React
  participant API as ConsultaPreviaRadicadoController
  participant S as ConsultaPreviaRadicadoService
  participant E as ConsultaPreviaRadicadoEstructuraService
  participant R as ConsultaPreviaRadicadoEstructuraRepository
  participant DB as Metadata DB

  FE->>API: GET estructura(idPlantilla, tipo)
  API->>API: validar params y claims
  API->>S: GetEstructuraAsync(...)
  S->>E: GetEstructuraAsync(...)
  E->>R: GetCamposEstructuraAsync(query, alias, requestId)
  R->>DB: query parametrizada
  DB-->>R: metadata campos
  R-->>E: modelos internos
  E->>E: normalizar y mapear
  E-->>S: AppResponses<Dto>
  S-->>API: AppResponses<Dto>
  API-->>FE: HTTP 200/400/500
```
