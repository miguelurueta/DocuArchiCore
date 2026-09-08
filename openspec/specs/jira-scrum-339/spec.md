# jira-scrum-339 Specification

## Purpose
TBD - created by archiving change scrum-339-actualizacion-config-campos-fijos-radica. Update Purpose after archive.
## Requirements
### Requirement: Configurable fixed-field length policy
The system MUST resolve functional max lengths for fixed radicacion fields from external configuration before falling back to code defaults.

#### Scenario: Asunto length is configured externally
- **WHEN** `Radicacion:CamposFijos:Asunto:maxLength` is configured with a positive value
- **THEN** the radicacion form metadata and backend dimension validation use that configured functional max length for `ASUNTO` / `Asunto`

#### Scenario: Anexos length is configured externally
- **WHEN** `Radicacion:CamposFijos:Anexos_Cor:maxLength` is configured with a positive value
- **THEN** the radicacion form metadata and backend dimension validation use that configured functional max length for `ANEXOS_COR` / `Anexos_Cor`

#### Scenario: Missing configuration preserves defaults
- **WHEN** the fixed-field configuration section is missing or incomplete
- **THEN** `Asunto` keeps functional max length `60`
- **AND** `Anexos_Cor` keeps functional max length `60`

### Requirement: Canonical fixed-field aliases
The system MUST canonicalize fixed-field equivalents through a central policy.

#### Scenario: Frontend field names are canonicalized
- **WHEN** the backend receives `ASUNTO`
- **THEN** validation evaluates it as canonical field `Asunto`
- **WHEN** the backend receives `ANEXOS_COR`
- **THEN** validation evaluates it as canonical field `Anexos_Cor`

#### Scenario: Case-insensitive equivalents
- **WHEN** field names arrive with different casing
- **THEN** the policy resolves equivalent fixed fields case-insensitively

### Requirement: Functional length cannot exceed physical capacity
The system MUST not accept values longer than the physical or metadata-backed max length.

#### Scenario: Functional length is lower than physical length
- **GIVEN** the physical column length for `Anexos_Cor` is `100`
- **AND** the configured functional length is `60`
- **WHEN** the request sends `ANEXOS_COR` with `61` characters
- **THEN** validation fails with `MaxLength` for `Anexos_Cor`

#### Scenario: Physical length is lower than configured length
- **GIVEN** the physical or metadata-backed length for a configured field is lower than the configured functional length
- **WHEN** the request sends a value longer than the physical or metadata-backed length
- **THEN** validation fails using the lower effective length

### Requirement: No new HTTP contract
The implementation MUST NOT create a new API, controller, DTO request/response, repository, SQL object, or database table for this configuration.

#### Scenario: Existing form endpoint remains source for frontend metadata
- **WHEN** the frontend loads radicacion form structure through the existing endpoint
- **THEN** it receives the configured `max_leng_campo` for `ASUNTO` and `ANEXOS_COR`
- **AND** no frontend contract change is required

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-339.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-339

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

