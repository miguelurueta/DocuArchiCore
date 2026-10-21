# jira-scrum-422 Specification

## Purpose
TBD - created by archiving change scrum-422-implementacion-cerrar-radicado. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-422.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-422

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: RQ-01 Authenticated close command
The system MUST expose only POST `/api/radicacion/estados/{idEstadoRadicado}/cierre` for this operation. It MUST require a positive route identifier, policyVersion `1.0`, confirmed true and a nonempty Idempotency-Key of at most 128 characters. Identity, database alias and ownership MUST be resolved from validated claims and persistence, never from client-supplied identity fields.

#### Scenario: Invalid or unauthorized request
- **WHEN** required input is invalid or the authenticated user does not own the radication state through the effective Gestion-to-Radicacion relation
- **THEN** the API returns the appropriate typed 400 or 403 response without reserving an idempotency key or changing data

### Requirement: RQ-02 Close eligibility and isolation from Workflow
The system MUST revalidate ownership, state 0, matching template/document type and module 3 under effective transactional locks before changing state to 2. It MUST NOT read, create or terminate Workflow tasks.

#### Scenario: Eligible radication without a Workflow task
- **WHEN** an authorized module-3 radication has a null, zero or nonexistent Workflow task reference
- **THEN** closure can succeed and the only business mutation is radication state 0 to 2

#### Scenario: Configuration changes before closure
- **WHEN** template, type, ownership or module no longer satisfies the close policy
- **THEN** closure is rejected and no partial closure, audit or reservation remains

### Requirement: RQ-03 Authorized durable replay
The system MUST authorize identity, alias and ownership before returning a replay. It MUST resolve completed idempotency before requiring state 0. Canonical SHA256 input MUST bind the state identifier, Gestion user, CLOSE_RADICATION operation, policyVersion and confirmation.

#### Scenario: Retry after committed closure
- **WHEN** an authorized request repeats a completed key with the same hash after state becomes 2
- **THEN** the original canonical result is returned with Replayed true and no additional writes

#### Scenario: Incompatible retry or independent second close
- **WHEN** the same key has a different hash or state is 2 without a compatible completed result
- **THEN** the API returns the corresponding idempotency or concurrency conflict; state 2 alone never proves success

### Requirement: RQ-04 Fail-closed atomic topology
The system MUST verify compatible schema, indexes, foreign keys, effective privileges and InnoDB for the state, idempotency, audit and all relevant configuration/user-relation tables. It MUST demonstrate effective locks against relevant concurrent changes through commit. Unsupported topology MUST fail with RADICATION_CLOSE_ATOMICITY_UNAVAILABLE before reservation or mutation. It MUST NOT automatically convert database engines.

#### Scenario: Nontransactional state or configuration table
- **WHEN** a participating table is MyISAM or the required transaction/locking guarantees cannot be established
- **THEN** the API returns 503 and no reservation, closure or audit is written

### Requirement: RQ-05 Single transaction and append-only audit
The system MUST use one physical connection and transaction for reservation, conditional state update, audit insertion and completion of idempotency. Completed idempotency and audit records MUST remain durable. Cancellation or failure before commit MUST roll back all these writes, preserving the principal cause separately from rollback failures.

#### Scenario: Failure after state update
- **WHEN** audit or completion fails after the conditional update
- **THEN** the state remains 0 after rollback and no orphan reservation or audit remains

#### Scenario: Competing requests
- **WHEN** two requests attempt to close the same state concurrently
- **THEN** only one closure and audit can commit; the other request produces an authorized replay or a typed conflict

### Requirement: RQ-06 Compatible policy and response contracts
The existing GET policy MUST add the canonical NextAction.CommandUri only to CloseRadication while preserving message, error codes, HTTP status and Workflow branches. The POST success data MUST expose IdEstadoRadicado, PreviousState, CurrentState, ClosedAtUtc, Replayed and AuditId through the actual configured AppResponses serialization. DI MUST remain in RadicacionTerminarServiceCollectionExtensions.

#### Scenario: Policy consumer compatibility
- **WHEN** the actual consumer reads a CloseRadication policy
- **THEN** the existing fields retain their meaning and CommandUri points to the single canonical close endpoint

### Requirement: RQ-07 Safe correlated diagnostics
The system MUST implement ERR-01 through ERR-08 from Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. Public codes and user messages MUST remain separate from available sanitized Stage, Operation, TechnicalCode and TechnicalDetail in meta.Metadata. meta.RequestId MUST correlate with structured logs in Production. Known causes, including failed repository results, MUST survive layer boundaries without exposing raw exceptions, SQL, secrets, absolute paths or personal/document data. Idempotency keys MUST NOT appear in telemetry.

#### Scenario: Technical failure in Production
- **WHEN** a known or unknown technical failure occurs, including a secondary rollback failure
- **THEN** the serialized HTTP response and correlated log provide safe available diagnostics while retaining the principal cause and excluding sensitive input

### Requirement: RQ-08 Evidence before integration
Implementation MUST retain Jira SCRUM-422 and G-07 approval traceability. Approval MUST require build, baseline regression, real MySQL transaction/concurrency/rollback checks, complete DI resolution, actual OpenAPI and authenticated HTTP evidence against an authorized isolated or local/QA fixture. Direct controller calls and mocks MUST NOT be reported as real HTTP E2E. Runtime frontend compatibility MUST remain pending if it cannot be exercised. Production mutations are forbidden.

#### Scenario: Missing real environment or fixtures
- **WHEN** an execution prerequisite is unavailable
- **THEN** the exact blocked checks are recorded without claiming enabled integration, approved E2E or completed implementation

