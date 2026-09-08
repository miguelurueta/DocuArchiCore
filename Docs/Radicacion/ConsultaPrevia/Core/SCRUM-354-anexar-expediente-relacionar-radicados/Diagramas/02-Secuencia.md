# Secuencia

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant API as ConsultaPreviaRadicadoController
    participant SVC as ConsultaPreviaRadicadoActionService
    participant REP as ConsultaPreviaRadicadoActionRepository
    participant DB as MySQL

    UI->>API: POST relacionar/anexar
    API->>API: valida body, defaulalias, usuarioid
    API->>SVC: request + permisos
    SVC->>SVC: valida modo/tipo/permisos
    SVC->>REP: consulta radicado origen/destino
    REP->>DB: QueryOptions sobre rad_gestion
    DB-->>REP: datos reales
    alt confirmar=false
        REP-->>SVC: requiereConfirmacion
    else confirmar=true
        REP->>DB: BeginTransaction
        REP->>DB: insert/update parametrizado
        REP->>DB: Commit o Rollback
        REP-->>SVC: resultado
    end
    SVC-->>API: AppResponses
    API-->>UI: HTTP catalogado
```

