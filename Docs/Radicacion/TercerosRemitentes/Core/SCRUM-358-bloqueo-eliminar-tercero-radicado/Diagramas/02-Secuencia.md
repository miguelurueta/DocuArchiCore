# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as TercerosController
    participant SVC as TercerosService
    participant REP as TercerosRepository
    participant DB as MySQL

    FE->>API: DELETE /terceros/{idRegistro}
    API->>SVC: EliminarAsync(idRegistro, idScript)
    SVC->>REP: TieneGuiasEnvioAsync(idRegistro)
    REP->>DB: ra_guia_interna.Destinatario_Ext
    SVC->>REP: SolicitaPlantillasRadicacionConReferenciaAsync(idScript,idRegistro)
    REP->>DB: ra_script_actividades por Id_Script
    REP->>DB: plantilla.Destinatario_Externo_id_Dest_Ext = idRegistro
    alt Existe referencia
        SVC-->>API: AppResponses error funcional
        API-->>FE: No eliminar, conservar selector
    else Sin referencia
        SVC->>REP: EliminarRegistroAsync
        REP->>DB: DELETE plantilla_validacion por PK
        API-->>FE: OK con rowTom
    end
```
