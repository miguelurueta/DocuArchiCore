## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-377.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-377

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

## Decisions

### D-01: AtomicRequired is the only consistency policy in this cut

The system SHALL execute a Normal Workflow transition only under `AtomicRequired`.
`EventualConsistency`, compensation and a second commit are out of scope and MUST NOT be an automatic fallback.

### D-02: Topology is resolved by trusted server configuration

Logical WF and DA aliases, their effective database namespaces and the route/tenant mapping SHALL be resolved on the server.
The observed local schema names are evidence only and MUST NOT be hard-coded or accepted from the HTTP request.

### D-03: One connection owns every mutation

The atomic unit of work SHALL own exactly one open `IDbConnection` and one `IDbTransaction` from one selected database engine.
WF and DA MAY be in different trusted namespaces only when the selected engine and its configured principal support one local transaction across them. Identifiers SHALL be qualified only by the engine dialect from trusted, allowlisted configuration.

### D-04: Persistent state is the concurrency authority

The service SHALL lock and re-read the effective active task inside the transaction, compare the server-derived token version and use conditional writes with exact affected-row counts.

### D-05: Termination idempotency is durable and transaction-bound

The effective WF namespace SHALL provide `workflow_terminaciones_idempotencia` as a transaction-capable table for the selected engine. Its unique intention is task, Workflow user, operation and client request identifier; it persists a payload hash, lifecycle state and canonical result before commit.

### D-06: Multi-engine support is explicit and fail-closed

The implementation SHALL support only engines declared in an approved engine matrix. It SHALL select an `IWorkflowDatabaseDialect` from trusted configuration, use provider-neutral connection/transaction contracts and preserve the same atomic invariants for every enabled engine. An undeclared engine, an unavailable capability or a WF/DA pair that cannot share one local transaction SHALL return `WORKFLOW_ATOMICITY_UNAVAILABLE`; it MUST NOT fall back to a second connection, compensation or eventual consistency.

The approved matrix targets MySQL 5.1 with `MySql.Data` 9.5.0 and SQL Server 2022 with
`Microsoft.Data.SqlClient` 6.1.3. MySQL may qualify WF/DA databases on one server and
port; SQL Server requires WF/DA schemas in one database and transaction domain.
PostgreSQL is not enabled. Every target remains fail-closed until its disposable G-01
and G-04 fixture has passed.

## Requirements

### Requirement: RQ-01 — Authenticated Normal-transition HTTP contract

The API SHALL expose `POST /api/workflow/tareas/{idTarea}/terminaciones` through an `[ApiController]` and `[Authorize]` controller. It SHALL accept only the approved Normal-transition input, `tokenVersion` and a mandatory `Idempotency-Key` header. The server SHALL derive aliases, effective user, route, destination and permissions; those values MUST NOT be client inputs.

#### Scenario: Manual connector request
- **WHEN** an authenticated caller submits a valid task identifier, connector identifier, token version and idempotency key
- **THEN** the API delegates to the application service and returns an `AppResponses<T>` result with a safe request correlation identifier

#### Scenario: Unsupported transition kind
- **WHEN** the effective connector is Final, automatic-not-managed or reassignment
- **THEN** the API returns a controlled conflict or validation error and performs no write

### Requirement: RQ-02 — Dynamic topology gate

Before the first mutation, the service SHALL resolve the effective WF and DA configuration from trusted server-side data. For the selected engine it SHALL verify the same local transaction domain, one-connection eligibility, transaction-capable tables, the required privileges and the idempotency contract. It SHALL use only allowlisted namespace/table identifiers.

#### Scenario: Eligible same-engine topology
- **WHEN** the effective aliases identify namespaces in one local transaction domain of a declared engine and the WF principal can use both tables
- **THEN** the service may open the one shared transaction for the Normal transition

#### Scenario: Ineligible topology or privilege
- **WHEN** aliases point to distinct transaction domains, the engine is not declared, configuration is incomplete, a table is not transactional or the WF principal lacks a required privilege
- **THEN** the service returns `WORKFLOW_ATOMICITY_UNAVAILABLE` with HTTP 503 before mutating any table

### Requirement: RQ-03 — Atomic Normal transition

For an eligible topology, the service SHALL close exactly one active WF state, create exactly one Normal successor and update the effective DA state only when server-side configuration requires it. It SHALL write audit and idempotency records in the same transaction and commit only after every required write succeeds.

The server SHALL derive the successor assignment as exactly one of: an individual
Workflow user, or one active Workflow group associated with the effective route and
destination activity. A group successor SHALL be persisted without an arbitrary user
assignment and remain selectable by the authorized group mechanism. The HTTP request
MUST NOT provide the user, group or assignment kind.

#### Scenario: Group successor
- **WHEN** a valid Normal connector resolves exactly one active destination group and no individual user
- **THEN** the shared transaction creates the successor for the destination activity with no `Id_Usuario`, preserving the trusted group association through activity and route

#### Scenario: Balanced assignment requested
- **WHEN** the effective connector requires workload balancing and no approved policy has already resolved an individual destination
- **THEN** the server rejects the transition before opening the unit of work and MUST NOT invoke legacy balancing, choose a user from counters, or fall back to group assignment

#### Scenario: Successful transition with DA update
- **WHEN** a valid Normal transition requires DA synchronization
- **THEN** the active state, successor, DA record, audit and idempotency result are committed together

#### Scenario: Failure after WF close and before DA update
- **WHEN** an induced persistence error occurs after the conditional WF close
- **THEN** the unit of work rolls back and leaves no WF, DA, audit or idempotency effect

### Requirement: RQ-04 — Persistent idempotency and concurrency

The service SHALL reserve, compare and complete the idempotency record using D-05 inside the shared transaction. A retry with the same task, user, operation, key and payload hash SHALL return the persisted canonical result without a second transition. A reused key with a different payload hash SHALL return `WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD` with HTTP 409.

#### Scenario: Parallel distinct keys
- **WHEN** two Normal-transition requests race for the same active task using different keys
- **THEN** exactly one transition commits and the other returns `WORKFLOW_TASK_CONCURRENCY_CONFLICT` with HTTP 409

#### Scenario: Retry after ambiguous client response
- **WHEN** a committed request is repeated with its compatible idempotency key
- **THEN** the stored result is returned and no new successor, DA update or audit is created

### Requirement: RQ-05 — Safe failure, observability and cancellation

Every functional outcome SHALL use the project error catalog/factory and return a stable Code, sanitized UserMessage and requestId. The implementation SHALL log only allowed structured metadata by transaction stage. Cancellation, unexpected errors and unexpected affected-row counts SHALL roll back before returning a safe response.

#### Scenario: Cancellation before commit
- **WHEN** the request cancellation token is signaled during the transaction
- **THEN** the transaction is rolled back, no post-commit effect runs and the response contains no internal exception detail

### Requirement: RQ-06 — Schema and verification evidence

The D-05 table SHALL be deployed in every eligible effective WF namespace before writes are enabled. The implementation and tests SHALL verify the selected engine's transaction capability, required columns and unique intention index. The test suite SHALL include a one-connection WF/DA fixture write followed by rollback and post-rollback assertions for every enabled engine/topology.

#### Scenario: Missing idempotency schema contract
- **WHEN** the effective WF namespace lacks the D-05 table, required column, unique index or selected-engine transaction capability
- **THEN** the service returns `WORKFLOW_ATOMICITY_UNAVAILABLE` before any mutation

### Requirement: RQ-07 — Explicit non-goals

This cut SHALL NOT invoke legacy Web Forms/VB code, Session, dynamic scripts/events, mail, outbox, dispatch, FINALIZAR, un-managed automatic transitions or reassignment. Future operations may reuse the infrastructure contracts only after defining their own state, idempotency and test requirements.

#### Scenario: Deferred operation submitted to this endpoint
- **WHEN** a caller attempts a deferred operation through the Normal-transition contract
- **THEN** the request is rejected without closing the task

### Requirement: RQ-08 — Provider-neutral atomic persistence

The transition SHALL use `DapperCrudEngine` and `QueryOptions` for conventional CRUD that can operate on the caller-owned connection and transaction. Locks, compare-and-swap, idempotency conflict handling, exact affected-row validation and engine-specific generated-id retrieval MAY use parameterized queries in the selected dialect. Provider-specific SQL MUST remain behind the dialect/store boundary and MUST NOT be interpolated from HTTP input.

#### Scenario: Declared engine is selected
- **WHEN** trusted configuration selects an engine present in the approved matrix
- **THEN** the matching dialect performs the topology validation and all transition primitives using one local connection and transaction

#### Scenario: Engine is unsupported or lacks a required capability
- **WHEN** configuration selects no dialect, an engine outside the matrix, or a capability incompatible with the atomic operation
- **THEN** the API returns `WORKFLOW_ATOMICITY_UNAVAILABLE` before any business-table mutation

#### Scenario: Per-engine rollback evidence
- **WHEN** a selected engine reaches an induced failure after the WF close and before a required later write
- **THEN** its disposable fixture proves rollback of WF, DA, audit and idempotency with post-rollback assertions

### Requirement: RQ-09 — Normal by default and virtual destination policies

The resolver SHALL join `wf.listado_actividades_workflow` to
`wf.actividades_generales_workflow` by the persisted general-activity foreign key and
use `Nombre_tipo_actividad` only to detect `USUARIORESPONSABLE` and
`USUARIORESPONSABLERADICADOR` as Normal variants with mandatory destination policies.
Every other activity SHALL use ordinary Normal termination by default. The resolver MUST
NOT infer, enable or reject Automatic, Final or Reassignment from activity type, name,
numeric ID or `actividad_final`; those future policies require their own explicit contracts.

#### Scenario: Ordinary activity name
- **WHEN** the joined activity name is neither virtual responsible value
- **THEN** the resolver prepares an ordinary Normal termination without consulting a modern policy-mapping table

#### Scenario: Virtual responsible activity
- **WHEN** `Nombre_tipo_actividad` is `USUARIORESPONSABLE` or `USUARIORESPONSABLERADICADOR`
- **THEN** the resolver treats it as a Normal variant only after its server-side destination policy resolves completely

### Requirement: RQ-10 — Fail-closed documentary requirements

For each configured authorization, authorization-signature, structure-copy, dossier,
digital-signature or total-structure-copy flag, zero SHALL mean not required. A required
flag SHALL continue only when a registered modern reader proves the condition satisfied
and current. A missing reader, indeterminate result or unsatisfied condition SHALL reject
before opening the unit of work and MUST NOT be converted to success.

#### Scenario: Required rule has no modern reader
- **WHEN** an effective connector enables a documentary requirement whose modern reader is unavailable
- **THEN** the server rejects the termination without closing Workflow or changing DA

### Requirement: RQ-11 — Exact DA target cardinality

When the server-side plan requires a DA update, preparation and the transactional
conditional write SHALL require exactly one DA record coherent with the task, radicado
and expected state. Zero or more than one matching record SHALL produce a controlled
conflict and no committed Workflow, DA, audit or idempotency effect.

#### Scenario: Missing or ambiguous DA record
- **WHEN** the required DA lookup resolves zero records or more than one record
- **THEN** the termination is rejected and no state is modified
