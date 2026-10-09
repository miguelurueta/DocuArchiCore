# jira-scrum-415 Specification

## Purpose
TBD - created by archiving change scrum-415-correcion-guardar-plantilla. Update Purpose after archive.
## Requirements
### Requirement: RQ-01: Resolve MUST return a coherent template pair

Every successful resolve response MUST contain either positive `templateDefinitionId` and `templateVersion` values or both values as `null`.

#### Scenario: Existing document has a valid template pair
- **WHEN** the persisted document contains a positive template ID and version
- **THEN** resolve returns those exact values and the code of that definition

#### Scenario: Existing document legitimately has no template
- **WHEN** both persisted values are null
- **THEN** resolve returns both values as null and does not query a definition with ID zero

#### Scenario: Existing metadata is inconsistent
- **WHEN** either value is absent, non-positive, or references no definition
- **THEN** resolve returns a sanitized functional error mapped to HTTP 409

### Requirement: RQ-02: Initial content MUST preserve selected template identity

The initial-content result MUST transport the exact positive definition ID and version selected to hydrate the HTML.

#### Scenario: Initial selection succeeds
- **WHEN** `ServiceInitialContentEditor` selects a definition and active version
- **THEN** its response contains that definition ID, that version number and that definition code

#### Scenario: Resolve consumes initial selection
- **WHEN** resolve receives a successful initial-content result
- **THEN** it projects the returned ID and version without resolving another definition by code

#### Scenario: Initial metadata is incomplete
- **WHEN** the initializer returns a partial or non-positive pair
- **THEN** resolve returns a sanitized functional conflict and no successful partial response

### Requirement: RQ-03: Full-save MUST reject an invalid pair before database access

`ServiceFullSaveEditorDocument.FullSaveAsync` MUST accept both values null or both positive and MUST reject every other combination before opening a connection or transaction.

#### Scenario: Request contains partial or non-positive metadata
- **WHEN** the request has only one value or a value not greater than zero
- **THEN** it returns `GD_EDITOR_TEMPLATE_PAIR_INVALID`, maps to HTTP 400 and performs no database access

#### Scenario: Request contains a valid pair
- **WHEN** both values are positive
- **THEN** the existing transactional flow is preserved

### Requirement: RQ-04: Public contracts and security MUST remain compatible

The implementation MUST preserve existing routes, `[ApiController]`, `[Authorize]`, claims, `AppResponses<T>`, camelCase public JSON names and request field `templateId`.

#### Scenario: Contract serialization
- **WHEN** the public resolve DTO is serialized
- **THEN** it includes `templateDefinitionId`, `templateVersion` and `templateCode` with current casing

#### Scenario: Failure is returned
- **WHEN** a template inconsistency occurs
- **THEN** the response contains a stable code, safe user message and request ID without SQL, stack traces, secrets, HTML or tokens

### Requirement: RQ-05: Verification and data audit MUST be evidence based

The change MUST include focused service/contract/controller tests and a reproducible E2E scenario for `resolve initial -> full-save create -> resolve existing`.

#### Scenario: Authorized environment is available
- **WHEN** E2E credentials, API and data are available
- **THEN** real requests verify the same definition ID and version across the complete flow

#### Scenario: Authorized environment is unavailable
- **WHEN** any prerequisite is missing
- **THEN** the scenario is retained in dry-run or prepared form and documentation states the exact blocker without claiming success

#### Scenario: Existing data is audited
- **WHEN** a read-authorized database is available
- **THEN** a read-only query reports counts by anomaly type without exposing document content

### Requirement: RQ-06: Architecture and traceability MUST be preserved

The change MUST follow `openspec/context/OPSXJ_BACKEND_RULES.md`, reference `openspec/context/multi-repo-context.md`, update the existing SCRUM-413 lifecycle documentation and create the SCRUM-415 ticket documentation under `Docs/GestorDocumental/Editor/DocumentLifecycle/Core/`.

#### Scenario: Reviewer inspects the change
- **WHEN** code, tests and documentation are reviewed
- **THEN** each changed symbol is traceable to SCRUM-415 and no duplicate controller, service, repository or endpoint exists

