# Diagrama de Secuencia

```mermaid
sequenceDiagram
    autonumber
    participant UI as Frontend
    participant API as TercerosPlantillaValidacionController
    participant SVC as TercerosPlantillaValidacionService
    participant DUP as TercerosDuplicidadValidacionService
    participant REP as TercerosDuplicidadReglasRepository
    participant DB as MySQL

    UI->>API: POST /api/PlantillaRadicado/terceros
    API->>SVC: CrearAsync(request, alias, requestId)
    SVC->>DB: Consulta script + metadata
    SVC->>SVC: ValidateCamposGuardar()
    SVC->>DUP: EvaluarAsync(idPlantilla, tabla, pk, campos, metadata)
    DUP->>REP: ObtenerReglasActivasAsync(idPlantilla)
    REP->>DB: SELECT ra_tercero_regla_duplicidad + campos
    DUP->>DUP: Filtra reglas aplicables a Unico_campo=1
    DUP->>REP: BuscarCandidatosAsync(tabla, campos de regla)
    REP->>DB: SELECT candidatos desde tabla dinamica
    DUP->>DUP: Normaliza y compara
    alt Duplicidad fuerte detectada
        DUP-->>SVC: TERCEROS_DUPLICIDAD_DETECTADA + detalle
        SVC-->>API: AppResponses success=false
        API-->>UI: 409 Conflict
    else Homonimia revisable sin confirmacion
        DUP-->>SVC: TERCEROS_HOMONIMIA_REQUIERE_REVISION + candidatos
        SVC-->>API: AppResponses success=false con data.Homonimia
        API-->>UI: 409 Conflict
    else Homonimia revisable confirmada
        DUP-->>SVC: TERCEROS_HOMONIMIA_REQUIERE_REVISION + candidatos
        SVC->>SVC: Valida codigo de regla y candidatos revisados
        SVC->>DB: CrearRegistroAsync / ActualizarRegistroAsync
        SVC-->>API: AppResponses success=true meta TERCEROS_HOMONIMIA_CONFIRMADA
        API-->>UI: 200 OK
    else Sin duplicidad
        DUP-->>SVC: OK
        SVC->>DB: CrearRegistroAsync / ActualizarRegistroAsync
        SVC-->>API: AppResponses success=true
        API-->>UI: 200 OK
    end
```
