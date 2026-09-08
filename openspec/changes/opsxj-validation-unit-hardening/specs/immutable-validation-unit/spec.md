## Purpose

Define one immutable, causal validation identity so CI can validate exactly the
functional multi-repository unit that a pull request and its archive represent.

## ADDED Requirements

### Requirement: Validation unit has an explicit immutable identity
Every functional validation unit SHALL declare `schemaVersion`, `issueKey`,
`changeName`, `manifestPath`, manifest digest, functional coordinator SHA,
materialized repository SHAs, selected profiles and allowed focal selectors.
The identity SHALL be calculated from those values and SHALL be persisted with
the change before a full reconstruction is requested.

#### Scenario: Functional pull request contains one unit
- **WHEN** CI evaluates a functional pull request
- **THEN** it resolves exactly the validation unit declared by that pull request
- **AND** it validates that the unit identity matches the manifest and request range

#### Scenario: Unit is missing or ambiguous
- **WHEN** the incoming range declares zero or more than one functional unit
- **THEN** CI fails before restore with a stable `OPSXJ_UNIT_*` failure code
- **AND** it does not select another active or archived manifest

### Requirement: Manifest selection is range-bound
CI SHALL select a functional manifest only from an explicit validation-unit
reference or from exactly one manifest path in the incoming commit range. A
documentation-only range SHALL not require or infer any manifest.

#### Scenario: Unrelated active manifests exist
- **WHEN** the repository contains manifests for other active changes
- **THEN** CI ignores them
- **AND** the selected manifest remains the one bound to the incoming unit

#### Scenario: Archive contains historic manifests
- **WHEN** an archive or a normal pull request is evaluated
- **THEN** CI never uses `openspec/changes/archive/**/build-manifest.json` as a fallback
- **AND** an archive manifest is accepted only when its own archive unit is explicit

### Requirement: Archive reuses verified merge-base evidence
An archive SHALL prove its functional evidence from the final integration PR's
merged commit and its immutable validation identity. The proof SHALL include
the coordinator PR, merge SHA, validation-unit ID, manifest digest, required
profiles, required checks and their successful conclusions.

#### Scenario: Archive of an already merged coordinator PR
- **WHEN** an archive is created after the final integration PR has merged
- **THEN** CI verifies the merge-base checks and identity from GitHub
- **AND** it accepts the archive without running a new heavy unit or requiring
  a downloadable Actions artifact

#### Scenario: Merge-base evidence cannot be proven
- **WHEN** the final integration PR, merge SHA or mandatory successful checks
  do not match the archive identity
- **THEN** archive CI fails with an evidence-specific code
- **AND** it does not create a synthetic attestation or treat artifact retention as proof
