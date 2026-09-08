# jira-scrum-357 Specification

## Purpose
TBD - created by archiving change scrum-357-reglas-validacion-tercero. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-357.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-357

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Configurable duplicate validation before tercero mutation
The system MUST evaluate configured duplicate rules before creating or updating dynamic terceros/remitentes.

#### Scenario: Create duplicate with equivalent unique field
- **GIVEN** an active duplicate rule references a real field with `Unico_campo=1`
- **AND** a candidate row already exists in the dynamic tercero table
- **WHEN** `POST /api/PlantillaRadicado/terceros` receives an equivalent value after normalization
- **THEN** the API returns `409`
- **AND** `meta.status` is `TERCEROS_DUPLICIDAD_DETECTADA`
- **AND** `data.duplicidad` includes rule, field and candidate details
- **AND** no duplicate row is inserted

#### Scenario: Update evaluates current and changed values
- **GIVEN** a duplicate rule combines dynamic fields
- **WHEN** `PUT /api/PlantillaRadicado/terceros/{idRegistro}` changes only one field of the combination
- **THEN** the validation evaluates current persisted values plus sent values
- **AND** excludes the edited record from candidate search

### Requirement: Dynamic metadata only
The implementation MUST NOT hardcode productive template IDs or productive dynamic column names.

#### Scenario: Resolve dynamic table and fields
- **WHEN** duplicate validation runs
- **THEN** the table name comes from `plantilla_validacion.Nombre_Plantilla`
- **AND** field names come from `campos_plantilla_validacion.Nombre_Campo`
- **AND** identifiers are validated before raw dynamic SQL is constructed

### Requirement: Unique field scope
Blocking duplicate rules MUST apply only to fields marked unique when the rule detail requires uniqueness.

#### Scenario: Existing rule references non unique field
- **GIVEN** a rule detail has `requiere_unico_campo=1`
- **AND** the referenced field has `Unico_campo<>1`
- **WHEN** duplicate validation evaluates rules
- **THEN** that rule is skipped for blocking duplicate validation
- **AND** valid rules continue to be evaluated

### Requirement: Real E2E evidence
The change MUST include a real E2E test against localhost API and MySQL.

#### Scenario: SCRUM-357 live test
- **WHEN** `RUN_SCRUM357_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum357TercerosDuplicidadReglas.live.e2e.test.js` runs
- **THEN** it creates real terceros for every configured validation rule case
- **AND** validates `TEXTO_BASICO`, `DOCUMENTO_COLOMBIA`, `NIT_BASE_DV`, `NOMBRE_TERCERO`, `NOMBRE_SIN_SUFIJO_JURIDICO`, `EMAIL`, and `TOKENS`
- **AND** validates that a rule requiring uniqueness does not block a field with `Unico_campo=0`
- **AND** validates edit flow excluding the current record and blocking another duplicate record
- **AND** verifies duplicate cases return `409` with `TERCEROS_DUPLICIDAD_DETECTADA`
- **AND** writes evidence under `Tools/e2e-agent/reports/scrum-357-terceros-duplicidad-reglas-live/summary.json`

