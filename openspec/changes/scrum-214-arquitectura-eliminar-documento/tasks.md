## 1. Discovery & Scope Confirmation

- [ ] 1.1 Confirmar alcance funcional exacto de SCRUM-214 en Jira y artefactos OpenSpec.
- [ ] 1.2 Confirmar repos impactados y clasificacion (`implementation_required` vs `traceability_only`) en `sync.md`.
- [ ] 1.3 Confirmar precedencia de paridad legacy contra `ClassEliminarDocListResult.vb`.
- [ ] 1.4 Confirmar rutas canonicas para dominio `EliminarDocumento` (API/Services/Repository/Models/Docs).

## 2. Architecture Baseline (Prompt 2)

- [ ] 2.1 Definir/validar contrato HTTP delete y boundary UseCase.
- [ ] 2.2 Confirmar claims requeridos, feature toggle y requestId propagation.
- [ ] 2.3 Asegurar separacion de responsabilidades Controller vs UseCase.

## 3. Restriction Pipeline Implementation (Prompt 3)

- [ ] 3.1 Implementar pipeline con orden deterministico y errores funcionales estables.
- [ ] 3.2 Implementar reglas base: existence, already removed, ownership, workflow, expediente, snapshot consistency.
- [ ] 3.3 Implementar reglas de firma: documento firmado + versiones firmadas.
- [ ] 3.4 Implementar bypass por master firma conforme politica legacy.
- [ ] 3.5 Cubrir pruebas unitarias del pipeline y reglas.

## 4. Snapshot & Repositories Implementation (Prompt 4)

- [ ] 4.1 Implementar `StorageDeleteSnapshotBuilder` como source-of-truth tecnico.
- [ ] 4.2 Implementar `IStorageDeleteReadRepository` y lecturas consolidadas.
- [ ] 4.3 Implementar `IStorageDeleteWriteRepository` en preparacion transaccional (sin mutaciones finales en esta fase).
- [ ] 4.4 Validar consistencia snapshot (metadata, relaciones, rutas, flags firma).
- [ ] 4.5 Cubrir pruebas unitarias de snapshot y repositorios.

## 5. Atomic DB Delete Implementation (Prompt 5)

- [ ] 5.1 Implementar `StorageDeleteTransactionCoordinator` con transaccion unica.
- [ ] 5.2 Implementar estrategia de locking (`FOR UPDATE`, serializable, orden estable).
- [ ] 5.3 Ejecutar mutaciones DB criticas con rollback total ante fallo.
- [ ] 5.4 Construir `StorageDeleteMutationReport` para handoff fisico.
- [ ] 5.5 Verificar idempotencia `DELETE_ALREADY_REMOVED => 409`.
- [ ] 5.6 Cubrir pruebas transaccionales (commit, rollback, concurrencia, deadlock controlado).

## 6. Physical Phase & Compensation Implementation (Prompt 6)

- [ ] 6.1 Implementar `StorageDeletePhysicalExecutor` consumiendo `StorageDeleteMutationReport`.
- [ ] 6.2 Implementar validacion de seguridad FS (canonical path, root whitelist, traversal block, extension whitelist).
- [ ] 6.3 Implementar politicas de resultado (success/partial/failure) con safe identifiers.
- [ ] 6.4 Implementar `StorageDeleteCompensationService` post-commit y `StorageDeleteAuditService`.
- [ ] 6.5 Cubrir pruebas de fase fisica, compensacion, auditoria y seguridad FS.

## 7. End-to-End Quality Closure (Prompt QA)

- [ ] 7.1 Completar suites de Controller/UseCase/Pipeline/Snapshot/Transaction/Physical/Compensation/Audit.
- [ ] 7.2 Ejecutar pruebas de regresion (upload/almacenar/AppResponses/endpoints existentes).
- [ ] 7.3 Ejecutar `dotnet build` y `dotnet test` con evidencia consolidada.
- [ ] 7.4 Validar umbrales de cobertura acordados para modulos criticos.
- [ ] 7.5 Documentar matriz de cobertura por area y riesgos residuales.

## 8. Documentation Closure (Audit-Ready)

- [ ] 8.1 Actualizar `SCRUM-214-Arquitectura-Delete-StorageEngine.md`.
- [ ] 8.2 Actualizar `SCRUM-214-Implementacion-Detallada-Delete-StorageEngine.md`.
- [ ] 8.3 Actualizar `SCRUM-214-Pruebas-Delete-StorageEngine.md`.
- [ ] 8.4 Actualizar `SCRUM-214-Observabilidad-Delete-StorageEngine.md`.
- [ ] 8.5 Actualizar `SCRUM-214-Metadata.md`.
- [ ] 8.6 Actualizar `SCRUM-214-ADR-Delete-StorageEngine.md`.
- [ ] 8.7 Actualizar `SCRUM-189-Matriz-Paridad-StorageEngine.md` como trazabilidad historica transversal.
- [ ] 8.8 Actualizar `SCRUM-189-Pruebas-E2E-StorageEngine.md` y `SCRUM-189-Metadata.md` con referencia de capacidad delete.

## 9. Validation & OpenSpec Governance

- [ ] 9.1 Ejecutar `openspec validate scrum-214-arquitectura-eliminar-documento --strict`.
- [ ] 9.2 Verificar consistencia entre proposal/design/spec/tasks/sync.
- [ ] 9.3 Publicar evidencia final (build/tests/cobertura/docs) en PR.
- [ ] 9.4 Preparar checklist de cierre SCRUM-214 y riesgos residuales.
