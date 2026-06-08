# jira-scrum-262 Specification

## Purpose
TBD - created by archiving change scrum-262-implementacion-workspace-doctor. Update Purpose after archive.
## Requirements
### Requirement: Workspace bootstrap command
The system MUST provide `opsxj:workspace:bootstrap` as the official command for materializing required backend repositories from `repo-catalog.json`.

#### Scenario: Bootstrap command is exposed
- **WHEN** an operator reads `Tools/jira-open/package.json`
- **THEN** it exposes `opsxj:workspace:bootstrap`
- **AND** the command executes `Tools/jira-open/workspace-bootstrap.ps1`

#### Scenario: Bootstrap reads repository catalog
- **WHEN** `opsxj:workspace:bootstrap` runs
- **THEN** it reads `openspec/context/repo-catalog.json`
- **AND** it resolves required repositories from catalog entries
- **AND** it does not use a hardcoded repository list

#### Scenario: Bootstrap clones required missing repositories
- **GIVEN** a workspace root with only the coordinator repo
- **WHEN** bootstrap runs with `-Materialization required`
- **THEN** it plans or clones required backend repositories into the relative paths declared by the catalog
- **AND** it reports each repo as `cloned`, `existing`, `missing`, `skipped` or `failed`

#### Scenario: Bootstrap omits DocuArchiCore.Web by default
- **WHEN** bootstrap runs without optional repo parameters
- **THEN** it does not clone `DocuArchiCore.Web`
- **AND** it treats that repo as optional because `requiredForBackendBuild` is false
- **AND** it honors `materializeOnlyOnExplicitImpact`

#### Scenario: Bootstrap does not overwrite existing folders
- **GIVEN** the target path for a repo already exists and is not a Git repository
- **WHEN** bootstrap evaluates that repo
- **THEN** it fails or reports an error for that repo
- **AND** it does not delete, overwrite or move the folder

#### Scenario: Bootstrap protects dirty repositories
- **GIVEN** a required repo exists with local changes
- **WHEN** bootstrap runs
- **THEN** it reports the repo as dirty
- **AND** it does not pull, checkout, reset or overwrite that repo

### Requirement: Workspace doctor command
The system MUST provide `opsxj:workspace:doctor` as the official diagnostic command for the multi-repo backend workspace.

#### Scenario: Doctor command is exposed
- **WHEN** an operator reads `Tools/jira-open/package.json`
- **THEN** it exposes `opsxj:workspace:doctor`
- **AND** the command executes `Tools/jira-open/workspace-doctor.ps1`

#### Scenario: Doctor detects workspace mode
- **WHEN** doctor runs
- **THEN** it classifies the workspace as `FULL`, `PARTIAL` or `CATALOG_ONLY`
- **AND** it includes the workspace mode in human and JSON output

#### Scenario: Doctor validates required repositories
- **WHEN** doctor runs in a partial workspace
- **THEN** it lists missing required repositories
- **AND** it does not attempt a full build if required repositories are missing

#### Scenario: Doctor validates project references
- **WHEN** doctor inspects `.csproj` files for present repos
- **THEN** it compares real `ProjectReference` entries against `allowedProjectReferences`
- **AND** it reports references that are not allowed by the catalog

#### Scenario: Doctor keeps DocuArchiCore.Web optional
- **WHEN** `DocuArchiCore.Web` is absent
- **THEN** doctor does not fail only because it is absent
- **AND** it reports the repo as optional if relevant

#### Scenario: Doctor rejects backend dependency on Web
- **WHEN** a backend project references `DocuArchiCore.Web`
- **THEN** doctor reports a boundary violation
- **AND** the message identifies the source project and expected fix

#### Scenario: Doctor does not mutate repositories
- **WHEN** doctor runs
- **THEN** it does not clone repositories
- **AND** it does not pull, checkout, reset, delete, move or modify files

### Requirement: Guard advisory integration
The doctor MUST integrate with `workspace:guard` in advisory mode.

#### Scenario: Doctor runs guard advisory
- **WHEN** doctor runs and `opsxj:workspace:guard` is available
- **THEN** it invokes the guard in advisory mode
- **AND** guard warnings are included in the doctor report
- **AND** guard warnings do not block doctor completion

#### Scenario: Guard unavailable is reported
- **WHEN** doctor cannot invoke `workspace:guard`
- **THEN** it reports a warning or precondition error
- **AND** it does not duplicate guard rules internally as a replacement

### Requirement: Reports and JSON output
Bootstrap and doctor MUST generate structured reports in a controlled tooling directory.

#### Scenario: Bootstrap report is generated
- **WHEN** bootstrap runs
- **THEN** it writes `Tools/jira-open/.opsxj/reports/workspace-bootstrap-report.json`
- **AND** the report includes workspace mode, catalog version, repo statuses, warnings and errors

#### Scenario: Doctor report is generated
- **WHEN** doctor runs
- **THEN** it writes `Tools/jira-open/.opsxj/reports/workspace-doctor-report.json`
- **AND** the report includes workspace mode, catalog version, repo findings, guard summary, warnings and errors

#### Scenario: Output json is supported
- **WHEN** bootstrap or doctor runs with `-Output json`
- **THEN** stdout contains machine-readable JSON
- **AND** the JSON includes `status`, `workspaceMode`, `warnings` and `errors`

### Requirement: Runtime validation without secret disclosure
Bootstrap and doctor MUST validate runtime preconditions and configuration without printing sensitive values.

#### Scenario: Catalog is missing or invalid
- **WHEN** `repo-catalog.json` is missing or invalid
- **THEN** bootstrap and doctor fail with an actionable message
- **AND** they do not continue with hardcoded defaults

#### Scenario: Secret markers are detected without values
- **WHEN** doctor detects a sensitive key or secret marker
- **THEN** it reports file, key or marker type
- **AND** it does not print the secret value

#### Scenario: Tests do not clone GitHub real repositories
- **WHEN** automated tests for bootstrap or doctor run
- **THEN** they use temporary local repos, bare repos, mocks or fixtures
- **AND** they do not clone real GitHub repositories

### Requirement: Technical and user documentation
The system MUST include enough technical and user-facing documentation to operate and maintain the new workspace commands.

#### Scenario: Technical implementation document exists
- **WHEN** a maintainer opens `Docs/Architecture/MultiRepo/SCRUM-262-Workspace-Bootstrap-Doctor.md`
- **THEN** it explains the implementation architecture of `workspace-bootstrap.ps1` and `workspace-doctor.ps1`
- **AND** it lists created artifacts, routes, parameters, report files, exit behavior and residual risks

#### Scenario: User guide explains daily operation
- **WHEN** a developer, tester or IIS owner opens the workspace bootstrap/doctor user guide
- **THEN** it shows copyable commands for Windows local usage
- **AND** it explains `-DryRun`, `-WorkspaceRoot`, `-Materialization`, `-IncludeOptionalRepos`, `-Mode ci`, `-ValidateSwagger` and `-Output json`
- **AND** it explains how to interpret `PASS`, `WARN` and `FAIL`

#### Scenario: Troubleshooting runbook is non-destructive
- **WHEN** an operator follows the troubleshooting runbook
- **THEN** the documented recovery steps do not delete, reset, clean, move or overwrite repositories
- **AND** the runbook covers missing repos, remote mismatch, dirty repos, SDK issues, ProjectReference violations and guard advisory warnings

#### Scenario: README links to detailed docs
- **WHEN** an operator opens `Tools/jira-open/README.md`
- **THEN** it lists the new npm commands
- **AND** it links to the technical guide, user guide or runbook for detailed usage

