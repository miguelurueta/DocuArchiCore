# jira-scrum-284 Specification

## Purpose
TBD - created by archiving change scrum-284-implementacion-garantia-endtoend-opsx. Update Purpose after archive.
## Requirements
### Requirement: Strict publish validation evidence gate
`opsxj:orchestrate:publish` MUST support an explicit `-RequireValidationEvidence` mode that blocks publish when required validation evidence is missing, failed, stale, invalid, or tied to another issue/change.

#### Scenario: Default publish remains lightweight
- **WHEN** `opsxj:orchestrate:publish` runs without `-RequireValidationEvidence`
- **THEN** publish MUST keep the existing behavior
- **AND** MUST NOT require build/API evidence
- **AND** MUST NOT run `dotnet build`
- **AND** MUST NOT run `opsxj:api:run`

#### Scenario: Strict publish blocks missing evidence
- **WHEN** `opsxj:orchestrate:publish -RequireValidationEvidence` runs for a change whose `PR Composition Strategy.Validation Mode` requires evidence
- **AND** the required evidence is absent
- **THEN** publish MUST fail with an actionable message listing missing checks

#### Scenario: Strict publish allows docs only
- **WHEN** `Validation Mode` is `docs_only`
- **AND** `opsxj:orchestrate:publish -RequireValidationEvidence` runs
- **THEN** publish MUST NOT require build/API evidence

#### Scenario: Strict publish accepts current PASS evidence
- **WHEN** required evidence exists with `status = PASS`
- **AND** the scope satisfies the `Validation Mode`
- **AND** the evidence belongs to the same `issueKey` and `changeName`
- **AND** the evidence `commitSha` is current
- **THEN** publish MAY continue to the next existing gate

#### Scenario: Strict publish blocks invalid evidence
- **WHEN** evidence JSON is invalid
- **OR** required evidence is `FAIL`
- **OR** evidence belongs to another `issueKey`
- **OR** evidence belongs to another `changeName`
- **OR** build/API evidence is stale
- **THEN** publish MUST fail with an actionable message

### Requirement: Validation evidence recording command
OPSXJ MUST provide a command to record structured validation evidence without executing the validation itself.

#### Scenario: Record validation evidence
- **WHEN** an operator runs `opsxj:validation:evidence` with `-IssueKey`, `-Type`, `-Scope`, and `-Status`
- **THEN** OPSXJ MUST write `Tools/jira-open/.opsxj/reports/validation-evidence.json`
- **AND** MUST include `schemaVersion`, `generatedAtUtc`, `issueKey`, `changeName`, `commitSha`, and `checks`
- **AND** MUST capture `commitSha` from the current Git `HEAD`

### Requirement: Orchestrate status reports validation evidence
`opsxj:orchestrate:status` MUST report validation evidence state when evidence exists or when `PR Composition Strategy` implies required evidence.

#### Scenario: Status JSON includes validation evidence
- **WHEN** `opsxj:orchestrate:status -Output json` runs
- **THEN** the JSON MUST include a `validationEvidence` section
- **AND** MUST report required, matched, missing, failed, stale, and mismatched evidence
- **AND** MUST NOT modify Jira, GitHub, Git, or OpenSpec

