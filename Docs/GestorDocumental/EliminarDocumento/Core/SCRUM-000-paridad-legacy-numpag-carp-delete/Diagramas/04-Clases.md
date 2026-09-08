# Clases

```mermaid
classDiagram
    class StorageDeleteTransactionCoordinator {
        +ExecuteAsync(context, cancellationToken)
    }
    class IStorageDeleteWriteRepository {
        +LockDocumentAsync()
        +LockDiskAsync()
        +DeleteDocumentAsync()
        +UpdateDiskUsageAsync()
        +UpdateDiskFolderPagesAsync()
        +InsertDeleteLogAsync()
    }
    class StorageDeleteLockedDiskRow {
        +int NumeroImagenes
        +int NumPagCarp
    }
    class StorageDeleteMutationReport {
        +Dictionary RowsAffected
    }

    StorageDeleteTransactionCoordinator --> IStorageDeleteWriteRepository
    StorageDeleteTransactionCoordinator --> StorageDeleteLockedDiskRow
    StorageDeleteTransactionCoordinator --> StorageDeleteMutationReport
```

