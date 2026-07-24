# jira-scrum-349 Specification

## Purpose
TBD - created by archiving change scrum-349-validacion-obli-camp-visible-tercero. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-349.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-349

### Requirement: Required fields depend on visibility
Create and update operations for terceros/remitentes MUST require dynamic fields only when metadata marks the field as visible and mandatory, excluding the primary key.

#### Scenario: Create ignores hidden mandatory field
- **WHEN** `CrearAsync` receives metadata with a field where `Visible_Campo != 1`, `Obligatorio_Campo == 1` and `IDENTI_CAMPO != 1`
- **AND** the request does not include that field
- **THEN** validation MUST NOT return `TERCEROS_CREAR_REQUIRED_FIELD`
- **AND** the service MUST NOT add the missing hidden field to the persistence payload

#### Scenario: Update ignores hidden mandatory field
- **WHEN** `ActualizarAsync` receives metadata with a field where `Visible_Campo != 1`, `Obligatorio_Campo == 1` and `IDENTI_CAMPO != 1`
- **AND** the request does not include that field
- **THEN** validation MUST NOT return `TERCEROS_EDITAR_REQUIRED_FIELD`
- **AND** the service MUST NOT add the missing hidden field to the persistence payload

#### Scenario: Create still requires visible mandatory field
- **WHEN** `CrearAsync` receives metadata with a field where `Visible_Campo == 1`, `Obligatorio_Campo == 1` and `IDENTI_CAMPO != 1`
- **AND** the request does not include that field
- **THEN** validation MUST return `TERCEROS_CREAR_REQUIRED_FIELD`
- **AND** the repository create operation MUST NOT be invoked

#### Scenario: Update still requires visible mandatory field
- **WHEN** `ActualizarAsync` receives metadata with a field where `Visible_Campo == 1`, `Obligatorio_Campo == 1` and `IDENTI_CAMPO != 1`
- **AND** the request does not include that field
- **THEN** validation MUST return `TERCEROS_EDITAR_REQUIRED_FIELD`
- **AND** the repository update operation MUST NOT be invoked

### Requirement: Public API contract remains stable
SCRUM-349 MUST NOT change the public controller, route, authorization, DTO or response envelope for create/update terceros.

#### Scenario: Existing clients continue using the same payload
- **WHEN** clients call `POST /api/PlantillaRadicado/terceros` or `PUT /api/PlantillaRadicado/terceros/{idRegistro}`
- **THEN** requests continue using `TerceroGuardarRequestDto` and `TerceroActualizarRequestDto`
- **AND** responses continue using `AppResponses<TerceroOperacionResponseDto>`
- **AND** authorization claims continue to be enforced by the existing controller

### Requirement: Live E2E validates hidden required metadata
SCRUM-349 MUST include a real E2E test that uses live login, API and database metadata to prove hidden mandatory fields do not block create/update operations.

#### Scenario: Live metadata toggles from visible mandatory to hidden mandatory
- **WHEN** the E2E test temporarily sets a candidate field as `Visible_Campo_pqr = 1` and `Obligatorio_Campo = 1`
- **AND** create/update requests omit that field
- **THEN** the API MUST return the existing required-field errors
- **WHEN** the same candidate field is temporarily set as `Visible_Campo_pqr = 0` and `Obligatorio_Campo = 1`
- **AND** create/update requests omit that field
- **THEN** the API MUST allow the operations
- **AND** the test MUST restore the original metadata after execution

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Repository and DI are not changed unnecessarily
- **WHEN** SCRUM-349 is implemented
- **THEN** no SQL is added to service or controller
- **AND** `CamposPlantillaValidacionR` continues projecting `Visible_Campo` and `Obligatorio_Campo` from metadata
- **AND** DI remains unchanged unless a real inconsistency is found and documented

