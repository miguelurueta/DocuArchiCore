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
    S->>R: CrearRegistroAsync(campos whitelist)
    R->>DB: InsertDynamicWithValidationAsync
    S->>R: SolicitaValoresRegistroAsync(idRegistro)
    R->>DB: QueryOptions select persistido
    S-->>C: AppResponses<TerceroOperacionResponseDto>
    C-->>UI: 200/400/500
```

