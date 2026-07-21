# jira-scrum-332 Specification

## Purpose
TBD - created by archiving change scrum-332-implementacion-api-formulario-tercero. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-332.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-332

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Dynamic third-party form API
The system MUST expose `POST /api/PlantillaRadicado/terceros/formulario` to return the dynamic third-party/remitente form by `IdScript`.

#### Scenario: Create mode returns metadata
- **WHEN** an authenticated user sends `IdScript > 0` and `Modo = crear`
- **THEN** the API returns `200 OK`
- **AND** the response is `AppResponses<TerceroFormularioResponseDto>`
- **AND** the response includes `NombrePlantillaValidacion`, `CampoPrimaryKey`, `Campos[]` and `Permisos`
- **AND** fields include name, alias, type, order, visible, required, primary key, representative flags and control metadata

#### Scenario: Edit mode returns metadata and values
- **WHEN** an authenticated user sends `IdScript > 0`, `Modo = editar` and valid `IdRegistro`
- **THEN** the API returns `200 OK`
- **AND** each configured field includes its current value when present in the source row

#### Scenario: Invalid request is rejected
- **WHEN** `IdScript <= 0`, `Modo` is not `crear|editar`, or `Modo = editar` without valid `IdRegistro`
- **THEN** the API returns a controlled error with code `TERCEROS_FORMULARIO_VALIDATION`

#### Scenario: Missing default alias is rejected
- **WHEN** the authenticated context does not include claim `defaulalias`
- **THEN** the API returns a controlled error with code `TERCEROS_FORMULARIO_CLAIM_REQUIRED`

#### Scenario: Missing metadata is rejected
- **WHEN** script, validation template, fields, primary key or edit record cannot be resolved
- **THEN** the API returns a controlled error with code `TERCEROS_FORMULARIO_NOT_FOUND`

#### Scenario: Duplicated primary key is rejected
- **WHEN** edit mode lookup by primary key returns more than one row
- **THEN** the API returns a controlled error with code `TERCEROS_FORMULARIO_DUPLICATED_PK`

### Requirement: Layered backend architecture
The implementation MUST keep HTTP, use case and persistence responsibilities separated.

#### Scenario: Controller delegates logic
- **WHEN** reviewing `TercerosPlantillaValidacionController`
- **THEN** it only validates claims, resolves request id, delegates to service and maps status
- **AND** it does not access repositories or SQL directly

#### Scenario: Repository uses DapperCrudEngine and QueryOptions
- **WHEN** reviewing `TercerosPlantillaValidacionRepository`
- **THEN** database access uses `DapperCrudEngine` and `QueryOptions`
- **AND** user input is passed as filters instead of SQL string interpolation

### Requirement: Technical documentation and E2E evidence
The change MUST include enterprise technical documentation and real E2E evidence.

#### Scenario: Documentation exists in canonical route
- **WHEN** documentation is reviewed
- **THEN** it exists under `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-332-formulario-dinamico-tercero/`
- **AND** it includes requirements, technical changes, functions, API contract, frontend document, tests, observability, risks and Mermaid diagrams

#### Scenario: Real E2E passes
- **WHEN** `RUN_SCRUM332_LIVE_E2E=1` is set
- **THEN** `Tools/e2e-agent/test/scrum332TercerosFormulario.live.e2e.test.js` validates create and edit modes against the live API and MySQL
- **AND** writes evidence to `Tools/e2e-agent/reports/scrum-332-terceros-formulario-live/summary.json`

