# Secuencia

```mermaid
sequenceDiagram
  participant Worker
  participant Service as RespuestaHistoricalBackfillService
  participant Checkpoint as CheckpointRepository
  participant Source as BackfillSourceRepository
  participant Location as ReemplazoPdfDocumentLocationRepository
  participant Attach as AdjuntosRespuestaRepository
  participant Store as ContextPersistenceRepositories

  Worker->>Service: RunBatchAsync(options)
  Service->>Checkpoint: GetByProcessAsync(processName, checkpointType)
  Service->>Store: InsertOperationAsync(...)
  Service->>Source: GetEffectiveBatchAsync(options)
  loop por respuesta efectiva
    Service->>Source: ResolveDocumentsAsync(row)
    Source->>Location: GetLocationByIdAsync("IMP03GESTIONTMP", idImagenRespuesta, alias)
    Source->>Attach: SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(idRespuestaRadicado, alias)
    Service->>Store: Insert context/document/event
  end
  Service->>Checkpoint: InsertAsync(lastIdRespuestaRadicado)
  Service-->>Worker: AppResponses<RespuestaHistoricalBackfillBatchResult>
```

