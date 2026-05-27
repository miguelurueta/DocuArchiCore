## 1. Scope and Impact Validation

- [x] 1.1 Confirmar alcance SCRUM-219 como fase física post-commit (sin cambios endpoint/controller).
- [x] 1.2 Actualizar `sync.md` con repos `implementation_required` reales (mínimo `MiApp.Services` y `MiApp.Models`; `MiApp.Repository` solo si auditoría/compensación requiere persistencia nueva).
- [x] 1.3 Confirmar no-ambigüedad con reglas existentes: la fase física no reevalúa restricciones globales ni por módulo.
- [x] 1.4 Levantar matriz de paridad contra `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental` (artefacto creado en storage vs política de eliminación en delete físico).

## 2. OpenSpec Hardening

- [x] 2.1 Consolidar `design.md` con secuencia de ejecución, política de éxito/parcial/fallo y códigos de error físicos.
- [x] 2.2 Consolidar `specs/jira-scrum-219/spec.md` con escenarios verificables de seguridad de rutas, compensación y no exposición de paths sensibles.
- [x] 2.3 Validar cambio con `openspec.cmd validate scrum-219-implementacion-eliminacion-fisica-docume`.

## 3. Service Layer Implementation (Physical Phase)

- [x] 3.1 Crear/ajustar `IStorageDeletePhysicalExecutor` y `StorageDeletePhysicalExecutor`.
- [x] 3.2 Implementar validación runtime sobre `StorageDeleteMutationReport` (`dbCommitSuccess`, `readyForPhysicalPhase`, identidad mínima).
- [x] 3.3 Implementar validación de ruta: canonical path, allowed root, anti-traversal, whitelist de extensiones.
- [x] 3.4 Implementar borrado por artefacto con captura individual de error y consolidación `DeletedFiles/MissingFiles/FailedFiles`.
- [x] 3.5 Implementar clasificación de resultado (`success`, `partial`, `failed`) con códigos funcionales controlados.
- [x] 3.6 Verificar paridad de artefactos con storage:
  - DIG principal
  - XML técnico asociado
  - XML índice expediente (si aplica por metadata/flujo)

## 4. Compensation and Audit

- [x] 4.1 Implementar/ajustar `IStorageDeleteCompensationService` para inconsistencias post-commit.
- [x] 4.2 Implementar/ajustar `IStorageDeleteAuditService` con logging estructurado y sin exposición de rutas.
- [x] 4.3 Garantizar que toda persistencia de auditoría/compensación use `DapperCrudEngine + QueryOptions` (sin SQL manual).

## 5. Integration with Existing Delete Flow

- [x] 5.1 Integrar fase física después del `StorageDeleteTransactionCoordinator` exitoso, usando exclusivamente `StorageDeleteMutationReport`.
- [x] 5.2 Confirmar que no se recalcula snapshot ni se repiten mutaciones DB críticas.
- [x] 5.3 Confirmar que no se altera el mapping HTTP/contract actual.

## 6. Tests

- [x] 6.1 Crear/ajustar `StorageDeletePhysicalExecutorTests` con casos:
  - report null/invalid
  - `dbCommitSuccess=false`
  - `readyForPhysicalPhase=false`
  - path traversal / outside root
  - extensión inválida
  - archivo inexistente tolerado
  - partial failure + compensation
- [x] 6.2 Crear/ajustar pruebas de `StorageDeleteCompensationService`.
- [x] 6.3 Crear/ajustar pruebas de `StorageDeleteAuditService`.
- [x] 6.4 Ejecutar `dotnet build` y `dotnet test`; documentar `passed/failed/skipped`.
- [x] 6.5 Agregar prueba de paridad: por cada artefacto generado en storage físico, existe caso de eliminación/reconciliación en delete físico.

## 7. Technical Documentation

- [x] 7.1 Crear/actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-219-Implementacion-Eliminacion-Fisica-Delete-StorageEngine.md`.
- [x] 7.2 Crear/actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-219-Pruebas-Eliminacion-Fisica-Delete-StorageEngine.md`.
- [x] 7.3 Crear/actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-219-Observabilidad-Eliminacion-Fisica-Delete-StorageEngine.md`.
- [x] 7.4 Crear/actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-219-Metadata.md`.
- [x] 7.5 Incluir sección “Paridad con AlmacenamientoDocumental” con matriz artefacto alta vs baja física.

## 8. Publish and Close

- [x] 8.1 Ejecutar `opsxj:orchestrate:publish -- SCRUM-219 -NonInteractive` tras validar evidencia.
- [x] 8.2 Verificar PRs mergeados en repos impactados.
- [x] 8.3 Ejecutar `opsxj:orchestrate:archive -- SCRUM-219 -NonInteractive`.

