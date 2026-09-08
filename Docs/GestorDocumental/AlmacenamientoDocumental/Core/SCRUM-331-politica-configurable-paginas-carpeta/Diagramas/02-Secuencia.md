# Secuencia

```mermaid
sequenceDiagram
    participant API as Almacenamiento API
    participant TX as StorageTransactionCoordinator
    participant A as StorageIdentityAllocator
    participant R as SystemStorageRepository
    participant P as StorageIdentityPolicy
    participant DB as system1/disco_detalle

    API->>TX: almacenar documento
    TX->>A: ReserveAsync(context, conn, tx)
    A->>R: LockByGabineteAsync
    R->>DB: SELECT system1 FOR UPDATE
    DB-->>R: SystemStorageRow
    R-->>A: current
    A->>P: Calculate(current, paginasDocumento)
    P-->>A: reservation + valores policy
    A->>A: Warning si carpetaNueva >= WarnNumeroCarpetaDesde
    A->>R: UpdateReservationAsync
    R->>DB: UPDATE system1
    A-->>TX: StorageIdentityReservationResult
```
