# jira-scrum-367 Specification

## Purpose
TBD - created by archiving change scrum-367-actualizacion-archivado-opsx. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-367.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-367

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Remote-first archive composition
The archive command MUST create its delivery branch from the exact `origin/main` commit and MUST perform archive mutations in an isolated Git worktree. The caller's branch, HEAD and tracked/untracked checkout state MUST remain unchanged.

#### Scenario: Dirty caller checkout is preserved
- **WHEN** `opsxj:orchestrate:archive` runs with local changes or untracked files
- **THEN** the command archives in a separate `archive/<changeName>` worktree and the original checkout has identical branch, HEAD and `git status --porcelain=v1` after the command

#### Scenario: Remote base is authoritative
- **WHEN** local `main` differs from `origin/main`
- **THEN** the archive worktree is based on the resolved `origin/main` SHA, not on the local branch or current checkout

### Requirement: Pull request and Jira ordering
The command MUST push only the dedicated archive branch, create or reuse an idempotent archive PR, and MUST NOT mark Jira finalizado until that PR is merged and the archive is verified on `origin/main` with the active change absent.

#### Scenario: Default archive remains pending
- **WHEN** archive is prepared without `-AutoMerge` or `-Finalize`
- **THEN** the command reports `archive_pr_pending`, leaves Jira open, and provides the archive PR as the next action

#### Scenario: Explicit finalization
- **WHEN** `-AutoMerge` or `-Finalize` is supplied and required checks pass
- **THEN** the archive PR is merged, `origin/main` is fetched and verified, and only then Jira transitions to finalizado

### Requirement: Remote-aware status
`opsxj:orchestrate:status` MUST distinguish a local archive from a remotely completed archive.

#### Scenario: Local-only archive
- **WHEN** the local filesystem contains an archive but `origin/main` does not
- **THEN** status reports `archive_local_only` as blocked and instructs the operator to merge and verify the archive PR

