# Flujo Plantilla Default

```mermaid
sequenceDiagram
    participant FE as Frontend Radicacion
    participant API as PlantillaRadicacionController
    participant SVC as PlantillaRadicacionDefaultService
    participant REP as ISystemPlantillaRadicadoR
    participant DB as MySQL

    FE->>API: GET /api/PlantillaRadicado/plantilla-default
    API->>API: ValidateClaim("defaulalias")
    API->>SVC: SolicitarPlantillaDefaultAsync(alias, requestId)
    SVC->>REP: SolicitaEstructuraPlantillaRadicacionDefault(alias)
    REP->>DB: system_plantilla_radicado util_default_radicado=1
    DB-->>REP: SystemPlantillaRadicado
    REP-->>SVC: AppResponses<SystemPlantillaRadicado>
    SVC-->>API: AppResponses<PlantillaRadicacionDefaultDto>
    API-->>FE: idPlantillaRadicado, nombrePlantilla, tipoPlantilla
    FE->>API: POST /validacion-dinamica/asignar-campos
```

