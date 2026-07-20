# jira-scrum-345 Specification

## Purpose
TBD - created by archiving change scrum-345-actualizacion-api-lista-plantilla. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-345.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-345

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Plantilla default endpoint
The radicacion backend MUST expose a lightweight endpoint to query the default radicacion template header without changing `GET /api/PlantillaRadicado/listaPlantilla`.

#### Scenario: Default template exists
- **WHEN** an authenticated user calls `GET /api/PlantillaRadicado/plantilla-default`
- **THEN** the API returns HTTP 200 with `AppResponses<PlantillaRadicacionDefaultDto>`
- **AND** `data.idPlantillaRadicado` is greater than zero
- **AND** `data.nombrePlantilla` is mapped from `Nombre_Plantilla_Radicado`
- **AND** `data.tipoPlantilla` is mapped from `Tipo_Plantilla`

#### Scenario: Default template is missing
- **WHEN** the repository does not resolve a default template
- **THEN** the API returns a controlled functional error
- **AND** the response includes `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND`
- **AND** the response does not expose repository exception details

#### Scenario: Alias claim is missing
- **WHEN** claim `defaulalias` is absent or invalid
- **THEN** the API returns a controlled bad request using the existing claim validation response shape

### Requirement: Layered implementation
The new behavior MUST follow the repository boundaries used by the DocuArchiCore multi-repo architecture.

#### Scenario: Controller delegates to service
- **WHEN** the endpoint handles a valid request
- **THEN** `PlantillaRadicacionController` delegates to `IPlantillaRadicacionDefaultService`
- **AND** the controller does not inject or call `ISystemPlantillaRadicadoR` directly

#### Scenario: Service reuses repository
- **WHEN** the service resolves the default template
- **THEN** it calls `ISystemPlantillaRadicadoR.SolicitaEstructuraPlantillaRadicacionDefault`
- **AND** it does not introduce new SQL for this query

#### Scenario: DI composition
- **WHEN** radicacion services are registered
- **THEN** `IPlantillaRadicacionDefaultService` is registered through `RadicacionServiceCollectionExtensions`
- **AND** `Program.cs` receives no direct service registration for this use case

### Requirement: Real E2E validation
The change MUST include a real E2E test that proves the default template id can be reused by the existing dynamic validation endpoint.

#### Scenario: Live API and DB path
- **WHEN** `RUN_SCRUM345_LIVE_E2E=1` and live credentials are available
- **THEN** the E2E logs in through the real API
- **AND** calls `GET /api/PlantillaRadicado/plantilla-default`
- **AND** uses the returned id in `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`
- **AND** validates the real `REMITENTE_COR -> IDENTIFICACION_REMITENTE` mapping
- **AND** writes sanitized evidence to `Tools/e2e-agent/reports/scrum-345-plantilla-default-radicacion-live/summary.json`

### Requirement: Enterprise technical documentation
The change MUST include technical documentation under the Radicacion/Validacion/Core enterprise documentation shape.

#### Scenario: Documentation folder is reviewed
- **WHEN** a reviewer opens `Docs/Radicacion/Validacion/Core/SCRUM-345-plantilla-default-radicacion`
- **THEN** it includes requirements, technical changes, API contracts, frontend integration, tests, observability, risks and diagrams

