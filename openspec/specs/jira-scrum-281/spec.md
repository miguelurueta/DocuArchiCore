# jira-scrum-281 Specification

## Purpose
TBD - created by archiving change scrum-281-implementacion-validacion-campos-provide. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The change MUST keep traceability between OpenSpec artifacts and Jira issue SCRUM-281.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the proposal, design or tasks
- **THEN** the artifacts identify Jira issue SCRUM-281 and the RADICACION cabinet index provider merge scope

### Requirement: Deterministic effective field merge
The system MUST deterministically merge seed/frontend fields, provider resolution fields and field ownership policy into `StorageContext.StorageEffectiveCamposIndexacion`.

#### Scenario: Effective fields are generated from seed and provider resolution
- **GIVEN** a request seed contains frontend index fields
- **AND** a `StorageCabinetIndexResolution` contains provider fields
- **AND** the provider policy defines ownership for the affected fields
- **WHEN** the Cabinet Index effective fields service builds final fields
- **THEN** `StorageContext.StorageEffectiveCamposIndexacion` contains a single deterministic final value per field identity
- **AND** the field order is stable between equivalent executions

### Requirement: RADICACION frontend-owned document type protection
RADICACION document type fields MUST remain owned by the frontend and MUST NOT be overwritten by provider values.

#### Scenario: RADICACION provider attempts to overwrite document type id
- **GIVEN** the seed contains `IdTipoDocumento` or `ID_TIPODOCUMENTO`
- **AND** the RADICACION provider resolution contains a different value for the same field
- **WHEN** effective fields are built
- **THEN** the seed/frontend value is preserved
- **AND** a non-blocking warning is recorded

#### Scenario: RADICACION provider attempts to overwrite document type name
- **GIVEN** the seed contains `NombreTipoDocumento` or `TIPODOCUMENTO`
- **AND** the RADICACION provider resolution contains a different value for the same field
- **WHEN** effective fields are built
- **THEN** the seed/frontend value is preserved
- **AND** a non-blocking warning is recorded

### Requirement: Conditional provider-owned TRD fields
RADICACION area, serie and subserie fields MUST support provider ownership only when the provider supplies a source value.

#### Scenario: Provider completes inherited TRD values
- **GIVEN** the RADICACION provider resolution contains non-empty `ID_AREA`, `ID_SERIE`, `ID_SUB_SERIE`, `NOMBREAREA`, `NOMBRESERIE` or `NOMBRESUBSERIE`
- **WHEN** effective fields are built
- **THEN** provider values are used for those fields according to `ProviderOwnedWhenSourceExists`

#### Scenario: Seed fallback completes missing provider value
- **GIVEN** the RADICACION provider policy allows fallback for a field
- **AND** the provider resolution does not contain a usable value for that field
- **AND** the seed contains a usable value
- **WHEN** effective fields are built
- **THEN** the seed value is used
- **AND** a fallback warning is recorded when configured by policy

### Requirement: Provider-wins regression protection
The system MUST preserve provider-wins behavior for providers and fields that are not explicitly configured as frontend-owned or fallback-owned.

#### Scenario: Non-RADICACION provider keeps provider precedence
- **GIVEN** a non-RADICACION provider has `ProviderOwned` policy for a field
- **AND** both seed and provider supply different values
- **WHEN** effective fields are built
- **THEN** the provider value is used
- **AND** no RADICACION-specific branch is required in the generic merge algorithm

### Requirement: Runtime validation for governed field merge
The system MUST validate seed fields, provider fields, ownership policy and final effective fields before downstream storage phases consume them.

#### Scenario: Invalid field identity fails
- **GIVEN** a seed or provider field has no logical name and no physical column identity
- **WHEN** merge validation runs
- **THEN** a controlled validation error is returned or thrown using the existing cabinet/storage error pattern

#### Scenario: Duplicate field fails controlled
- **GIVEN** two seed fields or two provider fields resolve to the same field identity
- **AND** no explicit conflict policy resolves the duplicate
- **WHEN** merge validation runs
- **THEN** the operation fails with a controlled duplicate-field error

#### Scenario: Required effective field missing fails
- **GIVEN** final effective fields do not contain a required cabinet metadata field
- **WHEN** final validation runs
- **THEN** validation fails before persistence or downstream storage phases

### Requirement: Merge observability
The merge and validation flow MUST emit structured logs for successful merges, warnings and validation failures without leaking sensitive data.

#### Scenario: Protected frontend field warning is logged
- **GIVEN** a provider attempts to overwrite a frontend-owned RADICACION field
- **WHEN** effective fields are built
- **THEN** a warning log is emitted with request, provider, cabinet and warning count context
- **AND** document content, tokens, passwords, connection strings and SQL values are not logged

#### Scenario: Merge completion is logged
- **GIVEN** effective fields are built successfully
- **WHEN** the merge completes
- **THEN** an information log includes requestId, usuarioId, providerName, cabinetName, sourceModule, seedFields, providerFields, effectiveFields, warningsCount and durationMs when available

### Requirement: No API, controller or persistence drift
SCRUM-281 MUST remain internal to Cabinet Index Providers unless implementation evidence requires a formally documented exception.

#### Scenario: Implementation stays internal
- **WHEN** the change is reviewed
- **THEN** no new controller, endpoint, Swagger document, public JSON contract, repository or persistence behavior is introduced
- **AND** any DI change is registered through a modular extension method rather than concrete service bindings in `Program.cs`

#### Scenario: Exception becomes necessary
- **WHEN** implementation evidence proves that API, DTO, repository or persistence changes are unavoidable
- **THEN** design, specs and tasks are updated before implementation continues
- **AND** the exception follows `openspec/context/OPSXJ_BACKEND_RULES.md` and the backend architecture review standard

### Requirement: Focused tests and documentation
The change MUST include focused tests and technical documentation for the ownership merge behavior.

#### Scenario: Focused tests cover ownership behavior
- **WHEN** tests are executed for Cabinet Index Providers
- **THEN** they cover RADICACION frontend-owned document type fields, conditional TRD provider ownership, seed fallback, duplicate fields, required-field validation, warnings and provider-wins regression

#### Scenario: Technical documentation exists in canonical path
- **WHEN** documentation is reviewed
- **THEN** it exists under `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-281-merge-validacion-campos-gobernados/`
- **AND** it documents changed functions, ownership matrix, precedence matrix, validation, tests, observability and residual risks

