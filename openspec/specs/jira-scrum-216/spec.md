# jira-scrum-216 Specification

## Purpose
TBD - created by archiving change scrum-216-implementacion-validacion-elimina-docume. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-216.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-216

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Delete validation must keep current HTTP contract
The delete endpoint MUST preserve `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` as external route and require query inputs `nombreGabinete` and `sourceModule`.

#### Scenario: Client requests delete with required query inputs
- **WHEN** a client invokes delete with valid `idAlmacen`, `nombreGabinete`, `sourceModule` and required auth claims
- **THEN** the API validates both query inputs as required
- **AND** gabinete-dependent validation is resolved against backend source of truth (system1 + tabla dinámica del gabinete)

### Requirement: Delete flow must evaluate restriction pipeline before transactional phases
The delete use case MUST evaluate a restriction pipeline and block the operation on first phase when business rules fail.

#### Scenario: Runtime context is invalid
- **WHEN** restriction context is null or has invalid technical fields (`idAlmacen`, `defaultDbAlias`, `usuarioId`, `requestId`)
- **THEN** the pipeline returns a blocked result with code `DELETE_RUNTIME_INVALID`
- **AND** the use case maps the result to validation response semantics

#### Scenario: One or more business restrictions fail
- **WHEN** any configured delete restriction returns a blocking error
- **THEN** the pipeline returns `CanDelete = false` and non-null error collection
- **AND** transactional delete phases are not executed

### Requirement: Functional error codes must be stable and mappable
The delete pipeline MUST emit stable domain error codes that can be mapped consistently to API responses.

#### Scenario: Document does not exist
- **WHEN** `idAlmacen` has no active document source of truth
- **THEN** the result includes `DELETE_NOT_FOUND`
- **AND** API semantics map to not-found response

#### Scenario: Document already removed
- **WHEN** the document is marked as previously removed
- **THEN** the result includes `DELETE_ALREADY_REMOVED`
- **AND** API semantics map to business conflict response

#### Scenario: Signed artifact restriction without master privilege
- **WHEN** document or versions are signed and caller does not have master delete-signature privilege
- **THEN** the result includes `DELETE_SIGNED_DOCUMENT_BLOCKED` or `DELETE_SIGNED_VERSIONS_BLOCKED`
- **AND** API semantics map to business conflict response

### Requirement: Rule execution must be observable and fault-tolerant
Restriction evaluation MUST log structured telemetry and convert unexpected rule exceptions into controlled functional errors.

#### Scenario: Rule dependency throws exception
- **WHEN** a rule fails due to dependency/runtime exception
- **THEN** the pipeline captures the failure as `DELETE_RULE_EXECUTION_FAILED`
- **AND** logs include requestId, idAlmacen, usuarioId, ruleCode, ruleOrder and duration
- **AND** no unhandled exception is propagated to controller boundary

