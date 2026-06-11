# SCRUM-267 - Diagrama Clases

```mermaid
classDiagram
    class AlmacenarDocumentoRequest {
        +CabinetIndexSeed
    }
    class StorageContext {
        +CabinetIndexSeed
        +CabinetIndexProviderContext
        +CabinetIndexResolution
        +EffectiveCamposIndexacion
    }
    class CabinetIndexSeedEnvelope {
        +SourceModule
        +ProviderKey
        +Version
        +Payload
    }
    class CabinetIndexProviderExecutionContext
    class CabinetIndexCommonContext
    class StorageCabinetIndexResolution
    class CabinetIndexResolutionPoint
    class IStorageCabinetIndexProvider
    class CabinetIndexEffectiveFieldsService
    class CabinetIndexFieldOwnershipPolicy

    AlmacenarDocumentoRequest --> CabinetIndexSeedEnvelope
    StorageContext --> CabinetIndexSeedEnvelope
    StorageContext --> CabinetIndexProviderExecutionContext
    StorageContext --> StorageCabinetIndexResolution
    CabinetIndexProviderExecutionContext --> CabinetIndexCommonContext
    CabinetIndexResolutionPoint --> IStorageCabinetIndexProvider
    CabinetIndexResolutionPoint --> CabinetIndexEffectiveFieldsService
    CabinetIndexEffectiveFieldsService --> CabinetIndexFieldOwnershipPolicy
```
