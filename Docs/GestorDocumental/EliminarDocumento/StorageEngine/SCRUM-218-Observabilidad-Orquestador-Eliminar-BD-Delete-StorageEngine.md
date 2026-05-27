# SCRUM-218 - Observabilidad Orquestador Eliminar BD (StorageEngine)

## Objetivo de observabilidad

Trazar claramente la fase transaccional DB de eliminación, separando:

- validaciones/restricciones (pre-gate)
- mutaciones DB (coordinator)
- handoff a fase física (sin ejecutar físico en este ticket)

## Eventos de log implementados

### `Information`

- inicio de orquestador DB:
  - `requestId`, `idAlmacen`, `gabinete`
- inicio de transacción DB
- commit exitoso DB
- fin de orquestador con `success/code`

### `Error`

- fallo de mutación transaccional
- fallo de rollback

## Campos mínimos recomendados

- `requestId`
- `idAlmacen`
- `nombreGabinete`
- `usuarioId`
- `sourceModule`
- `disco`
- `paginasLiberadas`
- `code` (`DELETE_DB_*`)
- `rowsAffected` por paso

## Correlación de fases

1. `DeleteDocumentoController` asigna `requestId`
2. `EliminarDocumentoUseCase` ejecuta restricciones
3. `StorageDeleteOrchestrator` inicia fase DB
4. `StorageDeleteTransactionCoordinator` ejecuta mutaciones
5. `StorageDeleteMutationReport` deja `readyForPhysicalPhase=true`

## Límites explícitos SCRUM-218

- no log de eliminación física (aún no aplica)
- no compensación post-commit física
- no recalculo de snapshot dentro del coordinator
