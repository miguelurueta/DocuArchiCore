# jira-scrum-283 Specification

## Purpose
TBD - created by archiving change scrum-283-implementacion-checklist-opsxj. Update Purpose after archive.
## Requirements
### Requirement: Orchestrated status command
The system MUST provide `opsxj:orchestrate:status` to inspect the current OPSXJ orchestrated flow state for a Jira issue or OpenSpec change.

#### Scenario: Ticket has no active change
- **WHEN** a user runs `opsxj:orchestrate:status SCRUM-283` and no matching active change exists
- **THEN** the command reports `NOT_STARTED`
- **AND** it suggests `opsxj:orchestrate:new` as the next action

#### Scenario: Ticket has an active change
- **WHEN** a user runs `opsxj:orchestrate:status SCRUM-283`
- **THEN** the command reads OpenSpec artifacts, `tasks.md`, `sync.md`, and `PR Composition Strategy`
- **AND** it reports checks, impacted repos, global status, and exactly one next action

### Requirement: Machine-readable status output
The system MUST support JSON output for agents and automation.

#### Scenario: JSON output requested
- **WHEN** a user runs `opsxj:orchestrate:status SCRUM-283 -Output json`
- **THEN** the output is valid JSON
- **AND** includes `issueKey`, `changeName`, `status`, `nextAction`, `checks`, and `repos`
- **AND** no human-oriented hint text is emitted before the JSON payload

### Requirement: Status command is read-only
The system MUST keep `opsxj:orchestrate:status` read-only.

#### Scenario: Status command executes
- **WHEN** `opsxj:orchestrate:status` runs against an existing change
- **THEN** it MUST NOT create commits
- **AND** it MUST NOT push
- **AND** it MUST NOT transition Jira
- **AND** it MUST NOT create, update, merge, or close GitHub PRs
- **AND** it MUST NOT modify OpenSpec artifacts or create OPSXJ lock/log files

### Requirement: Flow blockers are visible
The system MUST identify blockers that prevent publish or archive from being the correct next step.

#### Scenario: Tasks are pending
- **WHEN** `tasks.md` contains pending `- [ ]` items
- **THEN** status is `BLOCKED`
- **AND** the next action is to complete `tasks.md`

#### Scenario: PR Composition Strategy is pending
- **WHEN** `design.md` has pending or invalid `PR Composition Strategy`
- **THEN** status is `BLOCKED`
- **AND** the next action is to complete `PR Composition Strategy`

#### Scenario: Traceability-only repo exists
- **WHEN** `sync.md` marks a repo as `traceability_only`
- **THEN** the repo is listed
- **AND** its PR state is `not_required`

