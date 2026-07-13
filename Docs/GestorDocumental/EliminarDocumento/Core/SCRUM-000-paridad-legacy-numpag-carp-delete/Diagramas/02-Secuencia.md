# Secuencia

```mermaid
sequenceDiagram
    participant API as Controller/API existente
    participant SVC as Servicio delete
    participant TX as StorageDeleteTransactionCoordinator
    participant REPO as IStorageDeleteWriteRepository
    participant DB as DB

    API->>SVC: Solicitud de eliminacion
    SVC->>TX: ExecuteAsync(context)
    TX->>DB: BeginTransaction
    TX->>REPO: LockDocumentAsync
    TX->>REPO: LockDiskAsync
    TX-->>TX: Aplicar regla legacy NUMERO_IMAGENES
    TX-->>TX: Warning si NUMPAG_CARP no alcanza
    TX->>REPO: DeleteDocumentAsync
    TX->>REPO: UpdateDiskUsageAsync
    Note over TX,REPO: No se llama UpdateDiskFolderPagesAsync en delete
    TX->>REPO: Mutaciones dependientes y log
    TX->>DB: Commit
    TX-->>SVC: DELETE_DB_OK
```

