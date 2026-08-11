# jira-scrum-370 Specification

## Purpose
TBD - created by archiving change scrum-370-publis-renaudable. Update Purpose after archive.
## Requirements
### Requirement: Jira traceability and tooling scope

The change MUST preserve traceability to Jira SCRUM-370 and apply the constraints in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Review of scope

- **WHEN** a reviewer opens proposal, design or documentation
- **THEN** they identify SCRUM-370, the OPSXJ tooling scope and the explicit non-applicability of API, DTO, model, DI, repository and SQL layers.

### Requirement: Resumable remote reconciliation

`opsxj:orchestrate:publish -Resume` MUST read and validate `orchestration-state.json` before evaluating a local diff, and GitHub MUST be the remote source of truth for PR state, merge SHA, merge time and checks.

#### Scenario: Merged PR no longer has a feature branch

- **WHEN** GitHub reports a persisted PR as merged
- **THEN** the node remains `implementation_required`, records the merge SHA/time and transitions to `merged` even if the feature branch or diff is absent.

#### Scenario: Remote reconciliation is unavailable

- **WHEN** GitHub times out or returns a transient failure after bounded retries
- **THEN** the node transitions to `blocked` with a safe `OPSXJ_GITHUB_*` code and a next action, without exposing secrets or raw exception text.

### Requirement: Dependency-safe publication

The resumed flow MUST resolve nodes from `dependsOn` and MUST not create a dependent PR before all implementation dependencies are merged.

#### Scenario: Services waits for DTOs

- **WHEN** Services depends on DTOs and the DTO PR is not merged
- **THEN** Services is persisted as `waiting_dependencies` and no Services PR is opened.

#### Scenario: No historical implementation exists

- **WHEN** a node has no persisted PR, no merge metadata and no real diff from its base
- **THEN** it MAY transition to `traceability_only`.

### Requirement: CI revalidation by dependency SHA

The resumed flow MUST compare the merged dependency SHA fingerprint to `validation.dependencySha` and rerun CI only when that fingerprint changes.

#### Scenario: New dependency merge

- **WHEN** DTOs merge with a SHA not yet observed by Services
- **THEN** Services validation is rerun once, the SHA fingerprint is stored and Services becomes `ci_pending`.

#### Scenario: Idempotent retry

- **WHEN** `-Resume` runs again with the same dependency SHA fingerprint
- **THEN** no additional CI rerun, PR or merge metadata is created.

### Requirement: Explicit auto-merge gate

`-AutoMerge` MUST be opt-in and MUST merge only a node in `ready_to_merge` whose observed required checks have all concluded `success`.

#### Scenario: Pending, skipped or failed check

- **WHEN** a required check is pending, skipped or failed
- **THEN** `-AutoMerge` returns `OPSXJ_AUTOMERGE_CHECKS_NOT_PASSED`, does not merge and preserves the actionable CI state.

#### Scenario: All checks pass

- **WHEN** all observed required checks are successful and the user supplies `-AutoMerge`
- **THEN** the merge is performed, and SHA/time/state are persisted as `merged`.

### Requirement: Compatible projection and structured evidence

Every meaningful transition MUST atomically persist the state and then update the compatible `sync.md` projection. The output for resumed publish MUST include structured repository state and next action.

#### Scenario: Resume output

- **WHEN** an operator executes `orchestrate:publish -Resume -Output json`
- **THEN** the output includes flowRunId, per-repo action, PR state, SHA, safe error code, next action and duration without secrets.

#### Scenario: Legacy invocation

- **WHEN** an operator executes `orchestrate:publish` without `-Resume` or `-AutoMerge`
- **THEN** the historical diff-based behavior remains available.

### Requirement: Publish without a circular task override

`opsxj:orchestrate:publish` MUST allow the explicitly marked terminal publication and handoff tasks to remain pending while it executes. All other pending OpenSpec tasks MUST continue to block the flow; `-ForceIncompleteTasks` is not the normal publication path.

#### Scenario: Terminal publication tasks are pending

- **WHEN** implementation, validation and review tasks are complete but the generated tasks 8.1 and 8.2 remain pending with `opsxj:post-publish`
- **THEN** `orchestrate:publish` proceeds without `-ForceIncompleteTasks`, records the deferred terminal tasks, and the tasks remain visible until publication and handoff really occur.

