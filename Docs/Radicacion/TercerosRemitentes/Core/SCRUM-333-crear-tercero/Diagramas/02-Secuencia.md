# Secuencia

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant C as Controller
    participant S as Service
    participant R as Repository
    participant DB as DB

    UI->>C: POST /api/PlantillaRadicado/terceros
    C->>C: Validar defaulalias y permiso
    C->>S: CrearAsync(request, alias, requestId)
    S->>R: SolicitaScriptFormularioAsync(idScript)
    R->>DB: QueryOptions select metadata
    S->>R: SolicitaCamposPlantillaValidacionPqr(idScript)
    S->>S: ResolvePrimaryKeyAsync
    S->>S: ValidateCamposGuardar con obligatorios
    S->>S: Normalizar JsonElement
    S->>R: ObtenerReglasActivasAsync
    S->>R: BuscarCandidatosAsync
    alt duplicidad bloqueante
        S-->>C: Error TERCEROS_DUPLICIDAD_DETECTADA
        C-->>UI: 409
    else homonimia sin confirmacion valida
        S-->>C: Error TERCEROS_HOMONIMIA_REQUIERE_REVISION
        C-->>UI: 409 con candidatos
    else OK o homonimia confirmada
    S->>R: CrearRegistroAsync(campos whitelist)
    R->>DB: InsertDynamicWithValidationAsync
    S->>R: SolicitaValoresRegistroAsync(idRegistro)
    R->>DB: QueryOptions select persistido
    S-->>C: AppResponses<TerceroOperacionResponseDto>
        C-->>UI: 200
    end
```

