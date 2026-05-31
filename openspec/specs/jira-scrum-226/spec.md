# jira-scrum-226 Specification

## Purpose
TBD - created by archiving change scrum-226-actualizacion-api-visualiza-documento-de. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The change artifacts MUST keep traceability between this OpenSpec change and Jira issue SCRUM-226.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** `proposal.md` and `design.md` identify Jira issue SCRUM-226 and the visualization-document scope

### Requirement: Backend update rules baseline
Backend update work MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, `AppResponses`, try/catch and test requirements

### Requirement: Visualizacion endpoint compatibility
The system MUST preserve the public visualization API contract.

#### Scenario: Resolve endpoint remains stable
- **WHEN** a client calls `POST /api/gestor-documental/documentos/visualizacion/resolve`
- **THEN** the route, HTTP method, request DTO and `AppResponses<VisualizacionDocumentoResponseDto?>` response contract remain compatible

#### Scenario: Download token endpoint remains stable
- **WHEN** a client calls `GET /api/gestor-documental/documentos/visualizacion/download/{token}`
- **THEN** the endpoint continues resolving only valid, non-expired tokens associated with the authenticated `usuarioId`

#### Scenario: Required claims are preserved
- **WHEN** the resolve endpoint executes
- **THEN** it still requires JWT claims `defaulalias` and `usuarioid`

### Requirement: Active storage route discovery
The system MUST discover active storage routes for a gabinete from `system1rut` using the repository abstraction.

#### Scenario: Repository queries active routes
- **WHEN** `GetRoutesAsync(nombreGabinete, defaultDbAlias)` is called
- **THEN** it queries table `system1rut`
- **AND** it filters `gabinete = nombreGabinete`, `tipo_rut = 1`, and `est_rut = 1`
- **AND** it maps `ruta_gabi`, `orden_rut`, and `IDRUT`

#### Scenario: Repository orders fallback routes
- **WHEN** multiple active routes exist for the same gabinete
- **THEN** results are ordered by `orden_rut ASC` and `IDRUT ASC`

#### Scenario: Repository uses approved DB access
- **WHEN** the route repository accesses the database
- **THEN** it uses `DapperCrudEngine` with `QueryOptions`
- **AND** it does not use manual SQL, direct `QueryAsync`, direct `ExecuteAsync`, concatenated SQL, or interpolated SQL

#### Scenario: Existing single-route consumers remain compatible
- **WHEN** existing services call `GetRouteAsync`
- **THEN** they continue receiving the first active route without requiring code changes in those callers

### Requirement: Multiplex route fallback
The visualization service MUST evaluate active storage routes in priority order until a document file is resolved.

#### Scenario: First route fails and second route succeeds
- **GIVEN** a document has valid metadata
- **AND** the first active route does not contain the expected folder or file
- **AND** the second active route contains the expected file
- **WHEN** the resolve endpoint is called
- **THEN** the service returns success using the second route
- **AND** the response does not expose physical route details

#### Scenario: All routes fail
- **GIVEN** active routes exist
- **AND** none contains a resolvable document file
- **WHEN** the resolve endpoint is called
- **THEN** the service returns `success=false`
- **AND** `meta.status` is `validation`
- **AND** `errors[].Message` contains a user-friendly message
- **AND** `message` contains only sanitized technical context

#### Scenario: Duplicate routes are configured
- **GIVEN** `system1rut` returns duplicated physical routes for a gabinete
- **WHEN** the service evaluates routes
- **THEN** duplicate routes are evaluated only once
- **AND** a warning log records the configuration inconsistency

### Requirement: Legacy path resolution safety
The visualization service MUST build and validate physical paths through existing storage path policies.

#### Scenario: Legacy folder is built safely
- **WHEN** metadata provides `DISC` and `IDEX`
- **THEN** the final folder follows `<ruta_gabi>/<gabinete><disco>/<carpetaD5>`
- **AND** the implementation uses `StorageFolderLegacyPolicy`, `Path.Combine`, and `IStoragePathResolver.ResolveSafePath`

#### Scenario: Path traversal is detected
- **GIVEN** a route or computed relative path would escape the configured storage root
- **WHEN** the service resolves the path
- **THEN** the operation is blocked with a controlled response
- **AND** no physical path is exposed in the response

### Requirement: Runtime validation before physical access
The visualization flow MUST reject invalid request, claim, metadata and route values before risky filesystem operations.

#### Scenario: Invalid request values
- **WHEN** request is null, `NombreGabinete` is empty, or `IdDocumento <= 0`
- **THEN** the service returns validation without attempting database or filesystem work beyond the required validation boundary

#### Scenario: Invalid metadata values
- **WHEN** metadata has `DISC <= 0`, `IDEX <= 0`, `PAG < 0`, or required fields are missing
- **THEN** the service returns validation
- **AND** it does not attempt physical path resolution

#### Scenario: Invalid route values
- **WHEN** no active routes exist or a route has empty `ruta_gabi`
- **THEN** the service returns validation or skips the invalid route according to fallback rules
- **AND** it logs the technical reason internally

### Requirement: UX-friendly error contract
The API MUST split technical diagnostics from user-facing error messages while preserving `AppResponses`.

#### Scenario: Controlled validation error
- **WHEN** document visualization cannot resolve a physical file
- **THEN** `message` contains a sanitized technical summary
- **AND** `errors[].Message` contains an actionable user-friendly message
- **AND** `meta.status` remains compatible with frontend toast semantics

#### Scenario: Sensitive details are not exposed
- **WHEN** any validation, infrastructure or unexpected error is returned
- **THEN** the response does not include physical paths, canonical paths, stacktraces, connection strings or secrets

### Requirement: Existing visual document behavior remains intact
The system MUST preserve current successful visualization behavior.

#### Scenario: PDF document is resolved
- **GIVEN** a PDF physical file exists in a valid route
- **WHEN** the resolve endpoint is called
- **THEN** the service returns `success=true`, `Origen=ORIGINAL`, `ContentType=application/pdf`, and a temporal download URL

#### Scenario: TIF document is resolved
- **GIVEN** a TIF/TIFF document or legacy numeric sidecars exist in a valid route
- **WHEN** the resolve endpoint is called
- **THEN** the service keeps converting the document to temporary PDF
- **AND** it returns `Origen=TIF_TO_PDF` and `ContentType=application/pdf`

### Requirement: Observability for route attempts
The system MUST log enough structured information to diagnose route fallback without exposing sensitive details to API clients.

#### Scenario: Route attempt is logged
- **WHEN** a route is evaluated
- **THEN** logs include `idDocumento`, `nombreGabinete`, `usuarioId`, route attempt index, `ordenRuta`, `idRuta`, result, fail reason and duration where available

#### Scenario: Winning route is logged
- **WHEN** a route successfully resolves the document
- **THEN** logs include the winning attempt index and resolution mode without leaking the path in the API response

