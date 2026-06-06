# Diagrama de Clases Delete (Detallado)

```mermaid
classDiagram
    class DeleteDocumentoController {
      +EliminarDocumento(long idAlmacen, string? nombreGabinete, string? sourceModule)
      -MapErrorResult(AppResponses~StorageDeleteResult~)
      -ErrorResult(code, requestId, field, technicalDetail)
    }

    class DeleteHttpResultMapper {
      +Map(ControllerBase, int, AppResponses~StorageDeleteResult~) ActionResult~AppResponses~StorageDeleteResult~~
    }

    class EliminarDocumentoUseCase {
      +ExecuteAsync(StorageDeleteRequest) AppResponses~StorageDeleteResult~
    }

    class DeleteErrorCatalog {
      +All IReadOnlyCollection~DeleteErrorDescriptor~
      +Resolve(string code) DeleteErrorDescriptor
      +ResolveHttpStatus(string code) int
    }

    class DeleteErrorDescriptor {
      +string Code
      +string Type
      +string Phase
      +string TechnicalMessage
      +string UserMessage
      +string ProbableCause
      +string SuggestedAction
      +int HttpStatus
      +string MetaStatus
    }

    class DeleteErrorResponseFactory {
      +Build~T~(code, requestId, field, technicalDetail, data) AppResponses~T~
      +BuildFromRestriction~T~(restrictionResult, requestId, technicalDetail) AppResponses~T~
      +BuildFromTransaction~T~(transactionResult, requestId) AppResponses~T~
      +ResolveHttpStatus(string code) int
      +EnsureRequestId(string requestId) string
      +Sanitize(string raw) string
    }

    class StorageDeleteRequest {
      +long IdAlmacen
      +string NombreGabinete
      +string SourceModule
      +long UsuarioId
      +string DefaultDbAlias
      +string RequestId
    }

    class StorageDeleteRestrictionPipeline {
      +EvaluateAsync(StorageDeleteRestrictionContext) StorageDeleteRestrictionResult
    }

    class IStorageDeleteRestriction {
      <<interface>>
      +int Order
      +string Code
      +EvaluateAsync(StorageDeleteRestrictionContext) StorageDeleteRestrictionResult
    }

    class StorageDeleteRestrictionContext {
      +long IdAlmacen
      +string NombreGabinete
      +string SourceModule
      +long UsuarioId
      +string DefaultDbAlias
      +string RequestId
      +StorageDeleteSnapshot Snapshot
    }

    class StorageDeleteSnapshot {
      +bool HasSharedDocumentRelation
      +bool IsSharedDocumentRecordActive
      +bool HasProduccionRecord
      +bool HasRadicadoRelacion
      +string LastOperation
      +string DocumentOwnerLogin
      +WorkflowDeleteRelationState WorkflowRelationState
      +WorkflowDeleteReplacementUpdate WorkflowReplacementUpdate
    }

    class WorkflowDeleteRelationState {
      +bool HasWorkflowTaskHint
      +bool HasRelationRow
      +bool IsRuntimeInvalid
      +long IdTareaWorkflow
      +int IdRutaWorkflow
      +string NombreRuta
      +string Radicado
      +long IdImagen
      +bool IsPrincipalDocument
      +bool HasReplacementCandidate
      +long ReplacementDocumentId
      +bool RequiresReplacementUpdate
    }

    class WorkflowDeleteReplacementUpdate {
      +string NombreRuta
      +string WorkflowDbAlias
      +long IdTareaWorkflow
      +long CurrentDocumentId
      +long ReplacementDocumentId
    }

    class WorkflowDeleteRelationResolver {
      +ResolveAsync(context, latestLog) WorkflowDeleteRelationState
    }

    class IWorkflowDeleteRelationRepository {
      <<interface>>
      +ResolveRelationAsync(...) WorkflowDeleteRelationState
      +UpdateWorkflowReplacementAsync(...) bool
    }

    class StorageDeleteOrchestrator {
      +ExecuteAsync(...) StorageDeleteResult
    }

    class StorageDeleteTransactionCoordinator {
      +ExecuteAsync(...) StorageDeleteTransactionResult
    }

    class StorageDeleteMutationReport {
      +long IdAlmacen
      +string NombreGabinete
      +long ExpedienteId
      +bool DbCommitSuccess
      +bool ReadyForPhysicalPhase
      +list PhysicalCandidates
    }

    class IStorageDeletePhysicalExecutor {
      <<interface>>
      +ExecuteAsync(context, report) StorageDeletePhysicalResult
    }

    class StorageDeletePhysicalResult {
      +bool Success
      +bool CompensationExecuted
      +bool XmlIndexReconciliationMarked
      +string ErrorCode
    }

    class IStorageDeleteCompensationService {
      <<interface>>
      +ExecuteAsync(context, report, errorCode, failedFiles) bool
    }

    class IStorageDeleteCompensationRepository {
      <<interface>>
      +WriteEvidenceAsync(StorageDeleteCompensationEvidence, alias) bool
    }

    class StorageDeleteCompensationEvidence {
      +string RequestId
      +long IdAlmacen
      +string NombreGabinete
      +string SourceModule
      +string ErrorCode
      +string FailedFilesJson
      +datetime CreatedAt
    }

    class AppResponses~T~ {
      +bool success
      +string message
      +T data
      +AppMeta meta
      +List~AppError~ errors
    }

    class AppMeta {
      +string Status
      +string RequestId
    }

    class AppError {
      +string Type
      +string Message
      +string Field
      +string Code
      +string UserMessage
    }

    DeleteDocumentoController --> EliminarDocumentoUseCase
    DeleteDocumentoController --> DeleteHttpResultMapper
    DeleteDocumentoController --> DeleteErrorResponseFactory
    EliminarDocumentoUseCase --> StorageDeleteRequest
    EliminarDocumentoUseCase --> StorageDeleteRestrictionPipeline
    EliminarDocumentoUseCase --> DeleteErrorResponseFactory
    DeleteErrorResponseFactory --> DeleteErrorCatalog
    DeleteErrorCatalog --> DeleteErrorDescriptor
    StorageDeleteRestrictionPipeline --> IStorageDeleteRestriction
    StorageDeleteRestrictionPipeline --> StorageDeleteRestrictionContext
    StorageDeleteRestrictionContext --> StorageDeleteSnapshot
    StorageDeleteSnapshot --> WorkflowDeleteRelationState
    WorkflowDeleteRelationState --> WorkflowDeleteReplacementUpdate
    WorkflowDeleteRelationResolver --> IWorkflowDeleteRelationRepository

    EliminarDocumentoUseCase --> StorageDeleteOrchestrator
    StorageDeleteOrchestrator --> StorageDeleteTransactionCoordinator
    StorageDeleteTransactionCoordinator --> IWorkflowDeleteRelationRepository
    StorageDeleteTransactionCoordinator --> StorageDeleteMutationReport
    StorageDeleteOrchestrator --> IStorageDeletePhysicalExecutor
    IStorageDeletePhysicalExecutor --> IStorageDeleteCompensationService
    IStorageDeleteCompensationService --> IStorageDeleteCompensationRepository
    IStorageDeleteCompensationRepository --> StorageDeleteCompensationEvidence

    EliminarDocumentoUseCase --> AppResponses~T~
    AppResponses~T~ --> AppMeta
    AppResponses~T~ --> AppError
```

## SCRUM-251 - Clases agregadas/extensiones

```mermaid
classDiagram
    class IStorageDeleteWriteRepository {
      +ResolveAnexosRespuestaByDocumentoAsync(nombreGabinete, idAlmacen, connection, transaction)
      +DeleteAnexosRespuestaByDocumentoAsync(nombreGabinete, idAlmacen, connection, transaction)
    }

    class StorageDeleteAnexoRespuestaRow {
      +long IdAnexoRespuesta
      +long IdRespuestaRadicado
      +long IdImagenGabinete
      +string NombreGabinete
      +string? NombreArchivo
    }

    class StorageDeleteMutationReport {
      +int ResponseAttachmentRowsFound
      +int ResponseAttachmentRowsDeleted
      +bool ResponseAttachmentCleanupExecuted
      +bool ResponseAttachmentCleanupFailed
      +bool RollbackExecuted
      +Dictionary RowsAffected
    }

    StorageDeleteTransactionCoordinator --> IStorageDeleteWriteRepository
    IStorageDeleteWriteRepository --> StorageDeleteAnexoRespuestaRow
    StorageDeleteTransactionCoordinator --> StorageDeleteMutationReport
```
