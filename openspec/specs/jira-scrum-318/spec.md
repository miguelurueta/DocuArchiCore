# jira-scrum-318 Specification

## Purpose
TBD - created by archiving change scrum-318-actualiza-api-pendientes-radicacion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-318.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-318

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Compatible pending-radicacion GET endpoint
The system MUST preserve `GET /api/tramite/tramites/apListaRadicadosPendientes` as a compatible endpoint returning `AppResponses<DynamicUiTableDto>`.

#### Scenario: Existing GET consumer requests pending radicados
- **WHEN** an authenticated user calls the GET endpoint with valid `usuarioid` and `defaulalias` claims
- **THEN** the API returns HTTP 200 with `success=true`
- **AND** the response contains a `DynamicUiTableDto`
- **AND** existing fields `id_estado_radicado`, `consecutivo_radicado`, `remitente` and `fecha_registro` remain available

### Requirement: AppTable server-side POST endpoint
The system MUST add `POST /api/tramite/tramites/apListaRadicadosPendientes` for AppTable server-side paging, simple search and allowlisted sorting.

#### Scenario: AppTable requests a paged list
- **WHEN** frontend posts a `DynamicUiTableQueryRequestDto` with `Page`, `PageSize`, `Search`, `SortField` and `SortDir`
- **THEN** the service normalizes the request
- **AND** limits page size to the configured maximum
- **AND** applies only allowlisted sort fields
- **AND** returns `Pagination.Page`, `Pagination.PageSize` and `Pagination.Total`

#### Scenario: AppTable search returns no rows
- **WHEN** frontend posts a search with no matching pending radicados
- **THEN** the API returns HTTP 200 with `success=true`
- **AND** the response contains an empty `Rows` collection
- **AND** `Pagination.Total` is `0`
- **AND** columns and row action metadata are still present

### Requirement: Pending radicado row contract
The pending-radicacion table MUST include workflow task and tramite metadata without changing write models.

#### Scenario: Pending rows are returned
- **WHEN** the repository returns pending rows
- **THEN** each row includes `id_estado_radicado`, `consecutivo_radicado`, `remitente`, `tramite`, `fecha_registro` and `id_tarea_workflow`
- **AND** `tramite` is resolved from `tipo_doc_entrante.Descripcion_Doc`
- **AND** the implementation uses a read-only projection

### Requirement: Assignment row action payload
The row action `asignacion-tarea` MUST include all identifiers required by frontend to continue the assignment flow.

#### Scenario: Frontend receives table actions
- **WHEN** the table response includes `CellActions`
- **THEN** the `asignacion-tarea` request payload fields include `id_estado_radicado`
- **AND** include `id_tarea_workflow`
- **AND** include `consecutivo_radicado`

### Requirement: Safe repository query
The repository MUST use `DapperCrudEngine` and `QueryOptions` with parameterized filters and no user-value SQL concatenation.

#### Scenario: Repository builds pending-radicacion query
- **WHEN** rows or counts are queried
- **THEN** dynamic values for plantilla, usuario radicador, estado and search are sent as parameters
- **AND** the query joins `tipo_doc_entrante`
- **AND** base table filters are qualified to avoid ambiguous columns
- **AND** no `.asmx`, WebForms or Session legacy dependency is used

### Requirement: Technical documentation and real E2E evidence
The change MUST include technical documentation and real E2E evidence under the project standards.

#### Scenario: Reviewer validates documentation
- **WHEN** the reviewer opens `Docs/Radicacion/Tramite/Core/SCRUM-318-actualiza-api-pendientes-radicacion`
- **THEN** the folder contains summary, requirements, technical changes, functions, API contracts, frontend document, tests, observability, risks and Mermaid diagrams
- **AND** `06-Documento-Tecnico-Frontend.md` includes endpoint contracts and request/response examples

#### Scenario: Reviewer validates E2E evidence
- **WHEN** the reviewer opens `Tools/e2e-agent/reports/scrum-318-pendientes-radicacion-live/summary.json`
- **THEN** the evidence shows live login, GET, POST paged list and POST search scenarios against API and DB

