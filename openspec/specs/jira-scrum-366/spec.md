# jira-scrum-366 Specification

## Purpose
TBD - created by archiving change scrum-366-actualizacion-pr-multirepo. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-366.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-366

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Dependency-aware PR composition
`opsxj:orchestrate:publish` MUST resolve the PR plan before creating satellite PRs.

#### Scenario: Dependent PR is not merged
- **WHEN** a PR plan row declares a repository dependency whose PR is pending or not merged
- **THEN** publish MUST leave the dependent repository without a new PR, report `waiting_dependencies`, and expose a recoverable `nextAction`

#### Scenario: Dependencies are merged
- **WHEN** every declared dependency is merged into its base branch
- **THEN** publish MAY process the dependent repository in PR-plan order and MUST reuse an existing PR instead of creating a duplicate

### Requirement: Single-repository coordinator scope
SCRUM-366 MUST keep implementation changes in `DocuArchiCore/Tools/jira-open` and MUST classify satellite repositories as traceability-only unless a real implementation diff is present.

#### Scenario: No satellite implementation diff
- **WHEN** publish evaluates a traceability-only repository
- **THEN** it MUST update traceability without opening an empty satellite PR

### Requirement: Evidence-safe publication
The dependency plan and traceability state MUST be resolved before the final evidence gate, and a blocked dependency MUST NOT be reported as a successful publish.

#### Scenario: Blocked non-interactive publish
- **WHEN** `-NonInteractive` encounters an unresolved dependency
- **THEN** the command MUST fail closed with a structured status and next action that can be retried after the dependency merge

