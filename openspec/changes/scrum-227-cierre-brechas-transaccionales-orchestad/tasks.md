## 1. Discovery and Scope Freeze

- [x] 1.1 Validar alcance funcional con base en `SCRUM-218-Pendientes-Orquestador-Eliminar-BD-Delete-StorageEngine.md`.
- [x] 1.2 Confirmar impacto real por repositorio en `sync.md`; si hay código fuera de `DocuArchiCore`, cambiar `traceability_only` a `implementation_required`.
- [x] 1.3 Definir política oficial por tabla/campo:
  - inventario (`anulación` por defecto)
  - índice electrónico
  - `NUMERO_IMAGENES` / `NUMPAG_CARP`
  - no reversión de `system1.proxid`
- [x] 1.4 Congelar no-alcance: sin fase física, sin cambios de endpoint/controller, sin cambios de contrato `AppResponses`.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `design.md` con:
  - secuencia transaccional completa
  - orden de locks
  - anti-ambigüedad con `RestrictionPipeline`
- [x] 2.2 Refinar `specs/jira-scrum-227/spec.md` con requisitos verificables de paridad y rollback.
- [x] 2.3 Refinar `tasks.md` con pasos ejecutables por componente y criterio de terminado.

## 3. Repository Layer (Delete Write)

- [x] 3.1 Extender `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs` con contratos faltantes de paridad.
- [x] 3.2 Implementar operaciones DB con `DapperCrudEngine + QueryOptions` (sin SQL manual fuera patrón).
- [x] 3.3 Incorporar mutaciones para:
  - resolver vínculo inventario
  - ajustar `NUMPAG_CARP`
  - anular inventario
  - limpiar índice electrónico
  - revertir contadores expediente/unidad
- [x] 3.4 Validar `rowsAffected` por cada paso crítico y mapear fallos controlados.

## 4. Transaction Coordinator

- [x] 4.1 Actualizar `StorageDeleteTransactionCoordinator` para ejecutar la secuencia completa en una sola transacción.
- [x] 4.2 Mantener isolation + rollback determinístico ante cualquier fallo pre-commit.
- [x] 4.3 Aplicar orden estable de locks definido en diseño.
- [x] 4.4 Agregar validaciones de no-negatividad para contadores críticos.
- [x] 4.5 Extender `StorageDeleteMutationReport` con ids/flags/rows por paso necesarios para handoff.

## 5. Orchestrator and UseCase Integration

- [x] 5.1 Verificar que `StorageDeleteOrchestrator` mantiene orden: restriction -> transaction DB.
- [x] 5.2 Verificar que `EliminarDocumentoUseCase` conserva mapeo de códigos DB a estados funcionales existentes.
- [x] 5.3 Confirmar no ambigüedad:
  - reglas globales/módulo se ejecutan solo en pipeline
  - coordinator no reevalúa reglas funcionales

## 6. Dependency Registration

- [x] 6.1 Confirmar DI en `DocuArchi.Api/Program.cs` para interfaces nuevas/ajustadas de delete DB phase.
- [x] 6.2 Verificar que no se alteran rutas ni contratos del endpoint existente.

## 7. Tests

- [x] 7.1 Ampliar `StorageDeleteTransactionCoordinatorTests.cs` para inventario/índice/expediente/unidad.
- [x] 7.2 Ampliar `StorageDeleteWriteRepositoryTests.cs` para `rowsAffected`, locks y no-negatividad.
- [x] 7.3 Ajustar `EliminarDocumentoUseCaseTests.cs` para mapping de nuevos códigos y no regresión de flujo.
- [x] 7.4 Incluir caso explícito de anti-ambigüedad: pipeline bloquea => coordinator no muta.
- [x] 7.5 Ejecutar pruebas focales de SCRUM-227 y consolidar evidencia (`passed/failed/skipped`).

## 8. Technical Documentation

- [x] 8.1 Actualizar `SCRUM-218-Implementacion-Orquestador-Eliminar-BD-Delete-StorageEngine.md` con secuencia cerrada SCRUM-227.
- [x] 8.2 Actualizar `SCRUM-218-Pruebas-Orquestador-Eliminar-BD-Delete-StorageEngine.md` con nuevos casos.
- [x] 8.3 Actualizar `SCRUM-218-Observabilidad-Orquestador-Eliminar-BD-Delete-StorageEngine.md` con pasos/fields adicionales.
- [x] 8.4 Actualizar `SCRUM-218-Metadata.md` con matriz paridad alta->delete y riesgos residuales.
- [x] 8.5 Actualizar `SCRUM-218-Pendientes-Orquestador-Eliminar-BD-Delete-StorageEngine.md` marcando brechas cerradas y abiertas.

## 9. Validation and Flow Closure

- [x] 9.1 Ejecutar `openspec.cmd validate scrum-227-cierre-brechas-transaccionales-orchestad`.
- [x] 9.2 Ejecutar `dotnet build`.
- [x] 9.3 Ejecutar `dotnet test` en scope impactado.
- [x] 9.4 Publicar con `opsxj:orchestrate:publish -- SCRUM-227 -NonInteractive`.
- [x] 9.5 Archivar con `opsxj:orchestrate:archive -- SCRUM-227 -NonInteractive` cuando PRs estén mergeados.
