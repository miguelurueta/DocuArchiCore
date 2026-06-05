# jira-scrum-218 Specification

## Purpose
TBD - created by archiving change scrum-218-implementacion-orchestador-eliminar-bd-d. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-218.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-218

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Add transactional DB delete coordinator phase
The delete flow MUST include a transactional DB phase coordinator that executes atomic mutations after restriction validation.

#### Scenario: Coordinator executes after restriction gate
- **WHEN** delete request has passed restriction pipeline and snapshot validation
- **THEN** coordinator starts DB transaction and executes mutation sequence
- **AND** produces a mutation report for physical phase

### Requirement: Enforce single-transaction atomicity for DB mutations
All critical DB delete mutations in this phase MUST run under one transaction with deterministic rollback behavior.

#### Scenario: Mutation failure before commit
- **WHEN** any critical mutation step fails before commit
- **THEN** coordinator performs rollback
- **AND** returns controlled DB-phase error

### Requirement: Deterministic locking order and concurrency guard
The DB phase MUST apply lock acquisition in stable order and detect concurrency conflicts.

#### Scenario: Lock conflict or stale state
- **WHEN** lock acquisition fails or state indicates already removed/conflict
- **THEN** coordinator aborts transaction path
- **AND** returns mapped conflict/lock error code

### Requirement: Keep phase boundaries without ambiguity
The transactional DB phase MUST NOT execute physical delete or re-evaluate business restrictions.

#### Scenario: DB phase execution
- **WHEN** coordinator is running
- **THEN** it does not execute filesystem delete
- **AND** it does not duplicate restriction-rule decisions
- **AND** it only uses validated snapshot/context as source-of-truth

### Requirement: Use approved data-access abstractions
All new DB reads/writes in this phase MUST use approved abstractions.

#### Scenario: Repository implementation review
- **WHEN** reviewers inspect write/read operations for transactional delete
- **THEN** implementation uses `DapperCrudEngine` + `QueryOptions`
- **AND** avoids unsafe SQL concatenation and unmanaged query paths

### Requirement: Emit mutation handoff contract for physical phase
Coordinator MUST emit a mutation report contract consumable by the physical delete phase.

#### Scenario: Successful DB commit
- **WHEN** transaction commits successfully
- **THEN** response includes `StorageDeleteMutationReport`
- **AND** report marks `dbCommitSuccess=true` and `readyForPhysicalPhase=true`

### Requirement: Preserve API contract and status mapping
This phase MUST preserve endpoint and response envelope contracts.

#### Scenario: Existing client integration
- **WHEN** client calls existing delete endpoint
- **THEN** route and response envelope remain backward compatible
- **AND** DB-phase errors map to expected status categories without contract changes

### Requirement: Update SCRUM-214 technical documentation set
The change MUST update transactional DB phase documentation under StorageEngine path.

#### Scenario: Documentation review
- **WHEN** reviewers inspect technical artifacts
- **THEN** SCRUM-214 architecture/implementation/tests/observability/metadata docs include DB atomic phase details
- **AND** include lock strategy, rollback policy, mutation report handoff, and residual risks

