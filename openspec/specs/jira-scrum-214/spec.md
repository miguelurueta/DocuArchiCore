# jira-scrum-214 Specification

## Purpose
TBD - created by archiving change scrum-214-arquitectura-eliminar-documento. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-214.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal, design and tasks identify Jira issue SCRUM-214

### Requirement: Backend update rules baseline
All implementation artifacts MUST comply with repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Constraints are explicit in artifacts
- **WHEN** design/spec/tasks are reviewed
- **THEN** they include route confirmation, interface policy, DI policy, AppResponses behavior, try/catch policy and testing requirements

### Requirement: Delete flow MUST be phased end-to-end
Delete StorageEngineV2 MUST execute in ordered phases with strict handoff contracts.

#### Scenario: Phase order is enforced
- **WHEN** a delete request is processed
- **THEN** execution order is Restriction Pipeline -> Snapshot -> DB Transaction -> Physical Phase -> Compensation/Audit
- **AND** later phases cannot run without successful handoff from prior phase

### Requirement: Restriction Pipeline MUST block invalid or forbidden operations
The system MUST evaluate business/runtime restrictions before any transaction or filesystem delete.

#### Scenario: Restriction blocks operation
- **WHEN** a blocking rule is triggered (e.g., signed document, workflow blocked, expediente blocked)
- **THEN** DB transaction does not start
- **AND** physical phase is not executed

### Requirement: Snapshot MUST be source-of-truth for delete
The system MUST build and validate a technical snapshot before DB transaction.

#### Scenario: Snapshot inconsistent
- **WHEN** snapshot validation fails
- **THEN** delete is blocked with controlled error
- **AND** no DB mutation or physical delete is executed

### Requirement: DB delete MUST be atomic
All DB mutations for delete MUST execute in one atomic transaction with deterministic rollback.

#### Scenario: DB mutation fails mid-transaction
- **WHEN** any critical mutation step fails
- **THEN** transaction is rolled back completely
- **AND** no partial commit remains

#### Scenario: Already removed idempotency
- **WHEN** target is already deleted
- **THEN** response maps to `DELETE_ALREADY_REMOVED`
- **AND** HTTP status is `409`

### Requirement: Physical phase MUST run post-commit and safely
Physical deletion MUST execute only after successful DB commit and only on validated safe paths.

#### Scenario: DB not committed
- **WHEN** `dbCommitSuccess=false` in mutation report
- **THEN** physical phase is skipped
- **AND** an auditable warning is recorded

#### Scenario: Path traversal attempt
- **WHEN** a candidate path escapes allowed storage roots
- **THEN** file delete is blocked
- **AND** result is controlled (`DELETE_PHYSICAL_PATH_INVALID`)

### Requirement: Post-commit compensation MUST be available
The system MUST execute compensation/audit when filesystem deletion fails after DB commit.

#### Scenario: Physical delete partial failure
- **WHEN** one or more physical artifacts fail to delete post-commit
- **THEN** compensation service is invoked
- **AND** compensation outcome is audited with requestId correlation

### Requirement: Public responses MUST not leak sensitive filesystem details
The system MUST expose safe identifiers only in public delete responses.

#### Scenario: Physical result returned
- **WHEN** API returns delete physical result
- **THEN** it excludes absolute/internal filesystem paths
- **AND** includes only safe artifact identifiers and controlled errors

### Requirement: Observability MUST be requestId-centered
The delete flow MUST emit structured logs with requestId across all phases.

#### Scenario: End-to-end traceability
- **WHEN** a delete request is executed
- **THEN** each phase logs requestId, phase name, duration and result counters
- **AND** correlation enables audit reconstruction of the operation

### Requirement: Regression safety MUST be proven before closure
Delete implementation MUST not break existing upload/store capabilities.

#### Scenario: Regression suite execution
- **WHEN** QA closure runs for SCRUM-214
- **THEN** regression tests for upload/store/AppResponses contracts pass
- **AND** no critical backward-incompatible behavior is introduced

### Requirement: Documentation closure MUST be audit-ready
The change MUST produce final architecture, implementation, test, observability and ADR artifacts for SCRUM-214.

#### Scenario: Audit package review
- **WHEN** reviewers inspect docs under `Docs/GestorDocumental/EliminarDocumento/StorageEngine/`
- **THEN** they find architecture, implementation details, test evidence, observability diagnostics, metadata and ADR decisions
- **AND** SCRUM-189 traceability docs are updated as transversal historical parity references

