# jira-scrum-280 Specification

## Purpose
TBD - created by archiving change scrum-280-trd-provider-radicacion. Update Purpose after archive.
## Requirements
### Requirement: Jira traceability

The change MUST keep traceability to Jira issue SCRUM-280 and the RADICACION provider objective.

#### Scenario: Reviewer opens the change artifacts

- **WHEN** a reviewer opens proposal, design, specs or tasks
- **THEN** the artifacts identify Jira issue SCRUM-280
- **AND** they identify the provider as `RadicacionCabinetIndexProvider`

### Requirement: RADICACION Cabinet Index Provider

The system MUST provide a single internal `RadicacionCabinetIndexProvider` implementation for RADICACION.

#### Scenario: Provider is resolved by policy

- **WHEN** a Cabinet Index policy resolves provider key `RADICACION`
- **THEN** the provider resolver can select `RadicacionCabinetIndexProvider`
- **AND** no controller, endpoint or repository is involved in the provider resolution

### Requirement: TRD source priority

The provider MUST build TRD fields using the official priority.

#### Scenario: Expediente source found

- **WHEN** the RADICACION source service returns expediente TRD fields
- **THEN** the provider uses expediente values for provider-owned TRD fields
- **AND** document origin values are not used as TRD authority

#### Scenario: Expediente absent and document origin found

- **WHEN** expediente does not provide TRD fields
- **AND** document origin provides TRD fields
- **THEN** the provider uses document origin values for provider-owned TRD fields

#### Scenario: Sources do not provide all TRD fields

- **WHEN** a TRD field remains empty after source resolution
- **THEN** the provider MAY use the frontend seed for allowed missing TRD fields
- **AND** it records non-blocking warnings when optional source data is missing

### Requirement: Frontend-owned document type

The provider MUST preserve document type values from frontend seed.

#### Scenario: Document type exists in frontend seed

- **WHEN** `IdTipoDocumento` and `NombreTipoDocumento` are present in `StorageTrd`
- **THEN** generated fields `ID_TIPODOCUMENTO` and `TIPODOCUMENTO` use frontend values
- **AND** source service values never overwrite them

#### Scenario: Required document type is missing

- **WHEN** `StorageTrd.IdTipoDocumento <= 0`
- **OR** `StorageTrd.NombreTipoDocumento` is empty
- **THEN** the provider fails fast with a Cabinet Index validation error

### Requirement: Provider output contract

The provider MUST return the existing `StorageCabinetIndexResolution` contract without extending public API contracts.

#### Scenario: Resolution is built

- **WHEN** the provider completes successfully
- **THEN** the resolution includes `ProviderName`, `ProviderVersion`, `CabinetName`, `SourceModule`, `Fields` and `Warnings`
- **AND** field entries use the current `StorageCabinetIndexField` shape
- **AND** no public DTO or JSON contract changes

### Requirement: Runtime validation

The provider MUST fail fast for invalid runtime state.

#### Scenario: Invalid context

- **WHEN** context is null, common context is null, default database alias is missing, provider version is empty, cabinet name is empty or source module is not RADICACION
- **THEN** the provider throws a Cabinet Index validation error

#### Scenario: Invalid source result

- **WHEN** the source result is null, inconsistent, or reports `Found=true` without TRD fields
- **THEN** the provider throws a Cabinet Index validation error

### Requirement: Modular dependency injection

The provider MUST be registered through the Storage Engine DI extension.

#### Scenario: Provider registration is added

- **WHEN** DI is updated
- **THEN** registration is added in `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`
- **AND** no concrete `AddScoped`, `AddTransient`, `AddSingleton` or `AddHostedService` for RADICACION is added directly in `Program.cs`

### Requirement: No persistence change

SCRUM-280 MUST NOT create repositories or SQL.

#### Scenario: Implementation completes

- **WHEN** the provider is implemented
- **THEN** `MiApp.Repository` and SQL behavior remain unchanged
- **AND** the provider consumes the SCRUM-279 source service instead of querying persistence

### Requirement: Documentation and tests

The change MUST include technical documentation and focused tests.

#### Scenario: Documentation is reviewed

- **WHEN** the change is reviewed
- **THEN** documentation exists under `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-280-trd-provider-radicacion/`
- **AND** it documents architecture, priority, functions, contracts, validation, tests, observability and changelog

#### Scenario: Tests are executed

- **WHEN** validation is performed
- **THEN** build and focal tests cover source priority, seed fallback, frontend-owned document type, warnings, runtime validation and DI registration

