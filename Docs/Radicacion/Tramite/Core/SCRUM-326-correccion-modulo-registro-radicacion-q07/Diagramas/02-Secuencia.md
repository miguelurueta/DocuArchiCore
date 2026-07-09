# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as RadicacionController
    participant SVC as RegistrarRadicacionEntranteService
    participant CFG as ConfiguracionPlantillaService
    participant REP as RegistrarRepository
    participant Q07 as RegistroLogRespuestalBuilder
    participant DB as Base de datos

    FE->>API: POST /api/radicacion/registrar-entrante
    API->>SVC: RegistrarRadicacionEntranteAsync(...)
    SVC->>CFG: SolicitaConfiguracionPlantillaAsync(idPlantilla, tipoPlantilla)
    CFG-->>SVC: Descripcion_tipo_radicacion
    SVC->>SVC: validar descripcion funcional
    SVC->>REP: RegistrarRadicacionEntranteAsync(..., moduloRegistro=RADICACION)
    REP->>Q07: Build(..., RADICACION)
    Q07-->>REP: Campos Q07 con MODULO_REGISTRO=RADICACION
    REP->>DB: INSERT ra_log_respuesta_radicado
```

