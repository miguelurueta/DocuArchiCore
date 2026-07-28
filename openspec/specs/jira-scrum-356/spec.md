# jira-scrum-356 Specification

## Purpose
TBD - created by archiving change scrum-356-actualizacion-reglas-formularios-tercero. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-356.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-356

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Terceros form exposes normalized validation metadata
The system SHALL expose normalized field validation metadata in terceros/remitentes dynamic form fields returned by `POST /api/PlantillaRadicado/terceros/formulario`.

#### Scenario: Visible VARCHAR field exposes max length
- **GIVEN** a visible field has `Tipo_Campo = VARCHAR(100)`
- **WHEN** the terceros/remitentes form is requested
- **THEN** the field includes `MaxLength = 100`

#### Scenario: Visible lowercase varchar field exposes max length
- **GIVEN** a visible field has `Tipo_Campo = varchar(135)`
- **WHEN** the terceros/remitentes form is requested
- **THEN** the field includes `MaxLength = 135`

#### Scenario: Visible CHAR field exposes max length
- **GIVEN** a visible field has `Tipo_Campo = CHAR(40)`
- **WHEN** the terceros/remitentes form is requested
- **THEN** the field includes `MaxLength = 40`

#### Scenario: Visible NVARCHAR field exposes max length
- **GIVEN** a visible field has `Tipo_Campo = NVARCHAR(80)`
- **WHEN** the terceros/remitentes form is requested
- **THEN** the field includes `MaxLength = 80`

#### Scenario: Non textual field does not invent max length
- **GIVEN** a visible field has `Tipo_Campo = DATE`
- **WHEN** the terceros/remitentes form is requested
- **THEN** the field includes `MaxLength = null`

#### Scenario: Capital text validation flag is exposed
- **GIVEN** a visible field has `valida_capital_text = 1`
- **WHEN** the terceros/remitentes form is requested
- **THEN** the field includes `ValidaCapitalText = true`

#### Scenario: Invisible field remains absent
- **GIVEN** a field has `Visible_Campo = 0`
- **WHEN** the terceros/remitentes form is requested
- **THEN** the field is not included in `data.Campos`

#### Scenario: Edit mode preserves values
- **GIVEN** the form is requested in `Modo = editar`
- **WHEN** the response is built
- **THEN** `Valor` continues to come from the selected record
- **AND** `MaxLength` and `ValidaCapitalText` come from metadata, not from the record value

