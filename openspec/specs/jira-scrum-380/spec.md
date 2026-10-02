# jira-scrum-380 Specification

## Purpose
TBD - created by archiving change scrum-380-notificaciones-desacopladas. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue

The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-380.

#### Scenario: Change references Jira issue

- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-380

### Requirement: Backend update rules baseline

Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Implementation constraints are reviewed

- **WHEN** proposal, design and tasks are reviewed
- **THEN** they include route confirmation, interface policy, modular DI, `AppResponses<T>`, safe Code/UserMessage/requestId errors, sanitization and test requirements

