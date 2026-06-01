## 1. Discovery

- [ ] 1.1 Review current `DeleteWorkflowStateRule` behavior and confirm where `IdTareaWorkflow` is sourced from `logdocuarchi`.
- [ ] 1.2 Review `StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync` and existing snapshot/context fields used by workflow restrictions.
- [ ] 1.3 Review `StorageDeleteTransactionCoordinator` and `IStorageDeleteWriteRepository` transaction boundaries before adding workflow replacement update.
- [ ] 1.4 Confirm route-name source for `nombreRuta` from existing workflow/ruta metadata and how it maps to `dat_adic_tar{nombreRuta}`.
- [ ] 1.5 Confirm replacement document validity rules for `<nombreGabinete>` rows, including deleted/inconsistent state columns.
- [ ] 1.6 Confirm no controller route, AppResponses shape, authentication, or public query parameter changes are required.

## 2. Design And Spec Alignment

- [x] 2.1 Refine `design.md` with source-of-truth, decision matrix, runtime validation, transaction behavior, observability, tests, and risks.
- [x] 2.2 Refine `specs/jira-scrum-238/spec.md` with testable requirements and scenarios.
- [x] 2.3 Validate OpenSpec after refinement.
- [x] 2.4 Update `sync.md` with actual implementation impact per repo before publish.

## 3. Models And Snapshot Contract

- [ ] 3.1 Add `WorkflowDeleteRelationState` under `MiApp.Models/Models/GestorDocumental/EliminarDocumento/`.
- [ ] 3.2 Add `WorkflowDeleteReplacementUpdate` or equivalent transaction payload model.
- [ ] 3.3 Extend `StorageDeleteSnapshot` with workflow relation fields required by rule and transaction coordinator.
- [ ] 3.4 Preserve existing fields used by current delete restrictions for backward compatibility.

## 4. Repository

- [ ] 4.1 Add `IWorkflowDeleteRelationRepository` with interface and implementation in the same file following local pattern.
- [ ] 4.2 Implement route table validation for `nombreRuta` using `^[A-Za-z0-9_]+$`.
- [ ] 4.3 Implement gabinete table validation for `nombreGabinete` using `^[A-Za-z0-9_]+$`.
- [ ] 4.4 Resolve workflow relation from `dat_adic_tar{nombreRuta}` by `INICIO_TAREAS_WORKFLOW_ID_TAREA`.
- [ ] 4.5 Resolve replacement document from `<nombreGabinete>` by `ENLASE = RADICADO` and `ID <> idAlmacen`.
- [ ] 4.6 Exclude deleted/inconsistent replacement candidates.
- [ ] 4.7 Implement transactional update for `dat_adic_tar{nombreRuta}.ID_IMAGEN`.
- [ ] 4.8 Use only `DapperCrudEngine` and `QueryOptions`; do not use raw SQL or direct Dapper commands.

## 5. Resolver And Rule

- [ ] 5.1 Add `IWorkflowDeleteRelationResolver` with interface and implementation in the same file following local pattern.
- [ ] 5.2 Validate runtime inputs before repository calls and return controlled `DELETE_RUNTIME_INVALID` state on invalid data.
- [ ] 5.3 Resolve `WorkflowDeleteRelationState` from repository results.
- [ ] 5.4 Update `StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync` to populate workflow relation fields.
- [ ] 5.5 Update `DeleteWorkflowStateRule` to stop blocking only on `IdTareaWorkflow > 0`.
- [ ] 5.6 Keep `DeleteWorkflowStateRule` as decision-only logic over resolved state; no DB access in the rule.
- [ ] 5.7 Preserve `DELETE_WORKFLOW_BLOCKED` code and HTTP `409` mapping.

## 6. Transaction

- [ ] 6.1 Update `StorageDeleteTransactionCoordinator` to execute workflow replacement update when required.
- [ ] 6.2 Ensure workflow replacement update and delete mutations share the same DB connection and transaction.
- [ ] 6.3 Roll back the whole transaction when workflow update fails.
- [ ] 6.4 Add structured logs for replacement update success/failure.

## 7. Dependency Injection

- [ ] 7.1 Register new service resolver under `// Services (L)` in `DocuArchi.Api/Program.cs`.
- [ ] 7.2 Register new repository under `// Repositories (R)` in `DocuArchi.Api/Program.cs`.
- [ ] 7.3 Verify no unnecessary controller or DTO registrations are added.

## 8. Tests

- [ ] 8.1 Add/update `DeleteWorkflowStateRuleTests`: no real relation allows, non-principal allows, principal without replacement blocks, principal replacement source mismatch blocks.
- [ ] 8.2 Add `WorkflowDeleteRelationResolverTests`: runtime validation, null state, source module rules, replacement update flag.
- [ ] 8.3 Add `WorkflowDeleteRelationRepositoryTests`: QueryOptions table names, filters, replacement lookup, invalid identifier rejection.
- [ ] 8.4 Add/update `StorageDeleteTransactionCoordinatorTests`: replacement update executed in transaction and rollback on failure.
- [ ] 8.5 Add/update provider/pipeline regression tests to ensure other delete restriction codes remain unchanged.
- [ ] 8.6 Add E2E/QT input evidence for at least one false-block historical workflow case and one principal workflow block case.

## 9. Documentation

- [ ] 9.1 Create `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-238-WorkflowDeleteRelation.md`.
- [ ] 9.2 Document legacy vs current behavior and why `logdocuarchi` is audit-only.
- [ ] 9.3 Document `dat_adic_tar{nombreRuta}` source-of-truth and decision matrix.
- [ ] 9.4 Document replacement update, transaction rollback behavior, and runtime validation.
- [ ] 9.5 Document test commands, QT/E2E evidence, and residual risks.
- [ ] 9.6 Update existing detailed implementation doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md`.
- [ ] 9.7 Update existing observability doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Observabilidad-Delete-StorageEngine.md`.
- [ ] 9.8 Update existing testing doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Pruebas-Delete-StorageEngine.md`.
- [ ] 9.9 Update final architecture overview `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/01-Arquitectura-Final-Delete-StorageEngine.md`.
- [ ] 9.10 Update final sequence diagram `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/02-Diagrama-Secuencia-Delete.md`.
- [ ] 9.11 Update final class diagram `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/03-Diagrama-Clases-Delete.md`.
- [ ] 9.12 Update final state diagram `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/04-Diagrama-Estados-Delete.md`.
- [ ] 9.13 Update rule priority matrix `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`.
- [ ] 9.14 Update delete error catalog `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/06-Catalogo-Codigos-Error-Delete.md`.
- [ ] 9.15 Update observability/traceability architecture `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/07-Observabilidad-Trazabilidad-Delete.md`.
- [ ] 9.16 Update test/closure criteria architecture `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md`.
- [ ] 9.17 Update support runbook `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/09-Runbook-Soporte-Delete.md`.
- [ ] 9.18 Update ADR `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/10-ADR-Delete-StorageEngine.md`.
- [ ] 9.19 Update representative function diagrams `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/11-Diagramas-Funciones-Representativas.md`.
- [ ] 9.20 Update function doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/10-DeleteWorkflowStateRule-EvaluateAsync/README.md`.
- [ ] 9.21 Update function doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/14-StorageDeleteTransactionCoordinator-ExecuteAsync/README.md`.
- [ ] 9.22 Ensure all updated diagrams mention `WorkflowDeleteRelationResolver`, `IWorkflowDeleteRelationRepository`, `dat_adic_tar{nombreRuta}`, and transactional replacement update where applicable.

## 10. Validation

- [ ] 10.1 Run focused .NET tests for workflow delete relation behavior.
- [ ] 10.2 Run broader delete restriction tests if shared snapshot/transaction contracts are modified.
- [ ] 10.3 Run `dotnet build` for impacted projects.
- [ ] 10.4 Run `openspec.cmd validate scrum-238-correcion-relacion-workflow-eliminar-doc`.
- [ ] 10.5 Record passed/failed/skipped counts and warnings.
