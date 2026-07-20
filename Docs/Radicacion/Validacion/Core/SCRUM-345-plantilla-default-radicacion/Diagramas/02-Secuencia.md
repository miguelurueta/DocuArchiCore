# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as Controller
    participant SVC as Service
    participant REP as Repository
    participant DB as MySQL
    FE->>API: GET /api/PlantillaRadicado/plantilla-default
    API->>API: ValidateClaim(defaulalias)
    API->>SVC: SolicitarPlantillaDefaultAsync(alias, requestId)
    SVC->>REP: SolicitaEstructuraPlantillaRadicacionDefault(alias)
    REP->>DB: util_default_radicado = 1
    DB-->>REP: SystemPlantillaRadicado
    REP-->>SVC: AppResponses<SystemPlantillaRadicado>
    SVC-->>API: AppResponses<PlantillaRadicacionDefaultDto>
    API-->>FE: idPlantillaRadicado
```

