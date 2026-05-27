## Context

- Jira issue key: `SCRUM-227`
- Jira summary: `CIERRE-BRECHAS-TRANSACCIONALES-ORCHESTADOR-DB-ELIMINAR-DOCUMENTO`
- Jira URL: `https://contasoftcompany.atlassian.net/browse/SCRUM-227`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-218-Pendientes-Orquestador-Eliminar-BD-Delete-StorageEngine.md`

## Problem Statement

La fase DB implementada en SCRUM-218 deja brechas frente a la paridad alta/delete:

- no se ajusta `disco_detalle.NUMPAG_CARP`
- no se resuelve política de inventario (`registro_producion_documental`)
- no se limpia índice electrónico (`ra_cert_indice_expediente`)
- no se revierte estado de expediente/unidad para folios
- no hay matriz explícita de orden de ejecución y locking para estos pasos

Esto afecta consistencia transaccional y complica cierre operativo del delete antes de fase física.

## Design Goals

- Cerrar brechas de paridad DB entre alta y eliminación sin cambiar contrato API.
- Ejecutar nuevas mutaciones en una única transacción con rollback total.
- Mantener separación de responsabilidades:
  - `RestrictionPipeline`: reglas funcionales/gatekeeper
  - `TransactionCoordinator`: atomicidad DB
  - fase física: fuera de este ticket
- Evitar ambigüedad con reglas existentes por módulo (`GD_PRODUCCION`, `WORKFLOW`, `DA_CONSULTA_LIBRE`).

## Non-Goals

- No ejecutar delete físico de archivos.
- No modificar endpoint/controller ni `AppResponses`.
- No reimplementar reglas existentes del pipeline.
- No revertir `system1.proxid`.

## Architecture Impact

### Servicios (MiApp.Services)

- Editar:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Orchestrator/StorageDeleteOrchestrator.cs`
- Objetivo:
  - extender secuencia transaccional para cubrir inventario, índice, expediente y unidad
  - preservar mapeo de códigos funcionales DB-phase

### Repositorios (MiApp.Repository)

- Editar:
  - `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs`
- Objetivo:
  - agregar contratos/mutaciones faltantes reutilizando `DapperCrudEngine + QueryOptions`
  - no introducir consultas SQL manuales fuera del patrón

### Modelos (MiApp.Models)

- Evaluar ajuste mínimo de:
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteMutationReport.cs`
- Objetivo:
  - incluir ids/flags necesarios para handoff consistente a fase física

## Execution Order and Anti-Ambiguity

Para evitar cruces con restricciones funcionales:

1. `RestrictionPipeline` completa evaluación y decide `CanDelete`.
2. Si `CanDelete=true`, inicia coordinator DB.
3. Coordinator solo valida precondiciones técnicas (snapshot/locks/rows).
4. Coordinator no duplica reglas de ownership/firma/workflow state.

## Transactional Sequence (Target)

1. Abrir transacción (`Serializable`).
2. Lock documento en gabinete.
3. Lock `disco_detalle`.
4. Resolver vínculo de inventario.
5. Mutar delete principal (gabinete) y contadores disco (`NUMERO_IMAGENES`, `NUMPAG_CARP`).
6. Aplicar política inventario (default: anulación).
7. Limpiar índice electrónico relacionado.
8. Revertir contadores expediente/unidad según tipo.
9. Registrar log de eliminación.
10. Validar no-negatividad final.
11. Commit y construir `StorageDeleteMutationReport`.
12. Cualquier error previo a commit => rollback total.

## Lock Order Policy

Orden obligatorio y estable:

1. documento gabinete
2. `disco_detalle`
3. inventario/producción
4. `expediente_archivo`
5. `unidad_conservacion`
6. `ra_cert_indice_expediente`
7. tablas de versiones (si aplica en esta fase)

## Table/Field Policies

- `system1.proxid`: no revertir.
- `disco_detalle.NUMERO_IMAGENES`: nunca negativo.
- `disco_detalle.NUMPAG_CARP`: nunca negativo y coherente con política legacy.
- `registro_producion_documental`: default anulación controlada, no hard-delete por defecto.
- `ra_cert_indice_expediente`: eliminación por vínculo real de inventario.
- `logdocuarchi`: conservar histórico e insertar evento de eliminación.

## Error and Observability Model

- Códigos esperados:
  - `DELETE_ALREADY_REMOVED`
  - `DELETE_DB_LOCK_FAILED`
  - `DELETE_DB_CONCURRENCY_CONFLICT`
  - `DELETE_DB_MUTATION_FAILED`
  - `DELETE_DB_ROLLBACK_FAILED`
  - `DELETE_DB_INCONSISTENT_STATE`
- Logs estructurados mínimos:
  - `requestId`, `sourceModule`, `nombreGabinete`, `idAlmacen`, `mutationStep`, `rowsAffected`, `durationMs`, `rollbackExecuted`

## Technical Documentation to Update

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-218-Implementacion-Orquestador-Eliminar-BD-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-218-Pruebas-Orquestador-Eliminar-BD-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-218-Observabilidad-Orquestador-Eliminar-BD-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-218-Metadata.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-218-Pendientes-Orquestador-Eliminar-BD-Delete-StorageEngine.md`

## Approach

- Refinar `spec.md` con requisitos verificables por capacidad.
- Refinar `tasks.md` en pasos ejecutables por componente/repositorio.
- Validar con `openspec.cmd validate scrum-227-cierre-brechas-transaccionales-orchestad`.
