# jira-scrum-267 Specification

## Purpose

Define the stable storage contract extension for Cabinet Index Providers using
an optional `CabinetIndexSeed` envelope, common context, specialized payload,
field ownership policy and effective indexing fields.

## Requirements

### Requirement: Optional cabinet index seed envelope
The storage API SHALL accept an optional `CabinetIndexSeed` envelope without
requiring existing consumers to send it.

#### Scenario: Existing request without CabinetIndexSeed
- **WHEN** a storage request is sent with the current contract and without `CabinetIndexSeed`
- **THEN** the request deserializes successfully
- **AND** the existing storage flow continues without provider resolution
- **AND** `EffectiveCamposIndexacion` is built from current `CamposIndexacion`

#### Scenario: New request with CabinetIndexSeed
- **WHEN** a storage request includes `CabinetIndexSeed`
- **THEN** the request deserializes successfully
- **AND** the envelope is validated before provider execution
- **AND** existing root properties remain unchanged

### Requirement: Common context and specialized payload separation
The system SHALL build a `CabinetIndexProviderExecutionContext` from common
request data plus the specialized seed payload.

#### Scenario: Common data remains in root contract
- **WHEN** the request contains `Inventario`, `Trd`, `Expediente`, `Workflow`, `AnexoRespuesta` and `CamposIndexacion`
- **THEN** those values are copied into `CommonContext`
- **AND** they are not required inside `CabinetIndexSeed.Payload`

#### Scenario: Specialized data is provider scoped
- **WHEN** a provider needs a parameter not present in the common contract
- **THEN** the parameter can be supplied in `CabinetIndexSeed.Payload`
- **AND** the payload is available to the provider through `SpecializedPayload`

#### Scenario: Payload duplicates common data
- **WHEN** `CabinetIndexSeed.Payload` contains a field that is already represented by the common contract
- **THEN** validation rejects it or records a controlled warning according to policy
- **AND** the common contract remains the source for that common value

### Requirement: Seed envelope validation
The system SHALL validate `CabinetIndexSeed` before resolving or executing any
provider.

#### Scenario: Missing provider key
- **WHEN** `CabinetIndexSeed` is present and `ProviderKey` is empty
- **THEN** the request fails with a controlled Cabinet Index error
- **AND** no provider is executed

#### Scenario: Invalid version format
- **WHEN** `CabinetIndexSeed.Version` is not strict semver such as `1.0.0`
- **THEN** the request fails with `CABIDX_SEED_VERSION_UNSUPPORTED` or an equivalent catalog error
- **AND** no transaction is opened

#### Scenario: Payload contains physical column names
- **WHEN** the payload sends physical database column names or SQL-like field names
- **THEN** validation fails before provider execution
- **AND** the error is observable through controlled logs

### Requirement: ProviderKey is a policy hint
The system SHALL treat `CabinetIndexSeed.ProviderKey` as input for policy
resolution and not as direct provider selection.

#### Scenario: ProviderKey supplied
- **WHEN** a request includes `ProviderKey`
- **THEN** the policy resolver evaluates it with the current storage context
- **AND** the provider resolver selects exactly one provider from the resolved policy

#### Scenario: Provider not resolved uniquely
- **WHEN** policy or provider resolution returns none or more than one provider
- **THEN** the flow fails fast with the existing Cabinet Index catalog errors
- **AND** `BuildAsync` is not executed

### Requirement: Pre-transaction provider resolution
The system SHALL resolve cabinet index providers before metadata, identity
reservation and transaction execution.

#### Scenario: CabinetIndexSeed triggers provider flow
- **WHEN** a valid request includes `CabinetIndexSeed`
- **THEN** the system validates the envelope
- **AND** builds `CabinetIndexProviderExecutionContext`
- **AND** resolves policy and provider
- **AND** executes `Provider.BuildAsync(context)` exactly once
- **AND** validates the resulting resolution before continuing storage

#### Scenario: Provider resolution fails
- **WHEN** provider resolution, payload validation or resolution validation fails
- **THEN** metadata analysis, identity reservation and transaction coordination are not executed

### Requirement: Effective indexing fields source of truth
The system SHALL generate `StorageContext.EffectiveCamposIndexacion` as the
internal source of truth for final indexing fields.

#### Scenario: Request fields only
- **WHEN** no provider fields are produced
- **THEN** effective fields are generated from normalized request `CamposIndexacion`

#### Scenario: Request and provider fields exist
- **WHEN** request fields and provider fields are both available
- **THEN** the system merges them through `FieldOwnershipPolicy`
- **AND** the final list has no duplicate logical names
- **AND** downstream storage consumes `EffectiveCamposIndexacion`

### Requirement: Field ownership policy
The system SHALL resolve field conflicts by policy per field, not by a global
"provider wins" rule.

#### Scenario: Frontend owned field conflicts
- **WHEN** a `FrontendOwned` field exists in request and provider output
- **THEN** the request value wins
- **AND** a non-blocking warning is recorded when policy requires it

#### Scenario: Provider owned field conflicts
- **WHEN** a `ProviderOwned` field exists in request and provider output
- **THEN** the provider value wins
- **AND** the conflict is observable

#### Scenario: Protected field conflict
- **WHEN** a field configured as `FailOnConflict` has conflicting values
- **THEN** the request fails before transaction

### Requirement: Storage context resolution audit
The system SHALL store cabinet index resolution audit data in
`StorageContext.CabinetIndexResolution`.

#### Scenario: Provider resolution succeeds
- **WHEN** provider resolution and validation pass
- **THEN** `StorageContext.CabinetIndexResolution` contains provider identity, resolved fields and warnings
- **AND** `StorageContext.EffectiveCamposIndexacion` contains the final normalized fields

### Requirement: Observability and fail-fast behavior
The system SHALL emit structured logs for seed handling, provider resolution,
effective fields and validation failures.

#### Scenario: Successful provider execution
- **WHEN** provider flow completes successfully
- **THEN** logs include request id, cabinet, source module, provider key, provider version, payload version, field counts, warning count and duration

#### Scenario: Invalid seed or payload
- **WHEN** seed or payload validation fails
- **THEN** logs include the controlled error code and request id
- **AND** no transaction is opened

### Requirement: Documentation and tests
The change SHALL include technical documentation, unit/integration tests and E2E
fixtures for old and new request shapes.

#### Scenario: Documentation is reviewed
- **WHEN** a reviewer opens the change documentation
- **THEN** it explains `CabinetIndexSeed`, `CommonContext`, `SpecializedPayload`, `FieldOwnershipPolicy`, `CabinetIndexResolution` and `EffectiveCamposIndexacion`

#### Scenario: Tests are executed
- **WHEN** the test suite runs
- **THEN** it covers backward compatibility, envelope validation, context building, ownership, provider flow, fail-fast behavior and E2E request shapes
