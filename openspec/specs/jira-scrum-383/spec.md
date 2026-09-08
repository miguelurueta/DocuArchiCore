# jira-scrum-383 Specification

## Purpose
TBD - created by archiving change scrum-383-resolucion-inmutable. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Immutable dependency resolution before publication
`opsxj:orchestrate:new` MUST generate OpenSpec artifacts locally, resolve every
declared dependency, and persist a valid resolution before it creates a
coordinator commit, push, pull request, Jira transition, or satellite mutation.

#### Scenario: Valid declared dependency graph

- **WHEN** a ticket has a valid PR composition graph and every dependency has
  an authorized remote and accessible 40-character SHA
- **THEN** the change writes a dependency resolution and sync projection before
  the single coordinator publication flow begins

#### Scenario: Invalid declared dependency graph

- **WHEN** a dependency has more than one declared PR candidate, an invalid
  remote, a missing SHA, inaccessible SHA, insufficient read permission, or a
  contradictory topology
- **THEN** the command fails with an `OPSXJ_DEPENDENCY_*` or topology code and
  a corrective next action without creating a commit, push, PR, Jira transition,
  state file, or satellite mutation

### Requirement: RQ-02 Versioned safe dependency state
New orchestration state MUST use schema version `1.1` and contain a
`dependencyResolution` with schema version `1.0`, source, timestamp, and
non-secret entries. Readers MUST accept schema `1.0` state by migrating its
shape in memory without rewriting a pre-existing state on retry.

#### Scenario: Resolution entry is persisted

- **WHEN** a dependency is resolved from the ticket and catalog
- **THEN** its canonical repo, purpose, selection, authorized remote, SHA, PR
  number/URL/head SHA/state, and reason code are persisted without tokens,
  passwords, signed URLs, local paths, or raw remote payloads

#### Scenario: Existing state is retried

- **WHEN** `orchestrate:new` is rerun for a valid existing state
- **THEN** the state, resolution, and sync projection remain byte-for-byte
  unchanged and no additional coordinator PR is created

### Requirement: RQ-03 Explicit resolution inputs
The ticket MAY declare a `Dependency Resolution` table with `Repo`,
`Selection`, `PR`, and optional `SHA` columns. `declared_pr` MUST use exactly
one declared pull request; absent declarations resolve the authorized merged
base branch and MUST NOT infer a PR from a branch name or PR text.

#### Scenario: Open PR is used only for development

- **WHEN** a declared PR is open and its head SHA is accessible
- **THEN** it is recorded as a `development_dependency` and is not treated as
  a final integration manifest selection

### Requirement: RQ-04 No satellite materialization during orchestration
`opsxj:orchestrate:new` MUST NOT invoke fetch, pull, checkout, detach, clone,
or worktree creation in satellite repositories. It MUST report the dedicated
`opsxj:workspace:reconstruct` next action instead.

#### Scenario: Busy satellite checkout

- **WHEN** a selected satellite has a dirty working tree or branch in use
- **THEN** `orchestrate:new` leaves it unchanged and does not create managed
  worktree metadata

### Requirement: RQ-05 Traceable dependency visibility
`sync.md` MUST project the non-secret dependency resolution in a deterministic
section, and status readers MUST retain compatibility with both state schemas.

#### Scenario: Operator reviews the plan

- **WHEN** an operator opens `sync.md` or orchestration state
- **THEN** the dependency source, selection, SHA, PR state, and reason are
  visible without exposing credentials or machine-local paths

