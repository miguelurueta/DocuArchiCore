# Diagramas de secuencia

## 1. Flujo actual de almacenamiento

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as AlmacenamientoDocumentalController
    participant U as StorageLargeUploadService
    participant UC as AlmacenarDocumentoUseCase
    participant O as DocumentStorageOrchestrator
    participant V as StorageValidationPipeline
    participant M as StorageDocumentMetadataAnalyzer
    participant R as StorageIdentityReservationCoordinator
    participant T as StorageTransactionCoordinator
    participant P as StoragePhysicalPhaseExecutor

    C->>API: POST upload-temporal/init
    API->>U: InitAsync
    U-->>API: RutaTemporalId / ArchivoTemporalId
    API-->>C: OK

    C->>API: PUT chunk
    API->>U: UploadChunkAsync
    U-->>API: OK
    API-->>C: OK

    C->>API: POST complete
    API->>U: CompleteAsync
    U-->>API: Completed
    API-->>C: OK

    C->>API: POST almacenamiento
    API->>UC: ExecuteAsync
    UC->>U: EnsureCompletedAsync
    UC->>O: ExecuteAsync
    O->>V: ValidateAsync
    O->>M: AnalyzeAsync
    O->>R: ReserveAsync
    O->>T: ExecuteAsync
    O->>P: ExecuteAsync
    P-->>O: Completed
    O-->>UC: AlmacenarDocumentoResult
    UC-->>API: AppResponses OK
    API-->>C: OK
```

## 2. Flujo propuesto con jobs asincronos

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as AlmacenamientoDocumentalController
    participant UC as AlmacenarDocumentoUseCase
    participant O as DocumentStorageOrchestrator
    participant P as StoragePhysicalPhaseExecutor
    participant PR as StorageProcessingPolicyResolver
    participant EQ as StorageProcessingJobEnqueuer
    participant DB as StorageProcessingJobRepository
    participant W as StorageDocumentProcessingWorker
    participant DPS as DocumentProcessingService

    C->>API: POST almacenamiento
    API->>UC: ExecuteAsync
    UC->>O: ExecuteAsync
    O->>P: ExecuteAsync
    P-->>O: Documento almacenado
    O->>PR: ResolveAsync(context, result)
    PR-->>O: Politica PDF/A metadata
    O->>EQ: EnqueueAsync(idAlmacen, politica)
    EQ->>DB: CreatePendingAsync
    DB-->>EQ: Jobs creados
    O-->>UC: Resultado + jobs pendientes
    UC-->>API: AppResponses OK
    API-->>C: OK Processing

    W->>DB: TryAcquireNextAsync
    DB-->>W: Job PDF_A_CONVERSION
    W->>DB: MarkRunningAsync
    W->>DPS: ConvertToPdfAAsync
    DPS-->>W: Resultado
    W->>DB: MarkCompletedAsync
```

## 3. Falla y reintento

```mermaid
sequenceDiagram
    participant W as Worker
    participant DB as JobRepository
    participant DPS as DocumentProcessingService
    participant OP as Operador/API Admin

    W->>DB: TryAcquireNextAsync
    DB-->>W: Job
    W->>DB: MarkRunningAsync
    W->>DPS: Execute
    DPS--xW: Error tecnico
    W->>DB: RegisterFailureAsync

    alt quedan intentos
        W->>DB: MarkRetryPendingAsync(nextRetryAt)
    else sin intentos
        W->>DB: MarkFailedAsync
    end

    OP->>DB: Retry job
    DB-->>OP: Job vuelve a PENDING
```

