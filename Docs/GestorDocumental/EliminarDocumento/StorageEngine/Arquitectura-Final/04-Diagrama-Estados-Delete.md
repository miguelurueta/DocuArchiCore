# Diagrama de Estados Delete (Detallado)

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido

    RequestRecibido --> ValidationRejected: payload inválido / módulo inválido
    RequestRecibido --> RestrictionEvaluating: payload válido

    RestrictionEvaluating --> BlockedNotFound: DELETE_NOT_FOUND
    RestrictionEvaluating --> BlockedAlreadyRemoved: DELETE_ALREADY_REMOVED
    RestrictionEvaluating --> BlockedOwner: DELETE_FORBIDDEN_OWNER
    RestrictionEvaluating --> BlockedPermission: DELETE_DA_GABINETE_PERMISSION_DENIED
    RestrictionEvaluating --> BlockedShared: DEL-BIZ-SHARED-ACTIVE
    RestrictionEvaluating --> BlockedProdRadicado: DEL-BIZ-PRODUCTION-RADICADO-ACTIVE
    RestrictionEvaluating --> BlockedWorkflow: DELETE_WORKFLOW_BLOCKED
    RestrictionEvaluating --> BlockedExpediente: DELETE_EXPEDIENTE_BLOCKED
    RestrictionEvaluating --> BlockedSigned: DELETE_SIGNED_DOCUMENT_BLOCKED
    RestrictionEvaluating --> BlockedSignedVersions: DELETE_SIGNED_VERSIONS_BLOCKED
    RestrictionEvaluating --> RestrictionApproved: CanDelete=true

    RestrictionApproved --> DbTransactionRunning
    DbTransactionRunning --> DbFailed: DELETE_DB_*
    DbTransactionRunning --> DbCommitted

    DbCommitted --> PhysicalRunning
    PhysicalRunning --> PhysicalSuccess: DELETE_OK
    PhysicalRunning --> PhysicalFailure: DELETE_PHYSICAL_* / DEL-FS-*

    PhysicalFailure --> CompensationPersisted: DEL-FS-COMPENSATION-PERSISTED
    PhysicalFailure --> CompensationFailed: DEL-FS-COMPENSATION-FAILED

    DbCommitted --> XmlIndexPolicy
    XmlIndexPolicy --> XmlMarked: DEL-FS-XML-INDEX-RECONCILE
    XmlIndexPolicy --> XmlSkipped: expediente no aplica

    ValidationRejected --> [*]
    BlockedNotFound --> [*]
    BlockedAlreadyRemoved --> [*]
    BlockedOwner --> [*]
    BlockedPermission --> [*]
    BlockedShared --> [*]
    BlockedProdRadicado --> [*]
    BlockedWorkflow --> [*]
    BlockedExpediente --> [*]
    BlockedSigned --> [*]
    BlockedSignedVersions --> [*]
    DbFailed --> [*]
    PhysicalSuccess --> [*]
    CompensationPersisted --> [*]
    CompensationFailed --> [*]
```
