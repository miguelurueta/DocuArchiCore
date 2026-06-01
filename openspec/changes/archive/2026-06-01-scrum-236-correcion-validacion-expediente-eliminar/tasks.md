## 1. Discovery

- [x] 1.1 Review the current expediente delete flow in `StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync`.
- [x] 1.2 Review current repository methods `HasExpedienteLinkAsync` and `IsAnyLinkedExpedienteClosedAsync` and confirm where `idAlmacen` is incorrectly treated as production record id.
- [x] 1.3 Review related existing tests for expediente, radicado/inventory, workflow, signed documents, and pipeline aggregation.
- [x] 1.4 Confirm no controller, endpoint, AppResponses, or pipeline-order changes are required.

## 2. Design And Spec Alignment

- [x] 2.1 Refine `design.md` with source-of-truth, non-goals, components, runtime behavior, observability, tests, and risks.
- [x] 2.2 Refine `specs/jira-scrum-236/spec.md` with testable requirements and scenarios.
- [x] 2.3 Validate OpenSpec after refinement.

## 3. Repository

- [x] 3.1 Add or replace repository contract for resolving expediente state by `idAlmacen + nombreGabinete` through `registro_producion_documental`.
- [x] 3.2 Implement resolver using only `DapperCrudEngine` and `QueryOptions`.
- [x] 3.3 Validate `idAlmacen`, `nombreGabinete`, and `defaultDbAlias` before database calls.
- [x] 3.4 Handle no production record as "no expediente relation".
- [x] 3.5 Handle production record without expediente index as "no expediente relation".
- [x] 3.6 Handle missing expediente row after an index link as warning/inconsistency without blocking solely for that missing row.
- [x] 3.7 Treat `ESTADO_EXPEDIENTE = NULL` as inactive and blockable.

## 4. Service And Rule

- [x] 4.1 Update `ResolveSnapshotAsync` to populate expediente snapshot fields from the corrected repository resolver.
- [x] 4.2 Keep `DeleteExpedienteStateRule` as the single emitter of `DELETE_EXPEDIENTE_BLOCKED`.
- [x] 4.3 Ensure `DeleteExpedienteStateRule` blocks when any linked expediente is closed, inactive, or null-state.
- [x] 4.4 Preserve behavior for documents with no resolvable expediente relation.
- [x] 4.5 Add structured logging for production-record resolution, expediente state, inconsistencies, and failures.

## 5. Tests

- [x] 5.1 Add/update unit tests: closed/inactive expediente blocks with `DELETE_EXPEDIENTE_BLOCKED`.
- [x] 5.2 Add/update unit tests: `ESTADO_EXPEDIENTE = NULL` blocks with `DELETE_EXPEDIENTE_BLOCKED`.
- [x] 5.3 Add/update unit tests: active expediente allows the expediente rule.
- [x] 5.4 Add/update unit tests: no production record allows as no expediente relation.
- [x] 5.5 Add/update unit tests: production record without expediente index allows.
- [x] 5.6 Add/update unit tests: missing expediente row from index logs/marks inconsistency and does not block solely for missing row.
- [x] 5.7 Add regression coverage for `DELETE_RADICADO_INVENTORY_BLOCKED`.
- [x] 5.8 Add regression coverage for `DELETE_WORKFLOW_BLOCKED`.
- [x] 5.9 Add regression coverage for signed-document restrictions.

## 6. Validation

- [x] 6.1 Run focused .NET tests for delete restriction and repository behavior.
- [x] 6.2 Run broader test project if shared contracts or models are modified. Not required: no shared DTO/model contract was modified.
- [x] 6.3 Run `openspec.cmd validate scrum-236-correcion-validacion-expediente-eliminar`.
- [x] 6.4 Record build/test results and any skipped tests with reason.

## 7. Documentation And Evidence

- [x] 7.1 Add implementation documentation for SCRUM-236 under `Docs/GestorDocumental/EliminarDocumento/StorageEngine/`.
- [x] 7.2 Document previous source-of-truth, corrected source-of-truth, root cause, risks, and compatibility notes.
- [x] 7.3 Add QT/E2E evidence for an equivalent case to `idAlmacen=15638`, expediente `575`, closed/inactive.
