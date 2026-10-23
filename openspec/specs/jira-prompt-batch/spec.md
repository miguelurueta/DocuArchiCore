# jira-prompt-batch Specification

## Purpose

Provide deterministic operator-driven publication of prompt files and folders to Jira with explicit destinations, recoverable writes and verifiable managed content.

## Requirements

### Requirement: File and folder planning
The CLI SHALL accept one Markdown prompt or a folder, generate a reviewable immutable plan automatically, and perform no Jira mutation while planning. It MUST report excluded files and require missing destinations explicitly.
#### Scenario: Folder with support files
- **WHEN** a folder contains numbered prompts, README and a 00 contract
- **THEN** prompts are candidates, support files are excluded unless explicitly attached, and no order-based blocking links are inferred.
#### Scenario: Invalid input
- **WHEN** a source/annex is missing, too large, outside the workspace or a destination is ambiguous
- **THEN** planning fails with an actionable error before any remote write.

### Requirement: Explicit destinations and dependencies
The CLI SHALL resolve project, issue type, assignee, sprint and required fields before application and SHALL reject dependency cycles. New sprints require explicit permission and MUST remain unstarted.
#### Scenario: Multiple groups
- **WHEN** explicit group settings select different existing sprints
- **THEN** each item records its resolved sprint in the plan.
#### Scenario: Cyclic dependencies
- **WHEN** the intended or reachable existing blocking graph contains a cycle
- **THEN** publication/link creation is blocked without silently removing dependencies.

### Requirement: Frozen reviewed content
The CLI MUST detect changed source bytes and altered plans before writes and MUST reject oversized descriptions without truncating prompts. Backend review blockers and majors MUST block planning; manual review MUST be recorded explicitly.
#### Scenario: Edited prompt after planning
- **WHEN** a source hash no longer matches
- **THEN** apply requires a new plan and changes no Jira resource.

### Requirement: Idempotent recovery and verified publication
The CLI SHALL persist intent and confirmed resource identifiers and verify tickets and both link directions. It MUST NOT blindly retry uncertain mutation requests.
#### Scenario: Creation accepted but response lost
- **WHEN** POST times out after Jira creates an issue
- **THEN** resume reconciles its identity and does not create another issue; absent/ambiguous search remains uncertain.
#### Scenario: Interrupted publication
- **WHEN** a batch stops after some writes
- **THEN** confirmed resources are preserved and resume continues only pending work after verification.

### Requirement: Managed updates
The CLI SHALL support explicit ticket/file binding and folder updates through persisted mappings. It MUST preserve state, sprint, assignee, comments and description nodes outside its managed block, and reject conflicting manual changes.
#### Scenario: Manual description change
- **WHEN** the managed block differs from the last verified baseline
- **THEN** update planning or application reports a conflict instead of replacing it.
#### Scenario: Unmanaged existing ticket
- **WHEN** an explicit ticket is bound for the first time
- **THEN** its existing description is retained and the planned managed section is appended.

### Requirement: Explicit adoption of previously published prompts
The CLI SHALL support `update KEY file --adopt-existing` to delimit an existing prompt without appending a second copy. Adoption MUST require a unique source paragraph with exact repository-relative path and matching SHA256 of the selected file, followed by contiguous plain Markdown code blocks whose concatenated text matches that file after line-ending normalization. It MUST preserve every node outside that range and reject ambiguity, unknown ADF content, preexisting managed markers, added annexes and changed source content. Planning SHALL NOT write a mapping or mutate Jira; application SHALL retain the existing snapshot conflict checks and verified mapping behavior.
#### Scenario: Published prompt already up to date
- **WHEN** source path, published hash and complete prompt match, with an introduction and contract outside the recognized range
- **THEN** the plan replaces only that range with a managed block, preserves introduction and contract, and records the recognized range and hashes.
#### Scenario: Published content differs
- **WHEN** the file hash or concatenated code blocks differ, or the source marker appears more than once
- **THEN** adoption fails without selecting a best-effort match or overwriting manual edits.

### Requirement: Read-only verification and isolated integration
Verify SHALL perform remote reads only and return differences or uncertainty with nonzero exit status. Existing opsxj commands MUST retain behavior. Credentials MUST NOT appear in plans, logs or command arguments.
#### Scenario: Verification after publication
- **WHEN** a field or link differs from the plan
- **THEN** verify reports the difference without modifying Jira.
#### Scenario: Local testing
- **WHEN** the automated batch suite runs
- **THEN** requests use an injected fake repository and no production Jira tickets, Git operations or workflows are triggered.
