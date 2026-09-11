# jira-scrum-395 Specification

## Purpose
TBD - created by archiving change scrum-395-lista-instrumentos-archivisticos. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-395.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-395

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: End-to-end contract validation (RQ-07)
The implementation MUST include real E2E validation of the list and detail endpoints with manager and restricted-user scopes.

#### Scenario: Manager and restricted user consume the API
- **WHEN** the integrated API is called with valid authenticated manager and non-manager contexts
- **THEN** the manager receives global scope, the non-manager receives only the allowed organigram scope, and evidence records HTTP status, requestId and sanitized response without credentials.

