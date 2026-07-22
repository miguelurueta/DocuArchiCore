# Secuencia

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant C as Controller
    participant S as Service
    participant R as Repository
    participant DB as DB

    UI->>C: PUT /api/PlantillaRadicado/terceros/{idRegistro}
    C->>C: valida defaulalias y TerceroEditar
    C->>S: ActualizarAsync(idRegistro, request)
    S->>R: SolicitaScriptFormularioAsync
    S->>R: SolicitaValoresRegistroAsync
    S->>S: ValidateCamposGuardar
    S->>R: ActualizarRegistroAsync
    R->>DB: UpdateDynamicWithValidationAsync
    S->>R: SolicitaValoresRegistroAsync
    S-->>C: AppResponses<TerceroOperacionResponseDto>
    C-->>UI: 200 OK
```
