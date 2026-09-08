# Secuencia

```mermaid
sequenceDiagram
  participant FE as React
  participant C as ConsultaPreviaRadicadoController
  participant F as ConsultaPreviaRadicadoService
  participant A as ConsultaPreviaRadicadoActionService
  participant D as DetalleService BE-03
  participant E as EstructuraService BE-01
  participant R as Repository detalle/estructura
  participant AR as ActionRepository
  participant U as IRemitDestInternoR

  FE->>C: POST /copiar-datos
  C->>C: valida body, defaulalias, usuarioid
  C->>F: CopiarDatosAsync
  F->>A: CopiarDatosAsync
  A->>D: GetDetalleAsync(origen)
  D->>R: GetDetalleRadicadoAsync
  A->>E: GetEstructuraAsync(destino)
  E->>R: GetEstructuraPlantillaAsync
  A->>A: mapear por canonico y detectar sobrescritura
  opt remitente o destinatario compatible
    A->>AR: GetReferenciasEspecialesOrigenAsync
    AR-->>A: IDs tecnicos del origen
    A->>AR: TerceroExternoExistsAsync
    A->>U: SolicitaEstructuraIdUsuarioGestion
    A->>A: lista blanca y omision segura
  end
  A-->>F: AppResponses payload
  F-->>C: AppResponses payload
  C-->>FE: 200/400/404/409/500
```

