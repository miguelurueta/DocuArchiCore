# Secuencia SCRUM-282

```mermaid
sequenceDiagram
    participant API as Controller existente
    participant UC as AlmacenarDocumentoUseCase
    participant RP as ICabinetIndexResolutionPoint
    participant P as Provider RADICACION
    participant OR as DocumentStorageOrchestrator
    participant TX as StorageTransactionCoordinator

    API->>UC: ExecuteAsync(request)
    UC->>UC: ValidateRequest
    UC->>UC: BuildStorageContext
    alt Seed o campos de indexacion
        UC->>RP: ResolveAsync(context)
        RP->>RP: Validate seed/policy
        RP->>P: BuildAsync(providerContext)
        P-->>RP: StorageCabinetIndexResolution
        RP->>RP: Validate + merge effective fields
        RP-->>UC: context enriquecido
    else Request legacy sin indices
        UC->>UC: Mantiene flujo previo
    end
    UC->>OR: ExecuteAsync(context)
    OR->>TX: ExecuteAsync(context, identity)
```
