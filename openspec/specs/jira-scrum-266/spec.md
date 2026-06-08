# jira-scrum-266 Specification

## Purpose
TBD - created by archiving change scrum-266-reconstruir-workspace-completo. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The change artifacts MUST keep traceability between the OpenSpec change and Jira issue SCRUM-266.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal, design, tasks and sync identify Jira issue SCRUM-266 and the workspace reconstruction scope

### Requirement: Workspace reconstruction command
The tooling MUST provide an official reconstruction flow that can be executed from the coordinator repo after cloning `DocuArchiCore`.

#### Scenario: Official reconstruction flow is documented
- **WHEN** a developer starts from a fresh machine with only `DocuArchiCore` cloned
- **THEN** the change documents the command sequence for bootstrap, doctor and API validation
- **AND** if `opsxj:workspace:reconstruct` is implemented, it is documented as the wrapper command

#### Scenario: Wrapper reuses existing commands
- **WHEN** `opsxj:workspace:reconstruct` runs
- **THEN** it orchestrates existing workspace commands instead of duplicating bootstrap, doctor, hygiene, guard or api-run rules internally

### Requirement: Repository catalog is the source of truth
Workspace reconstruction MUST consume `openspec/context/repo-catalog.json` for repository identity, paths, remotes and materialization decisions.

#### Scenario: Required repos are resolved from catalog
- **WHEN** reconstruction determines which repos to materialize
- **THEN** it reads repo names, relative paths, remotes and required/optional flags from `repo-catalog.json`

#### Scenario: No hardcoded satellite repository paths
- **WHEN** the reconstruction implementation is reviewed
- **THEN** it does not hardcode sibling repo paths such as `..\DocuArchi.Api` as the authoritative source

### Requirement: Safe synchronization defaults
Workspace reconstruction MUST avoid destructive or surprising Git operations by default.

#### Scenario: Pull is not default
- **WHEN** reconstruction runs without explicit sync options
- **THEN** `SyncMode` defaults to `none`
- **AND** no `git pull` is executed

#### Scenario: Dirty repo is protected
- **WHEN** a materialized repo has local changes
- **THEN** reconstruction does not pull, checkout, overwrite or clean that repo
- **AND** the report includes a warning identifying the repo

#### Scenario: Origin mismatch fails in non-interactive mode
- **WHEN** a repo exists at the expected path but its `origin` does not match the catalog remote
- **AND** reconstruction runs with `-NonInteractive`
- **THEN** reconstruction fails with an actionable diagnostic

### Requirement: Optional web repo is not materialized by default
`DocuArchiCore.Web` MUST remain outside the default backend reconstruction flow.

#### Scenario: Backend reconstruction omits web repo
- **WHEN** reconstruction runs with default materialization
- **THEN** `DocuArchiCore.Web` is not cloned or required

#### Scenario: Optional repo can be explicit
- **WHEN** the user requests an optional repo through the supported parameter
- **THEN** reconstruction may materialize it only if the catalog allows it

### Requirement: Workspace modes are reported
Reconstruction MUST classify and report workspace mode.

#### Scenario: Full workspace
- **WHEN** all required backend repos are present
- **THEN** the report marks the workspace as `full`

#### Scenario: Partial workspace
- **WHEN** some required backend repos are missing before bootstrap or fail to materialize
- **THEN** the report marks the workspace as `partial`
- **AND** identifies missing or failed repos

#### Scenario: Catalog-only or dry-run mode
- **WHEN** reconstruction runs without materializing repos
- **THEN** it reports the materialization plan without claiming build, run or Swagger validation passed

### Requirement: Guard, doctor and API validation are integrated without false claims
Reconstruction MUST integrate existing validation commands when available and MUST not claim a validation passed if the command was skipped or unavailable.

#### Scenario: Guard advisory runs when available
- **WHEN** `opsxj:workspace:guard` exists
- **THEN** reconstruction runs it in advisory mode
- **AND** reports warnings without blocking only for advisory findings

#### Scenario: Doctor runs after bootstrap when available
- **WHEN** `opsxj:workspace:doctor` exists
- **THEN** reconstruction runs it after bootstrap and includes its status in the reconstruction report

#### Scenario: API validation is conditional
- **WHEN** `opsxj:api:run` exists and `-SkipApiValidation` is not set
- **THEN** reconstruction invokes `api:run -- -ValidateOnly -NoBrowser`

#### Scenario: Missing api-run does not create false positive
- **WHEN** `opsxj:api:run` does not exist or API validation is skipped
- **THEN** reconstruction does not report Swagger as validated
- **AND** the report records the skipped validation

### Requirement: Reconstruction report
The reconstruction flow MUST produce a machine-readable report under `Tools/jira-open/.opsxj/reports/`.

#### Scenario: Report is generated
- **WHEN** reconstruction completes or fails in a controlled way
- **THEN** `workspace-reconstruction-report.json` is generated
- **AND** it includes status, workspace mode, sync mode, repos cloned/existing/dirty/failed, warnings and errors

#### Scenario: JSON output is supported
- **WHEN** reconstruction runs with `-Output json`
- **THEN** stdout contains machine-readable JSON suitable for CI or tooling

### Requirement: Documentation for user workflow
The change MUST include technical and user-facing documentation for reconstructing the workspace from Git.

#### Scenario: New machine instructions exist
- **WHEN** a developer or tester uses a new machine
- **THEN** documentation explains the exact commands from `git clone DocuArchiCore` through workspace validation

#### Scenario: Command responsibilities are distinct
- **WHEN** documentation is reviewed
- **THEN** it clearly explains the difference between `workspace:bootstrap`, `workspace:doctor`, `workspace:hygiene`, `workspace:guard`, `api:run` and the optional `workspace:reconstruct` wrapper

