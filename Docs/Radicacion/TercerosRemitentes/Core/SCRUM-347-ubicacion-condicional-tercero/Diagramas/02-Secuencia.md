# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as TercerosController
    participant S as TercerosPlantillaValidacionService
    participant U as TercerosPlantillaUbicacionService
    participant R as TercerosPlantillaUbicacionRepository
    participant DB as DB

    FE->>API: POST /terceros/formulario
    API->>S: ObtenerFormularioAsync
    S->>U: ObtenerMetadataFormularioAsync
    U->>R: ObtenerEstadoUbicacionAsync
    R->>DB: relacion_script_plantilla + plantilla_validacion
    alt habilitada
        U->>R: ObtenerPaisesAsync
        R->>DB: pais_radicacion
        U-->>S: metadata habilitada
    else deshabilitada
        U-->>S: habilitada=false
    end
    S-->>API: AppResponses<TerceroFormularioResponseDto>
    API-->>FE: 200
```
