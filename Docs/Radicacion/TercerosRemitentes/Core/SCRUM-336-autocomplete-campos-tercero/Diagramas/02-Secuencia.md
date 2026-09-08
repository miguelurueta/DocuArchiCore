# Secuencia

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant C as Controller
    participant S as Service
    participant R as Repository
    participant DB as Base de datos

    UI->>C: POST campos/autocomplete
    C->>C: Validar defaulalias
    C->>S: AutocompleteCampoAsync
    S->>R: SolicitaScriptFormularioAsync
    S->>R: SolicitaCamposPlantillaValidacionPqr
    S->>S: Validar nombreCampo y tipo_iteractua_campo
    S->>R: SolicitaOpcionesAutocompleteCampoAsync
    R->>DB: QueryOptions + DapperCrudEngine
    DB-->>R: opciones
    R-->>S: AppResponse<List<Option>>
    S-->>C: AppResponses<List<Option>>
    C-->>UI: 200 OK
```
