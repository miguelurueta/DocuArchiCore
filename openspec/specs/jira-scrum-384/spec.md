# jira-scrum-384 Specification

## Purpose
TBD - created by archiving change scrum-384-reconstruccion-integrada-manifiesto. Update Purpose after archive.
## Requirements
### Requirement: Immutable final integration manifest

The tooling MUST generate and validate a version-1 `build-manifest.json` with
exactly the seven backend repositories required by `repo-catalog.json`, their
canonical names, authorized remotes, reachable 40-hex SHAs, catalog version,
solution, `snapshotKind=functional_commit`, and a normalized digest.

#### Scenario: Satellite main advances after the snapshot

- **WHEN** a required satellite branch advances after the final manifest was
  generated
- **THEN** materialization keeps the SHA recorded in the manifest
- **AND** the report records that same SHA and digest

#### Scenario: Mutable or transient source is proposed for a final manifest

- **WHEN** generation receives a commit not contained by an allowed base branch
  or an explicitly approved integration branch
- **THEN** it fails before writing a candidate manifest
- **AND** it reports a code and corrective action

### Requirement: Dedicated manifest reconstruction

`opsxj:workspace:reconstruct` MUST consume a manifest only through a clean,
explicitly supplied and managed integration workspace; it MUST NOT clone,
fetch, checkout, detach or create a worktree in a development checkout.

#### Scenario: Development workspace is dirty

- **WHEN** the coordinator development checkout has local changes and a
  separate dedicated workspace is supplied
- **THEN** the reconstruction materializes only in the dedicated workspace
- **AND** the dirty development checkout remains byte-for-byte unchanged

#### Scenario: Unsafe destination is supplied

- **WHEN** the destination is the development checkout, its workspace parent,
  or an unmanaged non-empty directory
- **THEN** reconstruction fails before Git or filesystem materialization
- **AND** it explains how to provide a dedicated workspace

#### Scenario: Dry run is requested

- **WHEN** `-DryRun` is used with a valid manifest
- **THEN** the command validates and reports the planned seven SHAs
- **AND** it does not create directories, clone, fetch, checkout or write a
  managed-workspace marker

### Requirement: Shared integrated validation profile

The tooling MUST expose a versioned integration profile that derives the SDK
from `global.json`, declares authorized restore and Release-build commands,
and accepts a received validation plan instead of duplicating test scripts.

#### Scenario: Reconstruction report is emitted

- **WHEN** a manifest reconstruction succeeds or is planned
- **THEN** its sanitized report includes manifest digest, planned or
  materialized heads, SDK/profile identity, executed commands and duration
- **AND** it excludes local absolute paths, credentials and raw command errors

