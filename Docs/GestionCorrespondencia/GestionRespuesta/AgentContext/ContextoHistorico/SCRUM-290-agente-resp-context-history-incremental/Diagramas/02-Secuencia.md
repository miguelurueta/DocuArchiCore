# Secuencia

```mermaid
sequenceDiagram
    participant Host as Worker/job
    participant Service as RespuestaHistoricalIncrementalService
    participant Checkpoint as CheckpointRepository
    participant Source as IncrementalSourceRepository
    participant Documents as BackfillSourceRepository
    participant Index as Context/Document Repositories
    participant Events as Event/Operation Repositories

    Host->>Service: RunIncrementalBatchAsync(options)
    Service->>Service: validar y decidir modo
    Service->>Checkpoint: GetByProcessAsync(process, checkpointType)
    Service->>Events: Insert operation (si no DryRun)
    alt by_id_plus_reconciliation
        Service->>Source: GetNewByIdBatchAsync(options)
    else by_updated_at
        Service->>Source: GetUpdatedAtBatchAsync(options)
    end
    loop por respuesta
        Service->>Documents: ResolveDocumentsAsync(source)
        Service->>Index: GetByStableSourceIdAsync(stableSourceId)
        alt hash igual
            Service->>Service: contar skippedSameHash
        else cambio o nuevo
            Service->>Index: persistir contexto/documento
            Service->>Events: registrar evento
        end
    end
    Service->>Checkpoint: actualizar checkpoint (si no DryRun)
    Service-->>Host: AppResponses<RespuestaHistoricalIncrementalBatchResult>
```

