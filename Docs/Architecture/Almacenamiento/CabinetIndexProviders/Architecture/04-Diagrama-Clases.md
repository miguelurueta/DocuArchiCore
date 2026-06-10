# Diagrama de clases - Cabinet Index Providers

## Diagrama Mermaid

```mermaid
classDiagram
    class DocumentStorageOrchestrator {
        +ExecuteAsync(StorageContext context)
    }

    class IStorageCabinetIndexPolicyResolver {
        +ResolveAsync(context)
    }

    class StorageCabinetIndexProviderPolicy {
        +ProviderName
        +Gabinete
        +SourceModule
        +Parameters
    }

    class IStorageCabinetIndexProviderResolver {
        +ResolveAsync(policy)
    }

    class IStorageCabinetIndexProvider {
        +ProviderName
        +BuildAsync(context)
    }

    class IStorageCabinetIndexProviderOptionsValidator {
        +ProviderName
        +Validate(parameters)
    }

    class CabinetIndexValidationService {
        +ValidateEffectiveFields(context)
    }

    class StorageCabinetIndexResolution {
        +ProviderName
        +Gabinete
        +Fields
        +MissingRequiredFields
        +Warnings
    }

    class StorageContext {
        +RequestIndexSeed
        +EffectiveCamposIndexacion
        +GabineteFieldsMetadata
        +CabinetIndexResolution
    }

    class RequestIndexSeed {
        +Fields
        +Trd
        +Source
    }

    class CabinetIndexMergeService {
        +Merge(seed, resolution, policy)
    }

    class CabinetIndexConflictPolicy {
        +CriticalConflictPolicy
        +ProviderPrecedence
        +AllowedSeedFields
    }

    class CampoIndexacionDto {
        +NombreCampo
        +Valor
        +EsObligatorio
    }

    class CabinetIndexResolutionMapper {
        +MapToCampoIndexacionDto(resolution)
    }

    class StorageCabinetIndexField {
        +LogicalName
        +PhysicalColumn
        +Value
        +Source
        +IsRequired
    }

    class StorageTransactionCoordinator {
        +ExecuteAsync(context, reservation)
    }

    DocumentStorageOrchestrator --> IStorageCabinetIndexPolicyResolver
    IStorageCabinetIndexPolicyResolver --> StorageCabinetIndexProviderPolicy
    DocumentStorageOrchestrator --> IStorageCabinetIndexProviderResolver
    IStorageCabinetIndexProviderResolver --> IStorageCabinetIndexProvider
    IStorageCabinetIndexProvider --> StorageCabinetIndexResolution
    IStorageCabinetIndexProvider --> IStorageCabinetIndexProviderOptionsValidator
    DocumentStorageOrchestrator --> CabinetIndexValidationService
    CabinetIndexValidationService --> StorageCabinetIndexResolution
    StorageCabinetIndexResolution --> StorageCabinetIndexField
    DocumentStorageOrchestrator --> CabinetIndexMergeService
    CabinetIndexMergeService --> RequestIndexSeed
    CabinetIndexMergeService --> StorageCabinetIndexResolution
    CabinetIndexMergeService --> CabinetIndexConflictPolicy
    DocumentStorageOrchestrator --> CabinetIndexResolutionMapper
    CabinetIndexResolutionMapper --> CampoIndexacionDto
    CabinetIndexResolutionMapper --> StorageContext
    StorageContext --> CampoIndexacionDto
    DocumentStorageOrchestrator --> StorageTransactionCoordinator
```

## Providers iniciales sugeridos

| Provider | Proposito |
| --- | --- |
| `RequestPayloadCabinetIndexProvider` | Construir indices desde campos enviados en el request. |
| `WorkflowCabinetIndexProvider` | Construir indices desde contexto de workflow. |
| `RadicacionCabinetIndexProvider` | Construir indices desde datos de radicacion. |
| `IntegrationCabinetIndexProvider` | Construir indices desde staging/cache/API de integracion. |
| `DefaultCabinetIndexProvider` | Construir indices por defaults controlados. |

## Contratos conceptuales

```text
IStorageCabinetIndexPolicyResolver
  -> decide provider y parametros

IStorageCabinetIndexProviderResolver
  -> obtiene provider registrado

IStorageCabinetIndexProvider
  -> construye indices completos usando contexto y request seed cuando la politica lo permita

RequestIndexSeed
  -> conserva campos enviados por frontend como insumo del provider

CabinetIndexMergeService
  -> aplica precedencia del provider y politica de conflicto antes de normalizar

CabinetIndexValidationService
  -> valida EffectiveCamposIndexacion contra GabineteFieldMetadata

CabinetIndexResolutionMapper
  -> convierte StorageCabinetIndexResolution.Fields a CampoIndexacionDto

StorageContext.EffectiveCamposIndexacion
  -> contrato efectivo unico para indices provenientes del frontend o de provider
```

## Principio SOLID

| Principio | Aplicacion |
| --- | --- |
| SRP | Cada provider conoce una fuente. |
| OCP | Nueva fuente = nuevo provider, no cambio del flujo. |
| LSP | Todos los providers devuelven la misma resolucion. |
| ISP | Interfaces separadas para policy, provider y validacion. |
| DIP | Orchestrator depende de abstracciones. |
