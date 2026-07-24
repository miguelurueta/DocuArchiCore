# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as TercerosPlantillaValidacionController
    participant SVC as TercerosPlantillaValidacionService
    participant META as CamposPlantillaValidacionR
    participant REPO as TercerosPlantillaValidacionRepository

    FE->>API: POST/PUT terceros
    API->>SVC: CrearAsync/ActualizarAsync(request, alias, requestId, usuarioId)
    SVC->>META: SolicitaValores(idScript, alias)
    META-->>SVC: metadata con Visible_Campo y Obligatorio_Campo
    SVC->>SVC: ValidateCamposGuardar
    alt campo visible obligatorio ausente
        SVC-->>API: AppResponses error required
        API-->>FE: 400 BadRequest
    else campo obligatorio no visible ausente
        SVC->>REPO: CrearRegistroAsync/ActualizarRegistroAsync
        REPO-->>SVC: resultado
        SVC-->>API: AppResponses success
        API-->>FE: 200 OK
    end
```
