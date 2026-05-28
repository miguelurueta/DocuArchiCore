# Diagrama de Secuencia Delete

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as DeleteDocumentoController
    participant UC as EliminarDocumentoUseCase
    participant RP as RestrictionPipeline
    participant ORQ as StorageDeleteOrchestrator
    participant DB as TransactionCoordinator
    participant FS as PhysicalExecutor
    participant CMP as CompensationService

    FE->>API: DELETE /eliminar-documento/{id}?nombreGabinete&sourceModule
    API->>UC: ExecuteAsync(request)
    UC->>RP: EvaluateAsync(context)
    alt Restricción bloquea
        RP-->>UC: CanDelete=false + errors[]
        UC-->>API: AppResponses(status=validation|forbidden|business|not_found)
        API-->>FE: 400|403|404|409
    else Restricción permite
        RP-->>UC: CanDelete=true
        UC->>ORQ: ExecuteAsync(context)
        ORQ->>DB: ExecuteAsync(context)
        alt Falla DB
            DB-->>ORQ: Fail(code=DELETE_DB_*)
            ORQ-->>UC: Fail
            UC-->>API: AppResponses(status=business|error)
            API-->>FE: 409|500
        else Commit DB OK
            DB-->>ORQ: Ok(mutationReport)
            ORQ->>FS: ExecuteAsync(context, mutationReport)
            alt Falla física parcial/total
                FS->>CMP: ExecuteAsync(errorCode, failedFiles)
                CMP-->>FS: persisted=true|false
                FS-->>ORQ: Fail(code=DEL-FS-COMPENSATION-*)
                ORQ-->>UC: Fail
                UC-->>API: AppResponses(status=business|error)
                API-->>FE: 409|500
            else Fase física OK
                FS-->>ORQ: Ok
                ORQ-->>UC: Ok
                UC-->>API: AppResponses(success=true)
                API-->>FE: 200
            end
        end
    end
```
