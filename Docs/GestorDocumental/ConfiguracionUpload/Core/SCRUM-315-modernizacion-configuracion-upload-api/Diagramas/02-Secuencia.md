# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as Controller
    participant CL as ClaimValidationService
    participant SV as Service
    participant RP as Repository
    participant DB as BD

    FE->>API: GET configuracion-upload?nameProceso=CORRESPO
    API->>CL: ValidateClaim(defaulalias)
    CL-->>API: DA
    API->>SV: Solicita(..., CORRESPO, DA, requestId)
    SV->>RP: Solicita(..., CORRESPO, DA)
    RP->>DB: QueryOptions RawSelect + Filters
    DB-->>RP: filas
    RP-->>SV: RaConfiguracionUploadModel
    SV-->>API: ConfiguracionUploadResponseDto
    API-->>FE: AppResponses DTO
```
