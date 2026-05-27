# SCRUM-218 - Implementación Orquestador Eliminar BD (StorageEngine)

## Objetivo

Implementar la fase transaccional DB para eliminación documental después del `RestrictionPipeline`, sin ejecutar fase física y sin romper el contrato del endpoint existente.

## Componentes nuevos

### Orquestación DB (Services)

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Orchestrator/IStorageDeleteOrchestrator.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Orchestrator/StorageDeleteOrchestrator.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/IStorageDeleteTransactionCoordinator.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`

### Repositorio de escritura (Repository)

- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs`
  - `LockDocumentAsync(...)`
  - `LockDiskAsync(...)`
  - `DeleteDocumentAsync(...)`
  - `UpdateDiskUsageAsync(...)`
  - `InsertDeleteLogAsync(...)`

### Contratos de salida (Models)

- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteMutationReport.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteTransactionResult.cs`

## Integración en flujo existente

### UseCase actualizado

- Archivo: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`
- Antes:
  - ejecutaba restricciones y retornaba `DELETE_NOT_IMPLEMENTED`.
- Ahora:
  1. construye `StorageDeleteRestrictionContext`
  2. ejecuta `IStorageDeleteRestrictionPipeline`
  3. si pasa reglas, ejecuta `IStorageDeleteOrchestrator` (fase DB)
  4. retorna `success=true` cuando commit DB es exitoso
  5. mapea códigos DB-phase a `meta.status` (`business` o `error`)

### DI actualizado

- Archivo: `DocuArchi.Api/Program.cs`
- Registros agregados:
  - `IStorageDeleteWriteRepository -> StorageDeleteWriteRepository`
  - `IStorageDeleteTransactionCoordinator -> StorageDeleteTransactionCoordinator`
  - `IStorageDeleteOrchestrator -> StorageDeleteOrchestrator`

## Secuencia transaccional DB implementada

1. validar `context` y `snapshot` (source-of-truth del pipeline)
2. abrir conexión por alias y transacción `IsolationLevel.Serializable`
3. lock del documento en tabla gabinete (`FOR UPDATE`)
4. lock de `disco_detalle` por gabinete+disco (`FOR UPDATE`)
5. validar que `NUMERO_IMAGENES` no quede negativo
6. `DELETE` en tabla gabinete por `ID`
7. `UPDATE disco_detalle.NUMERO_IMAGENES`
8. `INSERT` auditoría en `logdocuarchi`
9. `COMMIT`
10. construir `StorageDeleteMutationReport` (`dbCommitSuccess=true`, `readyForPhysicalPhase=true`)

## Códigos funcionales DB-phase

- `DELETE_DB_OK`
- `DELETE_ALREADY_REMOVED`
- `DELETE_DB_LOCK_FAILED`
- `DELETE_DB_CONCURRENCY_CONFLICT`
- `DELETE_DB_INCONSISTENT_STATE`
- `DELETE_DB_MUTATION_FAILED`
- `DELETE_DB_ROLLBACK_FAILED`

## Política de no ambigüedad

- No se cambia orden ni semántica de reglas en `RestrictionPipeline`.
- No se duplican reglas de ownership/workflow/firma/radicado en coordinator.
- La fase DB se ejecuta solo cuando `restrictionResult.CanDelete == true`.
- No se ejecuta fase física en SCRUM-218.

## Reutilización aplicada

- `IDbConnectionFactory` para conexión y transacción.
- `IDapperCrudEngine + QueryOptions` para lock/delete/update.
- `ILogDocuarchiRepository` para auditoría transaccional.
- `StorageDeleteSnapshot` existente como source-of-truth.

## Alcance fuera de este ticket

- no elimina archivos físicos (`DIG/XML/FXL`)
- no compensa fallos post-commit físicos
- no cambia contrato HTTP ni ruta del controller
