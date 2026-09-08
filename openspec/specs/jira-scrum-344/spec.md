# jira-scrum-344 Specification

## Purpose
TBD - created by archiving change scrum-344-actualizacion-orchestador-fjujo. Update Purpose after archive.
## Requirements
### Requirement: Archived status resolution
`opsxj:orchestrate:status` MUST resolve an issue/change from either the active OpenSpec change directory or the archive directory.

#### Scenario: Active change is already archived
- **WHEN** `orchestrate:status SCRUM-343` is executed and `openspec/changes/<change>` does not exist
- **AND** `openspec/changes/archive/<date>-<change>` exists
- **THEN** the command reports lifecycle `archived`
- **AND** it reads `tasks.md`, `sync.md`, specs and PR status from the archive path
- **AND** it does not fail only because the active directory is absent

### Requirement: Atomic archive cleanup
`opsxj:orchestrate:archive` MUST avoid leaving both active and archived copies of the same change.

#### Scenario: Archive command completes
- **WHEN** OpenSpec archive completes for a change
- **THEN** `openspec/changes/<change>` is removed if it still exists
- **AND** `openspec/changes/archive/<date>-<change>` remains available
- **AND** final cleanup removes managed worktrees, metadata, issue logs and locks

### Requirement: Focused publish avoids empty PRs
`opsxj:orchestrate:publish` MUST keep repositories without real diffs as traceability-only and MUST NOT create empty satellite PRs.

#### Scenario: Impacted satellite has no diff
- **WHEN** a repo is impacted for traceability or no implementation diff is detected
- **THEN** the repo is reported as tracked without PR
- **AND** `sync.md` records `traceability_only`
- **AND** no GitHub PR is opened for that repo

### Requirement: Temporary public visibility remains transactional
When `-TemporaryPublicRepos` is used, the orchestrator MUST open and close repository visibility inside a controlled window.

#### Scenario: Temporary public CI window
- **WHEN** `orchestrate:publish` runs with `-TemporaryPublicRepos`
- **THEN** the command opens visibility for the resolved impacted repositories
- **AND** restores private visibility in a `finally` path
- **AND** the output includes both public and private visibility steps

### Requirement: Timing summary
The orchestrator MUST emit timing data for expensive publish/archive phases.

#### Scenario: Publish or archive completes
- **WHEN** `orchestrate:publish` or `orchestrate:archive` runs
- **THEN** output includes a `Timing summary`
- **AND** the summary includes phase durations in milliseconds/seconds
- **AND** a structured `timing_summary` log entry is written when issue logs are retained

### Requirement: Backend/tooling rules baseline
Tooling update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Review implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they identify impacted repos, route ownership, testing requirements and documentation location

