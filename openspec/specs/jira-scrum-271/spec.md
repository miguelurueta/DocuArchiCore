## Purpose

Define the GitHub Actions multi-repo backend CI gate for DocuArchiCore and its sibling backend repositories, including reconstruction, integrated build validation, required diagnostics, and branch protection governance.

## Requirements

### Requirement: Traceability to Jira issue
The change artifacts MUST keep traceability between this OpenSpec change and Jira issue SCRUM-271.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-271 and the source prompt path

### Requirement: Integrated multi-repo build gate
GitHub Actions MUST provide a CI gate that validates the integrated backend workspace rather than only the individual repository.

#### Scenario: DocuArchiCore workflow validates integrated build
- **WHEN** the DocuArchiCore workflow runs on pull request, push to main, or workflow_dispatch
- **THEN** it reconstructs the multi-repo workspace
- **AND** restores `DocuArchiCore.sln`
- **AND** builds `DocuArchiCore.sln` in Release configuration
- **AND** treats `MSB9008` missing project references as errors

#### Scenario: Missing sibling project fails the gate
- **WHEN** a required sibling project such as `DocuArchiCore.Abstractions.csproj` is missing
- **THEN** the workflow fails during reconstruct, restore, or build
- **AND** diagnostic artifacts are published when available

### Requirement: Reusable workflow
DocuArchiCore MUST expose a reusable GitHub Actions workflow for backend multi-repo validation.

#### Scenario: Reusable workflow is callable
- **WHEN** another backend repo calls the reusable workflow
- **THEN** the workflow accepts `changed_repo` and `changed_ref`
- **AND** accepts `dotnet_version` and `node_version`
- **AND** requires the `MULTIREPO_READ_TOKEN` secret

#### Scenario: Workflow runtime is standardized
- **WHEN** the reusable workflow runs
- **THEN** it uses `windows-latest`
- **AND** configures .NET `10.0.x` by default
- **AND** configures Node `22` by default

### Requirement: Changed repository checkout policy
The workflow MUST use the pull request ref only for the repository that triggered the validation and use `main` for sibling repositories.

#### Scenario: Pull request from satellite repo
- **WHEN** a PR in `MiApp.Services` triggers the satellite caller
- **THEN** `MiApp.Services` is checked out at the PR SHA or branch
- **AND** `DocuArchiCore`, `DocuArchi.Api`, `MiApp.Models`, `MiApp.DTOs`, `MiApp.Repository`, and `DocuArchiCore.Abstractions` are checked out from `main`

#### Scenario: Pull request from DocuArchiCore
- **WHEN** a PR in `DocuArchiCore` triggers the local caller
- **THEN** `DocuArchiCore` is checked out at the PR SHA or branch
- **AND** sibling repositories are checked out from `main`

### Requirement: Private repository access
The workflow MUST access private sibling repositories using a GitHub secret and MUST NOT expose credentials.

#### Scenario: Token is configured
- **WHEN** the workflow needs to clone private sibling repositories
- **THEN** it uses `MULTIREPO_READ_TOKEN`
- **AND** the token is referenced only through GitHub secrets
- **AND** the token is not printed in logs

#### Scenario: Token missing or invalid
- **WHEN** `MULTIREPO_READ_TOKEN` is missing or lacks repository read access
- **THEN** the workflow fails before a false successful build can be reported

### Requirement: OPSXJ reconstruction
The workflow MUST use existing OPSXJ workspace reconstruction tooling.

#### Scenario: Workspace reconstruct runs in CI
- **WHEN** the workflow materializes the workspace
- **THEN** it runs `opsxj:workspace:reconstruct`
- **AND** passes `-WorkspaceRoot` using `github.workspace`
- **AND** uses `-SyncMode fetch`
- **AND** uses `-SkipApiValidation`
- **AND** uses `-NonInteractive`

### Requirement: Diagnostic artifacts
The workflow MUST publish CI diagnostics useful for failed reconstruct, restore, build, or test runs.

#### Scenario: Reports exist
- **WHEN** OPSXJ reports or test result files are produced
- **THEN** the workflow uploads them as artifacts
- **AND** artifact upload runs with `if: always()`

### Requirement: Satellite caller template
The change MUST provide a reusable caller template for satellite backend repositories.

#### Scenario: Template is copied to satellite repository
- **WHEN** the template is copied to `MiApp.Services`
- **THEN** it runs as a self-contained satellite workflow when private cross-repo reusable workflows are unavailable
- **AND** sets `changed_repo` internally to `MiApp.Services`
- **AND** uses the PR head SHA or push SHA as `changed_ref`
- **AND** preserves the same reconstruct, restore, build, artifact, and `MSB9008` failure contract as the central workflow

### Requirement: GitHub configuration guide
The change MUST document required GitHub repository configuration.

#### Scenario: Reviewer configures branch protection
- **WHEN** a maintainer follows the guide
- **THEN** `main` is configured to require pull requests
- **AND** require successful status checks before merge
- **AND** require the multi-repo backend build check
- **AND** prevent bypassing by default unless explicitly approved

#### Scenario: GitHub plan blocks branch protection
- **WHEN** GitHub returns `403` because branch protection is unavailable for the current private repository plan
- **THEN** the limitation is recorded as residual configuration evidence
- **AND** the guide remains the official procedure to apply once the plan or visibility supports it

#### Scenario: Reviewer configures secret
- **WHEN** a maintainer follows the guide
- **THEN** `MULTIREPO_READ_TOKEN` is configured with minimum read permissions for all required backend repos

### Requirement: Real GitHub validation
The implementation MUST be validated with real GitHub workflow executions before closure.

#### Scenario: Manual workflow dispatch
- **WHEN** `workflow_dispatch` is executed in `DocuArchiCore`
- **THEN** the run reconstructs the workspace and builds the solution
- **AND** the run URL is recorded in the final evidence

#### Scenario: Pull request validation
- **WHEN** a PR or draft PR is opened in `DocuArchiCore`
- **THEN** the multi-repo backend build runs
- **AND** the PR URL is recorded in the final evidence

#### Scenario: Satellite pull request validation
- **WHEN** a PR or draft PR is opened in a satellite repo such as `MiApp.Services`
- **THEN** the satellite workflow checks out the satellite PR SHA
- **AND** the integrated build runs against sibling repos from `main`
- **AND** the PR URL and workflow run URL are recorded in the final evidence

#### Scenario: Controlled ProjectReference failure
- **WHEN** a temporary branch introduces an invalid `ProjectReference`
- **THEN** the workflow fails with `MSB9008` treated as error
- **AND** branch protection blocks merge when enabled, or the GitHub plan limitation is recorded when branch protection cannot be enabled
- **AND** the temporary change is reverted or discarded

### Requirement: E2E exclusion
The initial CI gate MUST NOT run `Tools/e2e-agent`.

#### Scenario: Workflow files are inspected
- **WHEN** a reviewer searches workflow files for `e2e-agent`
- **THEN** no workflow executes `Tools/e2e-agent`
- **AND** documentation states that E2E remains out of scope for this phase
