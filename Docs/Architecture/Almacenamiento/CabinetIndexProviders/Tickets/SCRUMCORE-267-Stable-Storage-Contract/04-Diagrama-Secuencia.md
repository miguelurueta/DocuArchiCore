# SCRUM-267 - Diagrama Secuencia

```mermaid
sequenceDiagram
    participant API as API Storage
    participant UC as AlmacenarDocumentoUseCase
    participant ORQ as DocumentStorageOrchestrator
    participant RP as CabinetIndexResolutionPoint
    participant POL as PolicyResolver
    participant PR as ProviderResolver
    participant P as Provider
    participant VAL as StorageValidationPipeline
    participant TX as StorageTransactionCoordinator

    API->>UC: AlmacenarDocumentoRequest
    UC->>UC: Build StorageContext
    UC->>ORQ: ExecuteAsync(context)
    ORQ->>RP: ResolveAsync(context)
    alt Sin CabinetIndexSeed
        RP-->>ORQ: EffectiveCamposIndexacion desde request
    else Con CabinetIndexSeed
        RP->>RP: Validate envelope
        RP->>POL: Resolve(context)
        POL-->>RP: Policy
        RP->>PR: Resolve(policy)
        PR-->>RP: Provider unico
        RP->>P: BuildAsync(executionContext)
        P-->>RP: StorageCabinetIndexResolution
        RP->>RP: FieldOwnershipPolicy + validation
        RP-->>ORQ: Resolution + EffectiveCamposIndexacion
    end
    ORQ->>VAL: ValidateAsync(context)
    ORQ->>TX: ExecuteAsync(context)
```
