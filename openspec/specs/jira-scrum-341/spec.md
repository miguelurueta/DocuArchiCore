# jira-scrum-341 Specification

## Purpose
TBD - created by archiving change scrum-341-implementacion-api-validacion-campos-rad. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-341.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-341

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Dynamic validation assignment API
The system MUST expose a backend API to resolve dynamic validation source values and return radication destination fields.

#### Scenario: Assign configured destination fields
- **WHEN** a valid request is posted to `/api/PlantillaRadicado/validacion-dinamica/asignar-campos`
- **THEN** the response uses `AppResponses<AsignacionCamposValidacionDinamicaResponseDto>`
- **AND** every returned field has `soloLectura = true`
- **AND** every returned field has `origen = "VALIDACION_DINAMICA"`

#### Scenario: Invalid request is rejected
- **WHEN** IdScript, CampoRadicacion, IdPlantillaRadicacion or IdRegistroValidacion are invalid
- **THEN** the API returns a functional error code without exposing SQL or stack traces

#### Scenario: Destination type and length are resolved from radication template
- **WHEN** a destination field is returned
- **THEN** Tipo_Campo and tam_campo are resolved from `detalle_plantilla_radicado`
- **AND** text values are truncated to destination length when applicable

### Requirement: Additive frontend metadata
The system MUST mark dynamic validation destination fields in the existing plantilla metadata response without breaking existing fields.

#### Scenario: Destination field metadata
- **WHEN** listaPlantilla returns a field configured as validation destination
- **THEN** the field includes `disable_campo = 1`
- **AND** `validacionDinamicaDestino = true`
- **AND** `validacionDinamicaOrigen` and `idScriptOrigen` identify the source script metadata

### Requirement: Enterprise technical documentation review command
The OPSXJ tooling MUST provide a local command to validate SCRUM technical documentation structure against the backend architecture review skill and Almacenamiento enterprise baseline.

#### Scenario: Manual documentation review passes
- **WHEN** an operator runs `npm.cmd --prefix Tools/jira-open run opsxj:docs-review -- SCRUM-341`
- **THEN** the command resolves the SCRUM documentation folder under `Docs`
- **AND** validates required files, API/frontend/test/observability sections, and renderable diagrams
- **AND** writes `Tools/jira-open/.opsxj/reports/docs-review-report.json`

#### Scenario: Orchestrated creation records documentation review advisory
- **WHEN** `opsxj:orchestrate:new` runs for a SCRUM issue
- **THEN** it attempts the same documentation review as advisory
- **AND** it records blockers or skipped review as OPSXJ warning without aborting initial orchestration

