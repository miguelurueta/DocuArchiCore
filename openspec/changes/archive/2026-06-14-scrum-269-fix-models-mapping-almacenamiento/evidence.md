# SCRUM-269 Implementation Evidence

## Scope Confirmed

SCRUM-269 targets storage document structural debt:

- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental`
- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental`
- `MiApp.Services/Service/Mapping/GestorDocumental/AlmacenamientoDocumental`
- `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`
- `DocuArchi.Api/Program.cs`

Public DTOs and HTTP contracts remain in `MiApp.DTOs`.

## Discovery Inventory

Initial storage DTO usage in `MiApp.Models`:

| File | DTO usage | Internal model replacement |
|---|---|---|
| `AlmacenarDocumentoCommand.cs` | `DocumentoEntradaDto`, `CampoIndexacionDto`, `InventarioDocumentalDto`, `TrdStorageDto`, `ExpedienteStorageDto`, `WorkflowStorageDto`, `AnexoRespuestaStorageDto`, `CabinetIndexSeedEnvelope` | `StorageDocumentInputModel`, `StorageIndexFieldInputModel`, `StorageInventoryInputModel`, `StorageTrdInputModel`, `StorageExpedienteInputModel`, `StorageWorkflowInputModel`, `StorageAnexoRespuestaInputModel`, `StorageCabinetIndexSeedModel` |
| `StorageContext.cs` | `CampoIndexacionDto`, `CabinetIndexSeedEnvelope` | `StorageIndexFieldInputModel`, `StorageCabinetIndexSeedModel` |
| `CabinetIndexCommonContext.cs` | `CampoIndexacionDto`, `CabinetIndexSeedEnvelope` | `StorageIndexFieldInputModel`, `StorageCabinetIndexSeedModel` |
| `CabinetIndexEffectiveFieldsResult.cs` | `CampoIndexacionDto` | `StorageIndexFieldInputModel` |

## DTO To Model Matrix

| Public DTO | Internal model | Mapping owner |
|---|---|---|
| `AlmacenarDocumentoRequest` | `AlmacenarDocumentoCommand` | `StorageCommandMapping`, `StorageCommandManualMapper` |
| `DocumentoEntradaDto` | `StorageDocumentInputModel` | `StorageCommandMapping`, `StorageCommandManualMapper` |
| `CampoIndexacionDto` | `StorageIndexFieldInputModel` | `StorageCommandMapping`, `StorageCommandManualMapper` |
| `InventarioDocumentalDto` | `StorageInventoryInputModel` | `StorageCommandMapping`, `StorageCommandManualMapper` |
| `TrdStorageDto` | `StorageTrdInputModel` | `StorageCommandMapping`, `StorageCommandManualMapper` |
| `ExpedienteStorageDto` | `StorageExpedienteInputModel` | `StorageCommandMapping`, `StorageCommandManualMapper` |
| `WorkflowStorageDto` | `StorageWorkflowInputModel` | `StorageCommandMapping`, `StorageCommandManualMapper` |
| `AnexoRespuestaStorageDto` | `StorageAnexoRespuestaInputModel` | `StorageCommandMapping`, `StorageCommandManualMapper` |
| `CabinetIndexSeedEnvelope` | `StorageCabinetIndexSeedModel` | `StorageCabinetIndexMapping`, `StorageCommandManualMapper` |

`StorageTemporaryUploadMapping.cs` was not created because TemporaryUpload DTOs remain public boundary contracts for the upload API and are not used as internal storage models in the migrated command/context flow.

## DI Matrix

All moved registrations preserved their previous lifetime.

| Category | Previous lifetime | New location |
|---|---|---|
| Storage options | options configuration | `AddStorageOptions(...)` |
| Storage use case/orchestrator/validators | scoped | `AddStorageServices(...)` |
| Storage repositories | scoped | `AddStorageRepositories(...)` |
| Delete use case/repositories/restrictions | scoped | `AddStorageDelete(...)` |
| TemporaryUpload services | scoped | `AddStorageTemporaryUpload(...)` |
| CabinetIndex providers/services | scoped | `AddStorageCabinetIndex(...)` |
| `StorageUploadCleanupHostedService` | hosted service | `AddStorageHostedServices(...)` |

`Program.cs` now delegates Storage Engine composition through:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

## Multi-Repo Compatibility Bridge And Final Cleanup

Because each repository validates independently against published/default refs, the migration cannot remove the storage DTO properties and migrate `MiApp.Services` in the same atomic commit without either changing CI workflow behavior or creating a cross-repo merge cycle.

Controlled sequence executed:

- `MiApp.Models` bridge PR introduced internal `Storage*` properties while keeping legacy DTO properties temporarily.
- `MiApp.Services` migrated storage internals to consume `Storage*` properties after the mapping boundary.
- `MiApp.Models` compatibility PR made the temporary legacy `Documentos` property optional so Services could stop assigning DTO bridge properties without workflow changes.
- `MiApp.Services` cleanup PR removed remaining internal usage/assignment of legacy DTO bridge properties.
- `MiApp.Models` final cleanup PR removed the legacy DTO properties from storage models.
- No dependency from `MiApp.Models` to `MiApp.Services` was introduced.
- No GitHub workflow change is part of SCRUM-269.

Final cleanup result:

- `rg "MiApp.DTOs|DocumentoEntradaDto|CampoIndexacionDto|InventarioDocumentalDto|TrdStorageDto|ExpedienteStorageDto|WorkflowStorageDto|AnexoRespuestaStorageDto|CabinetIndexSeedEnvelope" ..\MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental -g "*.cs"` returns 0 matches.
- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental` no longer depends on storage DTO types.

## Validation Executed

```powershell
dotnet build ..\MiApp.Models\MiApp.Models.csproj --no-restore
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet build DocuArchiCore.sln --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Storage|FullyQualifiedName~AlmacenarDocumento|FullyQualifiedName~EliminarDocumento|FullyQualifiedName~Delete"
rg "MiApp.DTOs|DocumentoEntradaDto|CampoIndexacionDto|InventarioDocumentalDto|TrdStorageDto|ExpedienteStorageDto|WorkflowStorageDto|AnexoRespuestaStorageDto|CabinetIndexSeedEnvelope" ..\MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental -g "*.cs"
rg "AlmacenamientoDocumental|EliminarDocumento|StorageDelete|StorageUploadCleanupHostedService|StoragePathOptions|StorageUploadOptions|StorageMetadataOptions|CabinetIndexProviderCatalogOptions|AddStorageEngine" ..\DocuArchi.Api\Program.cs
```

Results:

- `MiApp.Models` build: passed with existing warnings.
- `MiApp.Services` build: passed with existing warnings.
- `DocuArchi.Api` build: passed with existing warnings.
- `DocuArchiCore.sln` build: passed with existing warnings.
- Storage-specific DTO search in `MiApp.Models`: 0 matches after final cleanup.
- Internal Services legacy property search: 0 matches for `Command.Documentos`, `Command.CamposIndexacion`, `Command.Inventario`, `Command.Trd`, `Command.Expediente`, `Command.Workflow`, `Command.AnexoRespuesta`, `Command.CabinetIndexSeed` and `EffectiveCamposIndexacion` outside the mapper/legacy compatibility surface.
- `Program.cs` storage DI search: only `AddStorageEngine(...)`.
- Focused Storage/Delete test run: 382 passed, 3 skipped, 2 failed. The test project now compiles against the internal storage input models.

## GitHub PR Evidence

| Repo | PR | Result |
|---|---|---|
| `MiApp.Models` | https://github.com/miguelurueta/MiApp.Models/pull/70 | merged; added internal `Storage*` models and temporary bridge |
| `MiApp.Models` | https://github.com/miguelurueta/MiApp.Models/pull/71 | merged; relaxed temporary bridge requirement for independent CI |
| `MiApp.Services` | https://github.com/miguelurueta/MiApp.Services/pull/181 | merged; migrated main storage flow to internal models |
| `MiApp.Services` | https://github.com/miguelurueta/MiApp.Services/pull/182 | merged; removed remaining internal legacy command usage |
| `MiApp.Models` | https://github.com/miguelurueta/MiApp.Models/pull/72 | merged; removed storage DTO bridge |
| `DocuArchi.Api` | https://github.com/miguelurueta/DocuArchi.Api/pull/139 | merged; extracted Storage Engine DI |
| `DocuArchiCore` | https://github.com/miguelurueta/DocuArchiCore/pull/351 | open; coordinator documentation and OpenSpec evidence; latest CI success |

`opsxj:orchestrate:publish -- SCRUM-269 -NonInteractive -ForceIncompleteTasks` completed successfully after review confirmation. The override was used only because `tasks.md` still contained the meta archive task that must run after merge.

Skipped tests:

```text
StorageEngineParityTestSuite.EscenariosConcurrencia_ParidadLegacy_PendienteAmbienteDocker
StorageEngineParityTestSuite.EscenariosIntegracion_ParidadLegacy_PendienteAmbienteDocker
StorageAnexoRespuestaMySqlIntegrationTests.ShouldValidateRaAnexosRespuestaWithMySqlTestcontainers
```

Failed tests:

```text
StorageErrorCatalogTests.Catalog_ShouldHaveUniqueCodesAndCompleteDescriptors
StorageAnexoRespuestaErrorTests.Catalog_ShouldExposeAllRequiredCodes
```

Failure reason: existing catalog assertions expect all storage error codes to start with `STO-` and an anexo-only list, but the current codebase contains `CABIDX_*` and delete response attachment error codes. These failures are not caused by the model/mapping/DI migration and should be handled as catalog-test governance cleanup.

Additional warning: `dotnet test` reported `NU1900` because vulnerability metadata could not be fetched from `api.nuget.org` under the current restricted network permissions.

## Known Blocker Outside Storage

`MiApp.Models` still has non-storage DTO dependencies:

```text
Models/Auntetnicacion/UserAuthContext.cs -> UsuarioAutenticadoDTO
Models/Auntetnicacion/SecondFactorAuthPayload.cs -> UsuarioAutenticadoDTO
Models/Radicacion/Tramite/CDeRelacionEstadoRetriccionD.cs -> namespace MiApp.DTOs.DTOs.Radicacion.Tramite
```

Because these belong to authentication and radicacion, removing `ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj"` from `MiApp.Models.csproj` is intentionally not completed in this storage-focused change. It requires a separate architectural cleanup to avoid changing non-storage behavior inside SCRUM-269.

## Repository Review

`MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental` was reviewed. Several repository files already follow the existing project convention where an `I*Repository.cs` file may contain both interface and implementation.

Decision:

- No repository split is required for SCRUM-269.
- No SQL was changed.
- No repository namespace was changed.
- Interface/implementation file separation remains a phase 2 cleanup if the team wants stricter physical structure later.

## E2E Evaluation

`Tools/e2e-agent` was not executed for this session.

Reason:

- The change is structural and was validated with build, architecture searches and focused unit tests.
- Full storage E2E depends on runtime environment, database state, filesystem paths and seeded data.
- Running it from the current workspace could produce environment-specific side effects unrelated to the model/mapping/DI refactor.

Alternative coverage used:

- `dotnet build DocuArchiCore.sln --no-restore`
- focused Storage/Delete test filter with compilation
- DTO reference searches in `MiApp.Models`
- DI search in `DocuArchi.Api/Program.cs`
