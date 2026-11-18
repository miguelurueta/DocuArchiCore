# jira-scrum-246 Specification

## Purpose
TBD - created by archiving change scrum-246-envio-correo-decide-llama-proveedor-emai. Update Purpose after archive.
## Requirements
### Requirement: A03 Approved temporary local retention

The local test environment MUST retain valid prepared and committed email attachment copies under the user-approved RetainAllDuringTests policy. It MUST NOT delete them automatically by age or activate a future retention proposal when SCRUM-246 closes.

#### Scenario: Local test policy is selected
- **WHEN** the user approves retaining test attachment copies without automatic deletion
- **THEN** the profile records the decision, RetentionDays remains null and integrity checks preserve the existing files

#### Scenario: Definitive policy is reviewed later
- **WHEN** SCRUM-246 closes or production cleanup is considered
- **THEN** the recorded follow-up requires a separate definitive retention decision and safe cleanup design; the suggested 30-day period is not treated as an active policy

### Requirement: A02 Deferred business document integration

The common attachment engine MUST retain its source extension point while business document selection, associations and send authorization are deferred by the user until their architecture is defined. This business-specific integration MUST NOT be required to complete the common engine delivery, but MUST be required before activating attachments for that business process.

#### Scenario: Process adapter not configured
- **WHEN** a business process has no authorized source adapter
- **THEN** attachment preparation remains denied without inferring authorization, while no-attachment dispatch keeps working

#### Scenario: Future architecture is defined
- **WHEN** an authorized source adapter is implemented and registered in a later scope
- **THEN** it can connect to the existing preparation contract and enable the corresponding flow after its checks, without modifying cabinet storage or replacing Worker contracts

### Requirement: A01 Optional durable email attachments

The system MUST preserve dispatch without attachments, bind prepared snapshots to authorized context and persist Outbox, idempotency, initial state, attachment manifest and attachment rows atomically. It MUST NOT modify cabinet storage, replacement or deletion. It MUST send actual attachments and MUST NOT substitute URLs automatically.

#### Scenario: No attachments
- **WHEN** a legacy request omits attachment references
- **THEN** dispatch uses the existing empty-attachment path and creates no attachment rows

#### Scenario: Source changes after preparation
- **WHEN** the source changes or disappears before sending or retrying
- **THEN** the worker reads the independent prepared copy and sends the exact authorized bytes

#### Scenario: Wrong authorization context
- **WHEN** company, user, database or business operation differs from preparation
- **THEN** the request is rejected before persistence or provider invocation

#### Scenario: Incomplete or altered attachment
- **WHEN** a committed row is missing, its manifest differs, a copy is missing or its size/hash differs
- **THEN** no provider receives the message and durable failure precedes terminal settlement

#### Scenario: Temporary snapshot access error
- **WHEN** storage or attachment repository is temporarily unavailable before a provider call
- **THEN** safe bounded retry is allowed without treating the email as already accepted

#### Scenario: Atomic insert failure
- **WHEN** any attachment INSERT fails
- **THEN** Outbox, reservation, initial state and all attachment rows roll back in the same database transaction

#### Scenario: Same key and different attachments
- **WHEN** attachment content, version, order, name, type or role changes under the same idempotency key
- **THEN** dispatch returns conflict, including in non-strict idempotency mode

#### Scenario: Activation and unsupported providers
- **WHEN** producers/authorization/scanning/durable storage are not configured or provider support is unavailable
- **THEN** attachments stay disabled or fail closed; no message is sent without its registered files

The original W09 schema/HTTP preservation requirement applies to the no-attachment legacy contract. A01 explicitly authorizes the additive Email-only migration, DTO property and safe error statuses.

### Requirement: W01 Reuse and trusted envelope

The worker MUST extend the existing Email components, preserve V1 and obtain the database alias from trusted configuration. It MUST compare broker and persisted identities and send only the persisted Outbox snapshot.

#### Scenario: Invalid message
- **WHEN** JSON or a positive int Outbox reference is invalid
- **THEN** the consumer dead-letters with a safe reason and never invokes the provider

#### Scenario: Envelope mismatch
- **WHEN** broker MessageId/CorrelationId or persisted identity/provider differs from the envelope
- **THEN** no send occurs and the message goes to DLQ

#### Scenario: Trusted database and sender
- **WHEN** a valid message is processed
- **THEN** the configured alias and persisted sender/content are used; no client-selected database or global sender fallback is introduced

### Requirement: W02 Read failure is distinct from absence

The processor MUST distinguish unsuccessful repository access from a successful empty lookup and MUST bound retries without sending on either condition.

#### Scenario: Database error
- **WHEN** repository returns success=false or throws before acquisition
- **THEN** controlled infrastructure diagnosis differs from absence; no provider is called; redelivery is bounded

#### Scenario: No Outbox row
- **WHEN** repository returns success=true with data=null
- **THEN** the reason identifies absence; no provider is called; configured delivery exhaustion reaches DLQ

### Requirement: W03 Persistent exclusion and replay

The worker MUST acquire the existing conditional Outbox transition before sending and MUST NOT re-send ENVIADO, FALLIDO, ENVIO_INCIERTO or competing ENVIANDO entries.

#### Scenario: Two processors race
- **WHEN** two instances read the same state and attempt
- **THEN** only the successful CAS owner invokes the provider, verified with disposable MySQL

#### Scenario: ACK lost
- **WHEN** an ENVIADO message is redelivered
- **THEN** the consumer completes it without calling a provider

#### Scenario: Correlation is not a deduplication key
- **WHEN** different MessageIds share CorrelationId
- **THEN** each valid Outbox remains independently processable

#### Scenario: State not sendable
- **WHEN** Outbox is FALLIDO, ENVIO_INCIERTO or unsupported
- **THEN** no provider call occurs; the message is dead-lettered for failure/review

#### Scenario: In-flight entry
- **WHEN** Outbox is ENVIANDO
- **THEN** a competing handler cannot send; stale recovery quarantines without republishing

### Requirement: W04 Durable outcome before settlement

The consumer MUST use mutually exclusive Complete, Abandon or DeadLetter after the required persistent transition. It MUST NOT call the publisher ACK/NACK API or settle a second time after settlement failure.

#### Scenario: Successful send
- **WHEN** provider accepts and ENVIADO with provider identifier is persisted
- **THEN** Complete follows the successful write; acceptance is not represented as delivery to a mailbox

#### Scenario: Sent persistence failed
- **WHEN** provider accepts but ENVIADO cannot be confirmed
- **THEN** no Complete occurs; ENVIO_INCIERTO is attempted and an unpersisted claim remains non-sendable until recovery

#### Scenario: Settlement failure
- **WHEN** Complete, Abandon or DeadLetter throws
- **THEN** no second settlement is attempted in the same callback

#### Scenario: Terminal failure
- **WHEN** FALLIDO is durably recorded
- **THEN** DeadLetter is the terminal settlement, with no extra Complete

#### Scenario: Failure write failed
- **WHEN** FALLIDO or required retry state cannot be saved
- **THEN** the consumer does not acknowledge silently or represent the write as successful

### Requirement: W05 Provider classification and uncertainty

Provider result classification MUST be additive and preserve existing constructor/deconstruction and IEmailProvider signatures. Only confirmed transient rejections qualify for automatic retry; unknown outcomes MUST NOT trigger automatic resend.

#### Scenario: Confirmed transient rejection
- **WHEN** provider demonstrably did not accept and returns transient rejection
- **THEN** REINTENTO is persisted before bounded retry

#### Scenario: Permanent or blocked provider
- **WHEN** provider is unknown, local content/configuration invalid, or Certimail remains blocked
- **THEN** no repeated external send occurs; durable failure precedes safe DLQ

#### Scenario: Unknown acceptance
- **WHEN** provider throws, times out, or is cancelled during possible acceptance
- **THEN** the state is uncertain or remains ENVIANDO for quarantine, never reset automatically to a sendable state

#### Scenario: Legacy provider result
- **WHEN** a preexisting adapter returns false without added classification
- **THEN** compatible bounded fallback is applied, documented and tested

#### Scenario: Stale recovery races with send
- **WHEN** recovery quarantines an expired ENVIANDO before a late result
- **THEN** the late result cannot overwrite the newer state or cause another send

### Requirement: W06 Bounded retries across republication

The worker MUST define delivery and persistent acquisition budgets that cannot reset on republication. Existing Intento MUST be documented as a CAS/recovery version, not a pure provider-call count. MaxRetries zero MUST NOT mean unlimited retries.

#### Scenario: Fresh delivery counter
- **WHEN** recovery republishes an exhausted REINTENTO with a fresh broker DeliveryCount
- **THEN** the persistent budget prevents a new provider invocation or endless republication

#### Scenario: Zero or one threshold
- **WHEN** legacy MaxRetries is 0 or 1
- **THEN** the effective delivery threshold is one, preserving current bounded behavior

#### Scenario: No successful read or acquisition
- **WHEN** repeated deliveries cannot access or acquire Outbox
- **THEN** a verified broker/local delivery ceiling terminates redelivery; no unbounded loop is claimed safe

#### Scenario: Retry delay
- **WHEN** a confirmed retry is eligible
- **THEN** the configured bounded fixed delay is used within processing/lock limits; no exponential-backoff guarantee is invented

### Requirement: W07 Per-message lifetime and bounded shutdown

Concurrent callbacks MUST own distinct disposable processing scopes. Processing concurrency MUST be separate from prefetch, and cancellation, lock renewal and shutdown MUST have validated bounded settings.

#### Scenario: Concurrent callbacks
- **WHEN** two messages execute simultaneously
- **THEN** scoped processors/repositories are not shared and both scopes are disposed

#### Scenario: Legacy configuration
- **WHEN** new concurrency/prefetch options are absent
- **THEN** legacy concurrency and prefetch=0 are preserved and documented

#### Scenario: Explicit options
- **WHEN** independent MaxConcurrentCalls and real prefetch are configured
- **THEN** the SDK receives distinct values; invalid ranges fail at startup

#### Scenario: Shutdown
- **WHEN** host cancellation occurs before or during send
- **THEN** new work stops; cancellation is propagated; resources close within a bounded deadline and possible acceptance is quarantined

### Requirement: W08 Safe health and telemetry

Health checks MUST describe what they actually verify without consuming/publishing messages or sending email. Logs/DLQ MUST use controlled safe diagnostics; metrics MUST have bounded-cardinality dimensions.

#### Scenario: Configuration-only health
- **WHEN** only options and registrations were checked
- **THEN** the result does not assert remote broker/provider connectivity

#### Scenario: Readiness failure
- **WHEN** repository or consumer is unhealthy
- **THEN** a bounded safe result is returned without secrets or message settlement

#### Scenario: Exception contains canaries
- **WHEN** SDK, provider or hosted service error includes token, connection string, SQL, path or body canaries
- **THEN** logs and DLQ contain none of those canaries and retain a controlled stage/code

#### Scenario: Telemetry correlation
- **WHEN** a callback is processed
- **THEN** stage durations and outcomes are measurable; only available W3C context is propagated and MessageId/user/radicado are not metric dimensions

### Requirement: W09 Composition and compatible boundaries

DI MUST remain modular in EmailServiceCollectionExtensions without a second consumer. HTTP/DTO V1/schema contracts MUST remain unchanged in this scope; ERR-01..08 MUST be applied if subsequent implementation touches HTTP errors.

#### Scenario: Composition flags
- **WHEN** UseAzureServiceBus is enabled or disabled and module registration is repeated
- **THEN** the intended real/no-op consumer and required hosted services resolve without duplicate consumers or scoped capture

#### Scenario: HTTP boundary untouched
- **WHEN** this asynchronous-only delta is reviewed
- **THEN** architecture review records justified not_applicable for API errors and preserves existing HTTP regressions

#### Scenario: HTTP error change appears
- **WHEN** implementation modifies serialized error handling
- **THEN** scope changes to existing_api_errors and ERR-01..08 code/test/Production evidence is required before approval

### Requirement: W10 Documentation correspondence and evidence

The change MUST follow openspec/context/OPSXJ_BACKEND_RULES.md with the explicit applicability decisions in design.md and maintain SCRUM-246 documentation, use cases, inventory and required diagrams. Documentation validation MUST use real syntax parsing and structural symbol/signature resolution.

#### Scenario: Required file missing
- **WHEN** any of the four Mermaid diagrams or the text flow is absent
- **THEN** the documentation test fails with the path and reason

#### Scenario: Invalid syntax or symbol
- **WHEN** Mermaid is invalid or a referenced class/interface/DTO/member/owner/signature/overload does not match code
- **THEN** the test fails with file, symbol and reason; only explicitly external/conceptual elements are excluded

#### Scenario: Documentation test passes
- **WHEN** all required files and references structurally match
- **THEN** the result is described as structural validation, not proof of behavioral completeness

#### Scenario: Integration evidence
- **WHEN** build, focal, disposable MySQL, isolated Azure and regression testing are reported
- **THEN** commands, SHAs, expected/observed results, fixture type and skips/blockers are explicit; mocked provider is not counted as real delivery

#### Scenario: Scope and deployment
- **WHEN** the change is prepared for approval
- **THEN** Certimail integration, optional second-company live test and production activation are not claimed; historical EN_COLA disposition remains a deployment gate

### Requirement: Explicit centralized dispatch from authenticated source aliases

Email dispatch MUST persist in its configured destination and accept another authenticated source alias only when explicitly configured. It MUST preserve company isolation and the original attachment authorization context.

#### Scenario: Accepted Workflow origin
- **WHEN** the authenticated source is WF, WF is accepted, and DA is the configured persistence alias
- **THEN** repository operations use DA while attachment authorization uses WF and the original company/user; routed idempotency is scoped to WF

#### Scenario: Unconfigured source or mismatched attachment
- **WHEN** the source is not accepted or a prepared attachment belongs to a different source/user/company
- **THEN** dispatch fails before persistence or publication

#### Scenario: Existing direct dispatch
- **WHEN** the authenticated source equals the configured destination
- **THEN** existing direct dispatch and idempotency key format are preserved

