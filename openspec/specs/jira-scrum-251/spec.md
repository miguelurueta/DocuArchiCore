# jira-scrum-251 Specification

## Purpose
TBD - created by archiving change scrum-251-implementacion-eliminacion-anexos-elimin. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-251.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-251

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Source-of-truth relation is explicit
The change MUST define `ra_anexos_respuesta` as a document-dependent relation keyed by storage document identity.

#### Scenario: Reviewer verifies source-of-truth
- **WHEN** design, specs and tasks are reviewed
- **THEN** they identify `ra_anexos_respuesta`
- **AND** they identify `id_anexo_respuesta`, `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`, `id_imagen_gabinete`, `nombre_gabinete` and `nombre_archivo`
- **AND** they define the cleanup key as `id_imagen_gabinete = idAlmacen` and `nombre_gabinete = nombreGabinete`

### Requirement: Response attachment cleanup is transactional
Delete StorageEngineV2 MUST clean matching `ra_anexos_respuesta` rows inside the same database transaction used for the storage delete.

#### Scenario: Matching response attachment relation exists
- **GIVEN** a document delete resolves `idAlmacen` and `nombreGabinete`
- **AND** `ra_anexos_respuesta` has rows where `id_imagen_gabinete = idAlmacen` and `nombre_gabinete = nombreGabinete`
- **WHEN** Delete StorageEngineV2 executes the database mutation phase
- **THEN** all matching rows are deleted before transaction commit
- **AND** the cleanup participates in rollback if any later database mutation fails

#### Scenario: No matching response attachment relation exists
- **GIVEN** no `ra_anexos_respuesta` rows match the document
- **WHEN** Delete StorageEngineV2 executes
- **THEN** the document deletion continues normally
- **AND** the mutation report records zero response attachment rows found and deleted

#### Scenario: Cleanup fails
- **GIVEN** matching `ra_anexos_respuesta` rows exist
- **WHEN** resolving or deleting those rows fails
- **THEN** the full database transaction is rolled back
- **AND** the operation returns a controlled delete failure code without exposing stack traces

#### Scenario: Later mutation fails after cleanup
- **GIVEN** response attachment cleanup has deleted matching rows inside the transaction
- **WHEN** a later database mutation fails before commit
- **THEN** the same transaction rolls back the response attachment cleanup
- **AND** no successful audit semantics are reported

### Requirement: Response attachment cleanup uses approved data access
The cleanup MUST use `DapperCrudEngine`, `QueryOptions`, and the shared Delete StorageEngine connection/transaction.

#### Scenario: Repository resolves rows
- **WHEN** the repository resolves response attachment rows for a document
- **THEN** it filters by `id_imagen_gabinete` and `nombre_gabinete`
- **AND** it does not use manual SQL, interpolated SQL, direct `ExecuteAsync`, or direct `QueryAsync`

#### Scenario: Repository deletes rows
- **WHEN** the repository deletes response attachment rows for a document
- **THEN** it deletes all rows matching `id_imagen_gabinete` and `nombre_gabinete`
- **AND** it uses the transaction passed by the transaction coordinator

#### Scenario: Invalid repository inputs
- **GIVEN** an invalid `idAlmacen`, invalid `nombreGabinete`, closed connection or null transaction
- **WHEN** repository cleanup methods are invoked
- **THEN** they fail with a controlled error before building unsafe mutation state

### Requirement: Multiple response attachment relations are cleaned and reported
Delete StorageEngineV2 MUST remove all duplicate matching response attachment relations for the deleted document.

#### Scenario: Multiple matching rows exist
- **GIVEN** multiple `ra_anexos_respuesta` rows match `idAlmacen` and `nombreGabinete`
- **WHEN** Delete StorageEngineV2 executes cleanup
- **THEN** all matching rows are deleted
- **AND** a warning/audit signal is emitted for the data inconsistency
- **AND** the mutation report records the found and deleted row counts

#### Scenario: Multiple matching rows fail validation
- **GIVEN** multiple matching rows exist
- **AND** one row is inconsistent with the source-of-truth identity
- **WHEN** cleanup validation runs
- **THEN** the operation rolls back
- **AND** it reports a controlled inconsistency error

### Requirement: Cleanup mutation report is complete
The delete mutation report MUST expose response attachment cleanup status and row counts.

#### Scenario: Successful cleanup report
- **WHEN** Delete StorageEngineV2 completes successfully
- **THEN** `StorageDeleteMutationReport` includes response attachment rows found, rows deleted, cleanup executed status, cleanup failed status and `RowsAffected["delete_response_attachments"]`

#### Scenario: Rollback report
- **WHEN** response attachment cleanup causes rollback
- **THEN** the report indicates cleanup failure and rollback execution consistently

#### Scenario: Existing mutation report fields remain intact
- **WHEN** Delete StorageEngineV2 returns a mutation report
- **THEN** existing gabinete, disk, inventory, expediente, workflow, audit and physical handoff fields remain compatible

### Requirement: Cleanup validation prevents inconsistent mutations
Delete StorageEngineV2 MUST validate required cleanup inputs and resolved row consistency before committing mutations.

#### Scenario: Invalid cleanup inputs
- **GIVEN** `idAlmacen <= 0`, an empty/invalid `nombreGabinete`, missing snapshot/context, closed connection or null transaction
- **WHEN** response attachment cleanup is reached
- **THEN** the operation fails with a controlled error
- **AND** the database transaction is rolled back

#### Scenario: Inconsistent resolved row
- **GIVEN** a resolved `ra_anexos_respuesta` row has inconsistent identifiers or mismatched source-of-truth values
- **WHEN** cleanup validation runs
- **THEN** the operation fails with a controlled inconsistency error
- **AND** the database transaction is rolled back

#### Scenario: Rows affected mismatch
- **GIVEN** response attachment rows were resolved
- **WHEN** cleanup delete reports fewer or more rows deleted than expected
- **THEN** the operation fails with a controlled cleanup error
- **AND** the database transaction is rolled back

### Requirement: Response attachment cleanup error catalog is centralized
The implementation MUST use catalog-based error descriptors/factory methods for response attachment cleanup outcomes.

#### Scenario: Required error codes exist
- **WHEN** cleanup errors are reviewed
- **THEN** the catalog includes `DELETE_RESPONSE_ATTACHMENT_NOT_FOUND`
- **AND** it includes `DELETE_RESPONSE_ATTACHMENT_INCONSISTENT`
- **AND** it includes `DELETE_RESPONSE_ATTACHMENT_DUPLICATED`
- **AND** it includes `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED`

#### Scenario: No hardcoded user-facing cleanup errors
- **WHEN** cleanup failure responses are produced
- **THEN** user-facing code/message values come from the centralized catalog
- **AND** technical details are limited to structured logs

### Requirement: Response attachment cleanup observability is structured
The implementation MUST emit structured logs for lookup, cleanup, warnings, failures and rollback.

#### Scenario: Successful cleanup logs
- **WHEN** cleanup succeeds
- **THEN** logs include lookup start, rows found, rows deleted and commit completion
- **AND** logs include available identifiers and cleanup counters

#### Scenario: Cleanup warning logs
- **WHEN** no rows or multiple matching rows are found
- **THEN** Warning logs capture the condition without blocking successful delete unless validation fails

#### Scenario: Cleanup failure logs
- **WHEN** cleanup fails or source-of-truth is inconsistent
- **THEN** Error logs include cleanup failure and rollback context

### Requirement: Response attachment cleanup test coverage is complete
The implementation MUST include unit, contract and integration/E2E evidence for the cleanup behavior.

#### Scenario: Unit coverage
- **WHEN** unit tests run
- **THEN** repository tests verify `QueryOptions` and shared transaction usage
- **AND** coordinator tests cover zero, one, multiple, cleanup failure, row mismatch and inconsistent row cases

#### Scenario: Contract coverage
- **WHEN** contract tests run
- **THEN** mutation report shape and controlled error shape are verified
- **AND** existing `AppResponses` shape remains compatible

#### Scenario: Integration or explicit skip
- **WHEN** integration/E2E coverage is evaluated
- **THEN** MySQL/Testcontainers or manual E2E evidence validates relation deletion and rollback
- **OR** the final report records an explicit skip reason such as Docker unavailability

### Requirement: StorageEngine delete documentation is updated
The implementation MUST update technical StorageEngine delete documentation with the new response attachment cleanup behavior.

#### Scenario: Documentation review
- **WHEN** a reviewer inspects the SCRUM-251 change
- **THEN** the documentation describes cleanup policy, source-of-truth table/columns, transaction order, rollback matrix, mutation report fields, observability and test evidence

#### Scenario: Architecture final review
- **WHEN** Arquitectura Final docs are reviewed
- **THEN** sequence, class, state, priority matrix, error catalog, observability, test criteria, runbook and ADR docs reflect response attachment cleanup

