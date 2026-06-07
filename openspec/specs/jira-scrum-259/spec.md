# jira-scrum-259 Specification

## Purpose

Define the versioned multi-repo backend workspace catalog for DocuArchi, including required repository inventory, optional `DocuArchiCore.Web` handling, allowed project reference boundaries, passive validation and non-regression guarantees for SCRUM-259.

## Requirements

### Requirement: Traceability to Jira issue

The change MUST keep traceability between OpenSpec artifacts and Jira issue `SCRUM-259`.

#### Scenario: Change references Jira issue

- **WHEN** a reviewer opens the change artifacts
- **THEN** `proposal.md`, `design.md`, `tasks.md`, `sync.md` and `specs/jira-scrum-259/spec.md` identify Jira issue `SCRUM-259`
- **AND** the artifacts reference `Docs/Architecture/MultiRepo/Prompts/PROMPT-01-crear-catalogo-multi-repo-versionado.md`

### Requirement: Repo catalog exists

The system MUST provide a versioned multi-repo catalog at `openspec/context/repo-catalog.json`.

#### Scenario: Catalog file is present and parseable

- **WHEN** `openspec/context/repo-catalog.json` is read
- **THEN** the file exists
- **AND** it is valid JSON
- **AND** PowerShell can parse it with `Get-Content -Raw | ConvertFrom-Json`
- **AND** it contains `schemaVersion`
- **AND** it contains `catalogVersion`
- **AND** it contains `workspace`
- **AND** it contains `repos`
- **AND** it contains `allowedProjectReferences`

### Requirement: Workspace metadata is declared

The catalog MUST describe the backend workspace layout without machine-specific paths.

#### Scenario: Workspace layout is sibling repositories

- **WHEN** the catalog is validated
- **THEN** `workspace.layout` is `sibling-repositories`
- **AND** `workspace.coordinatorRepo` is `DocuArchiCore`
- **AND** `workspace.solution` is `DocuArchiCore.sln`
- **AND** `workspace.solutionRelativePath` is `DocuArchiCore.sln`
- **AND** `workspace.defaultBaseBranch` is declared

### Requirement: Required backend repos are declared

The catalog MUST declare the backend repositories required by the current workspace.

#### Scenario: Backend repo inventory is complete

- **WHEN** the catalog is validated
- **THEN** it declares `DocuArchiCore`
- **AND** it declares `DocuArchi.Api`
- **AND** it declares `DocuArchiCore.Abstractions`
- **AND** it declares `MiApp.DTOs`
- **AND** it declares `MiApp.Models`
- **AND** it declares `MiApp.Repository`
- **AND** it declares `MiApp.Services`

#### Scenario: Required repo fields are present

- **WHEN** any repo entry is validated
- **THEN** it contains `name`
- **AND** it contains `canonicalName`
- **AND** it contains `role`
- **AND** it contains `relativePath`
- **AND** it contains `remoteUrl`
- **AND** it contains `projectFile`
- **AND** it contains `requiredForBackendBuild`
- **AND** it contains `optional`
- **AND** it contains `materializeOnlyOnExplicitImpact`
- **AND** it contains `allowedBaseBranches`
- **AND** it contains `validationCommands`

### Requirement: Web repo is optional

The catalog MUST declare `DocuArchiCore.Web` as outside the backend build principal.

#### Scenario: Web repo is not required for backend build

- **WHEN** `DocuArchiCore.Web` is validated in the catalog
- **THEN** `requiredForBackendBuild` is `false`
- **AND** `optional` is `true`
- **AND** `materializeOnlyOnExplicitImpact` is `true`

#### Scenario: Backend catalog does not force Web materialization

- **WHEN** a backend-only ticket consumes the catalog in future tooling
- **THEN** `DocuArchiCore.Web` is not required
- **AND** absence of `DocuArchiCore.Web` does not invalidate the backend build catalog

### Requirement: Allowed project references are declared

The catalog MUST declare permitted project dependencies between backend repos.

#### Scenario: Allowed dependency matrix exists

- **WHEN** `allowedProjectReferences` is validated
- **THEN** it declares permitted dependencies for `DocuArchiCore`
- **AND** it declares permitted dependencies for `DocuArchi.Api`
- **AND** it declares permitted dependencies for `MiApp.Services`
- **AND** it declares permitted dependencies for `MiApp.Repository`
- **AND** it declares permitted dependencies for `MiApp.Models`

#### Scenario: Repository cannot depend on Services

- **WHEN** the allowed dependencies for `MiApp.Repository` are inspected
- **THEN** `MiApp.Services` is not present as an allowed dependency

#### Scenario: Backend cannot depend on Web

- **WHEN** backend dependencies are inspected
- **THEN** no backend repo declares `DocuArchiCore.Web` as an allowed dependency

### Requirement: Catalog contains no secrets or local absolute paths

The catalog MUST be safe to commit and portable across local Windows, Codespaces and CI.

#### Scenario: Secret-like values are rejected

- **WHEN** the catalog validator scans `repo-catalog.json`
- **THEN** it fails if it finds secret-like keys or values containing `password`
- **AND** it fails if it finds `token`
- **AND** it fails if it finds `secret`
- **AND** it fails if it finds `apiKey`
- **AND** it fails if it finds `bearer`
- **AND** it fails if it finds `connectionString`
- **AND** it fails if it finds `privateKey`
- **AND** it fails if it finds `clientSecret`

#### Scenario: Local absolute paths are rejected

- **WHEN** the catalog validator scans `repo-catalog.json`
- **THEN** it fails if it finds machine-local absolute paths such as `C:\`
- **AND** it fails if it finds machine-local absolute paths such as `D:\`

### Requirement: Passive validation command

The repository MUST provide a passive validation command for the catalog.

#### Scenario: PowerShell validator succeeds for valid catalog

- **WHEN** `Tools/jira-open/test-repo-catalog.ps1` is executed against a valid catalog
- **THEN** it exits successfully
- **AND** it reports that required repos are declared
- **AND** it reports that `DocuArchiCore.Web` is optional
- **AND** it reports that `MiApp.Repository -> MiApp.Services` is not allowed

#### Scenario: PowerShell validator fails for invalid catalog

- **WHEN** the catalog is missing, invalid or violates required rules
- **THEN** `Tools/jira-open/test-repo-catalog.ps1` exits with non-zero status
- **AND** it prints a human-readable failure message

### Requirement: Catalog is passive in SCRUM-259

SCRUM-259 MUST NOT change runtime behavior of existing orchestration, build or project references.

#### Scenario: opsxj runtime is unchanged

- **WHEN** SCRUM-259 is implemented
- **THEN** `Tools/jira-open/opsxj.ps1` does not change repository impact detection
- **AND** it does not change repository clone/materialization
- **AND** it does not change branch creation
- **AND** it does not change PR publish/archive behavior

#### Scenario: Backend build contract is unchanged

- **WHEN** SCRUM-259 is implemented
- **THEN** `DocuArchiCore.sln` is not modified
- **AND** project references are not modified
- **AND** no backend repo is moved or renamed
- **AND** `DocuArchiCore.Web` is not added to the backend build principal

