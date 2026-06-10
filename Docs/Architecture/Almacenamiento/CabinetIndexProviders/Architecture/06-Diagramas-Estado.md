# Diagramas de estado - Cabinet Index Providers

## 1. Estado de resolucion de provider

```mermaid
stateDiagram-v2
    [*] --> PolicyResolutionStarted
    PolicyResolutionStarted --> NoPolicyFound
    PolicyResolutionStarted --> AmbiguousPolicy
    PolicyResolutionStarted --> PolicyResolved

    NoPolicyFound --> Failed
    AmbiguousPolicy --> Failed
    PolicyResolved --> ProviderResolutionStarted

    ProviderResolutionStarted --> ProviderNotRegistered
    ProviderResolutionStarted --> ProviderResolved

    ProviderNotRegistered --> Failed
    ProviderResolved --> [*]
```

## 2. Estado de construccion de indices

```mermaid
stateDiagram-v2
    [*] --> ProviderSelected
    ProviderSelected --> ParametersValidation
    ParametersValidation --> ParametersInvalid
    ParametersValidation --> BuildingIndexes

    ParametersInvalid --> Failed

    BuildingIndexes --> RequestSeedRead
    RequestSeedRead --> BuildingIndexes
    BuildingIndexes --> ExternalSourceLookup
    BuildingIndexes --> LocalSourceLookup
    BuildingIndexes --> IndexesBuilt

    ExternalSourceLookup --> ExternalSourceTimeout
    ExternalSourceLookup --> ExternalSourceFailed
    ExternalSourceLookup --> IndexesBuilt

    LocalSourceLookup --> LocalPayloadMissing
    LocalSourceLookup --> IndexesBuilt

    ExternalSourceTimeout --> Failed
    ExternalSourceFailed --> Failed
    LocalPayloadMissing --> Failed

    IndexesBuilt --> SeedProviderMerge
    SeedProviderMerge --> ConflictDetected
    ConflictDetected --> Failed
    SeedProviderMerge --> DescriptorValidation
    DescriptorValidation --> DescriptorValidationFailed
    DescriptorValidation --> ResolutionCompleted

    DescriptorValidationFailed --> Failed
    ResolutionCompleted --> [*]
```

## 3. Estado frente a la transaccion

```mermaid
stateDiagram-v2
    [*] --> ValidationPipelineCompleted
    ValidationPipelineCompleted --> IndexSourceResolution
    IndexSourceResolution --> FrontendFieldsSelected
    IndexSourceResolution --> ProviderResolution
    FrontendFieldsSelected --> EffectiveFieldsNormalized
    ProviderResolution --> ProviderIndexesBuilt
    ProviderIndexesBuilt --> SeedProviderMerge
    SeedProviderMerge --> EffectiveFieldsNormalized
    EffectiveFieldsNormalized --> CabinetIndexValidation
    CabinetIndexValidation --> CabinetIndexesReady
    CabinetIndexesReady --> PhysicalMetadataAnalysis
    PhysicalMetadataAnalysis --> IdentityReservation
    IdentityReservation --> TransactionBegin
    TransactionBegin --> PersistCabinetIndexes
    PersistCabinetIndexes --> Commit
    Commit --> PhysicalPhase
    PhysicalPhase --> [*]

    IndexSourceResolution --> FailBeforeTransaction
    ProviderResolution --> FailBeforeTransaction
    CabinetIndexValidation --> FailBeforeTransaction
    FailBeforeTransaction --> [*]
```

## 4. Estados logicos recomendados

| Estado | Significado |
| --- | --- |
| `PolicyResolutionStarted` | Se busca politica de provider. |
| `PolicyResolved` | Existe una politica unica aplicable. |
| `ProviderResolved` | El provider esta registrado y disponible. |
| `BuildingIndexes` | El provider esta construyendo indices. |
| `RequestSeedRead` | El provider recibe campos frontend como valores semilla cuando la politica lo permite. |
| `IndexesBuilt` | El provider retorno salida estandar. |
| `SeedProviderMerge` | Se consolidan valores semilla y salida del provider con precedencia del provider. |
| `ConflictDetected` | Existe conflicto no permitido entre request seed y provider. |
| `IndexSourceResolution` | Se decide si los indices vienen del frontend/request actual o de provider. |
| `FrontendFieldsSelected` | Se seleccionan `Command.CamposIndexacion` como fuente. |
| `ProviderResolution` | Se ejecuta la ruta de policy/provider cuando aplica. |
| `EffectiveFieldsNormalized` | Los indices finales quedan en `StorageContext.EffectiveCamposIndexacion`. |
| `DescriptorValidation` | Se valida contra descriptor del gabinete. |
| `ResolutionCompleted` | Indices listos para persistencia. |
| `FailBeforeTransaction` | Falla antes de abrir transaccion. |
| `PersistCabinetIndexes` | TransactionCoordinator inserta indices. |
