# jira-scrum-264 Specification

## Purpose
TBD - created by archiving change scrum-264-sanitizar-secretos-configuracion-multi-r. Update Purpose after archive.
## Requirements
### Requirement: Configuration catalog source of truth
The system MUST provide `openspec/context/config-catalog.json` as the versioned source of truth for multi-repo configuration keys.

#### Scenario: Catalog exists and is valid
- **WHEN** configuration governance validation runs
- **THEN** `openspec/context/config-catalog.json` exists
- **AND** it contains `schemaVersion`, `catalogVersion`, and `settings`
- **AND** each setting declares `key`, `required`, `secret`, `category`, `sources`, `exampleValue`, and `owners`

#### Scenario: Catalog rejects unsafe secret examples
- **WHEN** a setting has `secret = true`
- **THEN** its `exampleValue` MUST be a placeholder
- **AND** the catalog MUST NOT contain a real password, token, API key, bearer credential, private key, DSN, or connection string value

#### Scenario: Catalog rejects ambiguous keys
- **WHEN** two settings use the same `key` or `environmentVariable`
- **THEN** validation MUST fail with an actionable error

### Requirement: Safe local configuration templates
The system MUST provide safe examples/templates for local configuration without versioning real secrets.

#### Scenario: Local templates contain placeholders only
- **WHEN** example/template files are inspected
- **THEN** they contain placeholders such as `<REQUIRED_SECRET>` or `<SET_WITH_USER_SECRETS>`
- **AND** they do not contain real credentials

#### Scenario: Local sensitive files are ignored
- **WHEN** `.env.local`, `appsettings.Local.json`, or equivalent local-only configuration is created
- **THEN** Git ignore policy prevents it from being accidentally versioned

### Requirement: Secret baseline governance
The system MUST support a secrets-specific baseline for historical findings that cannot be removed in this change.

#### Scenario: Baseline entry is valid
- **WHEN** `openspec/context/workspace-secrets-baseline.json` exists
- **THEN** each entry declares `rule`, `file`, `owner`, `reason`, `acceptedUntil`, and `severity`
- **AND** `acceptedUntil` is an ISO date

#### Scenario: Expired baseline fails
- **WHEN** a baseline entry has an expired `acceptedUntil`
- **THEN** validation MUST fail
- **AND** the output MUST identify the file and rule without printing the secret value

### Requirement: Workspace guard blocks new secrets
`opsxj:workspace:guard` MUST block newly introduced secrets while preserving historical baseline behavior.

#### Scenario: Strict changed-only detects new secret
- **WHEN** `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly` evaluates a changed file with a new high-confidence secret
- **THEN** the command MUST fail
- **AND** the finding MUST include rule, severity, file, and expected fix
- **AND** the output MUST NOT include the full secret value

#### Scenario: Baseline historical secret is tolerated
- **WHEN** a finding matches a valid non-expired entry in `workspace-secrets-baseline.json`
- **THEN** `advisory` reports it
- **AND** `strict` does not fail solely for that baselineed finding

#### Scenario: JSON output redacts values
- **WHEN** guard runs with `-Output json`
- **THEN** the JSON report MUST include metadata and findings
- **AND** it MUST NOT include full secret values

### Requirement: Workspace doctor validates configuration safely
`opsxj:workspace:doctor` MUST validate configuration governance without exposing secret values.

#### Scenario: Doctor validates catalog and required keys
- **WHEN** doctor runs in a workspace with `config-catalog.json`
- **THEN** it validates the catalog
- **AND** it reports required keys and expected sources
- **AND** it redacts any resolved value

#### Scenario: Doctor supports partial workspace
- **WHEN** doctor runs in `PARTIAL` or `CATALOG_ONLY` mode
- **THEN** it reports configuration validation as actionable warnings or controlled failures
- **AND** it does not assume all repos are materialized

### Requirement: Reports are generated in controlled tooling path
Configuration and secret scanning reports MUST be machine-readable and generated under `Tools/jira-open/.opsxj/reports/`.

#### Scenario: Config report generated
- **WHEN** configuration validation runs
- **THEN** `Tools/jira-open/.opsxj/reports/workspace-config-report.json` is generated or updated
- **AND** it contains status, workspace mode, config catalog version, warnings, and errors

#### Scenario: Secret scan report generated
- **WHEN** secret scanning runs
- **THEN** `Tools/jira-open/.opsxj/reports/workspace-secret-scan-report.json` is generated or updated
- **AND** it contains findings without secret values

### Requirement: API run remains compatible
The configuration governance changes MUST NOT break the existing `opsxj:api:run` workflow.

#### Scenario: API validation remains executable
- **WHEN** the environment can start `DocuArchi.Api`
- **THEN** `npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -NoBrowser` continues to resolve `DocuArchi.Api` from `repo-catalog.json`
- **AND** configuration validation does not print secrets

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-264.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-264
- **AND** sync documents the impacted repositories and impact type

