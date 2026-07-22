# jira-scrum-346 Specification

## Purpose
TBD - created by archiving change scrum-346-finalizar-api-default-plantila. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-346.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-346

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Expose default radicacion template endpoint
The backend MUST expose `GET /api/PlantillaRadicado/plantilla-default` for authenticated frontend consumers.

#### Scenario: Authenticated user requests default template
- **WHEN** an authenticated user calls `GET /api/PlantillaRadicado/plantilla-default` with claim `defaulalias`
- **THEN** the API returns `AppResponses<PlantillaRadicacionDefaultDto>`
- **AND** the response data contains only `idPlantillaRadicado`, `nombrePlantilla`, and `tipoPlantilla`

#### Scenario: Missing default alias claim
- **WHEN** the request does not have a valid `defaulalias` claim
- **THEN** the controller returns `BadRequest`
- **AND** the controller does not call `IPlantillaRadicacionDefaultService`

#### Scenario: Functional service error
- **WHEN** `IPlantillaRadicacionDefaultService` returns `success=false`
- **THEN** the controller returns `BadRequest` with the service `AppResponses<PlantillaRadicacionDefaultDto>`

### Requirement: Preserve existing plantilla APIs
The change MUST NOT alter the observable behavior of `GET /api/PlantillaRadicado/listaPlantilla`.

#### Scenario: Endpoint added without replacing listaPlantilla
- **WHEN** reviewers inspect `PlantillaRadicacionController`
- **THEN** `SolicitaPlantillaDefaultRadicacion` exists as an additional action
- **AND** `SolicitaEstructuraCamposRadicacion` remains available for `GET /api/PlantillaRadicado/listaPlantilla`

### Requirement: Controller tests are active
Controller tests for plantilla default MUST be active and executable.

#### Scenario: Focal tests run
- **WHEN** `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "PlantillaRadicacionDefault"` is executed
- **THEN** the focal tests pass
- **AND** no `PlantillaRadicacionDefault` controller test remains skipped because of a missing controller method

