```mermaid
sequenceDiagram
  participant FE as React
  participant API as PlantillaRadicacionController
  participant S as AsignacionCamposValidacionDinamicaService
  participant R as Repositories
  participant DB as MySQL
  FE->>API: POST /validacion-dinamica/asignar-campos
  API->>API: valida claim defaulalias
  API->>S: AsignarCamposAsync
  S->>R: script activo
  R->>DB: ra_script_actividades
  S->>R: relacion fuente/destino
  R->>DB: rel_campos_val_radic
  S->>R: datos fuente y detalle destino
  R->>DB: plantilla_validacion / detalle_plantilla_radicado
  S-->>API: AppResponses
  API-->>FE: 200 o 400/500
```
