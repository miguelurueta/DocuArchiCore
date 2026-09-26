# jira-scrum-378 Specification

## Purpose
TBD - created by archiving change scrum-378-eventos-configurables. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-378.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-378

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: RQ-01 Typed event catalog replaces legacy script execution
The system MUST provide workflow termination extensibility through a typed, approved event catalog instead of compiling or executing legacy scripts.

#### Scenario: Legacy script behavior is configured
- **WHEN** a configuration attempts to use PRETERMINARACTIVIDAD, TERMINARACTIVIDAD, FINALIZAR, VBCodeProvider, CodeDom, dynamic code, reflection-selected code, Session, HttpContext.Current, connection strings or arbitrary client payload
- **THEN** the system rejects the configuration as invalid and does not execute any handler

#### Scenario: Approved typed capability is configured
- **WHEN** a workflow transition has configured events
- **THEN** the system resolves only catalog entries that are enabled, approved, versioned, feature-flagged and allowed for the requested phase/capability

### Requirement: RQ-02 BeforeTransition is pure and veto-capable
BeforeTransition handlers MUST run as deterministic, read-only validations before durable mutation and MAY veto the transition using structured violations.

#### Scenario: BeforeTransition allows the transition
- **WHEN** all configured BeforeTransition handlers return allowed
- **THEN** the termination flow continues to the existing atomic transition

#### Scenario: BeforeTransition vetoes the transition
- **WHEN** a configured BeforeTransition handler returns violations
- **THEN** the operation returns a controlled workflow event error with Code, UserMessage and requestId, and WF, Radicacion, audit, idempotency and outbox remain unchanged

#### Scenario: BeforeTransition fails or times out
- **WHEN** a BeforeTransition handler throws, times out or is cancelled
- **THEN** the system returns a sanitized functional failure and produces no external side effect

### Requirement: RQ-03 Posterior effects use transactional outbox
AfterTransition and CompensableIntegration effects MUST be persisted as outbox intents inside the same transaction as the confirmed transition and dispatched only after commit.

#### Scenario: No approved posterior events exist
- **WHEN** a transition completes with no approved posterior event configuration
- **THEN** no outbox row is inserted and the transition result remains unchanged

#### Scenario: Approved posterior events exist
- **WHEN** the transition is confirmed and approved posterior events exist
- **THEN** the system inserts minimal outbox intents using the same transition connection/transaction before commit

#### Scenario: Posterior dispatch fails
- **WHEN** the dispatcher fails to execute a posterior handler
- **THEN** Workflow and Radicacion remain confirmed and the outbox message becomes retryable or dead-lettered with sanitized operational details

### Requirement: RQ-04 Plugins and finalization events remain gated
Exceptional plugins and finalization events MUST remain disabled unless their separate decisions are explicitly approved.

#### Scenario: Plugin event is configured before D-04 approval
- **WHEN** a catalog entry requires plugin execution before D-04 approval
- **THEN** the event is rejected as not approved and cannot be enabled by a client request

#### Scenario: Finalization event is configured before finalization policy
- **WHEN** BeforeFinalization or AfterFinalization is configured before the finalization prompt/policy is approved
- **THEN** the event is rejected as configuration invalid

### Requirement: RQ-05 Outbox idempotency and worker concurrency
The outbox MUST prevent duplicate effects and support safe worker concurrency.

#### Scenario: Repeated dispatch uses same idempotency key
- **WHEN** the same event, transition, version and idempotency key is dispatched more than once
- **THEN** only one external effect is executed and repeated attempts are treated as replay or conflict

#### Scenario: Two workers claim the same message
- **WHEN** two workers attempt to claim the same pending outbox message
- **THEN** only one worker obtains the lease and executes the handler

### Requirement: RQ-06 Sanitized errors and telemetry
Workflow event failures MUST use stable codes, safe UserMessage values and requestId/correlation metadata without leaking technical or sensitive data.

#### Scenario: Event error is returned or persisted
- **WHEN** a catalog, veto, outbox, idempotency, dispatch or handler error occurs
- **THEN** the visible/persisted detail contains a stable workflow event code and sanitized detail without stack traces, SQL, paths, secrets, connection strings or document content

### Requirement: RQ-07 HTTP contract remains server-owned
The HTTP boundary MUST NOT allow clients to select handlers, assemblies, event types, feature flags or arbitrary event payloads.

#### Scenario: Existing termination endpoint is updated
- **WHEN** the controller contract changes
- **THEN** it keeps ApiController, Authorize, AppResponses, Swagger/OpenAPI responses and delegates all workflow event decisions to services

### Requirement: RQ-08 Notifications are outbox intentions only
Notification-related workflow events MUST be represented as outbox intentions and MUST NOT directly use SMTP, legacy notification repositories or provider secrets.

#### Scenario: Notification is requested by workflow configuration
- **WHEN** a transition event requires a notification
- **THEN** Workflow publishes a minimal idempotent intent and a notification service/gateway owns provider, template, recipients and delivery

### Requirement: RQ-09 Evidence, documentation and rollout controls
The change MUST include technical documentation, diagrams, tests, build evidence, E2E inventory decision and architecture review before publish.

#### Scenario: Change is ready to publish
- **WHEN** implementation is complete
- **THEN** OpenSpec validation, build/tests, documentation, E2E inventory decision and backend architecture review are current and recorded

