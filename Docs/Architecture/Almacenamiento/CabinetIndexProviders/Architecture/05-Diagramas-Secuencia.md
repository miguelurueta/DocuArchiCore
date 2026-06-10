# Diagramas de secuencia - Cabinet Index Providers

## 1. Secuencia principal

```mermaid
sequenceDiagram
    participant UC as AlmacenarDocumentoUseCase
    participant O as DocumentStorageOrchestrator
    participant V as StorageValidationPipeline
    participant IDX as IndexSourceResolver
    participant PR as CabinetIndexPolicyResolver
    participant RR as CabinetIndexProviderResolver
    participant P as CabinetIndexProvider
    participant MG as CabinetIndexMergeService
    participant MAP as CabinetIndexResolutionMapper
    participant CV as CabinetIndexValidationService
    participant M as StorageDocumentMetadataAnalyzer
    participant IR as StorageIdentityReservationCoordinator
    participant TX as StorageTransactionCoordinator
    participant PHY as StoragePhysicalPhaseExecutor

    UC->>O: ExecuteAsync(StorageContext)
    O->>V: ValidateAsync(context) / validacion base
    V-->>O: OK
    O->>IDX: ResolveIndexSource(context)
    alt indices vienen del frontend
        IDX-->>O: Command.CamposIndexacion
        O->>MAP: Normalize request fields to EffectiveCamposIndexacion
    else indices vienen de provider
        O->>IDX: Build RequestIndexSeed from Command.CamposIndexacion / request blocks
        O->>PR: ResolveAsync(context)
        PR-->>O: ProviderPolicy
        O->>RR: ResolveAsync(policy.ProviderName)
        RR-->>O: Provider
        O->>P: BuildAsync(context + RequestIndexSeed, policy.Parameters)
        P-->>O: StorageCabinetIndexResolution
        O->>MG: Merge seed + resolution using provider precedence
        MG-->>O: Consolidated fields
        O->>MAP: Map consolidated fields to CampoIndexacionDto
    end
    MAP-->>O: context.EffectiveCamposIndexacion
    O->>CV: Validate effective fields against GabineteFieldMetadata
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

La secuencia conserva una sola salida interna: `StorageContext.EffectiveCamposIndexacion`. El `StorageDocumentMetadataAnalyzer` se ejecuta despues de la normalizacion para que el flujo actual del frontend y el flujo nuevo de provider compartan el mismo comportamiento.

## 1.1. Fuente frontend actual

```mermaid
sequenceDiagram
    participant O as DocumentStorageOrchestrator
    participant CMD as Command.CamposIndexacion
    participant MAP as IndexFieldsNormalizer
    participant CV as CabinetIndexValidationService
    participant M as StorageDocumentMetadataAnalyzer
    participant TX as StorageTransactionCoordinator

    O->>CMD: Leer campos enviados por frontend
    CMD-->>O: IReadOnlyList<CampoIndexacionDto>
    O->>MAP: Normalizar a campos efectivos
    MAP-->>O: StorageContext.EffectiveCamposIndexacion
    O->>CV: Validar contra GabineteFieldMetadata
    CV-->>O: OK
    O->>M: AnalyzeAsync(context)
    M-->>O: PhysicalMetadata
    O->>TX: ExecuteAsync(context)
```

## 1.2. Fuente provider

```mermaid
sequenceDiagram
    participant O as DocumentStorageOrchestrator
    participant SEED as RequestIndexSeed
    participant P as CabinetIndexProvider
    participant MG as CabinetIndexMergeService
    participant MAP as CabinetIndexResolutionMapper
    participant CV as CabinetIndexValidationService
    participant M as StorageDocumentMetadataAnalyzer
    participant TX as StorageTransactionCoordinator

    O->>SEED: Capturar campos frontend como seed
    SEED-->>O: RequestIndexSeed
    O->>P: BuildAsync(context + seed, policy)
    P-->>O: StorageCabinetIndexResolution
    O->>MG: Aplicar provider wins y politica de conflicto
    MG-->>O: Campos consolidados
    O->>MAP: Convertir campos consolidados a CampoIndexacionDto
    MAP-->>O: StorageContext.EffectiveCamposIndexacion
    O->>CV: Validar contra GabineteFieldMetadata
    CV-->>O: OK
    O->>M: AnalyzeAsync(context)
    M-->>O: PhysicalMetadata
    O->>TX: ExecuteAsync(context)
```

## 1.3. Provider con TRD parcial desde frontend

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant O as DocumentStorageOrchestrator
    participant P as TrdCabinetIndexProvider
    participant MG as CabinetIndexMergeService
    participant CV as CabinetIndexValidationService

    FE->>O: Trd parcial + CamposIndexacion
    O->>P: BuildAsync(context con RequestIndexSeed)
    P-->>O: TRD resuelta / normalizada
    O->>MG: Merge seed + provider fields
    MG-->>O: Provider prevalece en campos TRD gobernados
    O->>CV: Validar campos efectivos contra descriptor
    CV-->>O: OK o conflicto critico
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
    O->>CV: Validate effective fields against GabineteFieldMetadata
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
    O->>CV: Validate effective fields against GabineteFieldMetadata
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
