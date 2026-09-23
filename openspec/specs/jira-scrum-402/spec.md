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
The backend MUST expose an authenticated edit-model endpoint for an existing expediente.

#### Scenario: Existing expediente edit model
- **WHEN** a user calls `GET /api/gestion-expedientes/{idExpediente}/edit-model`
- **THEN** the API returns `AppResponses<ExpedienteEditModelDto>` with expediente detail, edit capabilities and required catalogs
- **AND** the response does not include document content, XML content or massive series/subseries payloads

#### Scenario: Blocked expediente edit model
- **WHEN** the expediente is not editable due to missing permission, auto-registration, state or ownership
- **THEN** the API returns capabilities with `PuedeEditar=false`, read-only fields and blocking reasons

### Requirement: Expediente update endpoint
The backend MUST expose an authenticated update endpoint for an existing expediente.

#### Scenario: Valid expediente update
- **WHEN** a user with `GA_EDITA_EXPEDIENTES` or `GA_MANAGER_GESTION` sends `PUT /api/gestion-expedientes/{idExpediente}`
- **THEN** the backend validates state, ownership, auto-registration, scope, references and retention
- **AND** updates `expediente_archivo` transactionally
- **AND** writes a functional log in `ra_log_expediente`
- **AND** returns `AppResponses<EditarExpedienteResponseDto>`

#### Scenario: Protected identity fields
- **WHEN** the frontend sends an update body
- **THEN** `IdExpediente` and `CodigoUnico` are not accepted from the body
- **AND** the route id remains the only expediente identifier used for the update

#### Scenario: Sanitized functional error
- **WHEN** validation, business or technical errors occur
- **THEN** the public response includes `Code`, `UserMessage` and `requestId`
- **AND** it does not expose raw exception messages, SQL, stack traces, physical paths, tokens, passwords or connection strings

### Requirement: Legacy parity for edit rules
The update flow MUST preserve critical legacy rules from `WebFormGaEditarExpediente.aspx.vb` and `ClassGaExpediente.Actualiza_Expediente_Conservacion`.

#### Scenario: Legacy edit restrictions
- **WHEN** an expediente is auto-registered, not editable by state, or belongs to another production-document owner
- **THEN** the update is rejected with a functional error

#### Scenario: Retention recalculation
- **WHEN** classification or opening date changes
- **THEN** retention dates are recalculated from the instrument, series or subseries configuration before persistence

