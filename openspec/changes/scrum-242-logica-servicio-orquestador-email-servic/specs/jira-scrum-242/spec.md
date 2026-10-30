## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-242.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-242

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Validated dispatch request
The service MUST validate non-null requests, database alias, active process/provider/type, functional traceability, recipient syntax and limits, CRLF injection, subject and body before any write or publication. Documentary processes require radicado; workflow and user processes require their corresponding entity reference. At least one valid To recipient and one body representation are required.

#### Scenario: Invalid process or traceability
- **WHEN** a catalog entry is missing/inactive or required process traceability is absent
- **THEN** the service returns a sanitized functional error without persistence or queue publication

#### Scenario: Invalid recipients or content
- **WHEN** the request exceeds configured limits, contains CRLF injection or has no valid To recipient or body
- **THEN** the service rejects it without side effects

### Requirement: Mandatory recipient validation with legacy option compatibility
The service MUST validate every To/Cc/Bcc address and reject the entire request when any address is invalid. EnablePartialSuccess remains accepted for compatibility but MUST NOT weaken validation, as integrated in SCRUM-245.

#### Scenario: Invalid recipient with either legacy option value
- **WHEN** any recipient is invalid, regardless of EnablePartialSuccess
- **THEN** the request returns EMAIL_RECIPIENTS_INVALID without persistence or publication

### Requirement: Stable identities and idempotency
The service MUST create MessageId only for new operations, preserve valid CorrelationId, and derive a deterministic key when no IdempotencyKey is supplied. Key normalization, business/database scope and content comparison MUST be documented. Persistent uniqueness MUST resolve concurrent requests; a preliminary existence check is insufficient. Replays MUST preserve original identities and avoid new writes/publication.

#### Scenario: Concurrent identical requests
- **WHEN** two instances submit the same key and equivalent content concurrently
- **THEN** only one transaction wins and the loser retrieves the original operation without publishing another request

#### Scenario: Key reused with incompatible content
- **WHEN** the same key is submitted with incompatible content
- **THEN** the service returns a functional conflict without creating a new operation

#### Scenario: Missing or invalid correlation
- **WHEN** correlation is absent and generation is disabled, or a supplied correlation is invalid
- **THEN** validation fails; generation occurs only for missing correlation when enabled

### Requirement: Atomic initial persistence
The service MUST use IRepositorioCorreo to persist Outbox, Idempotencia and the initial EN_COLA Estado in one transaction using DapperCrudEngine and QueryOptions. The service MUST NOT execute SQL or simulate atomicity with independent writes. All generated timestamps MUST be UTC.

#### Scenario: Failure on any initial record
- **WHEN** insertion of Outbox, Idempotencia or Estado fails before commit
- **THEN** all three writes are rolled back and no queue message is published

#### Scenario: Incomplete repository dependency
- **WHEN** EMAIL-02 cannot atomically persist all three entities
- **THEN** implementation is reported blocked instead of substituting sequential writes

### Requirement: Publication after commit and recovery
The service MUST publish EmailQueueMessageV1 to correo.enviar.v1 through IServicioColaCorreo only after successful commit. The message MUST preserve persisted identifiers, traceability, provider/type and certificate requirement. Recovery belongs to the existing EMAIL-05/06 mechanism; this ticket MUST NOT implement Worker, provider delivery, webhooks or DLQ. At-least-once broker delivery is supported, not exactly-once delivery.

#### Scenario: Queue fails after commit
- **WHEN** persistence succeeds but publication fails
- **THEN** durable records and identities are preserved, a controlled result is returned and the documented recovery mechanism can resume the operation without new identities

#### Scenario: Queue infrastructure unavailable
- **WHEN** the queue contract or recovery mechanism is not available in the selected dependencies
- **THEN** the dependency is reported blocked without substituting a successful no-op publisher

### Requirement: Cancellation and state query
CancellationToken MUST propagate through service, repository and queue. ConsultarEstadosAsync MUST query states by MessageId without changing them. The service MUST NOT downgrade final states.

#### Scenario: Cancellation before commit
- **WHEN** cancellation occurs during initial persistence before commit
- **THEN** persistence rolls back and publication does not begin

#### Scenario: Cancellation after commit
- **WHEN** cancellation occurs after commit
- **THEN** durable records remain recoverable and the service does not claim that committed writes were reverted

#### Scenario: Read existing states
- **WHEN** a valid MessageId is queried
- **THEN** states are returned through AppResponses without writes or publication

### Requirement: Safe errors and observable execution
Responses MUST preserve AppResponses and include functional Code, safe UserMessage and requestId on errors. Error catalog/factory behavior MUST sanitize raw exceptions. Logging/tracing MUST include requestId, trusted usuarioId when available, stage, durationMs, errorCode and metaStatus with minimal safe identifiers. Tokens, passwords, connection strings, documentary content, sensitive SQL and full message bodies/recipient lists MUST NOT be logged.

#### Scenario: Technical exception
- **WHEN** a repository or queue operation throws an exception containing secrets, paths or SQL
- **THEN** the returned error and telemetry contain only sanitized information and preserve request traceability

### Requirement: Modular integration and evidence
The implementation MUST preserve existing IServicioCorreo consumers, extend the existing EmailServiceCollectionExtensions module and introduce no new endpoints. Tests MUST cover service validation, response contracts, DI resolution, atomic rollback, concurrency and publication failure. An E2E inventory decision and technical documentation MUST be recorded under Docs/Email/Despacho/Core/SCRUM-242-servicio-despacho-correo/.

#### Scenario: Resolve service through DI
- **WHEN** the email module is registered with valid dependency configuration
- **THEN** IServiceDespachoCorreo resolves once with its repository, queue, options and key factory dependencies

#### Scenario: Compose the integrated dispatch module
- **WHEN** AddEmailDispatchEngine is called with configured dependencies
- **THEN** the service and publisher are registered once; UseAzureServiceBus selects Azure and its hosted services, otherwise the local in-memory transport is selected

#### Scenario: Standalone dispatch registration without a publisher
- **WHEN** AddEmailDispatchService is used without registering IServicioColaCorreo
- **THEN** service resolution fails rather than fabricating a production publisher

#### Scenario: Validate delivery readiness
- **WHEN** the change is proposed for publication
- **THEN** build and focused test evidence concern the implemented service, unavailable tests have explicit reasons and architectural review is tied to the reviewed commit

### Requirement: Current company-aware dispatch contract
The principal SolicitarEnvioAsync overload MUST receive a positive idEmpresa from trusted backend context, resolve an authorized company sender and scope persisted idempotency by company. The obsolete overload without company MUST reject before repository or queue effects.

#### Scenario: Missing company
- **WHEN** idEmpresa is non-positive or the obsolete overload is used
- **THEN** EMAIL_COMPANY_REQUIRED is returned without persistence or publication
