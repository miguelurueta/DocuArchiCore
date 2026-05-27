# SCRUM-227 - Observabilidad Cierre Brechas Transaccionales Delete (StorageEngine)

## Objetivo

Dejar trazabilidad de la fase DB de delete al cerrar brechas de paridad (inventario, índice, expediente/unidad y carpeta de disco).

## Eventos clave

### Information

- inicio de transacción DB delete
- commit exitoso
- paso de mutación ejecutado (`update_disk`, `update_disk_folder_pages`, `annul_inventario`, `delete_indice`, `update_expediente_*`, `update_unidad_*`)

### Warning

- relación opcional no encontrada (inventario/expediente/unidad)
- mutación opcional con `rowsAffected=0` en escenarios permitidos

### Error

- lock fallido
- inconsistencia de contadores negativos
- conflicto de concurrencia (`rowsAffected != 1` en paso crítico)
- rollback fallido

## Campos mínimos sugeridos en logs

- `requestId`
- `idAlmacen`
- `nombreGabinete`
- `sourceModule`
- `mutationStep`
- `rowsAffected`
- `rollbackExecuted`
- `durationMs`

## Códigos funcionales DB-phase relevantes

- `DELETE_ALREADY_REMOVED`
- `DELETE_DB_LOCK_FAILED`
- `DELETE_DB_CONCURRENCY_CONFLICT`
- `DELETE_DB_INCONSISTENT_STATE`
- `DELETE_DB_MUTATION_FAILED`
- `DELETE_DB_ROLLBACK_FAILED`

## Evidencia operacional

- `StorageDeleteMutationReport.RowsAffected` refleja ejecución por paso.
- `DbCommitSuccess=true` y `ReadyForPhysicalPhase=true` al finalizar fase DB.
