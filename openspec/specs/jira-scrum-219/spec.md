# jira-scrum-219 Specification

## Purpose
TBD - created by archiving change scrum-219-implementacion-eliminacion-fisica-docume. Update Purpose after archive.
## Requirements
### Requirement: Physical delete must be parity-mirror of physical storage
The system MUST implement physical delete as the counterpart of `AlmacenamientoDocumental` physical phase for managed artifacts.

#### Scenario: Storage-generated artifact has no delete policy
- **WHEN** an artifact generated/updated by storage (DIG, XML técnico, XML índice expediente when applicable) has no explicit delete/reconcile rule
- **THEN** the implementation MUST be considered incomplete
- **AND** release criteria for SCRUM-219 MUST fail

### Requirement: Physical phase must execute only with valid DB handoff
The system MUST execute physical deletion only when `StorageDeleteMutationReport` indicates committed DB transaction and enabled physical phase.

#### Scenario: Skip when DB is not committed
- **WHEN** `dbCommitSuccess = false`
- **THEN** the system MUST skip physical deletion
- **AND** return controlled code `DELETE_PHYSICAL_SKIPPED_DB_NOT_COMMITTED`

#### Scenario: Skip when handoff is invalid
- **WHEN** mutation report is null or missing required fields (`requestId`, `idAlmacen`, `gabinete`)
- **THEN** the system MUST not delete files
- **AND** return controlled code `DELETE_PHYSICAL_INVALID_REPORT`

### Requirement: Physical phase must not re-run business validations
The physical phase MUST NOT re-evaluate functional restrictions already enforced by RestrictionPipeline.

#### Scenario: Restriction ownership/module already evaluated
- **WHEN** physical phase starts
- **THEN** it MUST use handoff data only
- **AND** MUST NOT apply ownership/module-state logic again

### Requirement: Filesystem security validation is mandatory
Every candidate path MUST pass canonicalization, allowed-root validation, anti-traversal checks, and extension whitelist validation.

#### Scenario: Path traversal attempt
- **WHEN** candidate path escapes allowed root or contains traversal pattern
- **THEN** the system MUST block file deletion
- **AND** return controlled code `DELETE_PHYSICAL_PATH_INVALID`

#### Scenario: Invalid extension
- **WHEN** candidate artifact extension is outside configured whitelist
- **THEN** the system MUST block deletion for that artifact
- **AND** register warning/error with safe identifiers

### Requirement: Compensation and audit must handle post-commit failures
If any physical deletion fails after DB commit, the system MUST trigger compensation flow and technical audit.

#### Scenario: Partial physical failure
- **WHEN** at least one artifact fails and another succeeds
- **THEN** the system MUST classify result as partial failure
- **AND** return controlled code `DELETE_PHYSICAL_PARTIAL_FAILURE`
- **AND** include compensation execution status

#### Scenario: Compensation fails
- **WHEN** compensation cannot be executed
- **THEN** the system MUST return controlled code `DELETE_COMPENSATION_FAILED`
- **AND** keep technical details only in internal logs/audit

### Requirement: Public result must not expose sensitive paths
API/service output MUST expose only safe file identifiers and must never expose absolute/internal storage paths.

#### Scenario: Physical result serialization
- **WHEN** `StorageDeletePhysicalResult` is produced
- **THEN** `DeletedFiles`, `MissingFiles`, `FailedFiles` MUST contain safe identifiers
- **AND** no absolute filesystem path may be returned to consumer

