# jira-scrum-276 Specification

## Purpose
TBD - created by archiving change scrum-276-valida-prompt. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-276.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-276

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Local prompt review command
OPSXJ MUST expose a local command named `prompt-review` to validate prompt files before they are used as Jira input.

#### Scenario: Valid prompt file
- **WHEN** the user runs `npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- <promptPath> -NonInteractive`
- **AND** the prompt has no blocking findings
- **THEN** the command exits with code `0`
- **AND** prints `PASS prompt-review`
- **AND** writes `Tools/jira-open/.opsxj/reports/prompt-review-report.json`

#### Scenario: Prompt has blockers
- **WHEN** the prompt misses mandatory enterprise sections or violates critical architecture rules
- **THEN** the command exits with code `1`
- **AND** prints `FAIL prompt-review`
- **AND** reports findings with severity `BLOCKER`

#### Scenario: Operational error
- **WHEN** the prompt path does not exist, points to a directory, has unsupported extension or is empty
- **THEN** the command exits with code `2`
- **AND** prints `ERROR prompt-review`
- **AND** writes a JSON report with `status = error`

### Requirement: Non-mutating prompt review
`prompt-review` MUST be local and non-mutating.

#### Scenario: Prompt review execution
- **WHEN** `prompt-review` runs
- **THEN** it MUST NOT call Jira
- **AND** it MUST NOT call GitHub
- **AND** it MUST NOT run build, product tests or E2E
- **AND** it MUST NOT modify the evaluated prompt

### Requirement: Prompt review rules
`prompt-review` MUST validate enterprise prompt structure, documentation, API, repository, DI, tests, E2E and observability rules.

#### Scenario: Repository prompt without required persistence pattern
- **WHEN** a prompt touches repositories
- **AND** it does not mention `DapperCrudEngine` or `QueryOptions`
- **THEN** the command reports blocking repository findings

#### Scenario: API prompt without Swagger
- **WHEN** a prompt touches API/controller creation
- **AND** it does not mention Swagger or OpenAPI
- **THEN** the command reports a blocking Swagger finding

