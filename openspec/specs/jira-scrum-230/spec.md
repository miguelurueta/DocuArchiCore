# jira-scrum-230 Specification

## Purpose
TBD - created by archiving change scrum-230-angente-test-e2e-flow-planer. Update Purpose after archive.
## Requirements
### Requirement: Runtime contract validation
The E2E agent MUST validate JSON API responses against the expected DocuArchi `AppResponses` contract when contract validation is enabled.

#### Scenario: Valid AppResponses contract
- **WHEN** an endpoint returns JSON with `success`, `message`, `data`, `meta` and `errors`
- **THEN** the contract validator marks the response as valid
- **AND** the probe or flow keeps its HTTP-derived classification

#### Scenario: Missing required contract field
- **WHEN** an endpoint returns JSON missing `success` or `message`
- **THEN** the response is classified as `contract_invalid`
- **AND** the report includes the missing field without storing sensitive payloads

#### Scenario: Metadata required by config
- **WHEN** `contractValidation.requireMeta=true`
- **AND** the response omits `meta`
- **THEN** the response is classified as `metadata_missing`

#### Scenario: Errors required by config
- **WHEN** `contractValidation.requireErrors=true`
- **AND** the response omits `errors`
- **THEN** the response is classified as `response_incomplete`

### Requirement: Endpoint dependency classification
The E2E agent MUST classify discovered endpoints by dependency type to improve planner/reporting context.

#### Scenario: Storage endpoint discovered
- **WHEN** an endpoint path, tag or operationId contains storage/upload/almacenamiento hints
- **THEN** the endpoint dependency type is `storage`

#### Scenario: Unknown endpoint discovered
- **WHEN** no known dependency hints match
- **THEN** the endpoint dependency type is `unknown`

### Requirement: OpenAPI cache
The E2E agent MUST optionally cache Swagger/OpenAPI responses with TTL.

#### Scenario: Cache hit
- **WHEN** `openApiCache.enabled=true`
- **AND** a valid cache entry exists before TTL expiration
- **THEN** the agent reads OpenAPI from cache
- **AND** the report records `openApiCache.status=hit`

#### Scenario: Cache miss
- **WHEN** no cache entry exists or TTL expired
- **THEN** the agent fetches OpenAPI from `{baseUrl}{openApiUrl}`
- **AND** updates the cache
- **AND** the report records `openApiCache.status=miss`

### Requirement: Rate limiting
The E2E agent MUST throttle outgoing API requests when rate limiting is enabled.

#### Scenario: Request rate exceeds configured limit
- **WHEN** `rateLimit.enabled=true`
- **AND** planned requests exceed `requestsPerSecond` and `burst`
- **THEN** the agent delays requests
- **AND** reports `throttledRequests` and `delayedRequests`

### Requirement: Circuit breaker
The E2E agent MUST stop execution after repeated critical failures when circuit breaker is enabled.

#### Scenario: Circuit breaker opens
- **WHEN** consecutive critical failures reach `circuitBreaker.maxConsecutiveFailures`
- **THEN** the circuit breaker opens
- **AND** remaining steps are not executed
- **AND** the report marks the run as `degraded` or `failed`

### Requirement: Resource ownership governance
The E2E agent MUST track ownership metadata for resources captured during flow execution.

#### Scenario: Flow output saved as resource
- **WHEN** a flow step saves output values into `createdResources`
- **THEN** each resource includes `ownership`
- **AND** default ownership is `agent_created` only for values created by a mutating step
- **AND** non-mutating or externally supplied values are `unknown` or `pre_existing`

### Requirement: Extended hardening report
The E2E agent MUST extend JSON and HTML reports with hardening metrics while preserving existing report fields.

#### Scenario: E2E flow report generated
- **WHEN** a flow run finishes
- **THEN** the JSON report includes `plannerDurationMs`, `swaggerParseDurationMs`, `authDurationMs`, `flowExecutionDurationMs`, `contractValidationFailures`, `rateLimit`, `circuitBreaker`, `openApiCache` and resource ownership
- **AND** the HTML report renders contract validation, rate limiter, circuit breaker and cache sections

### Requirement: SCRUM-229 compatibility
The SCRUM-230 changes MUST remain backward-compatible with the SCRUM-229 probe and generic flow commands.

#### Scenario: Existing commands still work
- **WHEN** a user runs `npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json`
- **OR** `npm.cmd --prefix Tools/e2e-agent run e2e-agent -- --config config.local.json --flow auto --dry-run`
- **THEN** the command remains valid
- **AND** existing output fields remain available

### Requirement: OPSXJ backend rules traceability
The change artifacts MUST reference repository and testing constraints from `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Change reviewed
- **WHEN** a reviewer opens proposal, design and tasks
- **THEN** they can identify that this ticket does not create .NET controllers/services/repositories
- **AND** Node.js agent tests are the primary validation path

