# jira-scrum-363 Specification

## Purpose
TBD - created by archiving change scrum-363-integracion-menu-inicio. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-363.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-363

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Declarative hierarchical menu authorization
The existing `POST /api/Menu/inicioMenu` contract MUST remain unchanged while active `adm_menu_permiso` associations filter menu nodes using the authenticated `perm` claims.

#### Scenario: Permissioned child preserves ancestors
- **WHEN** a user owns a permission associated with a child node
- **THEN** the response contains that child and every required ancestor, even when an ancestor is only a container

#### Scenario: Multiple associations use OR semantics
- **WHEN** a node has multiple active permission associations
- **THEN** the node is visible when the user owns at least one active associated permission

#### Scenario: Legacy and inactive associations
- **WHEN** a node has no active association
- **THEN** its existing legacy visibility behavior is preserved; inactive associations do not authorize it

#### Scenario: RBAC schema unavailable
- **WHEN** the administrative menu-permission source is missing or incompatible
- **THEN** administrative nodes fail closed, the response remains sanitized, and the application executes no DDL, seed or repair

#### Scenario: No N+1 queries
- **WHEN** a menu contains multiple protected nodes
- **THEN** associations and active permission codes are loaded in bounded batch queries and filtering occurs in memory

