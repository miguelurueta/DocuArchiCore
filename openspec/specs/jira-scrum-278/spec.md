# jira-scrum-278 Specification

## Purpose
TBD - created by archiving change scrum-278-implementacion-contrato-proveedor-radica. Update Purpose after archive.
## Requirements
### Requirement: Jira traceability
The change MUST keep traceability to Jira issue SCRUM-278.

#### Scenario: Reviewer opens the change
- **WHEN** a reviewer opens proposal, design, specs or tasks
- **THEN** the artifacts identify Jira issue SCRUM-278 and the source prompt for the RADICACION provider contract

### Requirement: RADICACION seed contract transport
The storage request contract MUST support optional `CabinetIndexSeed` transport for RADICACION without requiring the field for existing request-only flows.

#### Scenario: Request omits CabinetIndexSeed
- **WHEN** an `AlmacenarDocumentoRequest` is created without `CabinetIndexSeed`
- **THEN** the request remains valid for the existing storage flow
- **AND** the resolution point builds effective fields from `CamposIndexacion` without executing a provider

#### Scenario: Request includes CabinetIndexSeed
- **WHEN** an `AlmacenarDocumentoRequest` includes `CabinetIndexSeed`
- **THEN** the seed is mapped to the internal command and `StorageContext`
- **AND** the provider execution context can read `SourceModule`, `ProviderKey`, `Version` and specialized `Payload`

### Requirement: TRD frontend ownership
RADICACION MUST preserve document type values sent by the frontend.

#### Scenario: TRD document type is mapped
- **WHEN** the frontend sends `Trd.IdTipoDocumento` and `Trd.NombreTipoDocumento`
- **THEN** the internal command preserves those values
- **AND** later provider fields MUST NOT overwrite the frontend-owned values

#### Scenario: Provider conflicts with frontend document type field
- **WHEN** a provider resolution includes `ID_TIPODOCUMENTO` or `TIPODOCUMENTO`
- **AND** the seed already contains frontend-owned values
- **THEN** the effective field builder keeps the frontend value
- **AND** records a warning/conflict count

### Requirement: Provider-owned TRD seed availability
The contract MUST transport area, serie and subserie fields as seed values for future provider completion.

#### Scenario: TRD area/serie/subserie are present
- **WHEN** the frontend sends `Trd.IdArea`, `Trd.IdSerie`, `Trd.IdSubSerie`, `Trd.NombreArea`, `Trd.NombreSerie` or `Trd.NombreSubSerie`
- **THEN** the internal command preserves those values
- **AND** later provider prompts can decide precedence without changing the root request contract

### Requirement: Common context and specialized payload separation
The provider execution context MUST separate common storage data from provider-specific payload.

#### Scenario: Common values are available in CommonContext
- **WHEN** the provider execution context is built
- **THEN** `NombreGabinete`, `RequestId`, `CamposIndexacion`, `Inventario`, `Trd`, `Expediente`, `Workflow` and `AnexoRespuesta` are available through `CommonContext`

#### Scenario: Specialized payload only contains provider-specific values
- **WHEN** `CabinetIndexSeed.Payload` includes `ModoResolucion` or `IdDocumentoOrigen`
- **THEN** those values remain in `SpecializedPayload`
- **AND** duplicated common values such as `IdRespuestaRadicado`, `IdTareaWorkflow`, `IdExpediente`, `IdTipoDocumento` or `NombreTipoDocumento` are rejected

### Requirement: Seed validation
The seed validation MUST fail fast for invalid provider seed metadata.

#### Scenario: ProviderKey missing
- **WHEN** `CabinetIndexSeed` is present without `ProviderKey`
- **THEN** validation fails with `CABIDX_SEED_PROVIDER_REQUIRED`

#### Scenario: Version is not semver
- **WHEN** `CabinetIndexSeed.Version` is not strict semver
- **THEN** validation fails with `CABIDX_SEED_VERSION_UNSUPPORTED`

#### Scenario: Payload duplicates common context
- **WHEN** `CabinetIndexSeed.Payload` includes common context data
- **THEN** validation fails with `CABIDX_SEED_PAYLOAD_INVALID`

### Requirement: Architecture constraints
The implementation MUST respect OPSXJ backend rules and the backend architecture review standard.

#### Scenario: No API or persistence needed
- **WHEN** SCRUM-278 is implemented as contract consolidation
- **THEN** no controller, endpoint, repository, SQL, DI registration or transaction behavior is added

#### Scenario: Documentation is reviewed
- **WHEN** documentation is inspected
- **THEN** it exists under `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-278-contrato-proveedor-radicacion/`
- **AND** no new documents are placed in the repository root or directly under `Docs`

### Requirement: Test coverage
The change MUST have tests proportional to the contract risk.

#### Scenario: Focused tests run
- **WHEN** focused tests are executed
- **THEN** they cover mapping, seed validation, common/payload separation, frontend-owned protection, no-seed compatibility and single provider execution

#### Scenario: E2E is not executed
- **WHEN** no API, end-to-end flow or functional storage behavior is changed
- **THEN** E2E may be skipped
- **AND** the reason and alternative focused coverage are documented

