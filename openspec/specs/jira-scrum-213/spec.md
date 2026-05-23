# jira-scrum-213 Specification

## Purpose
TBD - created by archiving change scrum-213-actualiza-inconsistencia-api-solicita-es. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-213.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-213

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Keep endpoint and response contract unchanged
The API MUST preserve the current route and response envelope while applying the fix.

#### Scenario: Existing consumer calls endpoint
- **WHEN** client calls `GET /api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea?idTareaWf={long}`
- **THEN** response type remains `AppResponses<List<RaRespuestaRadicado>>`
- **AND** no new public endpoint is required for synchronization

### Requirement: Resolve empty primary lookup using workflow fallback
When primary lookup by `ID_TAREA_WF` is empty, the service MUST attempt workflow fallback by task id.

#### Scenario: Primary query returns empty result
- **WHEN** repository returns `success=true` and `data=[]` for `idTareaWf`
- **THEN** service MUST call `ISolicitaGabineteRadicadoWorkflowService.SolicitaPorIdTareaWorkflowAsync(...)`
- **AND** fallback outcome MUST be logged

### Requirement: Synchronize ID_TAREA_WF only for inconsistent rows
The system MUST update `ra_respuesta_radicado.ID_TAREA_WF` by `RADICADO` only when existing value is `NULL` or `0`.

#### Scenario: Valid radicado resolved from workflow
- **WHEN** fallback returns a valid radicado
- **THEN** repository MUST execute conditional update:
- **AND** update criteria MUST include `ID_TAREA_WF IS NULL OR ID_TAREA_WF = 0`
- **AND** synchronization MUST be scoped to that radicado only

### Requirement: Requery is conditional on affected rows
The service MUST requery by `ID_TAREA_WF` only if synchronization affects rows.

#### Scenario: Synchronization affected rows
- **WHEN** update result returns `RowsAffected > 0`
- **THEN** service MUST requery by `ID_TAREA_WF`
- **AND** final response uses requery data

#### Scenario: Synchronization affected zero rows
- **WHEN** update result returns `RowsAffected = 0`
- **THEN** service MUST NOT perform unnecessary requery
- **AND** empty-result semantics MUST be preserved

### Requirement: Technical update result contract in repository
Repository synchronization method MUST return a technical result object, not `AppResponses`.

#### Scenario: Repository exposes synchronization method
- **WHEN** synchronization method is declared
- **THEN** it returns `UpdateIdTareaWfResult`
- **AND** result includes `Success`, `RowsAffected`, and `ErrorMessage`

### Requirement: Approved data access path
Data access for this fix MUST use `DapperCrudEngine` and `QueryOptions`.

#### Scenario: Repository implementation review
- **WHEN** reviewer inspects synchronization and query code paths
- **THEN** no direct `QueryAsync/ExecuteAsync` data-access path is used for this fix
- **AND** filters/updates are parameterized via approved abstractions

### Requirement: Controlled failures and observability
Controller, service, and repository MUST use controlled error handling and structured logs.

#### Scenario: Exception in fallback or synchronization
- **WHEN** workflow fallback or synchronization throws an exception
- **THEN** response MUST remain controlled (`success=false`, errors populated)
- **AND** stacktrace MUST NOT be exposed to clients
- **AND** logs MUST include `requestId`, `idTareaWf`, fallback and sync markers

### Requirement: Documentation path and completeness
Technical documentation for this fix MUST be updated in the new documentation path.

#### Scenario: Documentation review for SCRUM-213
- **WHEN** reviewer checks fix documents
- **THEN** references point to `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/`
- **AND** include API base update, detailed implementation, frontend integration, tests, observability, and metadata

