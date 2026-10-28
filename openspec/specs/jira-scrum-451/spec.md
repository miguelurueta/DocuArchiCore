# jira-scrum-451 Specification

## Purpose
TBD - created by archiving change scrum-451-02-ocr-almacenamiento-intencion-durable. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 — Atomic durable admission
The system MUST register an enabled document's intent in the same active connection and transaction as the document. A separate committed transaction MUST NOT substitute for atomic admission. The intent MUST remain waiting_physical_confirmation until durable verification.

#### Scenario: Admission fails before commit
- **WHEN** required intent persistence fails after document insert and before commit
- **THEN** document and intent roll back and the original cause reaches the storage error boundary

#### Scenario: Crash after commit
- **WHEN** the process stops after commit and before physical confirmation
- **THEN** a durable pending intent contains sufficient recovery metadata and cannot be dispatched prematurely

### Requirement: RQ-02 — Complete physical confirmation
The system MUST verify every expected file against a durable versioned expected set of safe relative names, ordinals, hashes and sizes, and persist the confirmed manifest before readiness. A single PDF or in-memory Completed MUST NOT establish completion.

#### Scenario: Partial multiple-file copy
- **WHEN** only the first of several expected files exists after a crash
- **THEN** the intent remains unavailable and no partial confirmed version is registered

#### Scenario: File contents differ
- **WHEN** an expected file has a different size or hash
- **THEN** confirmation fails even if its name and document id match

#### Scenario: Confirmation is repeated
- **WHEN** confirmation is retried for identical identity, complete content and profile versions
- **THEN** it produces one canonical confirmed version without duplicate jobs

### Requirement: RQ-03 — Bounded recoverable confirmation
The system MUST reconcile pending intents with stable ordered cursor pages scoped to the authorized base and document identity. Recovery MUST revalidate document existence and the expected complete physical set without skipping unprocessed rows.

#### Scenario: More than one pending page
- **WHEN** processing changes the pending members of the first page
- **THEN** subsequent cursor pages reach remaining eligible intents without an OFFSET-dependent skip

#### Scenario: Provider unavailable during recovery
- **WHEN** database or physical storage is temporarily unavailable
- **THEN** the pending intent remains durable without changing a prior successful storage response

### Requirement: RQ-04 — Compensation preserves cause and excludes dispatch
The system MUST cancel or invalidate affected intents using atomic identity/state/revision checks during compensation. Confirmation and dispatch MUST obey the same concurrency exclusion. Secondary compensation failure MUST NOT replace the primary storage cause.

#### Scenario: Compensation races confirmation
- **WHEN** compensation wins the state/revision transition during confirmation
- **THEN** confirmation cannot enable cancelled content and no processing is dispatched for it

#### Scenario: Compensation also fails
- **WHEN** physical storage fails and DB or file compensation also fails
- **THEN** HTTP preserves the primary cause and records secondary failure separately with safe correlated diagnostics

### Requirement: RQ-05 — Nonblocking policy and OCR independence
The system MUST use SCRUM-450 base/cabinet policy and server-resolved identity. Disabled policy MUST preserve normal storage without creating an OCR job and its exclusion decision MUST be auditable. HTTP storage MUST NOT execute or wait for OCR or require an external OCR service write.

#### Scenario: OCR disabled, stopped or unavailable
- **WHEN** policy is disabled, the worker is stopped or the OCR engine is down
- **THEN** storage can complete its own transaction/files without calling an OCR processor and retains its success contract

#### Scenario: Confirmation fails after physical success
- **WHEN** document and full files are saved but confirmation persistence fails
- **THEN** storage success is preserved and its precommitted intent remains recoverable

### Requirement: RQ-06 — Classified post-commit inconsistencies
The system MUST distinguish document-content inconsistency from failure of a derived expediente index XML. It MUST NOT infer confirmation solely from StorageDocumentState.Completed.

#### Scenario: Derived index failure
- **WHEN** only expediente index XML update fails and all files plus required document XML are verified complete
- **THEN** the index inconsistency remains observable without implying incomplete document content

#### Scenario: Required content missing
- **WHEN** the document record, required XML or expected file is missing or inconsistent
- **THEN** the intent cannot become ready regardless of an in-memory Completed state

### Requirement: RQ-07 — Mutation invalidation and current text
The system MUST inventory covered PDF replacement, editor and deletion paths and invalidate/version through actual shared boundaries. If a reliable mutation hook is unavailable, reads for covered documents MUST verify the current manifest or report unavailability. Stale text MUST NOT be served as current.

#### Scenario: Content replaced or deleted
- **WHEN** covered content changes outside initial storage
- **THEN** prior extraction is not returned as current, historical evidence is retained and coverage limits are documented

### Requirement: RQ-08 — HTTP compatibility and safe diagnostics
The system MUST apply ERR-01..ERR-08 from Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md to affected storage operations. It MUST preserve message meaning, public Code/UserMessage, HTTP status, requestId and actual consumer behavior. Available safe Stage, Operation, TechnicalCode and TechnicalDetail are additive; unknown causes MUST NOT be invented. Sanitization MUST precede truncation; responses/logs MUST exclude SQL, secrets, paths, stacks and personal/document data.

#### Scenario: Production error contract
- **WHEN** HTTP storage fails in Production with known cause, unknown cause or unsuccessful repository result without exception
- **THEN** serialized HTTP and correlated logs preserve the available primary cause safely and retain existing public semantics

#### Scenario: Sensitive values across truncation boundary
- **WHEN** technical input exceeds the output limit and includes sensitive values
- **THEN** sanitization runs before truncation and final HTTP/logs contain no sensitive values

### Requirement: RQ-09 — Repository boundaries and invariants
The system MUST follow openspec/context/OPSXJ_BACKEND_RULES.md and openspec/context/multi-repo-context.md, reuse IDapperCrudEngine/QueryOptions with parameterized compatible MySQL persistence, expose testable interfaces and use modular DI with safe lifetimes. Events MUST identify documents without idSolicitud or historical-context coupling. No new OCR worker/extractor, in-memory-only queue or forgotten task MAY be introduced.

#### Scenario: Colliding numeric document ids
- **WHEN** two bases or cabinets contain the same numeric document id
- **THEN** admission, recovery, cancellation and reads never change or expose the other identity

#### Scenario: Worker resolves dependencies
- **WHEN** the hosted worker performs recovery
- **THEN** scoped dependencies resolve inside a scope and are not captured by singleton services

### Requirement: RQ-10 — SCRUM traceability and executed evidence
The system MUST retain SCRUM-451 traceability, link prior SCRUM-450 documentation and keep changes/tests/hashes in its own SCRUM directory. Approval MUST require executed real-provider/file, Production HTTP, consumer and DI evidence. E2E inventory MUST precede E2E. Baseline reconstruct and prompt-review MUST NOT count as functional acceptance.

#### Scenario: Missing infrastructure
- **WHEN** a required DB, file, HTTP or E2E case cannot run
- **THEN** it is blocked/skipped with reason and no requirement is declared passed using only mocks or textual approval

#### Scenario: Deployment handoff
- **WHEN** implementation is handed over
- **THEN** artifacts identify reviewed commits, rollout/rollback, migration applicability and default-disabled production activation without automatic application DDL or OCR activation

