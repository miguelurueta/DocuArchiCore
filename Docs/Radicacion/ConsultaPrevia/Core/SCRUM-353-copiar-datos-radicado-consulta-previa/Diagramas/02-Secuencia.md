# Secuencia

```mermaid
sequenceDiagram
  participant FE as React
  participant C as ConsultaPreviaRadicadoController
  participant F as ConsultaPreviaRadicadoService
  participant A as ConsultaPreviaRadicadoActionService
  participant D as DetalleService BE-03
  participant E as EstructuraService BE-01
  participant R as Repository existente

  FE->>C: POST /copiar-datos
  C->>C: valida body, defaulalias, usuarioid
  C->>F: CopiarDatosAsync
  F->>A: CopiarDatosAsync
  A->>D: GetDetalleAsync(origen)
  D->>R: GetDetalleRadicadoAsync
  A->>E: GetEstructuraAsync(destino)
  E->>R: GetEstructuraPlantillaAsync
  A->>A: mapear por canonico y detectar sobrescritura
  A-->>F: AppResponses payload
  F-->>C: AppResponses payload
  C-->>FE: 200/400/404/409/500
```

