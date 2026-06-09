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
        +Validate(resolution, descriptor)
    }

    class StorageCabinetIndexResolution {
        +ProviderName
        +Gabinete
        +Fields
        +MissingRequiredFields
        +Warnings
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
  -> construye indices completos

CabinetIndexValidationService
  -> valida contra descriptor del gabinete
```

## Principio SOLID

| Principio | Aplicacion |
| --- | --- |
| SRP | Cada provider conoce una fuente. |
| OCP | Nueva fuente = nuevo provider, no cambio del flujo. |
| LSP | Todos los providers devuelven la misma resolucion. |
| ISP | Interfaces separadas para policy, provider y validacion. |
| DIP | Orchestrator depende de abstracciones. |

