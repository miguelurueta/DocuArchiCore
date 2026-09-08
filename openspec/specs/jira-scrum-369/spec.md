# jira-scrum-369 Specification

## Purpose
TBD - created by archiving change scrum-369-estado-persistido. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-369.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-369

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Persisted orchestration state
The system MUST create `orchestration-state.json` for an `opsxj:orchestrate:new` change and validate schema version `1.0` before reuse.

#### Scenario: First orchestration
- **WHEN** a valid change has a coordinator PR and a valid PR Plan or declared topology template
- **THEN** the system writes an atomic state with repo impact, dependencies, PR, validation and archive fields

#### Scenario: Corrupt state
- **WHEN** the persisted JSON is corrupt or lacks a required field
- **THEN** the command stops with a safe `OPSXJ_STATE_*` code and does not modify `sync.md`

### Requirement: Compatible sync projection
The system MUST preserve the existing `sync.md` column contract and project its values from persisted state.

#### Scenario: Repeated orchestration
- **WHEN** `opsxj:orchestrate:new` is run again for the same issue
- **THEN** it reuses the existing state and coordinator PR without duplicating nodes, URLs, SHA or `sync.md` rows

### Requirement: Explicit dependency source
The system MUST resolve dependencies from the PR Plan. The `dto-service-api-core` template MAY be used only when that plan does not declare dependencies.

#### Scenario: Template graph
- **WHEN** the declared template is `dto-service-api-core` and PR Plan dependencies are empty
- **THEN** the state records DTOs → Services → API → Core dependencies for the repos that exist in `sync.md`

#### Scenario: Template conflict
- **WHEN** a PR Plan declares dependencies and also declares a non-`none` topology template
- **THEN** the command stops with `OPSXJ_TOPOLOGY_PLAN_CONFLICT` and a next action
