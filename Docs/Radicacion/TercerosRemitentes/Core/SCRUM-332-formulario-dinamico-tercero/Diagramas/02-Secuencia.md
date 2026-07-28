# Secuencia

```mermaid
sequenceDiagram
  participant UI as Frontend
  participant C as Controller
  participant S as Service
  participant R as Repository
  participant DB as MySQL

  UI->>C: POST formulario
  C->>C: valida defaulalias
  C->>S: ObtenerFormularioAsync
  S->>R: SolicitaScriptFormularioAsync
  R->>DB: ra_script_actividades + relacion_script_plantilla + plantilla_validacion
  S->>DB: campos_plantilla_validacion via ICamposPlantillaValidacionR
  alt modo editar
    S->>R: SolicitaValoresRegistroAsync
    R->>DB: tabla dinamica por primary key
  end
  S-->>C: AppResponses<TerceroFormularioResponseDto>
  C-->>UI: 200/400/500 segun catalogo
```

## Actualizacion SCRUM-356

Antes de retornar `AppResponses<TerceroFormularioResponseDto>`, el service ejecuta `MapCampo` y resuelve `MaxLength`/`ValidaCapitalText` desde metadata de `campos_plantilla_validacion`.
