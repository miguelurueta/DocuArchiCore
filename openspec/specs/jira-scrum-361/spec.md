# jira-scrum-361 Specification

## Purpose
TBD - created by archiving change scrum-361-persistencia-base-administracion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-361.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-361

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Resolve effective RBAC permissions
The system MUST resolve distinct permission codes for an internal user only when the user-profile assignment, profile, profile-permission assignment and permission are active.

#### Scenario: Inactive relationship denies a permission
- **WHEN** any relationship or referenced profile/permission is inactive
- **THEN** its permission code is omitted from the effective result

#### Scenario: Multiple active profiles repeat a permission
- **WHEN** a user has more than one active profile granting the same active permission
- **THEN** the result contains that code once

### Requirement: Resolve menu permission requirements
The system MUST return active permission codes associated with an existing menu node, without relying on fixed menu IDs.

#### Scenario: Menu has inactive mapping or permission
- **WHEN** the menu mapping or permission is inactive
- **THEN** it is omitted from the returned requirements

### Requirement: Preserve alias isolation
Repositories MUST use the backend-resolved `QueryOptions.DefaultAlias` for every RBAC query and MUST NOT accept a database alias from a frontend request.

#### Scenario: Two aliases are resolved independently
- **WHEN** requests are executed with different backend aliases
- **THEN** each query executes through its respective connection context

