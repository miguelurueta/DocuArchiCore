## ADDED Requirements

### Requirement: Traceability and bounded first vertical slice

The system MUST keep traceability between this change and Jira issue `SCRUM-375`.
The change implements only the read-only preview of permitted Workflow transitions;
it MUST NOT terminate a task, create a successor, execute scripts, emit events, or
write Workflow, Radicacion, audit, outbox, or notification data.

#### Scenario: Reviewer verifies the scope boundary

- **WHEN** a reviewer opens the OpenSpec artifacts or the endpoint implementation
- **THEN** they can identify `SCRUM-375`, the read-only preview scope, and the
  explicit exclusion of the subsequent termination command.

### Requirement: Authenticated transition preview endpoint

The API MUST expose `GET /api/workflow/tareas/{idTarea}/transiciones`, protected by
`[ApiController]` and `[Authorize]`, and it MUST return the repository-standard
`AppResponses<T>` envelope. The operation MUST obtain the effective Workflow alias
and current user only from trusted, normalized request claims.

#### Scenario: Authorized caller requests a preview

- **WHEN** an authenticated caller sends a valid active task identifier
- **THEN** the endpoint returns `200` with the task state, an opaque `tokenVersion`,
  the effective route and current activity, and the transitions authorized for that
  caller.

#### Scenario: Invalid task identifier is supplied

- **WHEN** `idTarea` is invalid
- **THEN** the endpoint returns `400` using the functional code
  `WORKFLOW_TASK_ID_INVALID` and a safe user-facing message.

### Requirement: Resolve the effective active task context

The preview service MUST resolve the task from its active Workflow state rather than
from a document-type route or client-supplied route/activity values. An active task
MUST satisfy the persisted active-state rules, including an active status and no
completion date, before its effective route and source activity are used.

#### Scenario: Task has a reassigned or special route

- **WHEN** the effective route differs from the route normally configured for a
  document type
- **THEN** the preview derives transitions from the effective task route and source
  activity, without inferring either value from the document type.

#### Scenario: Task is absent or inactive

- **WHEN** the task does not exist or is no longer active
- **THEN** the endpoint returns `404` with
  `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE` without exposing internal task details.

### Requirement: Dynamic connector discovery and authorization

The system MUST resolve connectors dynamically from `actividades_disponibles_envio`
for route-based tasks and from
`wf_registro_conectores_actividades_envio_flujo_trabajo` for flow-based tasks. It
MUST apply server-side authorization using the effective user, group, role,
assignment, and, where applicable, source-user restrictions. Client input MUST NOT
select the route, activity, destination, alias, or authorization result.

#### Scenario: Route and flow connectors are configured

- **WHEN** an active task has configured route or flow connectors
- **THEN** the service resolves their `ConnectorSource` as `Ruta` or `Flujo` and
  lists only connectors permitted to the current caller that also have an approved,
  versioned functional classification.

#### Scenario: Caller is not authorized for the task

- **WHEN** the task exists but the caller lacks the required assignment, group, role,
  or source-user authorization
- **THEN** the endpoint returns `403` with `WORKFLOW_TASK_ACCESS_DENIED` and does
  not disclose connectors or internal authorization data.

#### Scenario: No configured connector is available

- **WHEN** the caller is authorized but no connector is configured or permitted
- **THEN** the endpoint returns a valid successful preview with an empty transition
  collection.

#### Scenario: A raw connector lacks functional classification

- **WHEN** a connector is found for the effective route/activity but its approved
  transition-kind mapping is absent, stale, or inconsistent
- **THEN** the endpoint returns `409` with
  `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`, a safe `UserMessage`, and a
  `requestId`; it MUST NOT infer `Normal`, return the connector as selectable, or
  represent the condition as an empty successful preview.

### Requirement: Distinct connector provenance and transition kind

Every returned transition MUST expose `ConnectorSource` as either `Ruta` or `Flujo`
and MUST expose a separately resolved `TransitionKind`. The canonical transition-kind
domain is `Normal`, `Final`, `Automatico`, and `Reasignacion`, but a value MAY be
returned only when an approved inventory/mapping identifies the effective connector,
its configuration version, and its functional owner. `ConnectorSource` MUST NOT be
used as a transition-kind value or default.

The preview MUST expose only declarative requirements with an authoritative source
and mapping. A missing mapping MUST NOT become `false`, a synthetic business
priority, or a client-side validation rule. `tokenVersion` MUST remain opaque to the
client and is reserved for the later termination command.

#### Scenario: Connector has declarative requirements

- **WHEN** an approved connector mapping declares a requirement with a verified
  source, such as connector configuration or an applicable Radicacion policy
- **THEN** the preview returns that requirement and its provenance without executing
  validation, scripts, or integrations.

#### Scenario: Final connector is available

- **WHEN** the approved D-03 inventory explicitly marks the effective connector as
  terminal
- **THEN** the preview reports `Final` without closing the task or creating any
  successor.

#### Scenario: Legacy managed destination or reassignment is encountered

- **WHEN** the legacy context resolves a human-confirmed managed destination or a
  privileged reassignment action
- **THEN** the preview does not infer `Automatico` or `Reasignacion` from that
  behavior; those values remain deferred until their independent policy and command
  contracts are approved.

### Requirement: Secure error and observability contract

The implementation MUST use the established `ErrorCatalog`, `ErrorDescriptor`, and
`ErrorResponseFactory` pattern, or an explicit equivalent already used by the target
component. Errors MUST include a stable `Code`, safe `UserMessage`, and correlated
`requestId`; they MUST never expose raw exception text, SQL, stack traces, paths,
tokens, connection strings, aliases, or administrative Workflow fields.

#### Scenario: Unexpected infrastructure failure occurs

- **WHEN** an unexpected exception is raised while resolving a preview
- **THEN** the endpoint returns `500` with
  `WORKFLOW_PREVIEW_UNEXPECTED_ERROR`, a sanitized public response, and structured
  internal telemetry containing the correlation id, permitted user/task identifiers,
  processing stage, and duration.

#### Scenario: Classification configuration is incomplete

- **WHEN** the functional classification gate prevents the preview from exposing a
  raw connector
- **THEN** structured telemetry records the safe connector provenance, mapping
  version/state, stage, and `requestId`, without logging tokens, SQL, aliases,
  connection strings, or document content.

### Requirement: Layer placement, dependency injection, and verification

The implementation MUST place the controller, HTTP DTOs, read models, services, and
repositories under their canonical `Workflow/Terminar` paths in `DocuArchi.Api`,
`MiApp.DTOs`, `MiApp.Models`, `MiApp.Services`, and `MiApp.Repository`. All
asynchronous boundaries MUST propagate `CancellationToken`. The API registration MUST
be encapsulated in `WorkflowTerminarServiceCollectionExtensions` and invoked only by
the high-level `AddWorkflowTerminar` call in `Program.cs`.

#### Scenario: Preview is implemented across repository layers

- **WHEN** a reviewer inspects the implementation
- **THEN** the controller delegates to a testable service, services delegate to
  interfaces, repositories use parameterized Dapper reads, and no layer introduces
  SQL in a controller or write-side effects.

#### Scenario: Automated checks run

- **WHEN** the change is validated
- **THEN** focused unit, integration or repository, contract, DI, and endpoint tests
  cover active-task resolution, route-versus-flow connectors, authorization, invalid
  and inactive tasks, empty results, unclassified-connector rejection, explicit
  terminal classification, rules provenance, SQL parameterization, cancellation,
  and the absence of writes or event dispatch.
#### Final scope decision: explicit capability and legacy functional policy

The implementation MUST reuse the approved functional policy of Radicacion/Workflow
through a backend use case. The Ruta and Flujo connector tables provide technical
source/destination and requirements only; they MUST NOT be treated as the source of
`TransitionKind`. The client MAY request an explicit capability/operation, but MUST
not provide route, activity, user, group or destination values. The backend MUST
validate that capability against the active task, policy and matching connector using
specialized Ruta/Flujo resolvers. A parallel `wf_transicion_clasificacion` table and
SQL seed are out of scope for SCRUM-375. `Final`, termination writes, AutoTerminar
execution and Reasignacion commands remain deferred.
#### Priority boundary

The preview MUST NOT expose or synthesize priority in SCRUM-375. `Prioridad_Actividad`
from a Ruta connector and `ESTADO_PRIORIDAD` from the active task have different
semantics and no confirmed Flujo equivalent; both remain outside this change.
