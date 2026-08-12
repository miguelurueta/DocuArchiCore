# jira-scrum-364 Specification

## Purpose
TBD - created by archiving change scrum-364-test-base-admiistracion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-364.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-364

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Declarative administrative-menu safety net
The coordinator test suite MUST verify the RBAC menu behavior already
implemented by the dependent repositories without changing production code.

#### Scenario: User does not have an administrative permission
- **WHEN** the menu contains a protected administrative node and the current
  user lacks the required `ADM_*` claim
- **THEN** the protected node and any empty administrative ancestor are omitted
  from the resulting menu

#### Scenario: Authorized child needs its ancestor
- **WHEN** a user has the permission required by a protected child node
- **THEN** the child and each ancestor required to navigate to it remain visible

#### Scenario: RBAC source is unavailable
- **WHEN** resolution of the declarative RBAC source reports unavailable
- **THEN** every administrative node is hidden and no administrative access is
  granted by stale or client-controlled data

### Requirement: Live evidence is externally gated
The final QA certification MUST require evidence that cannot be fabricated by
unit tests: DBA-authorized manual SQL provisioning, a running isolated API,
test identities for the RBAC matrix and the FE-01 React implementation.

#### Scenario: Live prerequisites are unavailable
- **WHEN** the database evidence, API, frontend module or safe test identities
  are missing
- **THEN** the documentation records the matrix as pending or blocked and the
  final verdict remains unapproved

