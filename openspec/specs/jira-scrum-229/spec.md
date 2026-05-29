# jira-scrum-229 Specification

## Purpose
TBD - created by archiving change scrum-229-agente-pruebas-e2e. Update Purpose after archive.
## Requirements
### Requirement: E2E agent CLI scaffold
The system MUST provide a Node.js CLI tool under `Tools/e2e-agent` for API technical probe execution.

#### Scenario: Tool structure exists
- **WHEN** the change is implemented
- **THEN** `Tools/e2e-agent/package.json`, `README.md`, `.gitignore`, `config.local.example.json` and the required `src/*.js` modules exist
- **AND** `reports/`, `.tmp/`, `.env` and local sensitive files are ignored by git

#### Scenario: Windows command support
- **WHEN** a user runs the tool on the project Windows environment
- **THEN** the README documents `npm.cmd --prefix Tools/e2e-agent install`
- **AND** the README documents `npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json`

### Requirement: Runtime configuration validation
The agent MUST validate local configuration before executing probes.

#### Scenario: Invalid config fails fast
- **WHEN** config is missing `baseUrl`, `openApiUrl`, `auth.loginUrl`, `auth.tokenPath`, valid `probe.includeMethods`, or valid `probe.timeoutMs`
- **THEN** execution stops with a clear error
- **AND** the process exits with code `2`

#### Scenario: Environment variables are resolved
- **WHEN** config contains `${E2E_USER}` or `${E2E_PASSWORD}`
- **THEN** the agent resolves values from environment variables
- **AND** missing required credentials fail before probe execution

### Requirement: JWT authentication
The agent MUST authenticate against the configured DocuArchi.Api login endpoint and keep the JWT only in memory.

#### Scenario: Login returns token
- **WHEN** `POST /api/accout/ValidaUserAplicacion` returns a response containing `data.token`
- **THEN** the agent extracts the token using `auth.tokenPath`
- **AND** subsequent protected probes use `Authorization: Bearer <token>`

#### Scenario: Login token missing
- **WHEN** login succeeds at HTTP level but no token exists at `auth.tokenPath`
- **THEN** the agent classifies authentication as `auth_failed`
- **AND** exits with code `2` if no further probe execution is possible

### Requirement: Swagger/OpenAPI discovery
The agent MUST discover endpoints from the configured Swagger/OpenAPI document.

#### Scenario: OpenAPI parsed successfully
- **WHEN** `{baseUrl}{openApiUrl}` returns a valid OpenAPI document
- **THEN** the agent extracts path, method, operationId, tags, security, path params, query params, request body, content types and responses

#### Scenario: Swagger invalid
- **WHEN** Swagger cannot be fetched or parsed
- **THEN** the agent fails with classification `swagger_error`
- **AND** exits with code `2`

### Requirement: Dry-run mode
The agent MUST support dry-run discovery without executing discovered API endpoints.

#### Scenario: Dry-run only authenticates and discovers
- **WHEN** the user runs `probe --dry-run`
- **THEN** the agent may call only the configured login endpoint and Swagger endpoint
- **AND** discovered business endpoints are classified and reported without being executed

### Requirement: Safe endpoint execution
The agent MUST execute only safe technical probes according to configuration.

#### Scenario: DELETE blocked by default
- **WHEN** `probe.allowDestructiveMethods=false`
- **AND** a discovered endpoint uses `DELETE`
- **THEN** the endpoint is not executed
- **AND** it is classified as `not_executable`
- **AND** the reason is `destructive_method_disabled`

#### Scenario: Auth probe without token
- **WHEN** a protected endpoint is executable
- **THEN** the agent calls it without `Authorization`
- **AND** expects HTTP `401` or `403`
- **AND** a `200` response is reported as `warning`

#### Scenario: Auth probe with token
- **WHEN** a protected endpoint is executable
- **THEN** the agent calls it with a valid JWT
- **AND** HTTP `401` is classified as `auth_failed`
- **AND** HTTP `500` is classified as `unexpected_500`

#### Scenario: Empty body probe
- **WHEN** an executable `POST`, `PUT`, or `PATCH` endpoint accepts JSON
- **THEN** the agent sends `{}` as an empty body probe
- **AND** HTTP `500` is classified as `unexpected_500`

### Requirement: Payload and parameter generation
The agent MUST generate minimal values for supported schemas and classify unsupported requirements.

#### Scenario: JSON body payload generated
- **WHEN** a request body schema is `application/json`
- **THEN** the agent generates required fields using type defaults and known DocuArchi field hints

#### Scenario: Path parameter generated
- **WHEN** an endpoint contains path params such as `id`, `idAlmacen`, `*Id`, `guid`, or `requestId`
- **THEN** the agent generates deterministic safe values
- **AND** unresolved required params are classified as `missing_path_param`

#### Scenario: Unsupported content type
- **WHEN** an endpoint requires `multipart/form-data` or `application/octet-stream`
- **THEN** the MVP classifies it as `unsupported_content_type`
- **AND** does not execute the endpoint unless a future explicit flow supports it

### Requirement: Result classification and exit codes
The agent MUST classify probe outcomes and return stable exit codes.

#### Scenario: Business or validation response
- **WHEN** an endpoint returns HTTP `400`, `404`, or `409` with `success=false` or `errors`
- **THEN** the result is classified as `business_or_validation`

#### Scenario: Critical execution failure
- **WHEN** any executable endpoint returns `unexpected_500`
- **OR** a protected endpoint returns `auth_failed` with a valid token
- **THEN** the process exits with code `1`

#### Scenario: Successful technical run
- **WHEN** no critical execution failures occur
- **THEN** the process exits with code `0`

### Requirement: Secret masking
The agent MUST prevent sensitive values from being printed or persisted.

#### Scenario: Reports are sanitized
- **WHEN** reports or logs include request metadata
- **THEN** passwords, JWTs, Authorization headers, Cookie headers, Set-Cookie headers and connection strings are masked
- **AND** the real login body is not persisted

### Requirement: JSON and HTML reports
The agent MUST generate machine-readable and human-readable reports.

#### Scenario: JSON report generated
- **WHEN** a probe run finishes
- **THEN** `reports/api-probe-{timestamp}.summary.json` is created
- **AND** it includes `runId`, `environment`, `baseUrl`, `startedAt`, `finishedAt`, `status`, `summary`, `auth`, `endpoints`, `failures` and `warnings`

#### Scenario: HTML report generated
- **WHEN** a probe run finishes
- **THEN** `reports/api-probe-{timestamp}.report.html` is created
- **AND** it includes summary, endpoint table, state filters, critical errors and basic metrics

### Requirement: Generic flow guidance
The documentation MUST explain how business flows work through generic inference or declarative configuration.

#### Scenario: Storage-like guidance documented
- **WHEN** a reviewer opens `Tools/e2e-agent/README.md`
- **THEN** it explains that `almacenamiento-documental` is an inferable/declarative example, not a hardcoded flow
- **AND** documents the generic `--flow auto` command

### Requirement: Generic automatic flow command
The agent MUST provide an automatic command compatible with the repository requirement model without requiring a hardcoded business flow.

#### Scenario: Flow command is available
- **WHEN** a user runs `npm run e2e-agent -- --config config.local.json --flow auto --env local --no-interactive`
- **THEN** the CLI authenticates with JWT
- **AND** discovers endpoints from Swagger/OpenAPI
- **AND** builds a generic executable plan or reports why the plan needs input
- **AND** writes JSON and HTML reports

### Requirement: Generic flow planning
The agent MUST infer flow candidates from OpenAPI metadata and optional local configuration.

#### Scenario: Flow is inferred from endpoint relationships
- **WHEN** endpoints share path prefixes, IDs, request fields or response fields
- **THEN** the planner proposes ordered steps
- **AND** maps response values from previous steps into later path/query/body inputs

#### Scenario: Flow is ambiguous
- **WHEN** required parameters cannot be inferred safely
- **THEN** the flow is marked `needs_input`
- **AND** the report includes missing fields and suggested config entries

#### Scenario: Mutating steps are protected
- **WHEN** a flow contains `POST`, `PUT`, `PATCH` or `DELETE`
- **THEN** execution requires explicit config permission for mutating/destructive methods
- **AND** blocked steps are reported without being executed

### Requirement: Flow fixtures
The agent MUST provide generic fixture support for endpoints that require files or binary bodies.

#### Scenario: File fixture metadata is generated
- **WHEN** a flow step declares or infers a file/body fixture
- **THEN** the agent reads fixture path, file name, extension, byte length and SHA256
- **AND** sends binary content only when the content type and mutation policy are allowed

### Requirement: Business rule matrix reporting
The agent MUST report declarative non-destructive business-rule matrices when configured for an endpoint.

#### Scenario: Rules are reported without destructive execution
- **WHEN** a flow report is generated
- **THEN** the report includes configured business rules with expected HTTP status and data requirements
- **AND** rules without concrete data are marked `not_executed`

### Requirement: Concurrency reporting
The agent MUST support basic concurrency execution for configured flows.

#### Scenario: Flow concurrency is requested
- **WHEN** the user runs with `--concurrency <n>` and `--duration <seconds>`
- **THEN** the agent runs flow iterations in parallel workers
- **AND** reports total requests, successful requests, failed requests, error rate, requests per second and latency percentiles

