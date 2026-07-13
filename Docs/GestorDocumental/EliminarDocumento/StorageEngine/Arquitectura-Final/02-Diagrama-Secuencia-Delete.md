# Diagrama de Secuencia Delete (Detallado)

```mermaid
sequenceDiagram
    autonumber
    participant FE as Frontend
    participant API as DeleteDocumentoController
    participant UC as EliminarDocumentoUseCase
    participant RP as RestrictionPipeline
    participant DP as RestrictionDataProvider
    participant WFR as WorkflowDeleteRelationResolver
    participant WFRR as WorkflowDeleteRelationRepository
    participant ORQ as StorageDeleteOrchestrator
    participant TX as TransactionCoordinator
    participant FS as PhysicalExecutor
    participant CMP as CompensationService
    participant REP as CompensationRepository

    FE->>API: DELETE /eliminar-documento/{id}\n?nombreGabinete&sourceModule
    API->>API: Validación de request + sourceModule whitelist
    alt request inválido
        API-->>FE: 400 validation\nerrors[] usuario
    else request válido
        API->>UC: ExecuteAsync(StorageDeleteRequest)
        UC->>UC: Build restriction context + requestId
        UC->>RP: EvaluateAsync(context)
        RP->>DP: ResolveSnapshotAsync(context)
        DP->>WFR: ResolveAsync(context, workflowLog)
        WFR->>WFRR: ResolveRelationAsync(idAlmacen,gabinete,tarea,ruta)
        WFRR-->>WFR: WorkflowDeleteRelationState
        WFR-->>DP: relation state + replacement update flag
        DP-->>RP: StorageDeleteSnapshot enriquecido

        alt Restricción bloquea
            RP-->>UC: CanDelete=false + code
            UC->>UC: Map code -> meta.status/http
            UC-->>API: AppResponses(success=false)
            API-->>FE: 400|403|404|409
        else Restricciones OK
            RP-->>UC: CanDelete=true
            UC->>ORQ: ExecuteAsync(context)

            ORQ->>TX: ExecuteAsync(context)
            opt WORKFLOW principal con sustituto
                TX->>WFRR: UpdateWorkflowReplacementAsync(ID_IMAGEN=sustituto)
            end
            alt Error transaccional DB
                TX-->>ORQ: Fail(DELETE_DB_*)
                ORQ-->>UC: Fail
                UC-->>API: AppResponses(status=business|error)
                API-->>FE: 409|500
            else Commit DB OK
                TX-->>ORQ: Ok(mutationReport)
                ORQ->>FS: ExecuteAsync(context, mutationReport)

                alt Fase física OK
                    FS-->>ORQ: Ok
                    ORQ-->>UC: Ok
                    UC-->>API: AppResponses(success=true)
                    API-->>FE: 200
                else Fase física falla
                    FS->>CMP: ExecuteAsync(errorCode, failedFiles)
                    CMP->>REP: WriteEvidenceAsync(...)
                    REP-->>CMP: persisted true|false
                    CMP-->>FS: true|false

                    alt compensation persisted
                        FS-->>ORQ: Fail(DEL-FS-COMPENSATION-PERSISTED)
                        ORQ-->>UC: Fail(status=business)
                        API-->>FE: 409
                    else compensation failed
                        FS-->>ORQ: Fail(DEL-FS-COMPENSATION-FAILED)
                        ORQ-->>UC: Fail(status=error)
                        API-->>FE: 500
                    end
                end
            end
        end
    end
```

## SCRUM-251 - Secuencia de cleanup de anexos respuesta

```mermaid
sequenceDiagram
    participant API as DeleteDocumentoController
    participant PIPE as RestrictionPipeline
    participant TX as StorageDeleteTransactionCoordinator
    participant REPO as IStorageDeleteWriteRepository
    participant DB as DB Transaction
    participant FS as Physical Delete

    API->>PIPE: validar restricciones delete
    PIPE-->>API: allow
    API->>TX: ExecuteAsync(context)
    TX->>DB: BeginTransaction
    TX->>REPO: LockDocumentAsync
    TX->>REPO: LockDiskAsync
    TX->>REPO: ResolveAnexosRespuestaByDocumentoAsync
    REPO-->>TX: rows found
    TX->>REPO: DeleteDocumentAsync
    TX->>REPO: UpdateDiskUsageAsync
    Note over TX,REPO: SCRUM-330: NUMPAG_CARP no se decrementa en delete
    TX->>REPO: DeleteAnexosRespuestaByDocumentoAsync
    TX->>REPO: Inventario / Expediente / Workflow / LogDocuarchi
    TX->>DB: Commit
    TX-->>API: MutationReport + ReadyForPhysicalPhase
    API->>FS: delete fisico post-commit

    alt cleanup fail or rows mismatch
        TX->>DB: Rollback
        TX-->>API: DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED
    end
```
