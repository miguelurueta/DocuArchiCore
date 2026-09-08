# jira-scrum-376 Specification

## Purpose
TBD - created by archiving change scrum-376-conectores-regla-terminar-tarea. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-376.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-376

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Trusted workflow transition context
The system MUST derive the effective workflow user, group, database alias, active task, route and source from authenticated claims and persisted data; the client MUST provide only a positive task identifier.

#### Scenario: Client attempts to choose routing data
- **WHEN** a caller supplies a task identifier but attempts to influence route, activity, group, destination or connector through any other input
- **THEN** the preview ignores those values and resolves every such value from server-side data

#### Scenario: Workflow identity cannot be resolved
- **WHEN** `login` or `defaulaliaswf` is absent or the login has no active workflow user
- **THEN** the API returns a sanitized `AppResponses` error with a stable functional code and requestId without returning connector data

### Requirement: Deterministic connector resolution
The system MUST resolve exactly the configured connector source for the active task: Ruta when no effective workflow flow exists and Flujo when `FLUJO_TRABAJO_WF` is positive.

#### Scenario: Ruta connector lookup
- **WHEN** an active Ruta task is requested
- **THEN** the repository filters `actividades_disponibles_envio` by the effective group, origin activity and route, and publishes only safe destination data

#### Scenario: Flujo connector lookup
- **WHEN** an active Flujo task is requested
- **THEN** the repository filters `wf_registro_conectores_actividades_envio_flujo_trabajo` by effective flow and source activity, applying the configured source-user restriction as a parameter

#### Scenario: Contradictory duplicate configuration
- **WHEN** a resolver receives the same stable connector identifier from both sources with different safe destination or rule data
- **THEN** it returns `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` instead of choosing a destination by database order

### Requirement: Typed and safe rule contract
The system MUST normalize verified connector flags into `ConnectorRuleSet` and return structured rule violations without exposing SQL, aliases, source/destination users or other administrative configuration.

#### Scenario: Rule has no approved source
- **WHEN** a policy requires a rule for which no approved configuration source exists, including related attachments
- **THEN** validation returns `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE` with HTTP 409 and no inferred boolean value

### Requirement: Read-only preview and observable errors
The future preview use case (Prompt 03) MUST expose `GET /api/workflow/tareas/{idTarea}/transiciones` as an authenticated read-only `AppResponses<WorkflowTransitionPreview>` endpoint with documented 200, 400, 401, 403, 404, 409 and 500 outcomes. SCRUM-376 itself is an internal, read-only resolver/validator and MUST NOT create an HTTP controller or endpoint.

#### Scenario: Active task is inaccessible
- **WHEN** a task does not exist, is inactive or belongs to another effective workflow user
- **THEN** the endpoint returns the appropriate sanitized 403 or 404 result, logs its stage with requestId and does not expose connectors

#### Scenario: Request is cancelled
- **WHEN** the HTTP request is cancelled during a repository read
- **THEN** the cancellation token reaches the Dapper query path and no partial response, write, event, outbox record, notification or state update is produced

