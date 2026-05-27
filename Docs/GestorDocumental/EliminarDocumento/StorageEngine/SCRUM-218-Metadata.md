# SCRUM-218 - Metadata

- Ticket: `SCRUM-218`
- Tema: `IMPLEMENTACION-ORCHESTADOR-ELIMINAR-BD-DOCUMENTO`
- Change OpenSpec: `scrum-218-implementacion-orchestador-eliminar-bd-d`
- Dominio: `GestorDocumental/EliminarDocumento/StorageEngine`
- Tipo de cambio: `Implementación fase transaccional DB`

## Componentes

- `StorageDeleteOrchestrator`
- `StorageDeleteTransactionCoordinator`
- `StorageDeleteWriteRepository`
- `StorageDeleteMutationReport`
- `StorageDeleteTransactionResult`

## Compatibilidad

- Endpoint/controller: `sin cambios de contrato`
- `RestrictionPipeline`: `sin cambios de orden ni semántica`
- Regla de no ambigüedad:
  - primero global/module restrictions
  - luego fase DB transaccional
  - fase física fuera de alcance SCRUM-218

## Source-of-truth

- `StorageDeleteSnapshot` construido en pipeline de restricciones.
- Coordinator no reconstruye snapshot.

## Códigos DB-phase

- `DELETE_DB_OK`
- `DELETE_ALREADY_REMOVED`
- `DELETE_DB_LOCK_FAILED`
- `DELETE_DB_CONCURRENCY_CONFLICT`
- `DELETE_DB_INCONSISTENT_STATE`
- `DELETE_DB_MUTATION_FAILED`
- `DELETE_DB_ROLLBACK_FAILED`

## Persistencia afectada

- `DELETE` en tabla gabinete dinámico (`ID`)
- `UPDATE disco_detalle.NUMERO_IMAGENES`
- `INSERT logdocuarchi`

## Side effects físicos

- `No` en SCRUM-218.

## Repos impactados

- `MiApp.Models`
- `MiApp.Repository`
- `MiApp.Services`
- `DocuArchi.Api`
- `DocuArchiCore` (tests + docs + OpenSpec tasks)
