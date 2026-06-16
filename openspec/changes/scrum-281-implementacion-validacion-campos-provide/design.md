## Context

- Jira issue key: SCRUM-281
- Jira summary: IMPLEMENTACION-VALIDACION-CAMPOS-PROVIDER-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-281
- Source prompt: Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/PROMPT-04-merge-validacion-campos-gobernados.md

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Docs/Architecture/Almacenamiento/CabinetIndexProviders/README.md
- Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-267-Stable-Storage-Contract/07-ADR-FieldOwnership.md
- Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-267-Arquitectura-CabinetIndexSeed.md
- tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/CabinetIndexContractAndFlowTests.cs

## Problem Statement

The current Cabinet Index Provider flow already supports `RequestIndexSeed`, `StorageCabinetIndexResolution` and `StorageContext.StorageEffectiveCamposIndexacion`, but SCRUM-281 must harden the merge rules for RADICACION fields that are governed by different owners.

The global rule remains provider-wins for fields governed by a provider. RADICACION needs an explicit exception: document type fields supplied by the frontend must be protected and must not be overwritten by the provider. At the same time, RADICACION provider fields for inherited TRD data must still be allowed to complete area, serie and subserie values when present.

## Goals

- Produce deterministic `StorageContext.StorageEffectiveCamposIndexacion` from seed fields, provider resolution fields and provider ownership policy.
- Protect RADICACION frontend-owned document type fields.
- Preserve provider-wins behavior for other providers and for provider-owned fields.
- Support conditional provider ownership for RADICACION area/serie/subserie fields.
- Validate final effective fields before downstream storage phases consume them.
- Add focused regression tests and technical documentation.

## Non-Goals

- Do not create controllers or endpoints.
- Do not modify Swagger/OpenAPI configuration.
- Do not change upload temporal behavior.
- Do not open transactions or persist data.
- Do not execute providers from the merge service.
- Do not execute `BuildAsync` from validation/merge code.
- Do not recalculate indexes outside the existing provider resolution point.
- Do not introduce repository changes unless an approved exception appears during implementation.
- Do not change public JSON contracts unless implementation evidence proves it is unavoidable.

## Repos and Responsibilities

| Repo | Responsibility for this SCRUM |
|---|---|
| DocuArchiCore | OpenSpec, tests, documentation and coordinator PR. |
| MiApp.Models | Internal models for ownership, merge result, warnings and validation state if existing models are insufficient. |
| MiApp.Services | CabinetIndexProviders merge, ownership policy and validation services. |
| DocuArchi.Api | DI modular registration only if new services need registration. No controllers/endpoints. |
| MiApp.DTOs | No planned change. Only touch if an existing external contract already requires it. |
| MiApp.Repository | No planned change. Only touch by approved exception and using DapperCrudEngine + QueryOptions. |

## Canonical Paths

Implementation must use the existing Cabinet Index Providers bounded context:

```text
MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
```

If DI changes are required:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

`Program.cs` may only call a high-level module extension if needed. Concrete `AddScoped`, `AddTransient`, `AddSingleton` or `AddHostedService` registrations must stay in the modular extension.

## Existing System Anchor

Known existing concepts from tests and documentation:

- `StorageContext.StorageCabinetIndexSeed`
- `StorageContext.CabinetIndexResolution`
- `StorageContext.StorageEffectiveCamposIndexacion`
- `StorageCabinetIndexResolution.Fields`
- `StorageCabinetIndexProviderPolicy.FieldOwnership`
- `CabinetIndexEffectiveFieldsService`
- `CabinetIndexFieldOwnershipPolicy`
- `CabinetIndexValidationService`
- `CabinetIndexResolutionPoint`

The implementation should prefer extending these components instead of creating a parallel merge pipeline.

## Official Flow

```text
RequestIndexSeed / existing request fields
  -> normalize seed fields
StorageCabinetIndexResolution.Fields
  -> normalize provider fields
StorageCabinetIndexProviderPolicy.FieldOwnership
  -> resolve ownership strategy per logical/physical field
CabinetIndexEffectiveFieldsService
  -> deterministic merge
  -> warnings and conflicts
  -> StorageContext.StorageEffectiveCamposIndexacion
CabinetIndexValidationService
  -> validate final effective fields
```

The merge service consumes an already-built provider resolution. It must not call provider `BuildAsync`.

## Ownership Strategies

Use or extend the existing strategy model to support:

| Strategy | Behavior |
|---|---|
| `FrontendOwned` | Keep seed/frontend value when provider also supplies the field; emit warning for attempted overwrite. |
| `ProviderOwned` | Provider value wins. |
| `ProviderOwnedWhenSourceExists` | Provider value wins only when provider supplies a non-empty source value; otherwise allowed seed fallback applies. |
| `SeedFallback` | Seed value may complete an empty provider field when the policy allows fallback. |
| `ConflictFail` | Critical conflict fails fast with a controlled validation error. |
| `ConflictWarnAndKeepFrontend` | Non-blocking conflict keeps frontend value and emits warning. |

## RADICACION Ownership Matrix

| Field | Required behavior |
|---|---|
| `ID_TIPODOCUMENTO` | `FrontendOwned` |
| `TIPODOCUMENTO` | `FrontendOwned` |
| `IdTipoDocumento` | `FrontendOwned` |
| `NombreTipoDocumento` | `FrontendOwned` |
| `ID_AREA` | `ProviderOwnedWhenSourceExists` |
| `ID_SERIE` | `ProviderOwnedWhenSourceExists` |
| `ID_SUB_SERIE` | `ProviderOwnedWhenSourceExists` |
| `NOMBREAREA` | `ProviderOwnedWhenSourceExists` |
| `NOMBRESERIE` | `ProviderOwnedWhenSourceExists` |
| `NOMBRESUBSERIE` | `ProviderOwnedWhenSourceExists` |

The field policy must be loaded from provider policy/catalog configuration or the existing policy mechanism. Do not hardcode RADICACION checks inside the generic merge algorithm.

## Merge Rules

1. Normalize seed fields and provider fields using stable field identity. Prefer logical name when available, otherwise physical column name.
2. Reject fields that have neither logical name nor physical column.
3. Reject duplicate seed/provider fields for the same identity unless an explicit policy defines how to resolve them.
4. For `FrontendOwned`, preserve seed value when provider value conflicts and emit a warning.
5. For `ProviderOwned`, use provider value.
6. For `ProviderOwnedWhenSourceExists`, use provider value when present; otherwise keep allowed seed value.
7. For `SeedFallback`, use seed only when provider has no value and fallback is explicitly allowed.
8. For `ConflictFail`, fail fast with a controlled validation error.
9. Build `StorageContext.StorageEffectiveCamposIndexacion` once with deterministic ordering.
10. Validate required fields and metadata compatibility after merge.

## Runtime Validation

Validation must cover:

- null seed or equivalent empty seed source;
- null resolution when provider resolution is expected;
- null `Fields`;
- field without logical name and without physical column;
- unknown ownership strategy;
- duplicate provider field;
- duplicate seed field;
- critical conflict without policy;
- empty effective result;
- required field missing or empty;
- value incompatible with cabinet metadata when metadata is available.

Validation errors must use existing storage/cabinet index error patterns where possible. If new error codes are needed, add them to the existing catalog rather than using raw strings.

## Observability

Log at `Information`:

- merge started;
- ownership policy loaded;
- merge completed.

Log at `Warning`:

- frontend-owned field protected;
- provider field ignored by policy;
- seed fallback used;
- optional field missing.

Log at `Error`:

- duplicate fields;
- missing required fields;
- invalid ownership policy;
- validation failure.

Minimum structured fields:

```text
requestId
usuarioId
providerName
cabinetName
sourceModule
seedFields
providerFields
effectiveFields
warningsCount
durationMs
errorCode
metaStatus
```

Never log tokens, passwords, connection strings, document contents, raw SQL or sensitive SQL values.

## API and Contract Impact

Expected impact: no public HTTP or JSON contract changes.

If implementation evidence proves API/controller changes are unavoidable, stop and update this design, spec and tasks before coding the API change. API changes must then follow `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger documentation, error catalog/factory and frontend contract documentation.

## Repository and Persistence Impact

Expected impact: none.

If persistence changes become unavoidable, they require explicit approval and must use `DapperCrudEngine + QueryOptions`, SQL parameters, internal typed results and repository tests. Repositories must not contain business rules or return `AppResponses<T>`.

## Documentation Plan

Create or update:

```text
Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-281-merge-validacion-campos-gobernados/
  01-Resumen.md
  02-Cambios-Tecnicos.md
  03-Funciones.md
  04-Contratos.md
  05-Pruebas.md
  06-Observabilidad.md
```

Also update Cabinet Index Provider architecture docs when behavior changes:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/README.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-281/
```

Do not create documents in repo root or directly under `Docs`.

## Test Strategy

Required focused tests under:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
```

Minimum cases:

- RADICACION preserves frontend `IdTipoDocumento`.
- RADICACION preserves frontend `NombreTipoDocumento`.
- RADICACION preserves physical fields `ID_TIPODOCUMENTO` and `TIPODOCUMENTO`.
- Provider completes area/serie/subserie when source value exists.
- Seed fallback completes allowed missing values.
- Required empty field fails validation.
- Duplicate physical/logical field fails with controlled error.
- Provider-wins behavior remains unchanged for non-RADICACION provider.
- Warning does not block when policy says warn and keep frontend.
- Validation service receives and validates effective fields, not raw provider fields.
- DI test if new services are registered.

Validation commands:

```powershell
openspec.cmd validate scrum-281-implementacion-validacion-campos-provide --strict
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CabinetIndexProviders"
```

E2E in `Tools/e2e-agent/` is not required if the change remains internal to merge/validation and does not alter API, frontend, StorageEngineV2 end-to-end behavior or persistence. If that boundary changes, execute E2E or document a formal technical justification.

## PR Composition Strategy

Strategy: multi_repo_independent

Reason: implementation likely spans service/model satellites plus coordinator tests/docs, but no public API contract or breaking sequence is expected.

Final integration PR: coordinator PR validates OpenSpec, tests and documentation after satellite implementation PRs exist.

Full reconstruct policy: run reconstruct/check only before publish if satellite implementation diffs exist.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | compatible model/policy support if required | build + focused tests | none | no API/JSON break |
| 2 | MiApp.Services | merge, ownership and validation behavior | build + CabinetIndexProviders tests | MiApp.Models if changed | tests green |
| 3 | DocuArchi.Api | DI modular registration only if required | build + DI tests | MiApp.Services if changed | no controller/endpoint diff |
| 4 | DocuArchiCore | OpenSpec, tests and docs | OpenSpec strict + focused tests | implementation PRs | architecture review passed |

## Architecture Review Gate

Before `opsxj:orchestrate:publish`:

- run backend architecture review against the final implementation diff;
- write `architecture-review.json` tied to current HEAD;
- resolve blocking findings;
- confirm no endpoint, JSON, SQL/persistence or direct `Program.cs` DI drift was introduced.
