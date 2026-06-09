# Diagramas de secuencia - Cabinet Index Providers

## 1. Secuencia principal

```mermaid
sequenceDiagram
    participant UC as AlmacenarDocumentoUseCase
    participant O as DocumentStorageOrchestrator
    participant V as StorageValidationPipeline
    participant PR as CabinetIndexPolicyResolver
    participant RR as CabinetIndexProviderResolver
    participant P as CabinetIndexProvider
    participant CV as CabinetIndexValidationService
    participant M as StorageDocumentMetadataAnalyzer
    participant IR as StorageIdentityReservationCoordinator
    participant TX as StorageTransactionCoordinator
    participant PHY as StoragePhysicalPhaseExecutor

    UC->>O: ExecuteAsync(StorageContext)
    O->>V: ValidateAsync(context)
    V-->>O: OK
    O->>PR: ResolveAsync(context)
    PR-->>O: ProviderPolicy
    O->>RR: ResolveAsync(policy.ProviderName)
    RR-->>O: Provider
    O->>P: BuildAsync(context, policy.Parameters)
    P-->>O: StorageCabinetIndexResolution
    O->>CV: Validate(resolution, descriptor)
    CV-->>O: OK
    O->>M: AnalyzeAsync(context, archivos)
    M-->>O: PhysicalMetadata
    O->>IR: ReserveAsync(context)
    IR-->>O: Reservation
    O->>TX: ExecuteAsync(context con indices, reservation)
    TX-->>O: TransactionResult
    O->>PHY: ExecuteAsync(context, result)
    PHY-->>O: Completed
```

## 2. Provider de integracion con staging local

```mermaid
sequenceDiagram
    participant O as DocumentStorageOrchestrator
    participant PR as CabinetIndexPolicyResolver
    participant P as IntegrationCabinetIndexProvider
    participant ST as IntegrationIndexStagingRepository
    participant CV as CabinetIndexValidationService

    O->>PR: ResolveAsync(context)
    PR-->>O: provider=IntegrationCabinetIndexProvider source=staging
    O->>P: BuildAsync(context, parameters)
    P->>ST: FindPayload(integrationCode, externalReference)
    ST-->>P: payload_json
    P-->>O: indices resueltos
    O->>CV: Validate(resolution, descriptor)
    CV-->>O: OK
```

## 3. Provider de integracion con API externa controlada

```mermaid
sequenceDiagram
    participant O as DocumentStorageOrchestrator
    participant PR as CabinetIndexPolicyResolver
    participant P as IntegrationCabinetIndexProvider
    participant API as External Integration API
    participant CV as CabinetIndexValidationService

    O->>PR: ResolveAsync(context)
    PR-->>O: provider=IntegrationCabinetIndexProvider source=externalApi timeoutMs=1000
    O->>P: BuildAsync(context, parameters)
    P->>API: GET index data
    API-->>P: payload
    P-->>O: indices resueltos
    O->>CV: Validate(resolution, descriptor)
    CV-->>O: OK

    Note over O,API: La llamada externa ocurre fuera del begin transaction.
```

## 4. Error por ambiguedad

```mermaid
sequenceDiagram
    participant O as DocumentStorageOrchestrator
    participant PR as CabinetIndexPolicyResolver

    O->>PR: ResolveAsync(context)
    PR-->>O: multiple policies match
    O--xO: FAIL CONFIG_AMBIGUOUS_INDEX_PROVIDER
```

## 5. Error por descriptor

```mermaid
sequenceDiagram
    participant O as DocumentStorageOrchestrator
    participant P as CabinetIndexProvider
    participant CV as CabinetIndexValidationService

    O->>P: BuildAsync
    P-->>O: indices resueltos
    O->>CV: Validate
    CV--xO: missing required field / invalid type
    O--xO: FAIL CABINET_INDEX_VALIDATION_FAILED
```

