# jira-scrum-324 Specification

## Purpose
TBD - created by archiving change scrum-324-implementacion-peristencia-contexto-hist. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-324.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-324

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Persist Document Processing results into historical context
The system MUST persist normalized Document Processing results into the existing historical context tables without replacing the Document Processing job tables.

#### Scenario: Ready document with accepted text
- **WHEN** Document Processing returns status `ready` with text accepted by the quality guard
- **THEN** the persistence layer updates or creates `ra_context_history_document_index`
- **AND** persists deterministic fragments in `ra_context_history_document_fragment`
- **AND** stores traceability to `operationId`, `stableSourceId`, `docprocJobId`, `processorType` and `processorJobId`

#### Scenario: Non-ready document status
- **WHEN** Document Processing returns `pending_dependency`, `pending_ocr`, `warning`, `low_quality`, `unsupported`, `failed`, `cancelled` or `skipped_duplicate`
- **THEN** the persistence layer maps the status to the conservative historical extraction status
- **AND** does not create new fragments
- **AND** records an operational event with the mapped status and sanitized error information when present

### Requirement: Status mapping
The system MUST map Document Processing statuses to historical context statuses consistently.

#### Scenario: Mandatory status mapping
- **WHEN** a persistence request is processed
- **THEN** `ready` maps to `ready`
- **AND** `pending_dependency` maps to `pending_ocr`
- **AND** `pending_ocr` maps to `pending_ocr`
- **AND** `warning` maps to `low_quality`
- **AND** `low_quality` maps to `low_quality`
- **AND** `unsupported` maps to `unsupported`
- **AND** `failed` maps to `failed`
- **AND** `cancelled` maps to `failed` unless the historical model supports `cancelled`
- **AND** `skipped_duplicate` maps to `skipped_duplicate`

### Requirement: Fragment quality guard
The system MUST reject corrupt or unusable text before fragment persistence.

#### Scenario: Text rejected
- **WHEN** extracted text is empty, too short, binary-looking, corrupt by invalid-character ratio, repetitive noise or duplicate by fragment hash
- **THEN** the quality guard returns an explicit rejection result
- **AND** no fragment is inserted
- **AND** the event `ctx_hist_doc_quality_rejected` or `ctx_hist_fragment_skipped` is recorded without logging document content

#### Scenario: Text accepted
- **WHEN** extracted text is usable
- **THEN** the quality guard returns accepted with text metrics
- **AND** fragment persistence may continue only for status `ready`

### Requirement: Deterministic and idempotent fragments
The system MUST generate deterministic fragment identifiers and hashes to prevent duplicate fragments across retries and reprocessing.

#### Scenario: Persisting fragments
- **WHEN** text is fragmented
- **THEN** `stable_source_hash` is calculated from `stableSourceId` or equivalent stable source data
- **AND** `fragment_hash` is calculated from normalized fragment text, `stableSourceId` and sequence
- **AND** `fragment_id` is deterministic
- **AND** sequence starts at 1 and remains stable for the same input text
- **AND** duplicate `fragment_hash` values are skipped without creating duplicate rows

#### Scenario: Reprocessing changed text
- **WHEN** a reprocess produces different accepted text for the same stable source
- **THEN** the system records an event describing the change
- **AND** applies the existing versioning or replacement policy documented for historical context
- **AND** does not silently delete previous evidence

### Requirement: Historical context summary status
The system MUST update `ra_context_history_context_index` only when the document set has a coherent state.

#### Scenario: Full indexing is allowed
- **WHEN** all required documents are `ready` and have valid fragments when text is required
- **THEN** the context can be marked `indexed`

#### Scenario: Full indexing is not allowed
- **WHEN** required documents remain `pending_ocr`, `low_quality`, `unsupported`, `failed`, `skipped_duplicate` without accepted fragments, or all documents lack useful text
- **THEN** the context MUST NOT be marked as fully `indexed`
- **AND** the system uses the closest supported conservative status in the existing schema

### Requirement: Operational events and observability
The system MUST record sanitized events for persistence decisions.

#### Scenario: Event metadata
- **WHEN** the persistence service receives, maps, rejects, persists or summarizes a Document Processing result
- **THEN** it records applicable events among `ctx_hist_docproc_result_received`, `ctx_hist_doc_quality_rejected`, `ctx_hist_fragment_persisted`, `ctx_hist_fragment_skipped`, `ctx_hist_status_updated` and `ctx_hist_context_summary_updated`
- **AND** includes `requestId`, `usuarioId`, `operationId`, `idRespuestaRadicado`, `documentContextId`, `docprocJobId`, `stableSourceId`, `status`, `errorCode` and `durationMs` when available
- **AND** does not log tokens, passwords, connection strings, SQL sensitive text or document content

### Requirement: Internal service contract
The system MUST expose an internal persistence service for Contexto Historico to persist Document Processing results.

#### Scenario: Persistence service is called
- **WHEN** `IRespuestaHistoricalDocumentProcessingPersistenceService.PersistAsync` receives a valid request
- **THEN** it returns a result with `Success`, `DocumentContextId`, `ExtractionStatus`, `FragmentCount`, `ContextSummaryUpdated`, `ErrorCode` and `UserMessage`
- **AND** all public collaborators are interface-based and registered through modular DI

### Requirement: No public API unless justified
The change MUST avoid creating a public API unless a real integration need is confirmed.

#### Scenario: No controller is created
- **WHEN** the implementation only supports internal Contexto Historico persistence
- **THEN** the technical documentation states that public API does not apply
- **AND** the integration path is through internal services and Document Processing outputs

### Requirement: E2E real validation
The system MUST be validated with a real end-to-end scenario when environment data is available.

#### Scenario: Real E2E available
- **WHEN** `id_respuesta_radicado=615` or an equivalent real fixture exists
- **THEN** the E2E runs through Contexto Historico and `IDocumentProcessingService`
- **AND** verifies `ra_docproc_job`, specialized processor tables when applicable, `ra_context_history_document_index`, fragments only for accepted ready documents, required hashes, idempotent reprocess and context summary status

#### Scenario: Real E2E blocked
- **WHEN** database connectivity, fixture data or service runtime is unavailable
- **THEN** the blocker is documented with exact command, failing condition and required data
- **AND** the change is not closed as fully validated

