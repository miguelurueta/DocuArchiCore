# jira-scrum-273 Specification

## Purpose
TBD - created by archiving change scrum-273-integracion-workflow-git-opsxjnew. Update Purpose after archive.
## Requirements
### Requirement: Orchestrated changes declare PR composition strategy
`opsxj:orchestrate:new` MUST generate a `PR Composition Strategy` section for every orchestrated change.

#### Scenario: New orchestrated change starts with pending strategy
- **WHEN** `opsxj:orchestrate:new SCRUM-273 -NonInteractive` creates or updates a change
- **THEN** the generated artifacts include `PR Composition Strategy`
- **AND** the strategy is initialized as `Strategy: pending`
- **AND** the final integration PR is initialized as `pending`
- **AND** the full reconstruct policy is initialized as `pending`
- **AND** the command does not fail solely because the strategy is pending

### Requirement: Publish blocks incomplete PR composition strategy
`opsxj:orchestrate:publish` MUST require a completed PR composition strategy before publishing satellite PRs.

#### Scenario: Strategy remains pending
- **WHEN** `opsxj:orchestrate:publish` runs for a change whose strategy is `pending`
- **THEN** the command fails
- **AND** the output includes `Policy enforced: PR Composition Strategy must be completed before opsxj:orchestrate:publish.`

#### Scenario: Final integration is not declared
- **WHEN** `opsxj:orchestrate:publish` runs for a change without a final integration PR declaration
- **THEN** the command fails

#### Scenario: Full reconstruct policy is not declared
- **WHEN** `opsxj:orchestrate:publish` runs for a change without a full reconstruct policy
- **THEN** the command fails

### Requirement: PR composition values are validated
OPSXJ MUST validate PR composition values against allowed enumerations.

#### Scenario: Invalid strategy value
- **WHEN** the strategy is not one of `docs_only`, `single_repo`, `multi_repo_independent`, `multi_repo_compatible_sequence`, or `multi_repo_breaking_sequence`
- **THEN** `opsxj:orchestrate:publish` fails with a clear validation error

#### Scenario: Invalid validation mode
- **WHEN** a PR plan row uses a validation mode outside `docs_only`, `fast_check`, `repo_build`, `architecture_guard`, or `full_reconstruct`
- **THEN** `opsxj:orchestrate:publish` fails with a clear validation error

#### Scenario: Invalid PR type
- **WHEN** a PR plan row uses a PR type outside `coordinator`, `bridge`, `consumer`, `cleanup`, `implementation`, `final_integration`, or `documentation`
- **THEN** `opsxj:orchestrate:publish` fails with a clear validation error

### Requirement: Sequence strategies declare merge order
Multi-repo sequence strategies MUST declare an ordered PR plan that can be reviewed before implementation PRs are published.

#### Scenario: Compatible sequence without order
- **WHEN** strategy is `multi_repo_compatible_sequence`
- **AND** the PR plan does not contain coherent ordered rows
- **THEN** `opsxj:orchestrate:publish` fails

#### Scenario: Breaking sequence without bridge or cleanup
- **WHEN** strategy is `multi_repo_breaking_sequence`
- **AND** the PR plan does not include bridge, cleanup and final integration rows
- **THEN** `opsxj:orchestrate:publish` fails

### Requirement: Archive validates PR plan consistency
`opsxj:orchestrate:archive` MUST validate that the PR composition strategy is consistent with `sync.md` and final integration evidence.

#### Scenario: PR plan contradicts sync
- **WHEN** a repo is listed as implementation in the PR plan but `sync.md` marks it `no_code_change` without justification
- **THEN** archive fails with a consistency error

#### Scenario: Final integration lacks full reconstruct evidence
- **WHEN** the final integration PR does not declare or document `full_reconstruct`
- **THEN** archive fails

#### Scenario: Traceability-only repo has no PR
- **WHEN** a repo is marked `traceability_only` in `sync.md`
- **THEN** archive does not require a satellite PR for that repo

### Requirement: GitHub workflow optimization remains a future phase
SCRUM-273 MUST NOT change GitHub Actions behavior to skip full reconstruct based on metadata.

#### Scenario: Metadata contract is documented
- **WHEN** a reviewer opens SCRUM-273 documentation
- **THEN** it describes `.opsxj/pr-validation.json` as a future GitHub Actions input contract
- **AND** states that absence of metadata preserves current workflow behavior
- **AND** does not require workflow YAML behavior changes in this SCRUM

