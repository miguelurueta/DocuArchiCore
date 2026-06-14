# jira-scrum-269 Specification

## Purpose
TBD - created by archiving change scrum-269-fix-models-mapping-almacenamiento. Update Purpose after archive.
## Requirements
### Requirement: Storage Models Must Be Migrated Away From Public DTOs
`MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental` MUST end the migration without `MiApp.DTOs` references for the storage document module.

#### Scenario: Storage models have no DTO namespace usage
- **WHEN** the final cleanup phase has been merged and architecture validation runs `rg "MiApp.DTOs" MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental -g "*.cs"`
- **THEN** the command returns zero matches.

#### Scenario: Multi-repo transition remains acyclic
- **WHEN** `MiApp.Models` and `MiApp.Services` are merged through independent repository PRs
- **THEN** `MiApp.Models` may temporarily expose legacy DTO properties beside `Storage*` properties only as a compatibility bridge.
- **AND** `MiApp.Services` uses `Storage*` properties for internal storage flow after mapping.
- **AND** no dependency from `MiApp.Models` to `MiApp.Services` or workflow branch coupling is introduced.
- **AND** a final cleanup removes the legacy DTO bridge after Services is merged.

#### Scenario: Project-level DTO reference is only removed when non-storage blockers are gone
- **WHEN** `MiApp.Models/MiApp.Models.csproj` is inspected
- **THEN** `ProjectReference` to `MiApp.DTOs.csproj` is removed only if no non-storage model still depends on DTOs.
- **AND** any remaining non-storage blocker is documented with file, domain and follow-up scope.

#### Scenario: Storage internal models replace DTO usage
- **WHEN** `AlmacenarDocumentoCommand`, `StorageContext`, `CabinetIndexCommonContext` and `CabinetIndexEffectiveFieldsResult` are inspected
- **THEN** their internal `Storage*` properties use storage internal models instead of `DocumentoEntradaDto`, `CampoIndexacionDto`, `InventarioDocumentalDto`, `TrdStorageDto`, `ExpedienteStorageDto`, `WorkflowStorageDto`, `AnexoRespuestaStorageDto` or `CabinetIndexSeedEnvelope`.
- **AND** any legacy DTO property that remains during transition is not consumed by internal `MiApp.Services` storage flow.

### Requirement: Storage Internal Input Models
The system MUST define minimal internal input models under `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Input/` for storage processing.

#### Scenario: Internal models are present
- **WHEN** the storage input folder is inspected
- **THEN** it contains the internal models required by the migrated command/context/cabinet index flow.

#### Scenario: Internal models remain minimal
- **WHEN** a reviewer compares each internal model with its usage sites
- **THEN** the model contains only properties used by the storage flow and no speculative fields.

### Requirement: Official Storage Mapping Boundary
DTO-to-model translation for storage MUST live in `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/`.

#### Scenario: Request maps to command through Services mapping
- **WHEN** `AlmacenarDocumentoRequest` enters the storage use case
- **THEN** Services maps it to `AlmacenarDocumentoCommand` and internal submodels before internal orchestration proceeds.

#### Scenario: Mapping is registered in AutoMapper profile
- **WHEN** `MiApp.Services/Service/Mapping/AutoMapperProfile.cs` is inspected
- **THEN** it registers the storage mapping classes used by the storage flow.

#### Scenario: No parallel mapping infrastructure
- **WHEN** storage mapping files are searched
- **THEN** no new mapping folder is introduced under `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Mapping`.

### Requirement: Public Storage Contracts Must Remain Stable
The refactor MUST preserve public HTTP, JSON and AppResponses contracts for storage document operations.

#### Scenario: Request JSON contract is preserved
- **WHEN** `AlmacenarDocumentoRequest` serialization/deserialization contract tests run before and after the change
- **THEN** the public JSON shape and property names remain unchanged.

#### Scenario: Response JSON contract is preserved
- **WHEN** `AlmacenarDocumentoResponse` and `AppResponses<AlmacenarDocumentoResponse>` contract tests run
- **THEN** the public response shape remains unchanged.

#### Scenario: Endpoints remain unchanged
- **WHEN** storage controllers are inspected
- **THEN** existing routes, feature flags, claims behavior, status codes and `AppResponses` conventions are preserved.

### Requirement: Storage Engine Dependency Injection Governance
Storage Engine dependency injection MUST be centralized in `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.

#### Scenario: AddStorageEngine is the official registration point
- **WHEN** `Program.cs` is inspected
- **THEN** it delegates Storage Engine registrations to `builder.Services.AddStorageEngine(builder.Configuration)`.

#### Scenario: Lifetimes are preserved
- **WHEN** DI registrations are moved from `Program.cs` to `AddStorageEngine(...)`
- **THEN** service lifetimes remain the same unless a documented technical justification exists.

#### Scenario: Storage options are moved
- **WHEN** storage option registrations are inspected
- **THEN** `StoragePathOptions`, `StorageUploadOptions`, `StorageMetadataOptions` and `CabinetIndexProviderCatalogOptions` are configured from `AddStorageEngine(...)`.

### Requirement: Storage Persistence Behavior Must Remain Stable
The refactor MUST NOT change storage SQL, tables, transaction semantics, compensation semantics or persistence behavior.

#### Scenario: SQL remains functionally unchanged
- **WHEN** repository changes are reviewed
- **THEN** no SQL functional behavior, table names or persistence rules are changed.

#### Scenario: Transaction flow remains intact
- **WHEN** storage transaction coordinator tests run
- **THEN** gabinete, inventario, expediente, workflow, anexo, XML and compensation phases preserve existing behavior.

### Requirement: Storage Observability Must Be Preserved
Storage observability MUST keep existing correlation and diagnostic fields while avoiding sensitive data.

#### Scenario: Existing observability fields remain available
- **WHEN** storage flow logs/metadata are reviewed
- **THEN** `requestId`, `usuarioId`, `nombreGabinete`, `idAlmacen`, `fase`, `errorCode`, `metaStatus` and `durationMs` remain preserved.

#### Scenario: Sensitive data is not logged
- **WHEN** new mapping/DI/storage logs are reviewed
- **THEN** they do not log full text, tokens, passwords, connection strings, document content, sensitive SQL values or complete sensitive physical paths.

### Requirement: Documentation Must Reflect Storage Structural Rules
Technical documentation MUST be updated to describe storage model independence, official mapping and DI governance.

#### Scenario: Documentation states the structural rule
- **WHEN** storage technical documentation is reviewed
- **THEN** it states the final target that `MiApp.Models` storage models do not reference `MiApp.DTOs`.
- **AND** if the migration is still in bridge phase, it documents the temporary compatibility properties and the required cleanup order.

#### Scenario: Documentation states official mapping and DI locations
- **WHEN** storage technical documentation is reviewed
- **THEN** it documents `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental/` and `AddStorageEngine(...)`.

### Requirement: Traceability to Jira Issue
The change MUST keep traceability between OpenSpec artifacts and Jira issue SCRUM-269.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens proposal, design, tasks or sync artifacts
- **THEN** they identify Jira issue SCRUM-269 and the change name `scrum-269-fix-models-mapping-almacenamiento`.

