# jira-scrum-232 Specification

## Purpose
Define the E2E agent light load testing capability delivered for SCRUM-232, preserving Jira traceability and keeping concurrency as a generic layer over the existing probe and flow engines.

## Requirements
### Requirement: Traceability to Jira issue
The change MUST keep traceability between SCRUM-232 and the E2E load testing implementation.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens proposal, design, tasks or specs
- **THEN** they identify Jira issue SCRUM-232 and the `ANGENTE-TEST-E2E-CONCURRENCIA` scope

### Requirement: OPSXJ backend rules baseline
The change MUST reference `openspec/context/OPSXJ_BACKEND_RULES.md` while clarifying that this ticket modifies the Node.js E2E agent, not .NET API controllers/services/repositories.

#### Scenario: Backend template does not leak into implementation
- **WHEN** tasks are reviewed
- **THEN** they do not require new Controllers, DTOs, Models, repositories or DB tables
- **AND** they identify `Tools/e2e-agent` as the implementation target

### Requirement: Flow load command
The E2E agent MUST provide a generic `flow:load` command for controlled light concurrency over the existing generic flow engine.

#### Scenario: Flow load dry run
- **WHEN** a user runs `npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --dry-run`
- **THEN** the agent authenticates, reads Swagger, resolves the generic plan, validates load options and generates a load report folder
- **AND** it does not execute business requests

#### Scenario: Flow load with input file
- **WHEN** a user runs `flow:load` with `--input-file`, `--users`, `--iterations` and `--allow-mutations`
- **THEN** the agent reuses the generic planner, input validation and flow execution behavior from `flow:auto`
- **AND** it executes the flow concurrently without hardcoding a controller-specific runner

### Requirement: Probe load command
The E2E agent MUST provide a generic `probe:load` command for concurrent technical probes over Swagger-discovered endpoints.

#### Scenario: Probe load filtered by tag
- **WHEN** a user runs `npm.cmd --prefix Tools/e2e-agent run probe:load -- --tag GestorDocumental --users 5 --iterations 10`
- **THEN** the agent discovers endpoints through Swagger, applies filters and executes safe probe requests concurrently
- **AND** destructive methods remain blocked by default

### Requirement: Load safety guards
Load commands MUST enforce safe defaults and explicit opt-in for mutations/destructive operations.

#### Scenario: Excessive users blocked
- **WHEN** `--users` exceeds the configured limit and `--force` is not provided
- **THEN** execution is blocked with classification `load_guard_blocked`
- **AND** exit code `3` is returned

#### Scenario: Mutations require opt-in
- **WHEN** a load run includes mutating operations without `--allow-mutations`
- **THEN** those operations are not executed
- **AND** the report records the safety decision

#### Scenario: DELETE remains blocked by default
- **WHEN** a load run discovers a DELETE endpoint
- **THEN** it is not executed unless destructive execution is explicitly allowed

### Requirement: Load metrics
Load commands MUST generate auditable metrics for virtual users, iterations, endpoints and global results.

#### Scenario: Metrics are calculated
- **WHEN** a load run completes
- **THEN** the JSON report includes total requests, passed, failed, durationMs, minMs, maxMs, avgMs, p50Ms, p90Ms, p95Ms, p99Ms, throughputPerSecond, errorRate and successRate

### Requirement: Placeholder resolution
The flow load command MUST resolve per-iteration placeholders without modifying the original input file.

#### Scenario: Dynamic request id
- **WHEN** the input file contains `{{runId}}`, `{{virtualUserId}}`, `{{iteration}}`, `{{sequence}}`, `{{uuid}}`, `{{randomNumber}}` or `{{requestId}}`
- **THEN** each virtual user iteration receives resolved values
- **AND** the effective input copy is saved only with masked sensitive values

### Requirement: Load reports
Each load run MUST create a unique report folder under `Tools/e2e-agent/reports`.

#### Scenario: Report files generated
- **WHEN** `flow:load` or `probe:load` finishes
- **THEN** the folder contains summary JSON, HTML report, metrics JSON and errors JSON
- **AND** dry-run also includes plan and editable input files when applicable

### Requirement: Security masking
Load reports and console output MUST not expose secrets.

#### Scenario: Sensitive values are masked
- **WHEN** reports include request metadata, auth metadata or input copies
- **THEN** passwords, Authorization, JWT, cookies, connection strings and login bodies are masked or omitted
