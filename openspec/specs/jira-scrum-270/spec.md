## Purpose
Define the dependency-injection governance rule for Storage Engine in `DocuArchi.Api`, centralizing AlmacenamientoDocumental and EliminarDocumento composition in `AddStorageEngine(...)` and preventing direct Storage Engine registrations from growing in `Program.cs`.

## Requirements

### Requirement: Storage Engine DI is centralized
`DocuArchi.Api` MUST expose `AddStorageEngine(IConfiguration)` as the official dependency-injection composition entry point for Storage Engine.

#### Scenario: Program uses official Storage Engine composition
- **WHEN** `DocuArchi.Api/Program.cs` configures application services
- **THEN** it calls `builder.Services.AddStorageEngine(builder.Configuration)`
- **AND** imports `DocuArchi.Api.Infrastructure.DependencyInjection`

#### Scenario: Extension method exists in expected location
- **WHEN** a reviewer inspects the API composition code
- **THEN** `StorageServiceCollectionExtensions.cs` exists under `DocuArchi.Api/Infrastructure/DependencyInjection`
- **AND** defines `public static IServiceCollection AddStorageEngine(this IServiceCollection services, IConfiguration configuration)`

### Requirement: Program.cs has no direct Storage Engine registrations
`Program.cs` MUST NOT directly register Storage Engine services, repositories, options, temporary upload, cabinet index, hosted cleanup, or delete restrictions.

#### Scenario: Storage registrations are searched in Program.cs
- **WHEN** the implementation runs a static search for Storage/Delete registration patterns in `Program.cs`
- **THEN** no direct `AddScoped`, `AddTransient`, `AddSingleton`, `AddHostedService`, or `Configure<T>` registrations remain for `AlmacenamientoDocumental`, `EliminarDocumento`, `StorageDelete`, `TemporaryUpload`, `CabinetIndex`, `StorageUploadCleanupHostedService`, or Storage options
- **AND** the only allowed Storage Engine reference in `Program.cs` is `AddStorageEngine(...)`

#### Scenario: Unrelated module registrations remain out of scope
- **WHEN** `Program.cs` still contains DI registrations for modules unrelated to Storage Engine
- **THEN** SCRUM-270 does not require moving them
- **AND** those registrations are not changed unless required to compile

### Requirement: Storage Engine registrations preserve behavior
All registrations moved or validated under `AddStorageEngine(...)` MUST preserve existing implementation type, lifetime and behavior.

#### Scenario: Registration inventory is generated
- **WHEN** the implementer audits current DI registrations
- **THEN** a matrix records service, implementation, previous lifetime, new lifetime and target registration method
- **AND** no lifetime differs without an explicit stop-and-review decision

#### Scenario: Multi-registration order is preserved
- **WHEN** `IStorageValidator` and `IStorageDeleteRestriction` registrations are moved or verified
- **THEN** the final registration order is equivalent to the previous functional order
- **AND** all delete restriction rules remain registered

### Requirement: Storage options and hosted services are registered through AddStorageEngine
Storage-specific options and hosted services MUST be configured by `AddStorageEngine(...)`.

#### Scenario: Storage options are configured
- **WHEN** `AddStorageEngine(...)` is inspected
- **THEN** it configures `StoragePathOptions`, `StorageUploadOptions`, `StorageMetadataOptions`, and `CabinetIndexProviderCatalogOptions`
- **AND** those configurations are not duplicated in `Program.cs`

#### Scenario: Cleanup hosted service is registered once
- **WHEN** hosted services are inspected
- **THEN** `StorageUploadCleanupHostedService` is registered by Storage Engine composition
- **AND** it is not duplicated in `Program.cs`

### Requirement: Storage and delete wiring is testable without side effects
The change MUST include tests or equivalent static checks that validate DI wiring without executing DB, filesystem or business flows.

#### Scenario: Required services are covered by wiring tests
- **WHEN** the wiring tests run
- **THEN** they validate registration presence for `IAlmacenarDocumentoUseCase`, `IDocumentStorageOrchestrator`, `IStorageTransactionCoordinator`, `IEliminarDocumentoUseCase`, `IStorageDeleteRestrictionPipeline`, `IStorageDeleteOrchestrator`, `IStorageDeleteTransactionCoordinator`, `IStorageDeletePhysicalExecutor`, `IStorageRouteRepository`, `IStoragePathResolver`, and `IStorageFolderLegacyPolicy`

#### Scenario: Descriptor-level validation is used when construction is unsafe
- **WHEN** a service cannot be safely constructed without DB, filesystem, external configuration or runtime context
- **THEN** the test validates `ServiceDescriptor` presence, lifetime and implementation instead of resolving the service

### Requirement: Functional boundaries remain unchanged
SCRUM-270 MUST NOT change observable Storage/Delete behavior.

#### Scenario: Public contracts are preserved
- **WHEN** the change is reviewed
- **THEN** endpoints, routes, HTTP status behavior, JSON contracts, DTOs, `AppResponses`, feature flags, SQL, table names and business rules are unchanged

#### Scenario: Internal business logic is not refactored
- **WHEN** diffs are reviewed
- **THEN** `AlmacenarDocumentoUseCase`, `DocumentStorageOrchestrator`, `StorageTransactionCoordinator`, `EliminarDocumentoUseCase`, `StorageDeleteTransactionCoordinator`, `StorageDeleteRestrictionPipeline`, `StorageDeletePhysicalExecutor`, controllers and repositories are not refactored beyond required namespace/using/wiring changes

### Requirement: DI governance is documented
The change MUST update technical documentation to make `AddStorageEngine(...)` the future governance rule for Storage Engine DI.

#### Scenario: Documentation states the official rule
- **WHEN** a developer reads Storage Engine architecture documentation
- **THEN** it states that new Storage Engine services, repositories, validators, restrictions and hosted services are registered in `AddStorageEngine(...)`
- **AND** direct Storage Engine registrations in `Program.cs` are forbidden

### Requirement: Guard strategy is explicit
The change MUST define whether the `program_no_storage_di` guard is activated now or deferred.

#### Scenario: Guard is activated
- **WHEN** the guard is activated as part of SCRUM-270
- **THEN** it detects direct Storage Engine registrations in `Program.cs`
- **AND** it allows `builder.Services.AddStorageEngine(builder.Configuration)`

#### Scenario: Guard is deferred
- **WHEN** the guard is deferred
- **THEN** documentation states the reason and the follow-up condition for enabling it
