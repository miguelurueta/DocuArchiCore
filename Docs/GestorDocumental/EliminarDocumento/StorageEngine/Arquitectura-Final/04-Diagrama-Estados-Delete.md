# Diagrama de Estados Delete (Detallado)

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido

    RequestRecibido --> ValidationRejected: payload inválido / módulo inválido
    RequestRecibido --> RestrictionEvaluating: payload válido

    RestrictionEvaluating --> BlockedNotFound: DELETE_NOT_FOUND
    RestrictionEvaluating --> BlockedAlreadyRemoved: DELETE_ALREADY_REMOVED
    RestrictionEvaluating --> BlockedOwner: DELETE_FORBIDDEN_OWNER
    RestrictionEvaluating --> BlockedPermission: DELETE_FORBIDDEN_OWNER
    RestrictionEvaluating --> BlockedShared: DEL-BIZ-SHARED-ACTIVE
    RestrictionEvaluating --> BlockedProdRadicado: DEL-BIZ-PRODUCTION-RADICADO-ACTIVE
    RestrictionEvaluating --> BlockedWorkflowExternal: DELETE_WORKFLOW_BLOCKED\nrelacion workflow + modulo externo
    RestrictionEvaluating --> BlockedWorkflowNoReplacement: DELETE_WORKFLOW_BLOCKED\nprincipal sin sustituto
    RestrictionEvaluating --> BlockedExpediente: DELETE_EXPEDIENTE_BLOCKED
    RestrictionEvaluating --> BlockedSigned: DELETE_SIGNED_DOCUMENT_BLOCKED
    RestrictionEvaluating --> BlockedSignedVersions: DELETE_SIGNED_VERSIONS_BLOCKED
    RestrictionEvaluating --> RestrictionApproved: CanDelete=true

    RestrictionApproved --> DbTransactionRunning
    DbTransactionRunning --> WorkflowReplacementUpdated: WORKFLOW principal con sustituto
    WorkflowReplacementUpdated --> DbCommitted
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
    BlockedWorkflowExternal --> [*]
    BlockedWorkflowNoReplacement --> [*]
    BlockedExpediente --> [*]
    BlockedSigned --> [*]
    BlockedSignedVersions --> [*]
    DbFailed --> [*]
    PhysicalSuccess --> [*]
    CompensationPersisted --> [*]
    CompensationFailed --> [*]
```

## SCRUM-251 - Estados de cleanup `ra_anexos_respuesta`

```mermaid
stateDiagram-v2
    [*] --> LookupResponseAttachments
    LookupResponseAttachments --> NoRows: found = 0
    LookupResponseAttachments --> OneRow: found = 1
    LookupResponseAttachments --> MultipleRows: found > 1
    LookupResponseAttachments --> CleanupFailed: resolver falla
    OneRow --> DeleteRows
    MultipleRows --> DeleteRows: warning duplicidad
    DeleteRows --> CleanupDone: deleted = found
    DeleteRows --> CleanupFailed: deleted != found
    DeleteRows --> CleanupFailed: delete falla
    CleanupDone --> CommitPending
    NoRows --> CommitPending
    CleanupFailed --> Rollback
    CommitPending --> Rollback: falla mutacion posterior
    CommitPending --> Commit
    Commit --> PhysicalDelete
    Rollback --> [*]
    PhysicalDelete --> [*]
```
