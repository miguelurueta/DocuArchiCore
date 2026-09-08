# jira-scrum-351 Specification

## Purpose
TBD - created by archiving change scrum-351-api-consulta-previa-radicado. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-351.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-351
- **AND** the artifacts reference `Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md`

### Requirement: Consulta previa query endpoint
The system MUST expose `POST /api/radicacion/consulta-previa/query` to query previous radicados with dynamic filters, pagination and sorting.

#### Scenario: Valid query returns AppTable data
- **GIVEN** an authenticated user with `defaulalias` and `usuarioid`
- **AND** a valid `idPlantilla`, `tipo`, `page` and `pageSize`
- **WHEN** the client posts a valid query
- **THEN** the API returns `200 OK`
- **AND** the response is `AppResponses<DynamicUiTableDto>`
- **AND** `data.tableId` is `consultaPreviaRadicados`
- **AND** `data.pagination.page`, `data.pagination.pageSize` and `data.pagination.total` are present
- **AND** `data.sorting` reflects the normalized sort

### Requirement: DynamicUiTableDto contract
The response MUST be compatible with `useDynamicUiTableQuery` and AppTable.

#### Scenario: Table contract includes core nodes
- **WHEN** the query succeeds
- **THEN** `data.columns`, `data.rows`, `data.cellActions`, `data.menuActions`, `data.userClaims`, `data.pagination` and `data.sorting` are present
- **AND** arrays are empty arrays when no values exist, not null
- **AND** the API does not return a flat public DTO as the primary contract

### Requirement: Actions column and row menu
The table MUST expose the required AppTable action column and row menu actions.

#### Scenario: Actions metadata is present
- **WHEN** the query succeeds
- **THEN** `columns` includes an action column with key/data index/field/column name `acciones`
- **AND** the action column is visible, not sortable, not filterable, pinned right and marked as action column
- **AND** `cellActions` includes `acciones_consulta_previa`
- **AND** `menuActions` includes exactly `detalle_radicado`, `copiar_datos_radicado`, `anexar_expediente` and `relacionar_radicado`
- **AND** each row action declares payload fields for `idRadicado`, `radicado`, `idPlantilla`, `tipo` and `codigoBarras`

### Requirement: Dynamic field whitelist
The system MUST validate filters, sort and projections against the Consulta Previa structure metadata from BE-01/SCRUM-350.

#### Scenario: Allowed dynamic field appears in result
- **GIVEN** a visible and consultable field configured for the plantilla/tipo
- **WHEN** the query includes that field
- **THEN** the service allows the filter or sort according to field rules
- **AND** the field can appear in `columns`
- **AND** row values use the public canonical name

#### Scenario: Field not allowed is rejected
- **WHEN** the client sends a filter for a field that does not belong to the plantilla/tipo whitelist
- **THEN** the API returns `400 BadRequest`
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_CAMPO_NO_PERMITIDO`

#### Scenario: Invisible field is rejected
- **WHEN** the client sends a filter or sort for a field marked invisible or not consultable
- **THEN** the API returns `400 BadRequest`
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_CAMPO_NO_VISIBLE`

### Requirement: General search over fixed and dynamic fields
The system MUST support a free-text `search` request value without requiring the client to specify a field name.

#### Scenario: Search finds text in fixed fields
- **GIVEN** a valid plantilla/tipo with fixed text fields
- **WHEN** the client sends `search` with a radicado, barcode, remitente, destinatario, asunto or identificacion value
- **THEN** the repository applies a parameterized OR search over eligible fixed fields
- **AND** the response returns matching AppTable rows

#### Scenario: Search finds text in dynamic fields
- **GIVEN** a visible and consultable dynamic text field configured for the plantilla/tipo
- **WHEN** the client sends `search` with a value contained in that dynamic field
- **THEN** the repository applies the search to that dynamic field through the normalized whitelist
- **AND** the response returns matching rows without the frontend sending a column name

#### Scenario: Search excludes unsafe or incompatible fields
- **WHEN** the query builds the general search plan
- **THEN** invisible fields, non-consultable fields, date fields, action fields and unsafe physical column names are excluded
- **AND** the SQL remains parameterized

### Requirement: Request validation
The system MUST validate query request shape and normalized values before repository access.

#### Scenario: Invalid plantilla
- **WHEN** `idPlantilla <= 0`
- **THEN** the API returns `400 BadRequest`
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_ID_PLANTILLA_INVALIDO`

#### Scenario: Invalid tipo
- **WHEN** `tipo` is not `entrante` or `saliente`
- **THEN** the API returns `400 BadRequest`
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_TIPO_INVALIDO`

#### Scenario: Invalid pagination
- **WHEN** `page < 1` or `pageSize` exceeds the allowed limit
- **THEN** the API returns `400 BadRequest`
- **AND** invalid page size uses `CONSULTA_PREVIA_QUERY_PAGE_SIZE_INVALIDO`

#### Scenario: Invalid operator
- **WHEN** a filter uses an unsupported operator
- **THEN** the API returns `400 BadRequest`
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_OPERADOR_INVALIDO`

#### Scenario: Invalid date range
- **WHEN** a range filter contains invalid dates or an incoherent range
- **THEN** the API returns `400 BadRequest`
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_FECHA_INVALIDA`

#### Scenario: Invalid sort
- **WHEN** sort targets a non-sortable or unknown field
- **THEN** the API returns `400 BadRequest`
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_SORT_INVALIDO`

### Requirement: Safe repository query
The repository MUST build safe parameterized queries with `DapperCrudEngine` and `QueryOptions`.

#### Scenario: QueryOptions are built from normalized model
- **WHEN** the service calls the repository with a normalized query model
- **THEN** the repository uses `QueryOptions`, `Limit`, `Offset`, `OrderByFields` and parameterized filters
- **AND** the repository computes total records with an equivalent parameterized count
- **AND** frontend-provided SQL, table names, column names, aliases, where clauses or order by fragments are never accepted
- **AND** free-text `search` is passed only as a parameter value, never concatenated into SQL

### Requirement: Empty results
The endpoint MUST return a successful AppTable contract when the query has no matches.

#### Scenario: No rows
- **WHEN** a valid query returns no rows
- **THEN** the response has `success=true`
- **AND** `data.rows` is an empty array
- **AND** `data.pagination.total` is `0`
- **AND** columns, action column, `cellActions` and `menuActions` are still returned

### Requirement: Security and claims
The controller MUST enforce authentication and required claims.

#### Scenario: Missing token
- **WHEN** the request has no valid bearer token
- **THEN** the API returns `401 Unauthorized`

#### Scenario: Missing defaulalias
- **WHEN** the authenticated request lacks `defaulalias`
- **THEN** the API returns a cataloged error
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_CLAIM_REQUIRED`

### Requirement: Error catalog and sanitization
The system MUST use the enterprise error catalog, descriptors and response factory for public errors.

#### Scenario: Repository failure is sanitized
- **WHEN** repository access fails with technical details
- **THEN** the API returns a sanitized `AppResponses<DynamicUiTableDto>`
- **AND** the functional code is `CONSULTA_PREVIA_QUERY_REPOSITORY_ERROR`
- **AND** the public payload does not expose SQL, stack traces, tokens, passwords, connection strings or physical paths

### Requirement: Documentation
The change MUST include enterprise technical documentation for the endpoint.

#### Scenario: Documentation exists
- **WHEN** the change is ready for review
- **THEN** documentation exists under `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-351-query-radicados-consulta-previa-apptable/`
- **AND** it covers context, scope, technical changes, functions, API contract, frontend contract, tests, observability, risks and diagrams

### Requirement: E2E real coverage
The change MUST include and execute a real E2E test unless a concrete environment blocker is documented.

#### Scenario: Live E2E validates successful contract
- **WHEN** `RUN_CONSULTA_PREVIA_QUERY_LIVE_E2E=1` is set in an environment with API, JWT and DB
- **THEN** `Tools/e2e-agent/test/consultaPreviaRadicadoQuery.live.e2e.test.js` validates a real `200 OK` query
- **AND** it validates columns, rows, pagination, sorting, actions and required row operational fields

#### Scenario: Live E2E validates negative cases
- **WHEN** the live E2E runs
- **THEN** it validates field not allowed, invalid page size, invalid sort, missing token and missing `defaulalias`
- **AND** evidence is written to `Tools/e2e-agent/reports/consulta-previa-radicado-query/evidence-<timestamp>.json`

### Requirement: Legacy debt is not migrated
The implementation MUST NOT migrate WebForms or legacy UI artifacts into the backend contract.

#### Scenario: Payload does not contain legacy artifacts
- **WHEN** the API returns success or errors
- **THEN** the payload does not contain `GridView`, `UpdatePanel`, `Hidden`, `Button_`, `REE_`, `FindControl`, `__doPostBack`, WebForms HTML or SQL fragments

