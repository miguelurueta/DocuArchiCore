# jira-scrum-212 Specification

## Purpose
TBD - created by archiving change scrum-212-fix-validacion-campos-lista-documentos. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-212.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-212

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Validate required request fields before repository access
The service MUST validate critical request fields and block execution when they are missing or invalid.

#### Scenario: NombreGabinete missing
- **WHEN** `NombreGabinete` is null, empty, or whitespace
- **THEN** response MUST be `validation`
- **AND** message MUST be `NombreGabinete requerido`
- **AND** repository MUST NOT be invoked

#### Scenario: NombreGabinete invalid format
- **WHEN** `NombreGabinete` does not match regex `^[A-Za-z0-9_]+$`
- **THEN** response MUST be `validation`
- **AND** message MUST be `NombreGabinete invalido`
- **AND** repository MUST NOT be invoked

### Requirement: Enforce strict CampoRadicado whitelist
The system MUST accept only allowed values for `CampoRadicado` and MUST reject missing values.

#### Scenario: CampoRadicado missing
- **WHEN** `CampoRadicado` is null, empty, or whitespace
- **THEN** response MUST be `validation`
- **AND** message MUST be `CampoRadicado requerido`
- **AND** no data access MUST run

#### Scenario: CampoRadicado outside whitelist
- **WHEN** `CampoRadicado` is not `RADICADO` or `ENLASE`
- **THEN** response MUST be `validation`
- **AND** message MUST be `CampoRadicado invalido`
- **AND** no fallback field replacement MUST occur

### Requirement: Require Radicado and block broad queries
The system MUST require `Radicado` and MUST reject broad document-list queries when it is missing.

#### Scenario: Radicado missing
- **WHEN** `Radicado` is null, empty, or whitespace
- **THEN** response MUST be `validation`
- **AND** message MUST be `Radicado requerido`
- **AND** repository MUST NOT execute query

#### Scenario: Radicado and Search empty
- **WHEN** request does not provide a valid `Radicado`
- **THEN** query by gabinete-only MUST be blocked
- **AND** no general query MUST be executed

### Requirement: No silent fallback behavior
Implementation MUST remove silent fallback paths that alter business semantics.

#### Scenario: CampoRadicado empty fallback attempt
- **WHEN** request arrives with invalid `CampoRadicado`
- **THEN** system MUST NOT fallback automatically to `ENLASE`

#### Scenario: Radicado empty fallback attempt
- **WHEN** request arrives with empty `Radicado`
- **THEN** system MUST NOT fallback to `Search`
- **AND** system MUST return `validation`

### Requirement: Defensive repository gate and approved data-access path
Repository MUST keep defensive validation and use only approved data-access abstractions for this endpoint.

#### Scenario: Invalid request reaches repository layer
- **WHEN** repository receives invalid normalized filters
- **THEN** repository MUST return `validation` result
- **AND** MUST NOT invoke `_dapperCrudEngine.GetAllAsync`

#### Scenario: Valid request reaches repository layer
- **WHEN** all required validations pass
- **THEN** repository MUST execute with `QueryOptions` and parameterized filters
- **AND** MUST avoid SQL concatenation and direct fallback logic

### Requirement: Preserve response contract and frontend compatibility
The change MUST keep endpoint and DTO compatibility while using the existing response envelope.

#### Scenario: Validation response shape
- **WHEN** a validation error occurs
- **THEN** response MUST preserve current JSON envelope (`success`, `message`, `meta`, `errors`)
- **AND** frontend-compatible endpoint/DTO contract remains unchanged

### Requirement: Claims-based security context
The request context MUST be derived from mandatory claims.

#### Scenario: Missing required claims
- **WHEN** claim `defaulalias` or `usuarioid` is missing/invalid
- **THEN** flow MUST return validation or controlled failure according to current API policy
- **AND** alias MUST NOT be inferred from request payload

### Requirement: Structured observability for validation and query decisions
The flow MUST emit logs that allow auditing why a query was blocked or accepted.

#### Scenario: Validation blocked
- **WHEN** request is rejected by validation
- **THEN** logs MUST include `requestId`, `usuarioid`, `alias`, `nombreGabinete`, `campoRadicado`, `radicado`, and validation stage

#### Scenario: Query allowed
- **WHEN** request passes validation and repository executes
- **THEN** logs MUST include decision stage and execution duration

