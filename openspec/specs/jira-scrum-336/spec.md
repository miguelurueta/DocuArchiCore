# jira-scrum-336 Specification

## Purpose
TBD - created by archiving change scrum-336-implementacion-api-tercero-auto-complete. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-336.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-336

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Autocomplete response DTO isolation
The terceros/remitentes autocomplete endpoint MUST use a domain-specific response DTO and MUST NOT expose legacy TomSelect DTOs directly.

#### Scenario: Autocomplete response contract is reviewed
- **WHEN** the endpoint returns autocomplete options for a tercero field
- **THEN** the response is wrapped in `AppResponses<List<TerceroCampoAutocompleteOptionDto>>`
- **AND** each item exposes only `idValue` and `texValue`
- **AND** the endpoint does not expose `rowTomSelect`, `ReturnAutoComplete` or fields unrelated to the SCRUM-336 contract

