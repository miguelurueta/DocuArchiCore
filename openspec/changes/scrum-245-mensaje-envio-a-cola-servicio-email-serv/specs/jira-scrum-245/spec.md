## ADDED Requirements

### Requirement: Conditional Outbox recovery reservation
The system MUST publish a recovered Outbox only after an atomic comparison of its persisted state and attempt counter updates exactly one record. It MUST defer recent in-flight work until the configured recovery expiry and exclude confirmed broker publications from automatic recovery.

#### Scenario: Competing recovery workers
- **WHEN** multiple workers attempt to reserve the same observed Outbox version
- **THEN** only one succeeds and a worker updating zero rows does not publish

#### Scenario: Recent in-flight work
- **WHEN** an Outbox has a recent attempt within RecoveryStaleAfterSeconds
- **THEN** recovery does not republish it

#### Scenario: Expired provider work with unknown outcome
- **WHEN** a persisted ENVIANDO reservation expires, including after provider acceptance, database outage or process interruption
- **THEN** recovery conditionally marks ENVIO_INCIERTO with a new attempt version and does not publish another message; reconciliation is required

#### Scenario: Late provider completion after quarantine
- **WHEN** a provider completes after recovery has quarantined its expired reservation
- **THEN** the old state and attempt version cannot overwrite the quarantine or authorize an ACK

### Requirement: Consumer confirmation requires persisted outcome
The consumer MUST verify envelope identity against the stored Outbox, claim its version before calling a provider, acknowledge only a confirmed persisted sent outcome and skip already-sent deliveries. It MUST preserve cancellation and avoid sending unknown or final states.

#### Scenario: Sent state cannot be persisted
- **WHEN** a provider accepts an email but the sent-state update fails or affects zero records
- **THEN** the consumer does not ACK and attempts to persist an uncertain outcome requiring reconciliation

#### Scenario: Duplicate of a sent email
- **WHEN** a redelivery references an Outbox already marked sent
- **THEN** it is acknowledged without another provider call

### Requirement: All configured provider adapters remain resolvable
The module MUST register both provider adapters once even when its DI extension is invoked repeatedly.

#### Scenario: Repeated module registration
- **WHEN** the module is registered twice
- **THEN** AZURE_ACS and CERTIMAIL each resolve to one adapter without enabling the blocked Certimail integration

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-245.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-245

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Authenticated company sender
The dispatch service MUST resolve an active sender from ra_email_configuracion_empresa using the authenticated company and optional FromEmail selector.

#### Scenario: Unique active sender
- **WHEN** the request omits FromEmail and the company has one active sender
- **THEN** its from_email and nombre_remitente are persisted in the outbox before publishing

#### Scenario: Missing or ambiguous sender
- **WHEN** no active sender matches or several match without a selector
- **THEN** the service returns a defined configuration or selection error without persistence or publication

#### Scenario: Company isolation
- **WHEN** a client selects a sender belonging only to another company
- **THEN** the service rejects the request and never falls back to a global sender

### Requirement: Authenticated company contract
The API MUST derive company from the emp claim and MUST NOT trust a company identifier in request JSON.

#### Scenario: Missing company claim
- **WHEN** emp is missing, invalid or nonpositive
- **THEN** the API returns 401 without calling the dispatch service

### Requirement: Durable sender snapshot and company idempotency
The service MUST persist the resolved sender and scope idempotency keys by company before publishing the unchanged V1 envelope.

#### Scenario: Same key in different companies
- **WHEN** two companies sharing a database and sender submit the same key
- **THEN** their persisted reservations are distinct

#### Scenario: Configuration changes after persistence
- **WHEN** sender configuration changes after an email was queued
- **THEN** the stored sender stays unchanged and consumers use the outbox snapshot

#### Scenario: Changed sender on replay
- **WHEN** the same explicit key resolves to different sender content
- **THEN** dispatch returns an idempotency conflict without rewriting or republishing the original

### Requirement: Queue remains independent of persistence
The queue publisher MUST validate a positive outbox reference and mandatory message identifiers without querying company configuration.

#### Scenario: Valid V1 envelope
- **WHEN** a persisted dispatch is published
- **THEN** IdEmailOutbox, MessageId and CorrelationId survive serialization without duplicating FromEmail

### Requirement: One configured database per queue
Dispatch, consumer and recovery MUST share `EmailDispatch:DefaultDbAlias` through the same options snapshot. Dispatch MUST reject another authenticated alias with `EMAIL_DATABASE_ALIAS_INVALID` before repository access, persistence or publication. V1 MUST NOT imply automatic routing between databases.

#### Scenario: Unsupported authenticated database
- **WHEN** the authenticated alias differs from the configured alias after trimming and case-insensitive comparison
- **THEN** dispatch returns HTTP 400 without repository or queue calls

#### Scenario: Recovery invoked with another database
- **WHEN** manual recovery receives an alias different from the configured database
- **THEN** recovery fails before accessing the repository or publishing a message

### Requirement: ACS honors the persisted sender
The ACS adapter MUST construct its SDK message using the valid sender persisted in the Outbox. A global legacy sender MUST NOT replace that value.

#### Scenario: Selected sender differs from legacy configuration
- **WHEN** the persisted sender is valid and differs from the legacy SenderAddress option
- **THEN** the SDK message uses the persisted sender

#### Scenario: Invalid persisted sender
- **WHEN** the persisted sender is empty, malformed or contains control characters
- **THEN** the adapter rejects it before calling the SDK, without falling back to global configuration

### Requirement: Mandatory recipient format validation
The dispatch API and service MUST validate every `To`, `Cc` and `Bcc` address for required value, length, control characters and syntactically valid email format before persistence or publication.

#### Scenario: Any invalid recipient
- **WHEN** a request contains one invalid recipient among otherwise valid recipients
- **THEN** the complete request fails with `EMAIL_RECIPIENTS_INVALID`, without creating an outbox record or publishing to the queue

### Requirement: Optional mailbox existence validation
The service MUST expose an opt-in extension point for mailbox existence validation without enabling it by default.

#### Scenario: Existence validation is disabled
- **WHEN** `EmailDispatch:EnableRecipientExistenceValidation` is false
- **THEN** syntactically valid recipients proceed without an external mailbox lookup

#### Scenario: Existence validation is enabled without an implementation
- **WHEN** the flag is true but no provider or directory validator is registered
- **THEN** the service fails with `EMAIL_RECIPIENT_VALIDATION_UNAVAILABLE` before persistence or publication
