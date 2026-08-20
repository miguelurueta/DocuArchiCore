# jira-scrum-389 Specification

## Purpose
TBD - created by archiving change scrum-389-publicacion-satelite-impacto. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-389.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-389

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Declared impact authorizes satellite publication
`opsxj:orchestrate:publish` MUST use the persisted `impact` and `impactType` from `orchestration-state.json` as the authorization boundary for satellite publication, and MUST verify that `sync.md` preserves those values before it performs a satellite mutation or changes repository visibility.

#### Scenario: Traceability-only satellites have divergent local branches

- **GIVEN** the coordinator is `implementation_required` and the five backend satellites are declared `traceability_only`
- **AND** every satellite has a real divergent branch for the change name
- **WHEN** `opsxj:orchestrate:publish` runs
- **THEN** it creates no satellite branch, worktree, commit, push or PR
- **AND** it emits `OPSXJ_TRACEABILITY_DIVERGENCE_IGNORED` for each deferred satellite
- **AND** it does not promote any `impactType`

#### Scenario: Publish receives an unapproved impact promotion

- **GIVEN** `orchestration-state.json` declares a satellite as `traceability_only`
- **AND** `sync.md` changes that satellite to `implementation_required`
- **WHEN** `opsxj:orchestrate:publish` runs
- **THEN** it fails with `OPSXJ_PUBLISH_IMPACT_TYPE_MISMATCH`
- **AND** it creates no remote mutation
- **AND** it directs the operator to use a new ticket or restore the plan

### Requirement: Traceability remains non-mutating
For a `traceability_only` satellite, the publisher MUST not query, update, merge, replace or create a PR. A persisted PR reference is diagnostic evidence only.

#### Scenario: Existing PR on a traceability-only satellite

- **GIVEN** state and `sync.md` contain an existing PR reference for a `traceability_only` satellite
- **WHEN** `opsxj:orchestrate:publish` runs
- **THEN** it emits `OPSXJ_TRACEABILITY_PR_PRESENT`
- **AND** it leaves that PR untouched

### Requirement: Visibility is restricted to authorized implementation
The temporary-public repository set MUST contain only entries declared `implementation_required` in the validated impact plan.

#### Scenario: Temporary visibility with traceability-only satellites

- **GIVEN** five satellite rows are `traceability_only`
- **WHEN** publish uses `-TemporaryPublicRepos`
- **THEN** none of those five repositories is changed to public or private

### Requirement: Empty implementation publication preserves declaration
When a declared `implementation_required` satellite has no functional diff, publish MUST not create an empty PR and MUST preserve `implementation_required` in its tracked state.

#### Scenario: Authorized satellite without a diff

- **GIVEN** a validated impact plan declares a satellite `implementation_required`
- **AND** the satellite has no functional diff
- **WHEN** publish runs
- **THEN** no satellite PR is created
- **AND** the entry remains `implementation_required`

