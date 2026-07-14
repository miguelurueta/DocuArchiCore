# Clases

```mermaid
classDiagram
    class StorageFolderPolicyOptions {
        +int MaxPaginasPorCarpeta
        +int MaxNumeroCarpeta
        +int WarnNumeroCarpetaDesde
        +Validate()
    }

    class StorageIdentityPolicy {
        -StorageFolderPolicyOptions options
        +Calculate(SystemStorageRow current, int numeroPaginasDocumento) StorageIdentityReservationResult
    }

    class StorageIdentityAllocator {
        -IStorageIdentityPolicy identityPolicy
        -ILogger logger
        +ReserveAsync(StorageContext context, IDbConnection connection, IDbTransaction transaction)
    }

    class StorageIdentityReservationResult {
        +StorageIdentityModel Identity
        +int PreviousFolder
        +int NewFolder
        +int PreviousFolderPages
        +int NewFolderPages
        +int MaxPaginasPorCarpeta
        +int MaxNumeroCarpeta
        +int WarnNumeroCarpetaDesde
    }

    StorageIdentityAllocator --> StorageIdentityPolicy
    StorageIdentityPolicy --> StorageFolderPolicyOptions
    StorageIdentityPolicy --> StorageIdentityReservationResult
```
