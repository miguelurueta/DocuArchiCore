# jira-scrum-315 Specification

## Purpose
TBD - created by archiving change scrum-315-actualizacion-servicio-configuracion-upl. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-315.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-315

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Configuracion upload frontend contract compatibility
The system MUST preserve the frontend request contract for configuration upload lookup.

#### Scenario: Frontend sends current request
- **WHEN** frontend sends `GET /api/gestor-documental/configuracion-upload?nameProceso=CORRESPO` with a valid Bearer token
- **THEN** the API accepts `nameProceso` from query string
- **AND** no request body is required
- **AND** the response uses `AppResponses<List<ConfiguracionUploadResponseDto>>`

### Requirement: Configuracion upload populated response
The system MUST return populated configuration fields for an existing process instead of a row with null properties.

#### Scenario: CORRESPO exists in configuration table
- **WHEN** `ra_config_upload_gestion` contains a row for `NAME_PROCESO = CORRESPO`
- **THEN** the response data contains `IdConfigUploadGestion`, `ExtensionUpload`, `LengUpload`, `NameProceso` and `EstadoProceso`
- **AND** none of those fields is null
- **AND** `ExtensionUpload` contains `.PDF`
- **AND** `LengUpload` is greater than zero
- **AND** `EstadoProceso` equals `1`

### Requirement: Public DTO boundary
The API MUST expose a public DTO instead of the persistence model.

#### Scenario: Swagger and controller response are inspected
- **WHEN** the configuration upload endpoint response type is reviewed
- **THEN** it references `ConfiguracionUploadResponseDto`
- **AND** it does not expose `RaConfiguracionUploadModel` as the public response contract

### Requirement: Explicit persistence projection
The repository MUST use `DapperCrudEngine + QueryOptions` with explicit column aliases.

#### Scenario: Repository builds query options
- **WHEN** the repository queries `ra_config_upload_gestion`
- **THEN** `RawSelect` contains explicit aliases for `ID_CONFIG_UPLOAD_GESTION`, `EXTENSION_UPLOAD`, `LENG_UPLOAD`, `NAME_PROCESO` and `ESTADO_PROCESO`
- **AND** the filter is parameterized by `NAME_PROCESO`
- **AND** `SELECT *` is not used

### Requirement: Real E2E evidence
The change MUST provide a live E2E test that validates the endpoint response or records the exact environment blocker.

#### Scenario: Live environment is available
- **WHEN** `RUN_CONFIG_UPLOAD_LIVE_E2E=1` is set and login succeeds
- **THEN** the E2E calls the real API and validates that required fields are not null
- **AND** it writes `Tools/e2e-agent/reports/configuracion-upload-live/summary.json`

#### Scenario: Live environment is unavailable
- **WHEN** login or transport fails before the endpoint call
- **THEN** the E2E fails
- **AND** it writes the blocker details to `summary.json` without storing JWT, passwords or authorization headers

