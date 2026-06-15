## Context

- Jira issue key: SCRUM-270
- Jira summary: FIX-DI-ALMACENAMIENTO-ELIMINAR
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-270
- Architectural prompt: `Docs/Architecture/Core/Prompts/PROMPT-AddStorageEngine-DI-Governance.md`

## Problem

`DocuArchi.Api/Program.cs` has historically accumulated direct dependency-injection registrations for multiple functional modules. The Storage Engine bounded context must not keep growing in `Program.cs` because that increases merge conflicts, makes module ownership unclear, and weakens the ability to guard future technical debt.

SCRUM-270 is specifically scoped to the Storage Engine composition boundary:

- `GestorDocumental/AlmacenamientoDocumental`
- `GestorDocumental/EliminarDocumento`
- shared Storage physical infrastructure
- temporary upload
- cabinet index
- Storage hosted services
- Storage/Delete repositories
- Storage/Delete validators, restrictions, policies and orchestration services

## Current Code Observation

Initial inspection shows that `DocuArchi.Api` already contains:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

and `Program.cs` already imports:

```csharp
using DocuArchi.Api.Infrastructure.DependencyInjection;
```

and calls:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

Therefore the implementation must be treated as a controlled completion and verification refactor, not as a blind rewrite. The expected work is to validate completeness, remove any residual direct Storage registrations from `Program.cs`, preserve lifetimes, add wiring coverage, update documentation, and optionally add a guard after migration.

## Goals

- Make `AddStorageEngine(...)` the single official DI composition point for Storage Engine.
- Preserve the current functional behavior, public contracts and lifetimes.
- Ensure `Program.cs` remains only a high-level bootstrap for Storage Engine.
- Validate that all Storage/Delete registrations are present exactly once.
- Document the DI governance rule for future development.
- Add or update tests that prove the composition is registered without executing DB or filesystem work.

## Non-Goals

- Do not change endpoints.
- Do not change routes.
- Do not change HTTP/JSON contracts.
- Do not change DTOs, `AppResponses`, SQL, table names or business rules.
- Do not refactor `AlmacenarDocumentoUseCase`, `EliminarDocumentoUseCase`, orchestrators, transaction coordinators or repositories beyond DI wiring.
- Do not introduce Entity Framework.
- Do not split `EliminarDocumento` into a new bounded context.
- Do not migrate unrelated DI modules out of `Program.cs`.
- Do not change feature flags such as `STORAGE_ENGINE_V2` or `DELETE_STORAGE_ENGINE_V2`.

## Affected Structure

Primary implementation repo:

```text
DocuArchi.Api
```

Expected code paths:

```text
DocuArchi.Api/Program.cs
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/HostedServices/StorageUploadCleanupHostedService.cs
```

Referenced service/repository namespaces:

```text
MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental
MiApp.Services.Service.GestorDocumental.EliminarDocumento
MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental
MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento
```

Documentation paths:

```text
Docs/Architecture/Core/Prompts/PROMPT-AddStorageEngine-DI-Governance.md
Docs/Architecture/MultiRepo/*
Docs/GestorDocumental/AlmacenamientoDocumental/*
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/*
```

## Architecture Decision

Use an extension method:

```csharp
public static IServiceCollection AddStorageEngine(
    this IServiceCollection services,
    IConfiguration configuration)
```

as the only official Storage Engine DI entry point.

Recommended internal grouping:

```text
AddStorageOptions(configuration)
AddStorageServices()
AddStorageRepositories()
AddStorageDelete()
AddStorageTemporaryUpload()
AddStorageCabinetIndex()
AddStorageHostedServices()
```

The exact private method names may differ if the existing code already has a clear grouping, but the final boundary must remain equivalent.

## DI Migration Rules

- Every moved registration keeps the same lifetime.
- If a lifetime mismatch is discovered, stop and document before changing it.
- No registration may be lost.
- No Storage/Delete registration may remain duplicated between `Program.cs` and `StorageServiceCollectionExtensions.cs`.
- Multiple implementations of the same interface are allowed only when required by existing behavior, such as ordered validators/restriction rules.
- The order of `IStorageValidator` and `IStorageDeleteRestriction` registrations must be preserved when behavior depends on enumeration order.

## Required Registration Inventory

Before modifying code, produce a matrix:

| Service | Implementation | Lifetime Before | Lifetime After | Target Method |
|---|---|---|---|---|

Minimum categories:

- Storage use cases and orchestrators.
- Storage validation pipeline and validators.
- Storage physical services and compensation services.
- Storage metadata, identity, naming, descriptor and XML services.
- Storage repositories.
- Temporary upload services and hosted cleanup service.
- Cabinet index services.
- Delete use case, orchestrator, transaction coordinator, physical executor, audit and compensation services.
- Delete lookup/write/workflow/compensation repositories.
- Delete restriction pipeline, data provider, override policy and all restriction rules.
- Storage options and cabinet index options.

## Program.cs Expected State

Allowed for Storage Engine:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

Forbidden in `Program.cs` after the change:

```text
MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental
MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental
MiApp.Services.Service.GestorDocumental.EliminarDocumento
MiApp.Repository.Repositorio.GestorDocumental.EliminarDocumento
StorageDelete
TemporaryUpload
CabinetIndex
StorageUploadCleanupHostedService
Configure<StoragePathOptions>
Configure<StorageUploadOptions>
Configure<StorageMetadataOptions>
Configure<CabinetIndexProviderCatalogOptions>
```

This restriction does not apply to unrelated modules that still remain in `Program.cs`.

## Validation Strategy

Required static checks:

```powershell
rg "AlmacenamientoDocumental|EliminarDocumento|StorageDelete|TemporaryUpload|CabinetIndex|StorageUploadCleanupHostedService|Configure<Storage" ..\DocuArchi.Api\Program.cs
```

Expected result:

- No direct Storage/Delete DI registrations in `Program.cs`.
- `AddStorageEngine(builder.Configuration)` may remain.

```powershell
rg "AddStorageEngine" ..\DocuArchi.Api
```

Expected result:

- one definition in `StorageServiceCollectionExtensions.cs`;
- one call in `Program.cs`;
- documentation/test references as applicable.

```powershell
rg "IStorageDeleteRestriction" ..\DocuArchi.Api\Infrastructure\DependencyInjection\StorageServiceCollectionExtensions.cs
```

Expected result:

- all required restriction rules are registered.

## Wiring Test Strategy

Add or update tests that validate registration, not execution.

The tests must not:

- touch DB;
- touch filesystem;
- execute storage/delete business flows.

Preferred assertions:

- `ServiceDescriptor` exists for required service/interface pairs.
- lifetime is preserved.
- multi-registration count and order are preserved for validators and delete restrictions.
- `StorageUploadCleanupHostedService` is registered as hosted service.
- `Program.cs` has no direct forbidden Storage registrations.

If service-provider construction is safe for a dependency, it may be used. If construction requires runtime infrastructure, use descriptor-level assertions instead.

## PR Composition Strategy

Strategy: `multi_repo_compatible_sequence`

Rationale:

- `DocuArchiCore` owns OpenSpec, prompts and documentation.
- `DocuArchi.Api` owns the actual DI composition code.
- Service/repository/model repos are referenced but should not receive code changes unless a missing registration exposes a real missing public type.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchi.Api | implementation | full_reconstruct | none | build, static DI checks, wiring tests |
| 2 | DocuArchiCore | final_integration | full_reconstruct | DocuArchi.Api merged | OpenSpec, docs, full reconstruct |

If implementation is confirmed already complete in `DocuArchi.Api`, the final PR may be limited to documentation, OpenSpec and verification evidence, but it must still preserve the final reconstruct gate.

## Documentation

Update documentation to state:

```text
Program.cs = high-level bootstrap
AddStorageEngine = official Storage Engine composition root
AlmacenamientoDocumental = storage module
EliminarDocumento = delete module
Storage shared infrastructure = common Storage Engine infrastructure
```

Document the future rule:

```text
New Storage Engine service/repository/rule registrations must be added to AddStorageEngine(...), never directly to Program.cs.
```

## Risks

- The current code may already contain `AddStorageEngine`; implementation must avoid duplicating or rewriting working registrations.
- Descriptor-level tests can prove wiring presence but not functional behavior; build and existing controller/use-case tests remain required.
- Moving registrations can silently change behavior if multi-registration order changes.
- Hosted service registration must stay equivalent because startup behavior can change if it is omitted or duplicated.
