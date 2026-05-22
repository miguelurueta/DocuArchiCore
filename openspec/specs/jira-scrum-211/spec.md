# jira-scrum-211 Specification

## Purpose
TBD - created by archiving change scrum-211-implementacion-valida-firma-electronica. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-211.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-211

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Signed document replacement guard
The replacement flow MUST validate digital signature status before any physical replacement operation.

#### Scenario: Signed document is rejected before file operations
- **GIVEN** a request to replace a document in `POST /api/gestor-documental/documentos/reemplazopdf`
- **AND** the document is reported as digitally signed by FirmaElectronica
- **WHEN** the replacement service processes the request
- **THEN** the service returns `success=false` with validation status
- **AND** no backup file is created
- **AND** no target file is overwritten
- **AND** no replacement audit log is persisted

### Requirement: Unsigned document keeps current behavior
The replacement flow for non-signed documents MUST remain compatible with current behavior.

#### Scenario: Non-signed document is replaced successfully
- **GIVEN** a valid replacement request for a non-signed document
- **WHEN** the replacement service processes the request
- **THEN** it preserves the existing successful replacement flow
- **AND** returns the same envelope shape used today

### Requirement: Compatibility preservation
This change MUST NOT break existing API integrations.

#### Scenario: Endpoint and contract remain unchanged
- **WHEN** controller and DTO diffs are reviewed
- **THEN** route template for replacement endpoint is unchanged
- **AND** request/response contract fields are not removed or renamed
- **AND** AppResponses envelope semantics remain unchanged

### Requirement: Controlled error handling for signature lookup
Errors during signature status lookup MUST be handled with controlled responses and observability.

#### Scenario: Signature validation dependency fails
- **GIVEN** an internal exception while checking signature status
- **WHEN** the replacement service handles the request
- **THEN** it returns a controlled error response (no stack trace in response body)
- **AND** logs the error with request context

### Requirement: Documentation update for business rule
Technical documentation MUST be updated to reflect the new signed-document replacement rule.

#### Scenario: Documentation references new guard
- **WHEN** sprint artifacts are reviewed
- **THEN** technical docs for ReemplazoPdf and FirmaElectronica include:
  - pre-replacement signature validation point
  - blocking behavior for signed documents
  - explicit statement that route/contract remain unchanged

### Requirement: Non-regression evidence
The sprint MUST include build and test execution evidence for this change.

#### Scenario: Build and tests are reported
- **WHEN** the implementation is completed
- **THEN** execution evidence includes `dotnet build` and relevant `dotnet test` runs
- **AND** results are reported with pass/fail/skipped summary

