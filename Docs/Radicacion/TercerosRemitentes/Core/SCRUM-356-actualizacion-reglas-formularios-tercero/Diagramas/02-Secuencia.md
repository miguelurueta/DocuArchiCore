# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant C as Controller
    participant S as TercerosPlantillaValidacionService
    participant R as CamposPlantillaValidacionR
    participant DB as MySQL
    FE->>C: POST /terceros/formulario
    C->>S: ObtenerFormularioAsync
    S->>R: SolicitaCamposPlantillaValidacionPqr
    R->>DB: relacion_script_plantilla + campos_plantilla_validacion
    DB-->>R: metadata
    R-->>S: CAMPOS_PLANTILLA_VALIDACION_PQR
    S->>S: MapCampo + ResolveMaxLength
    S-->>C: AppResponses<TerceroFormularioResponseDto>
    C-->>FE: Campos enriquecidos
```
