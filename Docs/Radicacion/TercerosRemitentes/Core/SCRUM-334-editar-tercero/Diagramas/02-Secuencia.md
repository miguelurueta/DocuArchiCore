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
    S->>S: ValidateCamposGuardar sin obligatorios
    S->>S: MergeCamposParaDuplicidad
    S->>S: ValidateRequiredFields sobre valores efectivos
    S->>S: DetectarCamposModificados
    S->>R: BuscarCandidatosAsync solo si regla intersecta cambios
    alt duplicidad bloqueante
        S-->>C: Error TERCEROS_DUPLICIDAD_DETECTADA
        C-->>UI: 409
    else homonimia sin confirmacion valida
        S-->>C: Error TERCEROS_HOMONIMIA_REQUIERE_REVISION
        C-->>UI: 409 con candidatos
    else OK o homonimia confirmada
        S->>R: ActualizarRegistroAsync solo campos modificados
        R->>DB: UpdateDynamicWithValidationAsync
        S->>R: SolicitaValoresRegistroAsync
        S-->>C: AppResponses<TerceroOperacionResponseDto>
        C-->>UI: 200 OK
    end
```
