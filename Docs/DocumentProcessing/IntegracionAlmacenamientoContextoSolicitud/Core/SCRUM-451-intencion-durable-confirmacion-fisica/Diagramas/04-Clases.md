# Relaciones de responsabilidad

```mermaid
classDiagram
    class IStorageProcessingAdmissionService
    class StorageProcessingAdmissionService
    class StorageProcessingAdmissionSnapshot
    class IStorageProcessingIntentRepository
    class IStorageProcessingManifestRepository
    class StorageProcessingStore
    class StorageTransactionCoordinator
    class OcrWorkerHostedService
    IStorageProcessingAdmissionService <|.. StorageProcessingAdmissionService
    StorageProcessingAdmissionService --> StorageProcessingAdmissionSnapshot
    StorageProcessingAdmissionService --> IStorageProcessingIntentRepository
    StorageProcessingAdmissionService --> IStorageProcessingManifestRepository
    IStorageProcessingIntentRepository --> StorageProcessingStore
    IStorageProcessingManifestRepository --> StorageProcessingStore
    StorageTransactionCoordinator --> IStorageProcessingAdmissionService
    OcrWorkerHostedService --> IStorageProcessingAdmissionService : resolver dentro de scope
```
