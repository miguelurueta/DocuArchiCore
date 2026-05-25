# jira-scrum-215 Specification

## Purpose
TBD - created by archiving change scrum-215-implementacion-api-eliminar. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-215.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-215

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Canonical Delete API Boundary for EliminarDocumento
The system MUST expose a canonical API delete entrypoint for the EliminarDocumento domain without modifying existing AlmacenamientoDocumental routes.

#### Scenario: Canonical route availability
- **WHEN** API routes are inspected for SCRUM-215
- **THEN** the endpoint `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen:long}` exists in `DeleteDocumentoController`
- **AND** existing upload/storage endpoints remain unchanged

### Requirement: Claims and Runtime Validation Gate
The API boundary MUST enforce mandatory claims and runtime input validation before invoking delete orchestration phases.

#### Scenario: Missing required claims
- **WHEN** request does not provide `defaulalias` or `usuarioid`
- **THEN** the API returns a controlled validation/forbidden response
- **AND** no downstream delete orchestration is executed

#### Scenario: Invalid route identifier
- **WHEN** `idAlmacen` is less than or equal to zero
- **THEN** the API returns `400` with controlled validation errors

### Requirement: Feature Toggle Protection
The delete API boundary MUST be guarded by feature toggle `DELETE_STORAGE_ENGINE_V2`.

#### Scenario: Feature toggle disabled
- **WHEN** the toggle is disabled
- **THEN** the API blocks execution with controlled response
- **AND** logs include toggle state and requestId

### Requirement: Internal Context Enrichment
The API boundary MUST build an internal request context using trusted server sources only.

#### Scenario: Request metadata enrichment
- **WHEN** a valid delete request is received
- **THEN** `StorageDeleteRequest` contains:
- `IdAlmacen` from route
- `DefaultDbAlias` from claims
- `UsuarioId` from claims
- `RequestId` from `X-Request-Id` or generated value
- `IpAddress` from server helper
- **AND** no client-provided body is used for trusted fields

### Requirement: UseCase Boundary Without Delete Execution
SCRUM-215 MUST implement the use case boundary only and must not execute DB/FS delete logic.

#### Scenario: Boundary delegates without mutation
- **WHEN** use case is invoked with valid request
- **THEN** it validates boundary inputs and returns controlled `AppResponses`
- **AND** it does not run SQL, transactions, physical delete, or compensation logic

### Requirement: Structured Observability Baseline
The delete boundary MUST emit structured logs with minimum operational fields.

#### Scenario: Observability fields present
- **WHEN** request lifecycle is logged
- **THEN** logs include `requestId`, `idAlmacen`, `usuarioid`, `alias`, `ipAddress`, `featureToggleState`, and `durationMs`

### Requirement: Non-Regression for Existing Storage Flows
Introducing EliminarDocumento boundary MUST not break current storage/upload contracts.

#### Scenario: Existing endpoints unaffected
- **WHEN** regression tests are executed for existing storage/upload capabilities
- **THEN** no contract or route regressions are introduced by SCRUM-215

