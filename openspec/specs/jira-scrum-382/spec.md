# jira-scrum-382 Specification

## Purpose
TBD - created by archiving change scrum-382-contrato-integracion-multi-repo. Update Purpose after archive.
## Requirements
### Requirement: Versioned multi-repository integration fixtures

The tooling MUST ship deterministic local fixtures for a catalog with exactly seven
required backend repositories and an optional `DocuArchiCore.Web` repository.

#### Scenario: Valid topology fixture

- **WHEN** a contract test loads the valid catalog fixture
- **THEN** it finds exactly seven `requiredForBackendBuild` repositories
- **AND** it finds the optional Web repository outside that required set

### Requirement: Immutable final manifest contract

The tooling MUST validate version-1 build manifests against canonical catalog names,
authorized remotes and 40-hex SHA values.

#### Scenario: Transient development dependency is used as final source

- **WHEN** a final manifest uses the SHA of an open `declared_pr` dependency
- **THEN** contract validation fails with a machine-readable code and corrective action

#### Scenario: SHA cannot be reached locally

- **WHEN** the test asks a local bare remote for an unknown SHA
- **THEN** the test fails without GitHub access or a mocked Git result

### Requirement: Stable validation identity

The tooling MUST derive a stable manifest digest and `validationUnitId` from the
functional SHA, manifest, seven repository SHAs, profile and classifier version.

#### Scenario: Equivalent JSON representations

- **WHEN** property and repository order differ and volatile values differ
- **THEN** both representations produce the same digest and validation identity

### Requirement: Validation planning and remote attestation fixtures

The tooling MUST provide version-1 fixtures for plans containing backend, OPSXJ,
Node/E2E and documentation profiles, and for compatible/incompatible remote
attestations.

#### Scenario: Attestation belongs to another unit

- **WHEN** a consumer requests an attestation for a different `validationUnitId`
- **THEN** validation fails with a readable next action

### Requirement: Safe post-snapshot classification fixtures

The tooling MUST distinguish allowed documentation/evidence from a functional change
after a snapshot.

#### Scenario: Functional file follows a snapshot

- **WHEN** a post-snapshot path is source code, a project, manifest or build workflow
- **THEN** the fixture classifies it as functional and rejects attestation reuse

