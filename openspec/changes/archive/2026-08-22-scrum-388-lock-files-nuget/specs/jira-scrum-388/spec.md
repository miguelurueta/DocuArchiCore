## ADDED Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-388.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-388

### Requirement: Locked dependency graph for applicable projects
The backend integration unit MUST version `packages.lock.json` only for projects with direct package dependencies: `DocuArchiCore`, `TramiteDiasVencimiento.Tests`, `DocuArchi.Api`, `MiApp.Services`, and `MiApp.Repository`. The lock files MUST resolve the current `net10.0` package graph without changing business dependencies.

Projects with no direct `PackageReference` (`DocuArchiCore.Abstractions`, `MiApp.DTOs`, and `MiApp.Models`) MUST NOT receive empty lock files.

#### Scenario: Locked restore succeeds for the committed graph
- **WHEN** the required repositories are materialized at the revisions declared by the manifest and `dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config` is run with SDK `10.0.302`
- **THEN** every applicable project restores from its versioned lock file without changing a lock file.

#### Scenario: Stale lock fails visibly
- **WHEN** a package dependency or its resolved version differs from the committed lock file
- **THEN** restore in locked mode fails with a non-zero exit code and does not silently rewrite the lock file.

### Requirement: Authorized NuGet sources
The coordinator repository MUST version `NuGet.config` that clears implicit sources and authorizes only the documented public source and package-source mapping needed by the current dependency graph. It MUST contain no credential, secret, private-feed change, or ignore-failed-source option.

#### Scenario: Unauthorized source is rejected
- **WHEN** a package can only be resolved from a source outside the versioned configuration or source mapping
- **THEN** restore fails before the integration is reported successful.

### Requirement: Canonical locked restore in local and CI validation
The integration validation profile, local preflight, and reusable multi-repo workflow MUST invoke the same locked restore command and configuration file. The CI cache MAY be used only as an accelerator and MUST NOT replace lock-file verification.

#### Scenario: Local and remote validation use the same restore policy
- **WHEN** the backend validation profile is selected for the same manifest and SDK locally and in CI
- **THEN** both executions use `--locked-mode` and the versioned `NuGet.config` before build or test.

### Requirement: Lock identity is auditable
The local validation report and remote attestation input MUST record the policy or SHA-256 identities of the applicable lock files without exposing credentials or local paths.

#### Scenario: Intentional dependency update is reviewable
- **WHEN** a dependency update is intentionally prepared
- **THEN** the documented update command regenerates the affected lock files, the lock-file diff is reviewable, and locked validation passes only after the updated files are committed.

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly confirm that this is a build/CI change with no controller, DTO, model, persistence, DI, or HTTP contract change; they include the source-policy, lock-file, documentation, and test requirements
