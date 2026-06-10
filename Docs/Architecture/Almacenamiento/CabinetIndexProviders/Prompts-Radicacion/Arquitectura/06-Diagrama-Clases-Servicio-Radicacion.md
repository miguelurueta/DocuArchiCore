# Diagrama de clases del servicio RADICACION

## Clases y contratos principales

```mermaid
classDiagram
    class RadicacionApplicationService {
        +ExecuteAsync(command, cancellationToken)
        -BuildStorageContext(command)
        -BuildRequestIndexSeed(command)
    }

    class StorageContext {
        +string RequestId
        +string SourceModule
        +string CabinetName
        +StorageCabinetIndexResolution CabinetIndexResolution
        +IReadOnlyList~CampoIndexacionDto~ EffectiveCamposIndexacion
    }

    class RequestIndexSeed {
        +RequestTrdSeed Trd
        +IReadOnlyList~CampoIndexacionDto~ Fields
    }

    class RequestTrdSeed {
        +int IdArea
        +int IdSerie
        +int IdSubSerie
        +int IdTipoDocumento
        +string NombreArea
        +string NombreSerie
        +string NombreSubSerie
        +string NombreTipoDocumento
    }

    class IStorageCabinetIndexProvider {
        <<interface>>
        +BuildAsync(context, seed, cancellationToken)
    }

    class RadicacionCabinetIndexProvider {
        +BuildAsync(context, seed, cancellationToken)
    }

    class StorageCabinetIndexResolution {
        +string ProviderName
        +string ProviderVersion
        +string CabinetName
        +string SourceModule
        +IReadOnlyList~StorageCabinetIndexField~ Fields
        +IReadOnlyList~StorageCabinetIndexWarning~ Warnings
    }

    class StorageCabinetIndexField {
        +string LogicalName
        +string PhysicalColumn
        +object Value
        +string Source
        +string Ownership
        +bool IsRequired
    }

    class CabinetIndexMergeService {
        +Merge(seed, resolution, ownershipPolicy, metadata)
    }

    class ICabinetIndexValidationService {
        <<interface>>
        +ValidateAsync(context, effectiveFields, cancellationToken)
    }

    class IRadicacionExpedienteGabineteIndexRepository {
        <<interface>>
        +TryGetRelacionDefaultAsync(idGabinete, cancellationToken)
        +TryGetValoresExpedienteParaGabineteAsync(idExpediente, idGabinete, obligatoria, cancellationToken)
    }

    class IRadicacionDocumentoOrigenIndexRepository {
        <<interface>>
        +TryGetTrdHeredableAsync(nombreGabineteOrigen, idImagenOrigen, cancellationToken)
    }

    class IStorageGabineteMetadataProvider {
        <<interface>>
        +GetMetadataAsync(cabinetName, cancellationToken)
    }

    RadicacionApplicationService --> StorageContext
    RadicacionApplicationService --> RequestIndexSeed
    RadicacionApplicationService --> IStorageCabinetIndexProvider
    RadicacionApplicationService --> CabinetIndexMergeService
    RadicacionApplicationService --> ICabinetIndexValidationService
    IStorageCabinetIndexProvider <|.. RadicacionCabinetIndexProvider
    RadicacionCabinetIndexProvider --> IRadicacionExpedienteGabineteIndexRepository
    RadicacionCabinetIndexProvider --> IRadicacionDocumentoOrigenIndexRepository
    RadicacionCabinetIndexProvider --> IStorageGabineteMetadataProvider
    RadicacionCabinetIndexProvider --> StorageCabinetIndexResolution
    StorageCabinetIndexResolution --> StorageCabinetIndexField
    CabinetIndexMergeService --> StorageCabinetIndexResolution
    CabinetIndexMergeService --> RequestIndexSeed
    StorageContext --> StorageCabinetIndexResolution
```

## Relacion de ownership

```mermaid
classDiagram
    class FieldOwnershipPolicy {
        +string ProviderName
        +string SourceModule
        +IReadOnlyDictionary~string, FieldOwnershipRule~ Rules
    }

    class FieldOwnershipRule {
        +string LogicalName
        +string PhysicalColumn
        +OwnershipMode Mode
        +ConflictMode ConflictMode
        +bool AllowSeedFallback
    }

    class OwnershipMode {
        <<enumeration>>
        FrontendOwned
        ProviderOwned
        ProviderOwnedWhenSourceExists
        SeedFallback
    }

    class ConflictMode {
        <<enumeration>>
        ConflictFail
        ConflictWarnAndKeepFrontend
        ConflictWarnAndKeepProvider
    }

    FieldOwnershipPolicy --> FieldOwnershipRule
    FieldOwnershipRule --> OwnershipMode
    FieldOwnershipRule --> ConflictMode
```

## Reglas de implementacion

- `RadicacionCabinetIndexProvider` solo construye `StorageCabinetIndexResolution`.
- `CabinetIndexMergeService` produce `EffectiveCamposIndexacion`.
- `StorageContext` transporta resolution y campos efectivos.
- Repositorios no retornan `DataSet`; retornan modelos tipados.
- Repositorios no aplican ownership; solo leen datos.
- Tipo documental frontend-owned se protege en provider y merge.

