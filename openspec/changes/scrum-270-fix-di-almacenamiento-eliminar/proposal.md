## Why

`DocuArchi.Api/Program.cs` has historically grown as a direct dependency-injection registration file for many backend modules. For Storage Engine this creates avoidable technical debt: high merge-conflict risk, unclear module ownership, weak guardability, and difficult reviews when multiple developers add services at the same time.

SCRUM-270 formalizes the Storage Engine composition boundary so all DI related to `AlmacenamientoDocumental` and `EliminarDocumento` is owned by `AddStorageEngine(...)` instead of scattered in `Program.cs`.

## What Changes

- Validate and complete `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.
- Ensure `Program.cs` uses only:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

for Storage Engine composition.

- Remove any remaining direct Storage/Delete DI registrations from `Program.cs`.
- Preserve all existing lifetimes, registration order, feature flags, contracts and behavior.
- Add descriptor-level wiring tests for Storage Engine DI without touching DB or filesystem.
- Update technical documentation with the future governance rule.
- Define whether `program_no_storage_di` is enabled now or deferred after migration.

## Capabilities

### New Capabilities

- jira-scrum-270: Storage Engine dependency-injection governance through `AddStorageEngine(...)`.

### Modified Capabilities

- storage-engine-composition: Storage/Delete composition is centralized under the API dependency-injection extension method.
- multirepo-backend-ci: final validation must preserve full reconstruct behavior for the coordinator PR.

## Non-Goals

- Do not change endpoints, routes, HTTP behavior, JSON contracts, DTOs or `AppResponses`.
- Do not change SQL, table names, business rules or feature flags.
- Do not introduce Entity Framework.
- Do not refactor Storage/Delete use cases, orchestrators, transaction coordinators, repositories or controllers.
- Do not migrate unrelated DI modules out of `Program.cs`.
- Do not add E2E to this ticket.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-270
- OpenSpec change path: `openspec/changes/scrum-270-fix-di-almacenamiento-eliminar/`
- Architectural prompt: `Docs/Architecture/Core/Prompts/PROMPT-AddStorageEngine-DI-Governance.md`
- Primary implementation repo: `DocuArchi.Api`
- Coordinator/documentation repo: `DocuArchiCore`
- Referenced repos: `MiApp.Services`, `MiApp.Repository`, `MiApp.Models`, `MiApp.DTOs`

Expected implementation paths:

```text
DocuArchi.Api/Program.cs
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

Expected documentation paths:

```text
Docs/Architecture/MultiRepo/*
Docs/GestorDocumental/AlmacenamientoDocumental/*
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/*
```
