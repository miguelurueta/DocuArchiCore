# 16 - Gobernanza DI de EliminarDocumento en Storage Engine

## Regla oficial

`EliminarDocumento` forma parte del bounded context operativo de Storage Engine. Su composicion de dependencias debe vivir en:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs
```

mediante:

```csharp
builder.Services.AddStorageEngine(builder.Configuration);
```

No se deben agregar registros directos de delete documental en `Program.cs`.

## Registros cubiertos

El metodo `AddStorageDelete()` debe contener:

- `IEliminarDocumentoUseCase`
- `IStorageDeleteLookupRepository`
- `IStorageDeleteWriteRepository`
- `IWorkflowDeleteRelationRepository`
- `IStorageDeleteCompensationRepository`
- `IStorageDeleteTransactionCoordinator`
- `IStorageDeleteOrchestrator`
- `IStorageDeletePhysicalExecutor`
- `IStorageDeleteCompensationService`
- `IStorageDeleteAuditService`
- `IWorkflowDeleteRelationResolver`
- `IStorageDeleteRestrictionDataProvider`
- `IDeleteOverridePolicy`
- `IStorageDeleteRestrictionPipeline`
- reglas `IStorageDeleteRestriction`

## Orden funcional de reglas

El orden de registro de `IStorageDeleteRestriction` es contractual para el pipeline. El orden esperado es:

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

## Validacion

La prueba `StorageEngineDependencyInjectionTests` valida:

- presencia de los servicios principales de delete;
- lifetime `Scoped` en servicios y reglas;
- orden exacto de `IStorageDeleteRestriction`;
- ausencia de registros directos de delete documental en `Program.cs`.

La prueba es de descriptors. No ejecuta reglas, no toca DB y no toca filesystem.

## Restricciones

SCRUM-270 no modifica:

- `DeleteDocumentoController`
- `EliminarDocumentoUseCase`
- `StorageDeleteTransactionCoordinator`
- `StorageDeleteRestrictionPipeline`
- `StorageDeletePhysicalExecutor`
- repositorios delete
- SQL
- contratos HTTP/JSON
- feature flags
