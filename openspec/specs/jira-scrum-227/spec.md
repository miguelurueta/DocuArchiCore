# jira-scrum-227 Specification

## Purpose
TBD - created by archiving change scrum-227-cierre-brechas-transaccionales-orchestad. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-227.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-227

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Close DB parity gaps from SCRUM-218 pending list
The delete DB coordinator MUST implement the missing transactional parity steps identified in SCRUM-218 pending documentation.

#### Scenario: Parity coverage review
- **WHEN** reviewers compare implementation against `SCRUM-218-Pendientes-Orquestador-Eliminar-BD-Delete-StorageEngine.md`
- **THEN** each listed gap has an implemented strategy
- **AND** unresolved gaps are explicitly documented with rationale

### Requirement: Keep single DB transaction for new mutation steps
All new DB mutation steps introduced by SCRUM-227 MUST execute inside the same transaction opened by `StorageDeleteTransactionCoordinator`.

#### Scenario: Failure in intermediate mutation step
- **WHEN** any new step fails before commit
- **THEN** coordinator performs rollback of the whole unit of work
- **AND** returns controlled DB-phase error code

### Requirement: Preserve restriction pipeline priority and avoid rule ambiguity
The sequence MUST preserve business-rule execution precedence: global/module restrictions first, transactional DB phase second.

#### Scenario: Delete request enters application flow
- **WHEN** a request is processed
- **THEN** restriction pipeline decides `CanDelete` before transaction starts
- **AND** transaction layer does not duplicate business restriction logic already covered by rules

### Requirement: Enforce deterministic lock order for expanded delete sequence
The expanded DB phase MUST acquire locks in stable order to reduce deadlock risk.

#### Scenario: Concurrent deletes on related entities
- **WHEN** two requests contend for shared records
- **THEN** lock acquisition order is consistent with design policy
- **AND** lock conflicts are mapped to controlled error path

### Requirement: Apply official table policies for delete DB phase
The implementation MUST enforce documented policies for critical tables/fields.

#### Scenario: Delete affecting storage counters and inventory
- **WHEN** delete mutates `disco_detalle`, inventario and expediente/unidad
- **THEN** counters never end negative
- **AND** default inventory action is controlled annulment (not hard delete)
- **AND** `system1.proxid` is not reverted

### Requirement: Update mutation report with data needed for physical handoff
`StorageDeleteMutationReport` MUST remain the source-of-truth handoff object for physical phase.

#### Scenario: Successful DB commit
- **WHEN** transaction commits
- **THEN** mutation report includes affected identifiers and per-step `rowsAffected`
- **AND** marks DB phase success flags for downstream physical execution

### Requirement: Update technical documentation set with SCRUM-227 outcomes
The StorageEngine technical docs MUST be updated to reflect implemented parity closure and residual risks.

#### Scenario: Technical review after implementation
- **WHEN** reviewer inspects docs under `Docs/GestorDocumental/EliminarDocumento/StorageEngine`
- **THEN** docs include matrix alta->delete, lock order, no-negativity rules, rollback strategy and residual gaps

