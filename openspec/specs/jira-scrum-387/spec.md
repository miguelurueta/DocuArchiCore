# jira-scrum-387 Specification

## Purpose
TBD - created by archiving change scrum-387-validacion-gate-archive. Update Purpose after archive.
## Requirements
### Requirement: Traceability and coordinator boundaries

The change MUST identify Jira SCRUM-387 and comply with
`openspec/context/OPSXJ_BACKEND_RULES.md`. It MUST remain in the coordinator
repository unless a public contract, domain model, persistence or API change is
explicitly introduced.

#### Scenario: Architecture review

- **WHEN** the implementation is reviewed
- **THEN** it identifies DocuArchiCore as the only changed repository and records
  that Controller, DTO, Model, Service, Repository and DI work are not applicable.

### Requirement: Final remote-attestation validation gate

The workflow MUST expose a `validation-gate` check for every pull request and
push. The gate MUST resolve the submitted plan and fail closed unless a remote,
successful attestation is compatible with the plan's `validationUnitId`,
`functionalSha`, manifest digest, profile set and materialized repository heads.
The gate MUST return a machine-readable failure code and an operator action.

#### Scenario: Compatible evidence reuses a unit

- **WHEN** the paths after the attestation snapshot are all allowlisted evidence
  and the remote attestation and its required checks are successful
- **THEN** `validation-gate` passes without scheduling a heavy reconstruction.

#### Scenario: Attestation is absent or incompatible

- **WHEN** the attestation is missing, pending, cancelled, failed, has a different
  unit, SHA, digest, profile or materialized head
- **THEN** `validation-gate` is blocked with a corrective action and does not
  report a documentation-only success.

### Requirement: Check-result applicability

The remote attestation MUST describe every required check and its conclusion.
`skipped` is accepted only for a check explicitly marked non-applicable by the
plan; a required skipped, pending, cancelled or failed check MUST block the gate.

#### Scenario: Required check is skipped

- **WHEN** an attestation marks a required OPSXJ, backend, E2E or docs check as
  `skipped`
- **THEN** the gate fails with a check-result failure code.

### Requirement: Explicit evidence allowlist

Only `Docs/**`, `docs/**`, archived OpenSpec artifacts, `sync.md`, architecture
review, validation evidence, `operationalSnapshot.json` and `flow-metrics.json`
may follow a functional snapshot without creating a new unit. The canonical
`openspec/specs/<capability>/spec.md` synchronized by that archive is also
allowed only when the plan is explicitly marked as archive evidence. Source code,
manifests, solutions, profiles, tooling and workflow files MUST invalidate reuse.

#### Scenario: Archive synchronizes its canonical specification

- **WHEN** an archive diff contains its archived artifacts and the matching
  `openspec/specs/<capability>/spec.md` synchronization
- **THEN** the detector and gate accept that canonical specification only for
  the marked archive evidence plan, while the same path in any other reuse plan
  requires a new unit.

#### Scenario: Functional path after snapshot

- **WHEN** a `.cs`, build manifest, solution, validation profile or workflow file
  appears after the attestation snapshot
- **THEN** the gate blocks reuse and names the invalidating condition.

### Requirement: Archive preserves immutable validation

`opsxj:orchestrate:archive` MUST retain its dedicated worktree, idempotent PR,
caller-checkout protection and remote verification before Jira Done. It MUST
prepare allowed operational evidence before the archive commit when possible,
avoid a second evidence-only commit, and require the visible immutable validation
gate before merging the archive PR. A retry of a prepared archive MUST not repeat
active-change gates or create a branch, worktree, PR, commit or Jira transition.

#### Scenario: Archive PR is allowlisted evidence

- **WHEN** the archive diff is restricted to allowed evidence and its validation
  gate has a compatible remote attestation
- **THEN** the archive PR runs no restore, build or full test and can be merged
  only after remote verification.

### Requirement: Administrative rollout is prepared, not applied

Documentation MUST provide reproducible commands and checks for branch protection,
minimal `actions: read`/`contents: read` permissions and legacy migration. The
implementation MUST NOT change repository visibility or branch protection.

#### Scenario: Rollout review

- **WHEN** an administrator reads the operational documentation
- **THEN** they can validate prerequisites and explicitly authorize the later
  protection change without the workflow having applied it.

