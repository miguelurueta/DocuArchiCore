# jira-scrum-291 Specification

## Purpose
TBD - created by archiving change scrum-291-agente-resp-context-history-extraccion-d. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-291.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-291

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Controlled document extraction service
The system MUST provide an internal batch service for ContextoHistorico document extraction without creating a public API in SCRUM-291.

#### Scenario: TXT document extraction succeeds
- **WHEN** a worker calls the service with a valid `stable_source_id` for a TXT file inside the configured limits
- **THEN** the service resolves the physical file through existing storage abstractions, extracts text, computes hash, creates stable fragments and persists `ready`

#### Scenario: Image document remains pending OCR
- **WHEN** a worker calls the service for a TIF/image document
- **THEN** the service persists `pending_ocr` without inserting textual fragments

#### Scenario: Force requires reason
- **WHEN** `Force=true` is requested without `Reason`
- **THEN** the service returns a validation error and does not query the document index

### Requirement: Storage and observability safety
The document extraction flow MUST NOT expose physical paths, bytes, full extracted text, SQL-sensitive details, tokens, passwords or connection strings in public results or logs.

#### Scenario: File resolution failure is sanitized
- **WHEN** the service cannot resolve a physical document
- **THEN** the item is marked `failed` with an error code and no physical path is returned

