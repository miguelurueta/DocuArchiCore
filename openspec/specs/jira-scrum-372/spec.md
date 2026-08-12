# jira-scrum-372 Specification

## Purpose
TBD - created by archiving change scrum-372-ci-multi-repo. Update Purpose after archive.
## Requirements
### Requirement: Traceability and tooling-only scope

The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-372, while limiting the change to OPSXJ, CI and technical documentation.

#### Scenario: Reviewer examines the change

- **WHEN** a reviewer opens the proposal, design, tasks or technical documentation
- **THEN** they identify SCRUM-372, the seven-repository backend topology and the explicit absence of business API, data or satellite-repository changes

### Requirement: Immutable functional build manifest

The system MUST generate and validate a versioned manifest from `openspec/context/repo-catalog.json` for every functional multi-repository snapshot.

#### Scenario: Generate a valid backend snapshot

- **WHEN** a functional snapshot is prepared
- **THEN** its manifest contains schema version, solution, the coordinator and exactly every catalog repository with `requiredForBackendBuild=true`
- **AND** every repository name is canonical, unique, has its authorized remote URL and a 40-character Git SHA
- **AND** optional repositories such as `DocuArchiCore.Web` are absent

#### Scenario: Materialize a snapshot in CI

- **WHEN** CI receives a valid manifest for a full reconstruction
- **THEN** it verifies each SHA exists in the declared remote, materializes the sibling topology and checks out each repository detached at its declared SHA before `dotnet restore` and `dotnet build DocuArchiCore.sln`
- **AND** it fails before build if the manifest is invalid, incomplete or refers to a repository outside the catalog

#### Scenario: Manifest follows a functional commit

- **WHEN** the manifest itself is committed as evidence after a functional change
- **THEN** its coordinator SHA identifies the preceding functional snapshot, avoiding an impossible self-referential Git commit hash
- **AND** a later functional change requires another manifest and another complete validation

### Requirement: Incoming-commit CI classification

The system MUST classify the exact commit range that caused a PR or `main` event and MUST retain a visible required workflow result.

#### Scenario: Documentation-only incoming commit

- **WHEN** the reliable incoming range contains only documentation, OpenSpec, archive or allowed evidence files
- **THEN** the detector returns `docs_only` and the heavy multi-repository job is reported as `skipped`, not absent or pending

#### Scenario: Build-relevant incoming commit

- **WHEN** the range contains source, project/solution, NuGet, lock, `Directory.Build.*`, manifest, workspace reconstruction or build-workflow changes
- **THEN** the detector returns `full_reconstruct`

#### Scenario: Tooling-only incoming commit

- **WHEN** the range only changes `Tools/jira-open/**` without a manifest/reconstruction/build-workflow change
- **THEN** OPSXJ tooling tests run and the multirepository workflow selects only its lightweight mode

#### Scenario: Range is unavailable

- **WHEN** the event payload does not provide a reliable incoming commit range
- **THEN** the detector selects `full_reconstruct` as the safe default

### Requirement: Read-only publish resume and idempotent archive

The system MUST reconcile remote state without changing a functional branch in `publish -Resume`, and MUST resume an already prepared archive from its archived artifacts.

#### Scenario: Resume publish

- **WHEN** an operator executes `orchestrate:publish -Resume`
- **THEN** OPSXJ reads the immutable plan and obtains PR, checks and merge SHA from GitHub
- **AND** it does not add, commit, push, create a PR, rerun CI, merge or write versioned state/sync files

#### Scenario: Resume an archive

- **WHEN** the active change has already been archived or archive state is prepared
- **THEN** OPSXJ validates the archived path and reuses its existing worktree, branch and PR without requiring active proposal, tasks or specifications
- **AND** Jira is updated only after checks pass and remote archive presence is verified

### Requirement: Validation conclusion policy

The system MUST accept a `skipped` check only when the persisted validation mode explicitly declares the heavy validation non-applicable.

#### Scenario: Required check is missing, pending or failed

- **WHEN** archive or auto-merge evaluates required checks
- **THEN** the operation remains blocked

#### Scenario: Docs-only heavy validation is skipped

- **WHEN** the persisted validation mode is `docs_only` and the corresponding heavy build check is `skipped`
- **THEN** the check is accepted as non-applicable while all other required checks still pass
