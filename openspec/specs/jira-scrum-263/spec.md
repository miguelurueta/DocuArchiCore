# jira-scrum-263 Specification

## Purpose
TBD - created by archiving change scrum-263-implementacion-validacion-swagger. Update Purpose after archive.
## Requirements
### Requirement: Api run command
The system MUST expose `opsxj:api:run` as the official command for discovering, starting and validating the DocuArchi API host.

#### Scenario: Command is exposed
- **WHEN** an operator reads `Tools/jira-open/package.json`
- **THEN** it exposes `opsxj:api:run`
- **AND** the command executes `Tools/jira-open/api-run.ps1`

#### Scenario: Command resolves API from catalog
- **WHEN** `opsxj:api:run` starts
- **THEN** it reads `openspec/context/repo-catalog.json`
- **AND** it resolves `DocuArchi.Api` from catalog metadata
- **AND** it does not use a hardcoded path to the API project

### Requirement: Startup project safety
The command MUST prevent the coordinator MVC project from being used as the API startup project.

#### Scenario: DocuArchiCore project is rejected
- **WHEN** catalog resolution selects `DocuArchiCore.csproj` or any non-API project
- **THEN** `api:run` fails with an actionable error
- **AND** it does not execute `dotnet run`

#### Scenario: Web repo is not required
- **WHEN** `DocuArchiCore.Web` is absent
- **THEN** `api:run` does not fail only because Web is absent
- **AND** it continues validating `DocuArchi.Api`

### Requirement: Workspace mode aware preflight
The command MUST detect workspace mode and only run the API when the required API project graph is present.

#### Scenario: Full workspace permits run
- **GIVEN** all required backend repos exist
- **WHEN** `api:run` executes
- **THEN** it can run preflight, start the API and validate Swagger

#### Scenario: Partial workspace without API references fails
- **GIVEN** `DocuArchi.Api` exists but a required ProjectReference repo is missing
- **WHEN** `api:run` executes
- **THEN** it fails before `dotnet run`
- **AND** it identifies the missing repo

#### Scenario: Catalog-only ValidateOnly is limited
- **GIVEN** only the catalog is available
- **WHEN** `api:run -ValidateOnly` executes
- **THEN** it validates catalog and logical API resolution
- **AND** it does not claim real startup or Swagger validation occurred

#### Scenario: Catalog-only run fails
- **GIVEN** only the catalog is available
- **WHEN** `api:run` executes without `-ValidateOnly`
- **THEN** it fails with an actionable workspace materialization message

### Requirement: Port and URL handling
The command MUST validate ports and URLs before startup.

#### Scenario: Default port occupied can use alternate port
- **GIVEN** the default port `5022` is occupied
- **WHEN** `api:run` executes without explicit `-Port` or `-Urls`
- **THEN** it may select an alternate available port
- **AND** it reports the selected port and reason

#### Scenario: Explicit occupied port fails
- **GIVEN** the requested explicit port is occupied
- **WHEN** `api:run -Port <port>` executes
- **THEN** it fails before startup
- **AND** it reports the process/port conflict if available

#### Scenario: Codespaces URL is accepted
- **WHEN** `api:run -Urls http://0.0.0.0:5022 -NoBrowser` executes
- **THEN** it accepts the bind URL
- **AND** it uses a reachable local URL for Swagger validation when needed

### Requirement: Swagger validation
The command MUST validate the default Swagger document after startup.

#### Scenario: Swagger document is valid
- **WHEN** `/swagger/v1/swagger.json` returns HTTP 200 with valid OpenAPI JSON
- **THEN** `api:run` reports Swagger as OK
- **AND** the JSON output sets `swaggerValidated` to true

#### Scenario: Swagger document is invalid
- **WHEN** `/swagger/v1/swagger.json` is unreachable or invalid
- **THEN** `api:run` reports FAIL
- **AND** the error includes the expected endpoint

#### Scenario: Health fallback is non-blocking
- **WHEN** Swagger fails and `/health` is not configured
- **THEN** `api:run` reports health as not configured
- **AND** it does not add a second blocking error for missing health

### Requirement: Process lifecycle
The command MUST handle process lifetime predictably.

#### Scenario: ValidateOnly cleans process
- **WHEN** `api:run -ValidateOnly` starts a temporary process
- **THEN** it stops that process before exiting
- **AND** no child process remains running from the validation

#### Scenario: ValidateOnly and KeepRunning conflict
- **WHEN** `api:run -ValidateOnly -KeepRunning` executes
- **THEN** it fails with a clear parameter conflict message

#### Scenario: NoBrowser does not open browser
- **WHEN** `api:run -NoBrowser` executes
- **THEN** it validates API and Swagger
- **AND** it does not attempt to open a browser window

### Requirement: Reports and JSON output
The command MUST provide stable human and machine-readable output.

#### Scenario: Report is generated
- **WHEN** `api:run` executes
- **THEN** it writes `Tools/jira-open/.opsxj/reports/api-run-report.json`
- **AND** the report includes API project, URL, workspace mode, Swagger result, warnings and errors

#### Scenario: Output json is supported
- **WHEN** `api:run -Output json` executes
- **THEN** stdout contains machine-readable JSON
- **AND** the JSON includes `status`, `workspaceMode`, `apiRepo`, `apiProject`, `port`, `urls`, `swaggerValidated`, `warnings` and `errors`

