# jira-scrum-265 Specification

## Purpose
TBD - created by archiving change scrum-265-auditar-gobernar-wortrre-historico. Update Purpose after archive.
## Requirements
### Requirement: Workspace hygiene command

The tooling MUST provide `opsxj:workspace:hygiene` as the official non-destructive workspace hygiene audit command.

#### Scenario: Command runs from coordinator repo
- **WHEN** a developer runs `npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene`
- **THEN** the command loads `openspec/context/repo-catalog.json`
- **AND** loads `openspec/context/workspace-layout-policy.json`
- **AND** audits the workspace without deleting, moving, renaming, resetting or pruning anything

### Requirement: Repo catalog remains source of truth

Workspace hygiene MUST use `repo-catalog.json` as the only source of truth for official repos.

#### Scenario: Official repo is detected
- **WHEN** a repo exists at the relative path declared in `repo-catalog.json`
- **THEN** hygiene classifies it as an official repo
- **AND** does not require the repo to be duplicated in `workspace-layout-policy.json`

### Requirement: Layout policy is auxiliary only

The system MUST use `workspace-layout-policy.json` only for auxiliary paths, managed worktree roots and ambiguous name patterns.

#### Scenario: Policy duplicates official repo list
- **WHEN** `workspace-layout-policy.json` contains official repo definitions, remote URLs or absolute local paths
- **THEN** hygiene fails policy validation with an actionable error

### Requirement: Non-destructive execution

Workspace hygiene MUST NOT perform destructive or mutating filesystem/Git actions.

#### Scenario: Historical clone is found
- **WHEN** hygiene detects a clone such as `DocuArchi.Api.scrum126-clean`
- **THEN** it reports a warning with suggested manual action
- **AND** it does not delete, move, rename, reset, checkout, switch, clean or prune the clone

### Requirement: Ambiguous clone detection

Workspace hygiene MUST detect clones whose names or origins make the active workspace ambiguous.

#### Scenario: Clone matches historical pattern
- **WHEN** a folder name matches `*.scrum*`, `*.clean*` or `*.local*`
- **AND** the folder is a Git repo or appears to be a repo clone
- **THEN** hygiene reports `ambiguous-clone`
- **AND** includes path, origin when available and suggested action

### Requirement: Duplicate origin detection

Workspace hygiene MUST detect multiple Git folders pointing to the same normalized origin.

#### Scenario: Two folders share origin
- **WHEN** two Git folders have the same normalized origin
- **AND** one of them is not the official path declared in `repo-catalog.json`
- **THEN** hygiene reports `duplicate-origin`
- **AND** identifies the official path and ambiguous path

### Requirement: Unknown repository detection

Workspace hygiene MUST detect Git repositories not declared in `repo-catalog.json` and not allowed by policy.

#### Scenario: Unknown Git repository exists
- **WHEN** a Git folder exists inside the workspace
- **AND** its origin does not match any catalog repo
- **AND** its path is not allowed by `workspace-layout-policy.json`
- **THEN** hygiene reports `unknown-repository` or `invalid-location`

### Requirement: Worktree classification

Workspace hygiene MUST classify worktrees without pruning or modifying them.

#### Scenario: Managed worktree exists
- **WHEN** a worktree path is under a root declared in `managedWorktreeRoots`
- **THEN** hygiene classifies it as managed
- **AND** emits `info` or includes it in managed worktree report data

#### Scenario: Unmanaged or orphan worktree exists
- **WHEN** a worktree is outside managed roots or points to a missing path
- **THEN** hygiene reports `unmanaged-worktree` or `orphan-worktree`
- **AND** does not run `git worktree prune`

### Requirement: Stable JSON output

Workspace hygiene MUST support machine-readable JSON output.

#### Scenario: JSON output requested
- **WHEN** a developer runs `opsxj:workspace:hygiene -- -Output json`
- **THEN** the output includes `status`, `workspaceMode`, `catalogVersion`, `policyVersion`, `reposDetected`, `reposCatalogued`, `ambiguousClones`, `duplicateOrigins`, `orphanWorktrees`, `warnings`, `errors` and `durationMs`

### Requirement: Hygiene report

Workspace hygiene MUST generate an auditable report under the tooling reports directory.

#### Scenario: Hygiene completes
- **WHEN** hygiene completes with pass, warn or fail
- **THEN** it writes `Tools/jira-open/.opsxj/reports/workspace-hygiene-report.json`
- **AND** does not write reports in the repository root

### Requirement: Offline by default

Workspace hygiene MUST NOT require network access by default.

#### Scenario: Default audit
- **WHEN** hygiene runs without `-CheckOnlineRemotes`
- **THEN** it inspects local Git metadata only
- **AND** does not call GitHub, fetch, pull or validate remote connectivity

### Requirement: Online remote check is explicit

Workspace hygiene MUST check remote accessibility only when explicitly requested.

#### Scenario: Online check requested
- **WHEN** hygiene runs with `-CheckOnlineRemotes`
- **THEN** remote access failures are reported as warnings unless a future strict mode explicitly changes the behavior
- **AND** remotes are not modified

### Requirement: Doctor conditional integration

Workspace doctor MUST optionally surface hygiene findings without duplicating hygiene rules.

#### Scenario: Doctor checks ambiguous clones
- **WHEN** a developer runs `opsxj:workspace:doctor -- -CheckAmbiguousClones`
- **THEN** doctor invokes or reuses hygiene logic
- **AND** includes a hygiene summary in the doctor report
- **AND** does not fail for hygiene warnings

### Requirement: Technical documentation

The change MUST include technical documentation for workspace hygiene.

#### Scenario: Reviewer inspects documentation
- **WHEN** a reviewer opens `Docs/Architecture/MultiRepo/SCRUM-265-Workspace-Hygiene.md`
- **THEN** it explains valid clones, valid worktrees, layout policy, commands, report format, troubleshooting and manual cleanup rules

