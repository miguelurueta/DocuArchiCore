# Secuencia

```mermaid
sequenceDiagram
    participant UI as Frontend
    participant C as Controller
    participant S as Service
    participant R as Repository
    participant DB as DB
    UI->>C: DELETE /api/PlantillaRadicado/terceros/{idRegistro}
    C->>C: Validar defaulalias y permiso
    C->>S: EliminarAsync(idRegistro, idScript)
    S->>R: SolicitaScriptFormularioAsync
    S->>R: SolicitaValoresRegistroAsync
    R->>DB: SELECT por primary key
    S->>S: Construir rowTom
    S->>R: TieneGuiasEnvioAsync
    R->>DB: SELECT ra_guia_interna WHERE Destinatario_Ext = idRegistro
    alt Tiene guias de envio
        S-->>C: Error TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO
        C-->>UI: 400 BadRequest
    else Sin guias
        S->>R: SolicitaPlantillasRadicacionConReferenciaAsync
        R->>DB: SELECT ra_script_actividades y plantillas dinamicas
        alt Tiene referencias en plantillas
            S-->>C: Error TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES
            C-->>UI: 400 BadRequest
        else Sin referencias
            S->>R: ExisteRelacionValidacionRadicacionAsync
            R->>DB: SELECT ra_relacion_pla_validacion_pla_radicacion
            alt Tiene relacion validacion-radicacion
                S-->>C: Error TERCEROS_ELIMINAR_HAS_RADICACION_RELATION
                C-->>UI: 400 BadRequest
            else Sin restricciones legacy
                S->>R: EliminarRegistroAsync
                R->>DB: DELETE por primary key
                S-->>C: AppResponses<TerceroOperacionResponseDto>
                C-->>UI: 200 OK
            end
        end
    end
```
