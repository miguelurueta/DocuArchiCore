## ADDED Requirements

### Requirement: Traceability to Jira issue

The change MUST keep traceability between OpenSpec artifacts and Jira issue `SCRUM-260`.

#### Scenario: Change references Jira issue

- **WHEN** a reviewer opens the change artifacts
- **THEN** `proposal.md`, `design.md`, `tasks.md`, `sync.md` and `specs/jira-scrum-260/spec.md` identify Jira issue `SCRUM-260`
- **AND** the artifacts reference `Docs/Architecture/MultiRepo/Prompts/PROMPT-02-implementar-opsxj-workspace-guard.md`

### Requirement: Workspace guard command exists

The system MUST expose a base workspace guard command through `Tools/jira-open/package.json`.

#### Scenario: Guard runs in advisory mode

- **WHEN** `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory` is executed
- **THEN** `Tools/jira-open/workspace-guard.ps1` runs
- **AND** violations are reported
- **AND** normal violations do not cause a non-zero exit code

#### Scenario: Guard runs in strict mode

- **WHEN** `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict` is executed
- **THEN** new unbaselined `error` violations cause a non-zero exit code

### Requirement: Catalog is mandatory source of truth

The guard MUST consume `openspec/context/repo-catalog.json` and MUST NOT redefine architectural repo matrices internally.

#### Scenario: Missing catalog fails

- **WHEN** `repo-catalog.json` is missing
- **THEN** the guard fails in both `advisory` and `strict`
- **AND** the failure explains that SCRUM-259 catalog is required

#### Scenario: Catalog contract is validated

- **WHEN** the guard loads the catalog
- **THEN** it validates `schemaVersion`
- **AND** it validates `workspace`
- **AND** it validates `repos`
- **AND** it validates required repo fields
- **AND** it validates `allowedProjectReferences`

#### Scenario: Critical catalog boundaries are enforced

- **WHEN** the catalog is validated
- **THEN** `MiApp.Repository` does not allow dependency to `MiApp.Services`
- **AND** `DocuArchiCore.Web` has `requiredForBackendBuild=false`
- **AND** `DocuArchiCore.Web` has `optional=true`
- **AND** `DocuArchiCore.Web` has `materializeOnlyOnExplicitImpact=true`

### Requirement: Baseline is formal

The guard MUST support `openspec/context/workspace-guard-baseline.json`.

#### Scenario: Baseline exists and is valid

- **WHEN** the guard runs
- **THEN** `workspace-guard-baseline.json` exists
- **AND** it has `schemaVersion`
- **AND** it has `entries`
- **AND** each entry has `rule`, `file`, `reason`, `owner`, `acceptedUntil` and `severity`

#### Scenario: Baseline severity is validated

- **WHEN** a baseline entry is loaded
- **THEN** `severity` is one of `error`, `warning` or `info`

#### Scenario: Expired baseline fails strict

- **WHEN** `-Mode strict` is used
- **AND** any baseline entry has `acceptedUntil` before the current date
- **THEN** the guard fails

### Requirement: Project references follow catalog

The guard MUST detect `ProjectReference` entries that are not permitted by `allowedProjectReferences`.

#### Scenario: Disallowed ProjectReference is detected

- **WHEN** a `.csproj` references a project outside its allowed dependencies
- **THEN** the guard emits `no-disallowed-project-reference`
- **AND** the violation includes file, line when available, problem and expected fix

### Requirement: Cross repo includes are detected

The guard MUST detect cross-repo file materialization patterns.

#### Scenario: Cross repo Compile Include is detected

- **WHEN** a `.csproj` contains `<Compile Include="..\\OtherRepo\\...">`
- **THEN** the guard emits `no-cross-repo-compile-include`

#### Scenario: Cross repo None Include is detected

- **WHEN** a `.csproj` contains `<None Include="..\\OtherRepo\\...">`
- **THEN** the guard emits `no-cross-repo-none-include`

#### Scenario: Cross repo Content Include is detected

- **WHEN** a `.csproj` contains `<Content Include="..\\OtherRepo\\...">`
- **THEN** the guard emits `no-cross-repo-content-include`

#### Scenario: Cross repo Link is detected

- **WHEN** a `.csproj` links a file from another repo into the current project
- **THEN** the guard emits `no-cross-repo-link`

### Requirement: Backend cannot depend on Web

The guard MUST block backend references to `DocuArchiCore.Web`.

#### Scenario: Backend reference to Web is detected

- **WHEN** an active backend `.csproj` references `DocuArchiCore.Web`
- **THEN** the guard emits `no-backend-reference-to-web`

### Requirement: Workspace integrity is validated

The guard MUST validate required repos and solution project paths.

#### Scenario: Missing required repo is detected

- **WHEN** a repo with `requiredForBackendBuild=true` is absent from disk
- **THEN** the guard emits `no-missing-required-repo`

#### Scenario: Missing solution project is detected

- **WHEN** `DocuArchiCore.sln` references a project path that does not exist
- **THEN** the guard emits `no-missing-sln-project`

### Requirement: Satellite tooling copies are detected

The guard MUST detect unexpected copies of `Tools/jira-open` outside the coordinator repo.

#### Scenario: Satellite tooling copy is detected

- **WHEN** a satellite repo contains `Tools/jira-open`
- **THEN** the guard emits `no-satellite-tools-jira-open-copy`

### Requirement: Basic secret markers are reported

The guard MUST report obvious secret markers in 2A without replacing enterprise secret scanning.

#### Scenario: Obvious secret marker is detected

- **WHEN** scanned files contain markers such as `password`, `connectionString`, `ClientSecret`, `AccessToken`, `ApiKey`, `Bearer` or `PrivateKey`
- **THEN** the guard emits `no-obvious-secret-marker`
- **AND** the documentation states enterprise scanning belongs to Prompt 2C

### Requirement: JSON output is valid and clean

The guard MUST support machine-readable JSON output.

#### Scenario: JSON output contains no human logs

- **WHEN** `-Output json` is used
- **THEN** stdout is valid JSON
- **AND** it contains `status`, `mode`, `summary` and `violations`
- **AND** it does not include human-formatted log lines outside the JSON document

### Requirement: ChangedOnly is local in 2A

The guard MUST support a basic local `ChangedOnly` mode.

#### Scenario: ChangedOnly uses local HEAD vs working tree

- **WHEN** `-ChangedOnly` is used in SCRUM-260
- **THEN** the guard evaluates files changed against local `HEAD`
- **AND** it includes untracked files
- **AND** it does not use merge-base, PR base or CI metadata

### Requirement: Orchestration runtime remains unchanged

SCRUM-260 MUST NOT alter existing orchestration behavior.

#### Scenario: Orchestrate commands are not changed

- **WHEN** SCRUM-260 is implemented
- **THEN** `orchestrate:new` behavior is unchanged
- **AND** `orchestrate:publish` behavior is unchanged
- **AND** `orchestrate:archive` behavior is unchanged
- **AND** CI/Codespaces enforcement is not activated

