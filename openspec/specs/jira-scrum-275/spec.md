# jira-scrum-275 Specification

## Purpose
TBD - created by archiving change scrum-275-vaidacion-opsx-code. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-275.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** `proposal.md` and `design.md` identify Jira issue SCRUM-275
- **AND** the change path is `openspec/changes/scrum-275-vaidacion-opsx-code/`

### Requirement: Backend architecture review standard reference
OPSXJ-generated OpenSpec artifacts MUST reference the backend architecture review standard used to constrain backend work.

#### Scenario: Generated artifacts include normative source
- **WHEN** `opsxj:orchestrate:new` generates `proposal.md`, `design.md` and `tasks.md`
- **THEN** the generated content references `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- **AND** keeps the baseline reference to `openspec/context/OPSXJ_BACKEND_RULES.md`

### Requirement: Architecture-aligned task template
`opsxj:orchestrate:new` MUST generate backend tasks that prevent known structural debt before implementation starts.

#### Scenario: Generated tasks prohibit Program.cs DI growth
- **WHEN** `tasks.md` is generated for a SCRUM change
- **THEN** it does not instruct the agent to register new module services directly in `Program.cs`
- **AND** it instructs the agent to register new DI in module extension methods

#### Scenario: Generated tasks enforce repository and documentation rules
- **WHEN** `tasks.md` is generated for a SCRUM change
- **THEN** it requires repositories to use `DapperCrudEngine + QueryOptions`
- **AND** it requires technical documentation under `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`
- **AND** it requires FIX changes to locate and update existing architecture documentation before creating new documentation

#### Scenario: Generated tasks enforce large-flow validation
- **WHEN** `tasks.md` is generated for a SCRUM change
- **THEN** it requires contract tests when API/DTO/JSON contracts are touched
- **AND** it requires DI tests when dependency composition is touched
- **AND** it requires E2E through `Tools/e2e-agent/` only for large, end-to-end or critical-flow changes

### Requirement: Architecture review evidence
OPSXJ MUST support a per-change architecture review evidence file bound to the reviewed HEAD commit.

#### Scenario: Evidence file is valid
- **WHEN** `openspec/changes/<change>/architecture-review.json` exists
- **THEN** it contains `schemaVersion`, `changeName`, `issueKey`, `skill`, `skillSource`, `reviewedAtUtc`, `reviewedBy`, `commitSha`, `status`, `findings`, `requiredE2E` and `e2eEvidence`
- **AND** `skill` is `backend-architecture-review`
- **AND** `status` is one of `passed`, `failed` or `advisory`

#### Scenario: Evidence is stale after new commits
- **WHEN** the current HEAD commit differs from `architecture-review.json.commitSha`
- **AND** HEAD is not an evidence-only commit whose parent is `architecture-review.json.commitSha`
- **THEN** OPSXJ treats the architecture review as stale

#### Scenario: Evidence is committed after review
- **WHEN** `architecture-review.json.commitSha` points to the reviewed commit
- **AND** current HEAD changes only `openspec/changes/<change>/architecture-review.json`
- **AND** current HEAD parent equals `architecture-review.json.commitSha`
- **THEN** OPSXJ treats the architecture review as current

### Requirement: Publish architecture review gate
`opsxj:orchestrate:publish` MUST enforce the architecture review gate without replacing existing gates.

#### Scenario: Publish is blocked without evidence
- **WHEN** `opsxj:orchestrate:publish` runs in required mode
- **AND** `architecture-review.json` is missing
- **THEN** publish fails with a clear architecture review policy message

#### Scenario: Publish is blocked by failed or stale review
- **WHEN** `opsxj:orchestrate:publish` runs in required mode
- **AND** `architecture-review.json.status` is not `passed`
- **THEN** publish fails
- **WHEN** `architecture-review.json.commitSha` does not match HEAD
- **THEN** publish fails

#### Scenario: Publish is blocked by missing E2E evidence when required
- **WHEN** `opsxj:orchestrate:publish` runs in required mode
- **AND** `architecture-review.json.requiredE2E` is `true`
- **AND** `architecture-review.json.e2eEvidence` is empty
- **THEN** publish fails

#### Scenario: Existing gates remain active
- **WHEN** `opsxj:orchestrate:publish` runs
- **THEN** `Assert-TasksCompletedForFlow`, `Assert-OpenSpecReviewGate` and `Assert-PrCompositionStrategy` remain active
- **AND** the architecture gate runs after the OpenSpec review gate and before satellite PR publication

### Requirement: Gate mode configuration
The architecture review gate MUST support controlled rollout modes without silently disabling governance.

#### Scenario: Required mode is default
- **WHEN** `OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE` is not set
- **THEN** the gate behaves as `required`

#### Scenario: Advisory and off modes are explicit
- **WHEN** `OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE` is `advisory`
- **THEN** failures are reported but do not block publish
- **WHEN** `OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE` is `off`
- **THEN** the bypass is explicit in output

