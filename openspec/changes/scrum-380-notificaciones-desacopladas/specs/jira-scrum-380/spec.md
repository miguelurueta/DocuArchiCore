## ADDED Requirements

### Requirement RQ-01: Notification eligibility

The system MUST request a Workflow email only when the effective connector or destination activity configuration enables email, for both Normal transitions and Final operations.

#### Scenario: Normal transition with email enabled

- **WHEN** a Normal transition commits and its effective configuration enables email
- **THEN** the system requests one logical `NOTIFICACION_TAREA_WORKFLOW` dispatch after the commit

#### Scenario: Finalization with email enabled

- **WHEN** the server resolves the unique final activity, commits the final state and email is enabled
- **THEN** the system requests the notification using the closed task ID and created final-state ID
- **AND** it does not create or report a successor task

#### Scenario: Email disabled

- **WHEN** a Normal or Final transition commits and effective email configuration is disabled
- **THEN** the system does not call the email dispatch service
- **AND** returns the original successful termination contract without a notification warning

#### Scenario: Email integration rollout disabled

- **WHEN** `EmailDispatch:EnableDispatchService` is false or absent
- **THEN** dependency injection resolves the disabled notification dispatcher
- **AND** no email service, broker or Workflow email worker is invoked
- **AND** a committed termination reports `NotRequested` without an artificial failure warning

### Requirement RQ-02: Trusted recipients

The system MUST resolve recipients from server-side Workflow data and MUST NOT trust recipients or company identity supplied in the HTTP body.

#### Scenario: Individual destination

- **WHEN** the destination is an active Workflow user with a valid email
- **THEN** that user is the `To` recipient

#### Scenario: Group destination

- **WHEN** the destination is a Workflow group
- **THEN** `To` contains the valid emails of all active group members
- **AND** duplicates, inactive members and invalid addresses are excluded

#### Scenario: No valid destination email

- **WHEN** no valid `To` recipient remains
- **THEN** the committed task remains successful
- **AND** the response contains a sanitized notification warning

#### Scenario: Authenticated company

- **WHEN** Workflow requests email dispatch
- **THEN** the company is obtained from the authenticated `emp` claim
- **AND** a company value supplied by the client cannot replace it

### Requirement RQ-03: Safe message content

The system MUST build a non-empty subject plus safe HTML and plain-text bodies from the implemented Workflow context.

#### Scenario: Individual message

- **WHEN** an individual notification is built
- **THEN** the subject/body include the applicable radicado, trámite and beneficiary/remitter context plus instructions to review the task
- **AND** dynamic HTML values are encoded

#### Scenario: Group message

- **WHEN** a group notification is built
- **THEN** the body identifies the destination group and includes the group-assignment note verified in the legacy behavior

#### Scenario: Sensitive infrastructure data

- **WHEN** the dispatch request and telemetry are produced
- **THEN** they contain no SMTP credentials, provider secrets, connection strings, raw SQL or legacy repository details

### Requirement RQ-04: Functional idempotency

The system MUST derive a deterministic notification identity from the committed task/state and MUST rely on the email service idempotency contract to avoid duplicate functional sends.

#### Scenario: First successful request

- **WHEN** a committed transition is notified for the first time
- **THEN** the request contains deterministic `CorrelationId` and `IdempotencyKey` values within contract limits

#### Scenario: Termination replay

- **WHEN** the same committed termination is replayed
- **THEN** Workflow submits the same logical email identity
- **AND** the email service returns the original dispatch identity instead of creating a duplicate

#### Scenario: Same key with incompatible content

- **WHEN** an idempotency key is reused with incompatible delivery content
- **THEN** the email service conflict is reported as a notification warning
- **AND** the committed Workflow state remains unchanged

### Requirement RQ-05: Non-blocking warning

The system MUST preserve successful Workflow termination after commit even when email registration or publication fails.

#### Scenario: Email accepted

- **WHEN** the email service accepts and queues the outbox
- **THEN** the termination response is successful and contains no warning

#### Scenario: Partial recipient acceptance

- **WHEN** the email service accepts valid recipients and reports partial success
- **THEN** the termination response remains successful
- **AND** contains a partial-notification warning

#### Scenario: Outbox persisted but publication uncertain

- **WHEN** the email response is unsuccessful with `persisted=true`
- **THEN** the termination response remains successful
- **AND** preserves available outbox/message identifiers
- **AND** warns that publication requires recovery by the email service

#### Scenario: Email request not persisted

- **WHEN** the email service rejects or cannot persist the request
- **THEN** the termination response remains HTTP-successful with `success=true`
- **AND** contains a sanitized warning
- **AND** no Workflow rollback is attempted

#### Scenario: Transition rollback

- **WHEN** the Workflow transaction fails or rolls back
- **THEN** no email dispatch is requested

### Requirement RQ-06: Dispatch traceability

The system MUST relate the dispatch to the committed task and created state and expose the identifiers returned by the email service when available.

#### Scenario: Dispatch request traceability

- **WHEN** Workflow constructs the request
- **THEN** `CodigoProceso` is `NOTIFICACION_TAREA_WORKFLOW`
- **AND** `EntidadNegocio` is `workflow_tarea`
- **AND** `IdEntidadNegocio` identifies `IdTarea`
- **AND** `ReferenciaFuncional` identifies `IdTarea` and `IdEstadoNuevo`

#### Scenario: Dispatch response traceability

- **WHEN** the email service returns dispatch data
- **THEN** Workflow records or returns the available `IdEmailOutbox`, `MessageId`, `CorrelationId`, provider, type, state and idempotent-replay indicator

#### Scenario: Delivery-state ownership

- **WHEN** physical delivery succeeds or fails later
- **THEN** the email-service worker records the delivery state by `MessageId`
- **AND** Workflow does not wait synchronously for that delivery

### Requirement RQ-07: Operational configuration

The deployment MUST verify the required email catalog and company sender configuration in every target database and MUST NOT claim readiness for a database that was not queried.

#### Scenario: Valid process catalog

- **WHEN** preflight runs for a target database
- **THEN** `NOTIFICACION_TAREA_WORKFLOW` exists and is active
- **AND** its default provider is active `AZURE_ACS`
- **AND** its default type is active `NORMAL`

#### Scenario: Automatic company sender

- **WHEN** `FromEmail` is omitted and the authenticated company has exactly one active sender
- **THEN** the email service uses its `from_email` and `from_name`
- **AND** persists those effective values in `ra_email_outbox`

#### Scenario: Missing company sender

- **WHEN** the authenticated company has no active sender
- **THEN** the email request is rejected with a controlled code
- **AND** Workflow returns a non-blocking warning

#### Scenario: Ambiguous company sender

- **WHEN** `FromEmail` is omitted and the company has multiple active senders
- **THEN** the email request is rejected until a valid selector is supplied

#### Scenario: Database unavailable for verification

- **WHEN** a target database cannot be inspected
- **THEN** its operational evidence is marked pending or blocked
- **AND** it is not reported as configured

### Requirement RQ-08: Compatibility and verification

The change MUST preserve existing Workflow atomicity, audit, idempotency and event infrastructure and MUST be verified with focused automated tests and real E2E evidence when the environment is available.

#### Scenario: Existing termination behavior

- **WHEN** the feature is exercised with email disabled
- **THEN** existing Normal and Final termination tests remain behaviorally compatible

#### Scenario: No Workflow email worker

- **WHEN** dependency injection is inspected
- **THEN** SCRUM-380 adds no Workflow hosted service or worker for email
- **AND** physical delivery remains owned by the email service worker

#### Scenario: Real E2E available

- **WHEN** an authorized configured environment is available
- **THEN** E2E covers individual, group, final and warning paths
- **AND** verifies persisted identifiers and later state lookup by `MessageId`

#### Scenario: Real E2E unavailable

- **WHEN** the required environment, credentials or catalog is unavailable
- **THEN** the blocker and alternative coverage are documented
- **AND** the E2E is not reported as passed
- **AND** the real E2E is transferred to a mandatory operational rollout gate
- **AND** local implementation may close while `EmailDispatch:EnableDispatchService` remains disabled

#### Scenario: Local-only implementation closure

- **WHEN** implementation, structural documentation tests and the controlled dispatch preparation run pass but no operational email environment exists
- **THEN** the change may be completed and archived locally without Jira, PRs or remote publication
- **AND** operational readiness and physical delivery are not claimed
- **AND** enabling the rollout remains prohibited until the deferred gate passes

#### Scenario: Controlled dispatch preparation run

- **WHEN** the operational email service is unavailable
- **THEN** an automated in-process run exercises the real Controller, mapping, termination service, commit, notification dispatcher, composer and request factory
- **AND** only `IServiceDespachoCorreo` is replaced by a capturing test boundary
- **AND** the run asserts the complete `SolicitudEnvioCorreoDto` after commit without outbox, broker or provider I/O
- **AND** this evidence is not reported as physical dispatch or delivery

### Requirement: Traceability to Jira issue

The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-380.

#### Scenario: Change references Jira issue

- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-380

### Requirement: Backend update rules baseline

Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Implementation constraints are reviewed

- **WHEN** proposal, design and tasks are reviewed
- **THEN** they include route confirmation, interface policy, modular DI, `AppResponses<T>`, safe Code/UserMessage/requestId errors, sanitization and test requirements
