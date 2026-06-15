# jira-scrum-277 Specification

## Purpose
TBD - created by archiving change scrum-277-opsxj-merger. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-277.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** `proposal.md` and `design.md` identify Jira issue SCRUM-277
- **AND** the change path is `openspec/changes/scrum-277-opsxj-merger/`

### Requirement: Archive preflight before mutation
`opsxj:orchestrate:archive` MUST run a complete preflight before modifying repository files, OpenSpec artifacts or Jira state.

#### Scenario: Preflight blocks before file mutation
- **WHEN** archive preflight fails
- **THEN** `sync.md` is not modified
- **AND** `openspec/changes/<change>` is not moved
- **AND** Jira is not transitioned to final state

#### Scenario: Preflight validates required state
- **WHEN** `opsxj:orchestrate:archive` starts
- **THEN** it validates working tree cleanliness, branch safety, Jira issue availability, coordinator PR state, CI status, PR Composition Strategy, OpenSpec artifacts, tasks, architecture review evidence and `sync.md` consistency before mutation

### Requirement: Squash merge aware archive
`opsxj:orchestrate:archive` MUST accept a GitHub-merged coordinator PR even when the change branch is not an ancestor of `main` because the PR was squash-merged.

#### Scenario: Squash merged PR is accepted
- **WHEN** the coordinator PR is reported by GitHub as `merged = true`
- **AND** `git merge-base --is-ancestor <changeBranch> <main>` fails
- **THEN** archive accepts the change as merged
- **AND** records merge source as `github_pr`
- **AND** records merge mode as `squash` or `unknown` if GitHub data is insufficient

#### Scenario: Unmerged PR is blocked
- **WHEN** the coordinator PR is not merged
- **AND** the branch is not an ancestor of `main`
- **THEN** archive fails before mutating files

### Requirement: Archive runs from main
`opsxj:orchestrate:archive` MUST not commit archive artifacts on the SCRUM branch.

#### Scenario: Current branch is not main
- **WHEN** archive starts from the SCRUM branch
- **AND** the working tree is clean
- **THEN** the command switches safely to `main` or stops with a clear actionable message

#### Scenario: Archive commit target
- **WHEN** archive creates a commit
- **THEN** the commit is created on `main`
- **AND** no archive commit is created on the SCRUM branch

### Requirement: Archive is transactional
Archive MUST avoid partially-applied closeout states.

#### Scenario: Later operation fails
- **WHEN** a post-preflight operation fails
- **THEN** the command reports the failed step and modified files
- **AND** does not transition Jira to final state unless OpenSpec archive completed successfully

### Requirement: Publish validates archive-ready PR strategy
`opsxj:orchestrate:publish` MUST reject or clearly warn about PR Composition Strategy values that will be rejected by archive.

#### Scenario: Strategy is not archivable
- **WHEN** publish validates PR Composition Strategy
- **AND** the strategy is not `docs_only`
- **AND** no PR plan row has `PR Type = final_integration` and `Validation Mode = full_reconstruct`
- **THEN** publish fails or produces a required-blocking policy message before PR publication

### Requirement: Architecture review evidence governance
OPSXJ MUST officially support evidence-only architecture review commits.

#### Scenario: Evidence-only commit is current
- **WHEN** `architecture-review.json.commitSha` points to the reviewed commit
- **AND** current HEAD modifies only `openspec/changes/<change>/architecture-review.json`
- **AND** current HEAD parent equals `architecture-review.json.commitSha`
- **THEN** architecture review evidence is considered current

#### Scenario: Evidence is stale
- **WHEN** current HEAD differs from `architecture-review.json.commitSha`
- **AND** HEAD is not an evidence-only commit whose parent is `architecture-review.json.commitSha`
- **THEN** architecture review evidence is considered stale

### Requirement: Tooling governance evidence file
The tooling guard MUST accept a versioned governance evidence file while preserving legacy PR/commit metadata compatibility.

#### Scenario: File-based tooling governance passes
- **WHEN** tooling files under `Tools/jira-open/` change
- **AND** `openspec/changes/<change>/tooling-governance.json` exists with valid schema, `mode = opsx:explore` and `authorized = true`
- **THEN** the tooling guard accepts the change without relying exclusively on PR body text

#### Scenario: Legacy metadata remains supported
- **WHEN** tooling files under `Tools/jira-open/` change
- **AND** PR or commit metadata contains the legacy required marker and key
- **THEN** the tooling guard remains compatible and passes

