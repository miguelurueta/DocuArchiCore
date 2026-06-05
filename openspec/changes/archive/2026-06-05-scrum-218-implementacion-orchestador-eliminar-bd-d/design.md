## Context

- Jira issue key: `SCRUM-218`
- Jira summary: `IMPLEMENTACION-ORCHESTADOR-ELIMINAR-BD-DOCUMENTO`
- Jira URL: `https://contasoftcompany.atlassian.net/browse/SCRUM-218`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

Se requiere implementar el orquestador transaccional de eliminacion DB (fase atomica) para Delete StorageEngineV2, consumiendo snapshot ya validado y respetando la separacion de fases: validacion -> mutacion DB -> fase fisica posterior.

El riesgo principal es introducir ambiguedad funcional con reglas ya existentes o mezclar responsabilidades de fase fisica dentro de la fase DB.

## Design Goals

- Implementar `StorageDeleteTransactionCoordinator` con atomicidad DB real.
- Ejecutar mutaciones DB en una transaccion unica con rollback total ante fallo.
- Mantener `RestrictionPipeline` como gatekeeper previo obligatorio.
- Generar `StorageDeleteMutationReport` como handoff oficial para fase fisica.
- Reusar componentes existentes sin duplicar logica de negocio.
- Asegurar observabilidad por fase y `requestId`.

## Non-Goals

- No ejecutar eliminacion fisica de archivos/XML/FXL.
- No implementar compensacion fisica post-commit en este ticket.
- No cambiar endpoint/controller ni contrato HTTP.
- No reimplementar reglas de restriccion ni snapshot builder.

## Current Architecture (Baseline)

- Validacion/gatekeeper ya existente:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/*`
- Snapshot/source-of-truth previo (fase anterior):
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/*`
- Use case actual:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`
- DI API:
  - `DocuArchi.Api/Program.cs`

## Target Architecture

### Transaction layer

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/IStorageDeleteTransactionCoordinator.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionResult.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteMutationReport.cs`

### Write repository layer

- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/StorageDeleteWriteRepository.cs`

### Orchestration integration

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Orchestrator/StorageDeleteOrchestrator.cs`

## Transaction Flow (DB phase only)

1. Recibir contexto con snapshot ya validado por pipeline.
2. Validar precondiciones runtime (`requestId`, `idAlmacen`, `alias`, snapshot completo).
3. Abrir transaccion DB con aislamiento fuerte (`Serializable` o equivalente aprobado).
4. Adquirir locks en orden estable para prevenir deadlocks.
5. Revalidar guardas de concurrencia (`already removed`, estado inconsistente).
6. Ejecutar secuencia de writes/delete DB en `WriteRepository`.
7. Confirmar `rowsAffected` esperados por paso critico.
8. Commit.
9. Construir `StorageDeleteMutationReport` para fase fisica.
10. Si falla cualquier paso antes de commit: rollback total y error controlado.

## Locking and Ambiguity Policy

- Lock order deterministico (obligatorio):
  - documento gabinete
  - disco_detalle
  - inventario/produccion
  - expediente/unidad
  - indice expediente
  - versiones
- No invertir orden de locks entre operaciones.
- Esta fase no debe emitir causales funcionales ya cubiertas por restriction rules.
- `DELETE_ALREADY_REMOVED` se trata como conflicto funcional (409) antes de mutaciones finales.

## Reuse-First Policy

- Reusar `DapperCrudEngine + QueryOptions` para todo acceso DB.
- Reusar repos/servicios existentes de expediente, workflow, indice, firma, metadata donde aplique.
- Prohibido crear stacks paralelos de acceso a datos.

## Error Model (DB phase)

Codigos esperados:

- `DELETE_ALREADY_REMOVED`
- `DELETE_DB_LOCK_FAILED`
- `DELETE_DB_CONCURRENCY_CONFLICT`
- `DELETE_DB_MUTATION_FAILED`
- `DELETE_DB_ROLLBACK_FAILED`
- `DELETE_DB_INCONSISTENT_STATE`

Mapping esperado:

- Conflictos funcionales/concurrencia -> 409
- Fallos tecnicos no recuperables -> 500

## Mutation Report Contract

`StorageDeleteMutationReport` debe incluir como minimo:

- `requestId`
- `idAlmacen`
- `gabinete`
- ids afectados (`produccion`, `indice`, `expediente`, `workflow`)
- `rowsAffected` por operacion
- `dbCommitSuccess`
- `readyForPhysicalPhase`
- rutas candidatas (sin ejecutar delete fisico)

## Testing Strategy

- Unit tests de coordinator y write repository.
- Integration tests de comportamiento transaccional DB.
- Casos de rollback por cada mutacion critica.
- Verificacion de orden de locks y guardas de concurrencia.
- Verificacion de no side effects de fase fisica en este ticket.

## Documentation Outputs

Actualizar obligatoriamente en:

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-214-Arquitectura-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-214-Implementacion-Detallada-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-214-Pruebas-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-214-Observabilidad-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-214-Metadata.md`

Contenido minimo:

- arquitectura de fase DB atomica
- estrategia lock/isolation
- secuencia mutaciones y rollback
- matriz de pruebas transaccionales
- handoff a fase fisica

## Approach

- Refinar `design/spec/tasks` con criterios verificables y sin ambiguedad.
- Implementar fase DB por capas (`Orchestrator -> Coordinator -> WriteRepository`).
- Validar con `openspec validate scrum-218-implementacion-orchestador-eliminar-bd-d`.
