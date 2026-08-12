# jira-scrum-371 Specification

## Purpose
TBD - created by archiving change scrum-371-archivo-idemponente. Update Purpose after archive.
## Requirements
### Requirement: Versioned validation evidence

The system MUST store validation evidence at
`openspec/changes/<change>/validation-evidence.json` and read it before the
legacy OPSXJ cache. The record SHALL contain its issue, change, SHA, source,
timestamps, aggregate result and individual checks.

#### Scenario: Evidence survives archive

- **WHEN** validation evidence is recorded for an active change and the change
  is archived
- **THEN** the same evidence file is present in the archived change directory
  and status uses it without requiring the local cache.

### Requirement: Reentrant orchestrated archive

The system MUST persist archive preparation metadata in
`orchestration-state.json` and reuse an existing safe managed worktree and its
archive PR during `-Resume`.

#### Scenario: Prepared archive is resumed

- **WHEN** an archive worktree already contains the archived change
- **THEN** `orchestrate:archive -Resume` MUST not re-run active-change artifact
  gates or create another worktree, branch or PR.

### Requirement: Guarded archive auto-merge

The system MUST query required GitHub checks before merging an archive PR. Jira
MUST transition to Done only after the PR is merged and the archive is verified
on remote main with no active remote change.

#### Scenario: CI is pending

- **WHEN** `orchestrate:archive -Resume -AutoMerge` finds pending or failed
  checks
- **THEN** it returns an archive retry state and MUST NOT merge or transition
  Jira.

### Requirement: Durable flow status

The system MUST create `flow-metrics.json` in an archive with planning,
publication, dependency wait, CI, merge, evidence, archive and Jira phases.
Archived `orchestrate:status -Output json` MUST expose the metrics and Jira
availability without requiring active review variables.

#### Scenario: Archived status

- **WHEN** an operator asks for an archived change status
- **THEN** the result includes the persisted flow metrics, archive state when
  available and a non-mutating Jira status snapshot.

