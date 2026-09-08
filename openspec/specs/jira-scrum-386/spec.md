# jira-scrum-386 Specification

## Purpose
TBD - created by archiving change scrum-386-plan-ci-atestacion. Update Purpose after archive.
## Requirements
### Requirement: Traceable, tooling-only delivery

The system MUST retain traceability to Jira issue SCRUM-386 and limit the
delivery to CI/OPSXJ tooling, GitHub workflows, focused tests and technical
documentation in DocuArchiCore.

#### Scenario: Reviewer examines the implementation

- **WHEN** a reviewer opens the OpenSpec change, workflow or documentation
- **THEN** it identifies SCRUM-386, the seven-repository manifest topology and
  the absence of business API, database, DTO, model, service or satellite-code
  changes

### Requirement: Deterministic validation plan

The system MUST derive a normalized `validation-plan` for each event using the
same classifier locally and in CI. The plan MUST include `baseSha`, `headSha`,
`functionalSha`, manifest digest, `validationUnitId`, classifier version,
profiles, required checks, post-snapshot allowlist and classification reasons.

#### Scenario: Pull-request payload has no `before`

- **WHEN** a `pull_request` event is classified
- **THEN** the detector uses the explicit `pull_request.base.sha` and
  `pull_request.head.sha` to calculate the complete PR diff
- **AND** it does not read `github.event.before` as a PR range

#### Scenario: Equivalent Git fixture is classified locally and remotely

- **WHEN** the same base SHA, head SHA, manifest and changed-path fixture are
  supplied to the local script and the workflow detector
- **THEN** both produce the same `validationUnitId`, profiles, required checks
  and validation decision

#### Scenario: Incoming range is unreliable

- **WHEN** a push range, SHA or manifest cannot be verified
- **THEN** the result is `blocked` with a machine-readable reason
- **AND** the workflow does not report a documentation-only success

### Requirement: Immutable functional snapshot and reuse boundary

The system MUST classify a functional snapshot from the complete PR diff and
MUST allow a later event to reuse it only when every post-snapshot path belongs
to the versioned evidence allowlist and a compatible successful remote
attestation is present.

#### Scenario: Functional change follows an attested snapshot

- **WHEN** source, project, NuGet, manifest, reconstruction or build-workflow
  files change after the snapshot
- **THEN** the detector creates a new validation unit and requires a new remote
  attestation

#### Scenario: Allowed archive or evidence change follows an attested snapshot

- **WHEN** the post-snapshot paths are limited to allowed documentation,
  validation evidence or archived OpenSpec artifacts
- **AND** a successful remote attestation matches the functional SHA, manifest
  digest and validation unit
- **THEN** the plan reuses that unit and schedules only the lightweight gate

#### Scenario: Documentation change has no compatible attestation

- **WHEN** a documentation, reconciliation or archive PR has no compatible
  successful remote attestation
- **THEN** the plan schedules a new immutable unit with the `docs` profile and
  a visible `docs-structure` required check
- **AND** it does not report success until that unit publishes a successful
  remote attestation

### Requirement: Profile union and explicit failure policy

The system MUST select the union of applicable `backend`, `opsxj`, `e2e-node`
and `docs` profiles. Capacity, token, secret, manifest or classifier failures
MUST remain visible as `blocked`; they MUST NOT be downgraded to `docs_only`.

#### Scenario: Multiple functional areas change

- **WHEN** a PR changes backend, OPSXJ and Node/E2E paths
- **THEN** the generated plan lists all three profiles and their required
  checks

#### Scenario: Documentation-only PR has no reusable unit

- **WHEN** a documentation-only PR has no compatible attestation
- **THEN** the workflow executes an isolated `docs` validation unit rather than
  silently skipping the required validation

#### Scenario: Archive PR resolves its manifest

- **WHEN** an OpenSpec archive PR has moved its active `build-manifest.json`
  under `openspec/changes/archive`
- **THEN** the detector resolves that archived manifest and validates the
  archive with the same deterministic plan contract

### Requirement: Remote attestation publication

After successful CI validation, the workflow MUST publish an immutable
`validation-attestation.json` artifact with `origin=remote`, run identifier,
functional SHA, manifest digest, validation unit, profiles, commands,
conclusions and materialized repository heads.

#### Scenario: Heavy validation succeeds

- **WHEN** every required heavy validation check succeeds
- **THEN** CI uploads an artifact named with the immutable validation unit
- **AND** the attestation records the run ID and exact materialized heads

#### Scenario: Validation is blocked or fails

- **WHEN** planning or execution is blocked or fails
- **THEN** CI does not publish a successful remote attestation

### Requirement: Required checks and concurrency remain observable

The workflow MUST run for every PR and push without `paths` filters. Heavy
validation concurrency MUST be keyed by `validationUnitId`; the lightweight
gate MUST be keyed by PR number or ref and no documentation event may cancel a
running heavy validation for the same immutable unit.

#### Scenario: Two PRs validate different units

- **WHEN** two PRs produce different validation units
- **THEN** their heavy validations run in separate concurrency groups

#### Scenario: Evidence commit arrives during heavy validation

- **WHEN** a later allowlisted evidence commit targets the same PR and unit
- **THEN** it does not cancel the heavy validation for that unit

