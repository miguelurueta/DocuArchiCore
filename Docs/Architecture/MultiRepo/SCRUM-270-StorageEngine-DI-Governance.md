# SCRUM-270 - Storage Engine DI Governance

## Objetivo

Centralizar la composicion de dependencias de Storage Engine en:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

mediante:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

`Program.cs` debe operar como bootstrap de alto nivel. Los registros directos de `AlmacenamientoDocumental`, `EliminarDocumento`, `TemporaryUpload`, `CabinetIndex`, restricciones delete, hosted services u options exclusivos de Storage Engine no deben agregarse directamente en `Program.cs`.

## Estado validado

La auditoria inicial del SCRUM-270 confirma:

- `Program.cs` ya invoca `builder.Services.AddStorageEngine(builder.Configuration);`.
- `Program.cs` no contiene registros directos de `AlmacenamientoDocumental`, `EliminarDocumento`, `StorageDelete`, `TemporaryUpload`, `CabinetIndex`, `StorageUploadCleanupHostedService` ni `Configure<Storage...`.
- `StorageServiceCollectionExtensions.cs` ya contiene `AddStorageEngine(...)` y agrupa options, delete, services, repositories, temporary upload, cabinet index y hosted services.
- La deuda observada en `Program.cs` sobre registros repetidos de Editor queda fuera del alcance de SCRUM-270.

## Regla multi-repo

Todo cambio futuro que agregue servicios, repositorios, reglas, validators, hosted services u options de Storage Engine debe modificar el repo `DocuArchi.Api` en la extension oficial:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

No se permite registrar componentes de Storage Engine directamente en:

```text
DocuArchi.Api/Program.cs
```

## Matriz DI validada

| Servicio | Implementacion | Lifetime Antes | Lifetime Despues | Metodo Destino |
|---|---|---|---|---|
| `IAlmacenarDocumentoUseCase` | `AlmacenarDocumentoUseCase` | Scoped | Scoped | `AddStorageServices` |
| `IDocumentStorageOrchestrator` | `DocumentStorageOrchestrator` | Scoped | Scoped | `AddStorageServices` |
| `IStorageTransactionCoordinator` | `StorageTransactionCoordinator` | Scoped | Scoped | `AddStorageServices` |
| `IStorageValidationPipeline` | `StorageValidationPipeline` | Scoped | Scoped | `AddStorageServices` |
| `IStorageValidator` | Storage validators | Scoped | Scoped | `AddStorageServices` |
| `IStoragePathResolver` | `StoragePathResolver` | Scoped | Scoped | `AddStorageServices` |
| `IStorageFolderLegacyPolicy` | `StorageFolderLegacyPolicy` | Scoped | Scoped | `AddStorageServices` |
| `IStorageRouteRepository` | `StorageRouteRepository` | Scoped | Scoped | `AddStorageRepositories` |
| `IStorageDbCompensationRepository` | `StorageDbCompensationRepository` | Scoped | Scoped | `AddStorageRepositories` |
| `IStorageDescriptorCatalogRepository` | `StorageDescriptorCatalogRepository` | Scoped | Scoped | `AddStorageRepositories` |
| `IStorageExtensionRepository` | `StorageExtensionRepository` | Scoped | Scoped | `AddStorageRepositories` |
| `IEliminarDocumentoUseCase` | `EliminarDocumentoUseCase` | Scoped | Scoped | `AddStorageDelete` |
| `IStorageDeleteLookupRepository` | `StorageDeleteLookupRepository` | Scoped | Scoped | `AddStorageDelete` |
| `IStorageDeleteWriteRepository` | `StorageDeleteWriteRepository` | Scoped | Scoped | `AddStorageDelete` |
| `IStorageDeleteTransactionCoordinator` | `StorageDeleteTransactionCoordinator` | Scoped | Scoped | `AddStorageDelete` |
| `IStorageDeleteOrchestrator` | `StorageDeleteOrchestrator` | Scoped | Scoped | `AddStorageDelete` |
| `IStorageDeletePhysicalExecutor` | `StorageDeletePhysicalExecutor` | Scoped | Scoped | `AddStorageDelete` |
| `IStorageDeleteRestrictionPipeline` | `StorageDeleteRestrictionPipeline` | Scoped | Scoped | `AddStorageDelete` |
| `IStorageDeleteRestriction` | Delete restriction rules | Scoped | Scoped | `AddStorageDelete` |
| `IStorageLargeUploadService` | `StorageLargeUploadService` | Scoped | Scoped | `AddStorageTemporaryUpload` |
| `IStorageUploadCleanupService` | `StorageUploadCleanupService` | Scoped | Scoped | `AddStorageTemporaryUpload` |
| `ICabinetIndexResolutionPoint` | `CabinetIndexResolutionPoint` | Scoped | Scoped | `AddStorageCabinetIndex` |
| `StorageUploadCleanupHostedService` | Hosted service | Singleton | Singleton | `AddStorageHostedServices` |
| `StoragePathOptions` | Configuration binding | Options pattern | Options pattern | `AddStorageOptions` |
| `StorageUploadOptions` | Configuration binding | Options pattern | Options pattern | `AddStorageOptions` |
| `StorageMetadataOptions` | Configuration binding | Options pattern | Options pattern | `AddStorageOptions` |
| `CabinetIndexProviderCatalogOptions` | Configuration binding | Options pattern | Options pattern | `AddStorageOptions` |

## Orden obligatorio

El orden de `IStorageValidator` y `IStorageDeleteRestriction` debe preservarse porque la enumeracion por interfaz participa en el comportamiento funcional.

Delete restrictions esperadas:

```text
DeleteDocumentExistsRule
DeleteAlreadyRemovedRule
DeleteSharedDocumentRule
DeleteProductionRadicadoRule
DeleteOwnershipRule
DeleteDocuarchiGabinetePermissionRule
DeleteWorkflowStateRule
DeleteRadicadoInventarioRule
DeleteExpedienteStateRule
DeleteSignedDocumentRule
DeleteSignedVersionsRule
DeleteSnapshotConsistencyRule
```

## Validaciones ejecutadas

```powershell
rg "AlmacenamientoDocumental|EliminarDocumento|StorageDelete|TemporaryUpload|CabinetIndex|StorageUploadCleanupHostedService|Configure<Storage" ..\DocuArchi.Api\Program.cs
```

Resultado: sin coincidencias.

```powershell
openspec.cmd validate scrum-270-fix-di-almacenamiento-eliminar --strict
```

Resultado: valido.

Se agrego prueba de descriptors:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngineDependencyInjectionTests.cs
```

La prueba valida registros, lifetimes, orden de validators/restrictions y ausencia de registros directos en `Program.cs` sin resolver servicios ni tocar DB/filesystem.

## Validacion de tests

La ejecucion focal obligatoria:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~StorageDelete|FullyQualifiedName~DeleteDocumento|FullyQualifiedName~EliminarDocumento|FullyQualifiedName~AlmacenarDocumento|FullyQualifiedName~Storage"
```

resultado SCRUM-270:

```text
310 superadas
3 omitidas
0 fallas
```

Para habilitar esta validacion se alinearon tests internos de Storage con los nombres actuales del modelo interno `AlmacenarDocumentoCommand`:

```text
StorageDocumentos
StorageCamposIndexacion
StorageInventario
StorageTrd
StorageExpediente
StorageWorkflow
StorageAnexoRespuesta
StorageCabinetIndexSeed
```

Los DTOs publicos mantienen sus nombres contractuales sin prefijo `Storage`.

## Guard futuro

Puede activarse un guard `program_no_storage_di` despues de confirmar el cierre de SCRUM-270. La regla debe permitir:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

y bloquear registros directos de Storage Engine en `Program.cs`.
