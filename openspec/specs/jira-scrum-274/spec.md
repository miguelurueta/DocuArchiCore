# jira-scrum-274 Specification

## Purpose
TBD - created by archiving change scrum-274-optimisar-workflow-git. Update Purpose after archive.
## Requirements
### Requirement: Workflow reads OPSXJ PR validation metadata
The multi-repo backend workflow MUST read `.opsxj/pr-validation.json` when it exists.

#### Scenario: Metadata exists and is valid
- **WHEN** a pull request includes `.opsxj/pr-validation.json`
- **THEN** the workflow parses it
- **AND** exposes the selected strategy, repo, PR type, validation mode, final integration flag and full reconstruct flag in logs or outputs

#### Scenario: Metadata is missing
- **WHEN** a pull request does not include `.opsxj/pr-validation.json`
- **THEN** the workflow preserves the current full multi-repo validation behavior

#### Scenario: Metadata is invalid JSON
- **WHEN** `.opsxj/pr-validation.json` is not valid JSON
- **THEN** the workflow fails
- **AND** the output includes `Invalid .opsxj/pr-validation.json`

### Requirement: Workflow validates allowed metadata values
The workflow MUST reject unsupported strategy, PR type and validation mode values.

#### Scenario: Unsupported validation mode
- **WHEN** metadata declares a validation mode outside `docs_only`, `fast_check`, `repo_build`, `architecture_guard`, or `full_reconstruct`
- **THEN** the workflow fails with a clear metadata validation error

#### Scenario: Unsupported PR type
- **WHEN** metadata declares a PR type outside the OPSXJ allowlist
- **THEN** the workflow fails with a clear metadata validation error

### Requirement: Main branch always runs full reconstruct
The workflow MUST run full reconstruct for every `push` to `main`.

#### Scenario: Push main with fast metadata
- **WHEN** the event is `push` to `main`
- **AND** metadata declares `validationMode=docs_only`, `fast_check`, `repo_build`, or `architecture_guard`
- **THEN** the effective validation mode is `full_reconstruct`

### Requirement: Final integration always runs full reconstruct
The workflow MUST run full reconstruct for final integration PRs.

#### Scenario: Final integration flag is true
- **WHEN** metadata declares `finalIntegration=true`
- **THEN** the effective validation mode is `full_reconstruct`

#### Scenario: Full reconstruct flag is true
- **WHEN** metadata declares `fullReconstructRequired=true`
- **THEN** the effective validation mode is `full_reconstruct`

### Requirement: Validation modes execute proportional checks
The workflow MUST execute only the selected validation path unless full reconstruct is forced by main/final-integration rules.

#### Scenario: docs_only PR
- **WHEN** metadata declares `validationMode=docs_only`
- **THEN** the workflow does not run `workspace:reconstruct`
- **AND** does not run `dotnet restore`
- **AND** does not run `dotnet build`

#### Scenario: repo_build PR
- **WHEN** metadata declares `validationMode=repo_build`
- **THEN** the workflow attempts the focal build for the declared repo
- **AND** does not run full reconstruct unless focal build is explicitly documented as requiring it

#### Scenario: architecture_guard PR
- **WHEN** metadata declares `validationMode=architecture_guard`
- **THEN** the workflow runs only allowlisted guards
- **AND** does not execute arbitrary commands from metadata

### Requirement: Full reconstruct behavior remains unchanged
The workflow MUST preserve the existing full reconstruct command sequence.

#### Scenario: full_reconstruct selected
- **WHEN** effective validation mode is `full_reconstruct`
- **THEN** the workflow runs `opsxj:workspace:reconstruct`
- **AND** runs `dotnet restore DocuArchiCore.sln`
- **AND** runs `dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008`

### Requirement: GitHub configuration is not mutated
SCRUM-274 MUST NOT modify secrets or branch protection automatically.

#### Scenario: Workflow optimization is implemented
- **WHEN** the change is reviewed
- **THEN** there are no changes that create, modify or remove GitHub secrets
- **AND** there are no automated branch protection mutations

