# jira-scrum-402 Specification

## Purpose
TBD - created by archiving change scrum-402-editar-expediente. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-402.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-402

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Expediente edit model endpoint
The backend MUST expose an authenticated edit-model endpoint for an existing expediente and MUST derive its editable context from persisted authoritative data.

#### Scenario: Existing expediente edit model
- **WHEN** a user calls `GET /api/gestion-expedientes/{idExpediente}/edit-model`
- **THEN** the API returns `AppResponses<ExpedienteEditModelDto>` with expediente detail, edit capabilities and required catalogs
- **AND** the response does not include document content, XML content or massive series/subseries payloads
- **AND** it returns a non-empty opaque `rowVersion`

#### Scenario: Functional state controls editing
- **WHEN** `ESTADO_EXPEDIENTE` is exactly `1`
- **THEN** state alone does not block editing regardless of `ESTADO_ARCHIVO_EXPEDIENTE`
- **AND** any null, unknown or different functional state blocks editing

#### Scenario: Blocked expediente edit model
- **WHEN** the expediente is not editable due to missing permission, auto-registration, functional state or ownership
- **THEN** the API returns capabilities with `PuedeEditar=false`, read-only fields and blocking reasons

#### Scenario: Persisted area resolves organization
- **WHEN** the expediente has a persisted area with one valid positive organization relationship
- **THEN** `idOrganigrama` is derived by the backend and `areasIniciales` corresponds to that organization

#### Scenario: Invalid persisted organization relationship
- **WHEN** the persisted area has no valid positive organization relationship or resolves ambiguously
- **THEN** the endpoint fails with `EXPEDIENTE_EDIT_ORGANIZATION_INVALID`
- **AND** it does not return a partially valid edit model

#### Scenario: Historical responsible cannot be resolved
- **WHEN** persisted responsible identification does not resolve to exactly one active responsible
- **THEN** `idResponsable` is null
- **AND** persisted responsible name and identification remain represented by the edit contract

### Requirement: Expediente update endpoint
The backend MUST expose an authenticated update endpoint for an existing expediente and MUST protect the write with an obligatory atomic concurrency token.

#### Scenario: Valid expediente update
- **WHEN** a user with `GA_EDITA_EXPEDIENTES` or `GA_MANAGER_GESTION` sends `PUT /api/gestion-expedientes/{idExpediente}` with the current `rowVersion`
- **THEN** the backend validates functional state, ownership, auto-registration, scope, references and retention
- **AND** updates `expediente_archivo` transactionally
- **AND** writes a functional log in `ra_log_expediente` in the same transaction
- **AND** returns `AppResponses<EditarExpedienteResponseDto>`

#### Scenario: Protected identity fields
- **WHEN** the frontend sends an update body
- **THEN** `IdExpediente` and `CodigoUnico` are not accepted from the body
- **AND** the route id remains the only expediente identifier used for the update

#### Scenario: Missing or malformed row version
- **WHEN** `rowVersion` is absent, blank or malformed
- **THEN** the update is rejected before writing with `EXPEDIENTE_EDIT_ROW_VERSION_REQUIRED` or `EXPEDIENTE_EDIT_ROW_VERSION_INVALID`

#### Scenario: Concurrent updates
- **WHEN** two updates use the same valid `rowVersion`
- **THEN** exactly one update succeeds
- **AND** the other returns `EXPEDIENTE_EDIT_CONCURRENCY` with HTTP 409
- **AND** the conflicting update does not write a functional log

#### Scenario: Preserve historical responsible by omission
- **WHEN** the request sends `idResponsable = null`
- **THEN** the persisted responsible name and identification are preserved
- **AND** null is not interpreted as an instruction to clear the responsible

#### Scenario: Explicit responsible replacement
- **WHEN** the request sends a positive active `idResponsable`
- **THEN** the backend persists the validated name and identification resolved for that responsible

#### Scenario: Sanitized functional error
- **WHEN** validation, business or technical errors occur
- **THEN** the public response includes `Code`, `UserMessage` and `requestId`
- **AND** it does not expose raw exception messages, SQL, stack traces, physical paths, tokens, passwords or connection strings

### Requirement: Legacy parity for edit rules
The update flow MUST preserve critical legacy rules from `WebFormGaEditarExpediente.aspx.vb` and `ClassGaExpediente.Actualiza_Expediente_Conservacion`, using the functional expediente state as the authoritative edit-state field.

#### Scenario: Legacy edit restrictions
- **WHEN** an expediente is auto-registered, has `ESTADO_EXPEDIENTE` different from `1`, or belongs to another production-document owner
- **THEN** the update is rejected with a functional error
- **AND** manager permission does not bypass functional state or auto-registration restrictions

#### Scenario: Physical archive state is not functional state
- **WHEN** `ESTADO_ARCHIVO_EXPEDIENTE` changes while `ESTADO_EXPEDIENTE` remains `1`
- **THEN** physical archive state alone does not change edit authorization

#### Scenario: Retention recalculation
- **WHEN** classification or opening date changes
- **THEN** retention dates are recalculated from the instrument, series or subseries configuration before persistence

