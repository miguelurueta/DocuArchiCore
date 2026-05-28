# Diagrama de Clases Delete

```mermaid
classDiagram
    class DeleteDocumentoController {
      +EliminarDocumento(idAlmacen, nombreGabinete, sourceModule)
    }

    class EliminarDocumentoUseCase {
      +ExecuteAsync(StorageDeleteRequest) AppResponses
    }

    class StorageDeleteRestrictionPipeline {
      +EvaluateAsync(StorageDeleteRestrictionContext) StorageDeleteRestrictionResult
    }

    class IStorageDeleteRestriction {
      <<interface>>
      +Order int
      +Code string
      +EvaluateAsync(context) StorageDeleteRestrictionResult
    }

    class StorageDeleteOrchestrator {
      +ExecuteAsync(context) StorageDeleteTransactionResult
    }

    class StorageDeleteTransactionCoordinator {
      +ExecuteAsync(context) StorageDeleteTransactionResult
    }

    class StorageDeletePhysicalExecutor {
      +ExecuteAsync(context, report) StorageDeletePhysicalResult
    }

    class StorageDeleteCompensationService {
      +ExecuteAsync(context, report, errorCode, failedFiles) bool
    }

    class StorageDeleteCompensationRepository {
      +WriteEvidenceAsync(evidence, defaultDbAlias) bool
    }

    class StorageDeleteRequest
    class StorageDeleteRestrictionContext
    class StorageDeleteSnapshot
    class StorageDeleteRestrictionResult
    class StorageDeleteTransactionResult
    class StorageDeleteMutationReport
    class StorageDeletePhysicalResult

    DeleteDocumentoController --> EliminarDocumentoUseCase
    EliminarDocumentoUseCase --> StorageDeleteRestrictionPipeline
    EliminarDocumentoUseCase --> StorageDeleteOrchestrator
    StorageDeleteRestrictionPipeline --> IStorageDeleteRestriction
    StorageDeleteOrchestrator --> StorageDeleteTransactionCoordinator
    StorageDeleteOrchestrator --> StorageDeletePhysicalExecutor
    StorageDeletePhysicalExecutor --> StorageDeleteCompensationService
    StorageDeleteCompensationService --> StorageDeleteCompensationRepository
    EliminarDocumentoUseCase --> StorageDeleteRequest
    StorageDeleteRestrictionPipeline --> StorageDeleteRestrictionContext
    StorageDeleteRestrictionContext --> StorageDeleteSnapshot
    StorageDeleteOrchestrator --> StorageDeleteMutationReport
    StorageDeletePhysicalExecutor --> StorageDeletePhysicalResult
```
