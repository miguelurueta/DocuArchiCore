## 1. Discovery

- [x] 1.1 Review current `DeleteWorkflowStateRule` behavior and confirm where `IdTareaWorkflow` is sourced from `logdocuarchi`.
- [x] 1.2 Review `StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync` and existing snapshot/context fields used by workflow restrictions.
- [x] 1.3 Review `StorageDeleteTransactionCoordinator` and `IStorageDeleteWriteRepository` transaction boundaries before adding workflow replacement update.
- [x] 1.4 Confirm route-name source for `nombreRuta` from existing workflow/ruta metadata and how it maps to `dat_adic_tar{nombreRuta}`.
- [x] 1.5 Confirm replacement document validity rules for `<nombreGabinete>` rows, including deleted/inconsistent state columns.
- [x] 1.6 Confirm no controller route, AppResponses shape, authentication, or public query parameter changes are required.

## 2. Design And Spec Alignment

- [x] 2.1 Refine `design.md` with source-of-truth, decision matrix, runtime validation, transaction behavior, observability, tests, and risks.
- [x] 2.2 Refine `specs/jira-scrum-238/spec.md` with testable requirements and scenarios.
- [x] 2.3 Validate OpenSpec after refinement.
- [x] 2.4 Update `sync.md` with actual implementation impact per repo before publish.

## 3. Models And Snapshot Contract

- [x] 3.1 Add `WorkflowDeleteRelationState` under `MiApp.Models/Models/GestorDocumental/EliminarDocumento/`.
- [x] 3.2 Add `WorkflowDeleteReplacementUpdate` or equivalent transaction payload model.
- [x] 3.3 Extend `StorageDeleteSnapshot` with workflow relation fields required by rule and transaction coordinator.
- [x] 3.4 Preserve existing fields used by current delete restrictions for backward compatibility.

## 4. Repository

- [x] 4.1 Add `IWorkflowDeleteRelationRepository` with interface and implementation in the same file following local pattern.
- [x] 4.2 Implement route table validation for `nombreRuta` using `^[A-Za-z0-9_]+$`.
- [x] 4.3 Implement gabinete table validation for `nombreGabinete` using `^[A-Za-z0-9_]+$`.
- [x] 4.4 Resolve workflow relation from `dat_adic_tar{nombreRuta}` by `INICIO_TAREAS_WORKFLOW_ID_TAREA`.
- [x] 4.5 Resolve replacement document from `<nombreGabinete>` by `ENLASE = RADICADO` and `ID <> idAlmacen`.
- [x] 4.6 Exclude deleted/inconsistent replacement candidates.
- [x] 4.7 Implement transactional update for `dat_adic_tar{nombreRuta}.ID_IMAGEN`.
- [x] 4.8 Use only `DapperCrudEngine` and `QueryOptions`; do not use raw SQL or direct Dapper commands.

## 5. Resolver And Rule

- [x] 5.1 Add `IWorkflowDeleteRelationResolver` with interface and implementation in the same file following local pattern.
- [x] 5.2 Validate runtime inputs before repository calls and return controlled `DELETE_RUNTIME_INVALID` state on invalid data.
- [x] 5.3 Resolve `WorkflowDeleteRelationState` from repository results.
- [x] 5.4 Update `StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync` to populate workflow relation fields.
- [x] 5.5 Update `DeleteWorkflowStateRule` to stop blocking only on `IdTareaWorkflow > 0`.
- [x] 5.6 Keep `DeleteWorkflowStateRule` as decision-only logic over resolved state; no DB access in the rule.
- [x] 5.7 Preserve `DELETE_WORKFLOW_BLOCKED` code and HTTP `409` mapping.
- [x] 5.8 Block any functional workflow relation from non-`WORKFLOW` source modules unless gabinete master delete permission is present.

## 6. Transaction

- [x] 6.1 Update `StorageDeleteTransactionCoordinator` to execute workflow replacement update when required.
- [x] 6.2 Ensure workflow replacement update and delete mutations share the same DB connection and transaction.
- [x] 6.3 Roll back the whole transaction when workflow update fails.
- [x] 6.4 Add structured logs for replacement update success/failure.
- [x] 6.5 Keep `logdocuarchi` delete audit values legacy-compatible: `USER_OPER` login, uppercase `GABINETE`, physical `RUT_DOCU`, `desc_op = Eliminar`, and `TIPOLOGIA_DOCUMENTAL` from TRD/inventario or `TIPODOCUMENTO`, never `DBT`.

## 7. Dependency Injection

- [x] 7.1 Register new service resolver under `// Services (L)` in `DocuArchi.Api/Program.cs`.
- [x] 7.2 Register new repository under `// Repositories (R)` in `DocuArchi.Api/Program.cs`.
- [x] 7.3 Verify no unnecessary controller or DTO registrations are added.

## 8. Tests

- [x] 8.1 Add/update `DeleteWorkflowStateRuleTests`: no real relation allows, non-principal allows, principal without replacement blocks, principal replacement source mismatch blocks.
- [x] 8.2 Add `WorkflowDeleteRelationResolverTests`: runtime validation, null state, source module rules, replacement update flag.
- [x] 8.3 Add `WorkflowDeleteRelationRepositoryTests`: QueryOptions table names, filters, replacement lookup, invalid identifier rejection.
- [x] 8.4 Add/update `StorageDeleteTransactionCoordinatorTests`: replacement update executed in transaction and rollback on failure.
- [x] 8.5 Add/update provider/pipeline regression tests to ensure other delete restriction codes remain unchanged.
- [x] 8.6 Add/update unit tests for SCRUM-238 delete audit values in `logdocuarchi`.
- [x] 8.7 Add/update unit tests for cross-module workflow relation blocking and gabinete master override.
- [x] 8.8 Add E2E/QT input evidence for at least one false-block historical workflow case and one principal workflow block case. Evidence added for `16151-contabil`, `15357-contabil`, and cross-module workflow evidence `16163-contabil`: `GD_PRODUCCION` blocked with `409 DELETE_WORKFLOW_BLOCKED`; `WORKFLOW` allowed with replacement `16163 -> 16164`.

## 9. Documentation

- [x] 9.1 Create `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-238-WorkflowDeleteRelation.md`.
- [x] 9.2 Document legacy vs current behavior and why `logdocuarchi` is audit-only.
- [x] 9.3 Document `dat_adic_tar{nombreRuta}` source-of-truth and decision matrix.
- [x] 9.4 Document replacement update, transaction rollback behavior, and runtime validation.
- [x] 9.5 Document test commands, QT/E2E evidence, and residual risks.
- [x] 9.6 Update existing detailed implementation doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md`.
- [x] 9.7 Update existing observability doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Observabilidad-Delete-StorageEngine.md`.
- [x] 9.8 Update existing testing doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Pruebas-Delete-StorageEngine.md`.
- [x] 9.9 Update final architecture overview `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/01-Arquitectura-Final-Delete-StorageEngine.md`.
- [x] 9.10 Update final sequence diagram `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/02-Diagrama-Secuencia-Delete.md`.
- [x] 9.11 Update final class diagram `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/03-Diagrama-Clases-Delete.md`.
- [x] 9.12 Update final state diagram `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/04-Diagrama-Estados-Delete.md`.
- [x] 9.13 Update rule priority matrix `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`.
- [x] 9.14 Update delete error catalog `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/06-Catalogo-Codigos-Error-Delete.md`.
- [x] 9.15 Update observability/traceability architecture `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/07-Observabilidad-Trazabilidad-Delete.md`.
- [x] 9.16 Update test/closure criteria architecture `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md`.
- [x] 9.17 Update support runbook `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/09-Runbook-Soporte-Delete.md`.
- [x] 9.18 Update ADR `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/10-ADR-Delete-StorageEngine.md`.
- [x] 9.19 Update representative function diagrams `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/11-Diagramas-Funciones-Representativas.md`.
- [x] 9.20 Update function doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/10-DeleteWorkflowStateRule-EvaluateAsync/README.md`.
- [x] 9.21 Update function doc `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/14-StorageDeleteTransactionCoordinator-ExecuteAsync/README.md`.
- [x] 9.22 Ensure all updated diagrams mention `WorkflowDeleteRelationResolver`, `IWorkflowDeleteRelationRepository`, `dat_adic_tar{nombreRuta}`, and transactional replacement update where applicable.

## 10. Validation

- [x] 10.1 Run focused .NET tests for workflow delete relation behavior.
- [x] 10.2 Run broader delete restriction tests if shared snapshot/transaction contracts are modified.
- [x] 10.3 Run `dotnet build` for impacted projects.
- [x] 10.4 Run `openspec.cmd validate scrum-238-correcion-relacion-workflow-eliminar-doc`.
- [x] 10.5 Record passed/failed/skipped counts and warnings.
