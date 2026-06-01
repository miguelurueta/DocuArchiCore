## Purpose

Define the accepted behavior for SCRUM-235: optimize almacenamiento documental transaction contention by reserving `system1` identity in a short transaction, preserving legacy API compatibility, and keeping same-expediente concurrent writes stable.

## Requirements

### Requirement: Short identity reservation transaction
The system MUST reserve almacenamiento identity in a short transaction before the document persistence transaction.

#### Scenario: Identity reservation commits before document persistence
- **WHEN** a valid almacenamiento request reaches the orchestration phase
- **THEN** the system reserves `PROXID`, `DISCO`, `NUMCARP` and `NUMPAG_CARP` in a dedicated short transaction
- **AND** commits that reservation before inserting gabinete, inventario, expediente/unidad, indice electronico or workflow records

#### Scenario: system1 lock is not held during document inserts
- **WHEN** the system inserts gabinete, inventario, expediente/unidad, indice electronico or workflow records
- **THEN** the `system1` row lock acquired for identity reservation has already been released

### Requirement: Monotonic non-reversible PROXID policy
The system MUST treat `system1.PROXID` as a monotonic sequence that is not reused after a committed reservation.

#### Scenario: Failure after reservation does not reuse PROXID
- **WHEN** identity reservation commits and a later document transaction or physical phase fails
- **THEN** the reserved `PROXID` is not decremented or reused
- **AND** the failure is traceable by `requestId` and `idAlmacen` when available

#### Scenario: Operational documentation explains gaps
- **WHEN** support reviews SCRUM-235 documentation
- **THEN** it explains that gaps in `PROXID` can be caused by compensated failures and do not imply document loss by themselves

### Requirement: Single disk quota lock for reservation
The system MUST avoid locking `disco_detalle` twice for the same identity reservation.

#### Scenario: Disk quota is updated during identity reservation
- **WHEN** identity reservation calculates folder/page impact
- **THEN** the system locks and updates `disco_detalle` once in the reservation phase
- **AND** the later document transaction does not repeat the same lock/update for the same reservation

#### Scenario: Disk quota remains consistent
- **WHEN** concurrent requests reserve identities for the same gabinete/disco
- **THEN** `disco_detalle.NUMERO_IMAGENES` and `NUMPAG_CARP` remain consistent with the committed reservations

### Requirement: Document transaction uses reserved identity
The document persistence transaction MUST accept and use a previously reserved identity.

#### Scenario: Transaction coordinator does not reserve identity
- **WHEN** `StorageTransactionCoordinator` persists document records
- **THEN** it receives a `StorageIdentityReservationResult`
- **AND** it does not invoke identity reservation, lock `system1`, update `system1`, or repeat disk quota reservation updates

#### Scenario: Existing functional operations are preserved
- **WHEN** the document transaction executes with a reserved identity
- **THEN** it still performs the required gabinete, inventario, expediente/unidad, indice electronico and workflow operations according to existing rules

### Requirement: Post-reservation compensation
The system MUST compensate failures after identity reservation without reusing `PROXID`.

#### Scenario: Failure before reservation commit rolls back locally
- **WHEN** identity reservation fails before commit
- **THEN** the reservation transaction rolls back
- **AND** no official `idAlmacen` is returned

#### Scenario: Failure after reservation commit is controlled
- **WHEN** a failure occurs after reservation commit
- **THEN** document records are rolled back or compensated according to the failing phase
- **AND** `PROXID` remains reserved
- **AND** audit/support information is available through `requestId`

### Requirement: Performance observability comparison
The system MUST emit enough `StoragePerf` data to compare SCRUM-235 behavior against SCRUM-233 baseline.

#### Scenario: Identity reservation stages are measured
- **WHEN** identity reservation executes
- **THEN** logs include `identityReservation.total`, `identityReservation.openConnection`, `identityReservation.begin`, `identityReservation.reserve`, `identityReservation.commit` and rollback when applicable
- **AND** logs include `requestId`, `stage`, `durationMs`, `nombreGabinete`, `usuarioId`, `idAlmacen`, `idExpediente`, `disco` and `carpeta` when available

#### Scenario: E2E evidence compares p95
- **WHEN** implementation is complete
- **THEN** E2E load runs for 20 and 50 users are executed or explicitly blocked
- **AND** the report compares p95 for endpoint and reservation stages against SCRUM-233 baseline

### Requirement: Same-expediente concurrency stability
The system MUST keep almacenamiento stable when concurrent requests target the same expediente.

#### Scenario: Concurrent same-expediente writes do not fail with DB or XML contention
- **WHEN** concurrent almacenamiento requests use the same `idExpediente`
- **THEN** the system prevents deadlocks in the expediente update path
- **AND** prevents concurrent write collisions over the same expediente XML file
- **AND** preserves 0 unexpected HTTP 500 and 0 timeouts in the required E2E load evidence

#### Scenario: Same-expediente serialization is documented
- **WHEN** E2E load evidence uses the same `idExpediente` for all requests
- **THEN** the documentation explains that endpoint latency can be dominated by functional serialization for that expediente
- **AND** distinguishes that from the optimized `system1` identity reservation stage

### Requirement: Existing API contract remains unchanged
The optimization MUST NOT change the public almacenamiento API contract.

#### Scenario: Request and response stay compatible
- **WHEN** a client consumes `POST /api/gestor-documental/almacenamiento`
- **THEN** request shape, response shape, `AppResponses`, `meta.status`, status codes and frontend behavior remain compatible

### Requirement: Technical documentation update
The implementation MUST identify and update existing technical documentation before creating new standalone documents.

#### Scenario: Documentation inventory is produced
- **WHEN** SCRUM-235 documentation is updated
- **THEN** it includes a matrix of existing documents reviewed with status and required changes

#### Scenario: Architecture/runbook/ADR are updated
- **WHEN** the transaction flow changes
- **THEN** documentation includes current vs target flow, Mermaid diagrams, ADR for `PROXID`, runbook for `system1` contention and before/after E2E evidence

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Implementation respects backend constraints
- **WHEN** proposal, design, tasks and implementation are reviewed
- **THEN** they preserve route confirmation, interface policy, DI registration, AppResponses/try-catch expectations and test requirements where applicable
