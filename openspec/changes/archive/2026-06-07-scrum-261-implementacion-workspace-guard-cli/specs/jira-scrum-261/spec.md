## ADDED Requirements

### Requirement: Traceability to Jira issue

The change MUST keep traceability between OpenSpec artifacts and Jira issue `SCRUM-261`.

#### Scenario: Change references Jira issue

- **WHEN** a reviewer opens the change artifacts
- **THEN** `proposal.md`, `design.md`, `tasks.md`, `sync.md` and `specs/jira-scrum-261/spec.md` identify Jira issue `SCRUM-261`
- **AND** the artifacts identify the phase as `PROMPT 3A - CLI gates`

### Requirement: Prompt 1 and Prompt 2A preconditions are required

The CLI gate integration MUST depend on the catalog and guard already implemented by SCRUM-259 and SCRUM-260.

#### Scenario: Required guard artifacts exist

- **WHEN** SCRUM-261 is implemented
- **THEN** `openspec/context/repo-catalog.json` exists
- **AND** `openspec/context/workspace-guard-baseline.json` exists
- **AND** `Tools/jira-open/workspace-guard.ps1` exists
- **AND** `Tools/jira-open/package.json` exposes `opsxj:workspace:guard`

#### Scenario: Missing precondition blocks strict flows

- **WHEN** `orchestrate:publish` or `orchestrate:archive` runs
- **AND** a required guard artifact is missing
- **THEN** the CLI fails before publishing or archiving
- **AND** the error explains which precondition is missing

### Requirement: CLI must not duplicate workspace guard rules

`opsxj` MUST invoke `opsxj:workspace:guard` instead of implementing parallel architecture rules.

#### Scenario: CLI delegates rules to guard

- **WHEN** `orchestrate:publish` validates architecture debt
- **THEN** it calls the workspace guard
- **AND** it does not duplicate `ProjectReference` allowlists
- **AND** it does not duplicate cross-repo `Compile Include` rules
- **AND** it does not duplicate repo dependency matrices outside `repo-catalog.json`

### Requirement: orchestrate:new runs advisory guard

`orchestrate:new` MUST run workspace guard in advisory mode without blocking normal exploration.

#### Scenario: Advisory guard runs during new

- **WHEN** `npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-261 -NonInteractive` runs
- **THEN** the CLI invokes `opsxj:workspace:guard -- -Mode advisory`
- **AND** the result is logged
- **AND** advisory findings do not prevent OpenSpec creation

#### Scenario: Runtime guard issue during new is non-blocking

- **WHEN** the advisory guard cannot run during `orchestrate:new`
- **THEN** the CLI records a warning
- **AND** the CLI continues unless the failure prevents basic change creation

### Requirement: orchestrate:publish blocks on strict guard failure

`orchestrate:publish` MUST run workspace guard in strict ChangedOnly mode before publishing.

#### Scenario: Publish runs strict ChangedOnly guard

- **WHEN** `orchestrate:publish` starts for a change
- **THEN** it invokes `opsxj:workspace:guard -- -Mode strict -ChangedOnly`
- **AND** it does so before final push, PR publication or sync finalization

#### Scenario: Publish stops when guard fails

- **WHEN** the strict guard returns a non-zero exit code
- **THEN** `orchestrate:publish` fails
- **AND** it does not publish PRs
- **AND** it does not push publish artifacts
- **AND** it displays the guard output including rule, file, problem and expected fix when available

#### Scenario: Publish continues on warnings

- **WHEN** the strict guard returns exit code `0`
- **AND** the guard status is `WARN`
- **THEN** `orchestrate:publish` continues
- **AND** the warnings are logged

### Requirement: orchestrate:archive blocks on strict guard failure

`orchestrate:archive` MUST run workspace guard in strict mode before archiving.

#### Scenario: Archive runs strict guard

- **WHEN** `orchestrate:archive` starts for a change
- **THEN** it invokes `opsxj:workspace:guard -- -Mode strict`
- **AND** it does so before moving OpenSpec artifacts to archive
- **AND** it does so before closing Jira

#### Scenario: Archive stops when guard fails

- **WHEN** the strict guard returns a non-zero exit code
- **THEN** `orchestrate:archive` fails
- **AND** it does not move OpenSpec artifacts
- **AND** it does not close Jira
- **AND** it logs the guard failure

#### Scenario: Squash merge is not newly broken

- **WHEN** a PR was squash-merged
- **THEN** SCRUM-261 does not add a new ancestry validation that rejects the archive only because the branch SHA is not an ancestor of `main`
- **AND** the workspace guard does not replace merge validation

### Requirement: Workspace modes are detected

The CLI gate integration MUST classify the workspace as `FULL`, `PARTIAL` or `CATALOG_ONLY`.

#### Scenario: Full workspace detected

- **WHEN** all required repos from `repo-catalog.json` are present
- **THEN** workspace mode is `FULL`
- **AND** the guard can validate project references, solution paths and required repos

#### Scenario: Partial workspace detected

- **WHEN** at least one required repo is absent
- **AND** some required repos are present
- **THEN** workspace mode is `PARTIAL`
- **AND** `orchestrate:new` continues with warning
- **AND** strict publish/archive relies on the guard exit code

#### Scenario: Catalog-only workspace detected

- **WHEN** only catalog, baseline and documentation/OpenSpec are available
- **THEN** workspace mode is `CATALOG_ONLY`
- **AND** publish/archive are conservative for code or tooling changes

### Requirement: Baseline remains owned by workspace guard

The CLI MUST respect baseline behavior implemented by `workspace-guard.ps1`.

#### Scenario: Baseline is delegated

- **WHEN** the CLI gate runs strict mode
- **THEN** baseline validation is performed by `workspace-guard.ps1`
- **AND** the CLI uses exit code and parsed output
- **AND** the CLI does not implement a second baseline engine

### Requirement: GuardExecutionContext is logged

The CLI MUST record a lightweight execution context for each guard run.

#### Scenario: Guard context is recorded

- **WHEN** any orchestrated flow invokes the guard
- **THEN** the CLI records `guardRunId`, `guardMode`, `changedOnly`, `workspaceMode`, `guardDurationMs` and `exitCode`
- **AND** it records warnings/errors/baseline counts when JSON output provides them

### Requirement: JSON output is supported with fallback

The CLI MUST support parsing guard JSON output when available and MUST fall back to exit code plus human output when JSON cannot be parsed.

#### Scenario: JSON output parse succeeds

- **WHEN** the guard is invoked with JSON output
- **AND** stdout parses as JSON
- **THEN** the CLI uses summary fields for logs

#### Scenario: JSON output parse fails

- **WHEN** guard JSON output cannot be parsed
- **THEN** the CLI falls back to exit code and human output
- **AND** publish/archive still block on non-zero exit code

### Requirement: CI and Codespaces enforcement remain out of scope

SCRUM-261 MUST NOT activate mandatory CI or Codespaces enforcement.

#### Scenario: CI remains unchanged

- **WHEN** SCRUM-261 is implemented
- **THEN** no GitHub Actions workflow is added or modified for workspace guard enforcement

#### Scenario: Codespaces remains unchanged

- **WHEN** SCRUM-261 is implemented
- **THEN** no Codespaces configuration is changed for workspace guard enforcement

### Requirement: Product code remains unchanged

SCRUM-261 MUST stay scoped to tooling, OpenSpec and documentation.

#### Scenario: No .NET product code changes

- **WHEN** SCRUM-261 is reviewed
- **THEN** no production `.csproj` or `.sln` is modified
- **AND** no controller, service, repository, DTO or model implementation is added
