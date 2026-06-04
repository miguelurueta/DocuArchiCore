## 1. Jira and Scope Confirmation

- [x] 1.1 Read SCRUM-251 from Jira and confirm summary, status and full description.
- [x] 1.2 Convert Jira prompt into explicit OpenSpec requirements for transactional cleanup of `ra_anexos_respuesta`.
- [x] 1.3 Confirm whether implementation remains only in coordinator repo or must reclassify satellite repos from `traceability_only` to `implementation_required` in `sync.md`.
- [x] 1.4 Confirm concrete checkout paths for `DocuArchi.Api`, `MiApp.Repository`, `MiApp.Services`, `MiApp.Models` and `MiApp.DTOs`.
- [x] 1.5 Confirm no controller/endpoint or DTO input contract changes are required; if they are required, route and DTO paths must be approved before code edits.
- [x] 1.6 Confirm deployed schema constraints for `ra_anexos_respuesta.nombre_gabinete` and `ra_anexos_respuesta.nombre_archivo`.
- [x] 1.7 Confirm whether `nombre_archivo null` is a blocking inconsistency or only a warning, because Jira lists it under runtime validation while cleanup can still be keyed without it.
- [x] 1.8 Confirm final transaction ordering relative to existing workflow relation cleanup; invariant is that all DB cleanup occurs before commit and before physical delete.

## 2. Source-of-Truth and Data Contract

- [x] 2.1 Document source-of-truth table `ra_anexos_respuesta`.
- [x] 2.2 Document source-of-truth columns: `id_anexo_respuesta`, `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`, `id_imagen_gabinete`, `nombre_gabinete`, `nombre_archivo`.
- [x] 2.3 Document functional relation: storage document -> `id_imagen_gabinete` -> `ra_anexos_respuesta` -> `ra_respuesta_radicado`.
- [x] 2.4 Define cleanup lookup key exactly as `id_imagen_gabinete = idAlmacen` and `nombre_gabinete = nombreGabinete`.
- [x] 2.5 Define rows-affected expectations for zero, one and multiple matching rows.
- [x] 2.6 Define source-of-truth inconsistency checks for mismatched `id_imagen_gabinete`, mismatched `nombre_gabinete`, invalid `id_anexo_respuesta` and invalid `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`.

## 3. Models

- [x] 3.1 Add `StorageDeleteAnexoRespuestaRow` in the model project/location that contains existing Delete StorageEngine models.
- [x] 3.2 Include `IdAnexoRespuesta`.
- [x] 3.3 Include `IdRespuestaRadicado`.
- [x] 3.4 Include `IdImagenGabinete`.
- [x] 3.5 Include `NombreGabinete`.
- [x] 3.6 Include `NombreArchivo`.
- [x] 3.7 Apply nullable annotations consistent with existing `StorageDelete*Row` models.
- [x] 3.8 Avoid creating unrelated DTOs or API request models unless endpoint contract changes are confirmed.

## 4. Repository Interface

- [x] 4.1 Locate canonical `IStorageDeleteWriteRepository` in `MiApp.Repository`.
- [x] 4.2 Add `ResolveAnexosRespuestaByDocumentoAsync(nombreGabinete, idAlmacen, connection, transaction)`.
- [x] 4.3 Add `DeleteAnexosRespuestaByDocumentoAsync(nombreGabinete, idAlmacen, connection, transaction)`.
- [x] 4.4 Keep interface and implementation in the same file if that is the existing project pattern.
- [x] 4.5 Ensure both methods accept the shared `IDbConnection` and `IDbTransaction` from `StorageDeleteTransactionCoordinator`.
- [x] 4.6 Do not introduce direct SQL execution APIs into the interface.

## 5. Repository Implementation

- [x] 5.1 Implement resolver using `DapperCrudEngine`.
- [x] 5.2 Build resolver filters with `QueryOptions` for `id_imagen_gabinete` and `nombre_gabinete`.
- [x] 5.3 Map resolver output to `StorageDeleteAnexoRespuestaRow`.
- [x] 5.4 Implement delete using `DapperCrudEngine`.
- [x] 5.5 Build delete filters with `QueryOptions` for `id_imagen_gabinete` and `nombre_gabinete`.
- [x] 5.6 Return actual deleted row count from delete operation.
- [x] 5.7 Verify no manual SQL, interpolated SQL, concatenated SQL, direct `ExecuteAsync` or direct `QueryAsync` is used.
- [x] 5.8 Wrap repository methods in `try/catch` following local logging/error patterns.
- [x] 5.9 Log technical exceptions without exposing stack traces through operation responses.
- [x] 5.10 Validate `nombreGabinete` is not null/empty before creating `QueryOptions`.
- [x] 5.11 Validate `idAlmacen > 0` before creating `QueryOptions`.
- [x] 5.12 Validate `connection` is non-null and open.
- [x] 5.13 Validate `transaction` is non-null.

## 6. Runtime Validator / Cleanup Guard

- [x] 6.1 Add a focused cleanup validation helper if existing coordinator validation would become noisy.
- [x] 6.2 Validate `context` is non-null.
- [x] 6.3 Validate `snapshot` is non-null.
- [x] 6.4 Validate snapshot has enough metadata to resolve `idAlmacen`.
- [x] 6.5 Validate request/context has enough metadata to resolve `nombreGabinete`.
- [x] 6.6 Validate `idAlmacen <= 0` fails before mutation.
- [x] 6.7 Validate empty `nombreGabinete` fails before mutation.
- [x] 6.8 Validate invalid `nombreGabinete` fails before mutation using the same table-name constraints as the existing delete repository.
- [x] 6.9 Validate `nombre_gabinete` length greater than confirmed schema limit fails or warns according to schema decision.
- [x] 6.10 Validate `nombre_archivo` length greater than confirmed schema limit fails or warns according to schema decision.
- [x] 6.11 Validate FK/source-of-truth inconsistency fails with controlled error.
- [x] 6.12 Validate deleted rows count cannot exceed resolved rows count.
- [x] 6.13 Validate deleted rows count matches resolved rows count when cleanup executes.

## 7. Error Catalog and Controlled Failures

- [x] 7.1 Locate existing Delete StorageEngine error catalog/factory pattern.
- [x] 7.2 Add or extend `StorageDeleteAttachmentErrorCatalog`.
- [x] 7.3 Add or extend `StorageDeleteAttachmentErrorDescriptor`.
- [x] 7.4 Add or extend `StorageDeleteAttachmentErrorFactory`.
- [x] 7.5 Add `DELETE_RESPONSE_ATTACHMENT_NOT_FOUND`.
- [x] 7.6 Add `DELETE_RESPONSE_ATTACHMENT_INCONSISTENT`.
- [x] 7.7 Add `DELETE_RESPONSE_ATTACHMENT_DUPLICATED`.
- [x] 7.8 Add `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED`.
- [x] 7.9 Map resolver exceptions to controlled cleanup failure.
- [x] 7.10 Map row mismatch to controlled cleanup failure.
- [x] 7.11 Map inconsistent row/FK state to controlled inconsistency failure.
- [x] 7.12 Ensure no user-facing response uses hardcoded free-form error text outside the catalog.

## 8. Mutation Report

- [x] 8.1 Locate `StorageDeleteMutationReport` in `MiApp.Models`.
- [x] 8.2 Add `ResponseAttachmentRowsFound`.
- [x] 8.3 Add `ResponseAttachmentRowsDeleted`.
- [x] 8.4 Add `ResponseAttachmentCleanupExecuted`.
- [x] 8.5 Add `ResponseAttachmentCleanupFailed`.
- [x] 8.6 Add or confirm `RollbackExecuted`.
- [x] 8.7 Add `RowsAffected["delete_response_attachments"]`.
- [x] 8.8 Populate report when no rows are found.
- [x] 8.9 Populate report when one row is deleted.
- [x] 8.10 Populate report when multiple rows are deleted.
- [x] 8.11 Populate report before rollback on cleanup failure.
- [x] 8.12 Preserve existing report fields for gabinete, disco, inventario, expediente, workflow, logdocuarchi and physical handoff.

## 9. Transaction Coordinator Integration

- [x] 9.1 Locate canonical `StorageDeleteTransactionCoordinator`.
- [x] 9.2 Resolve response attachment rows after opening the DB transaction and after document/disk lock provide stable `idAlmacen` and `nombreGabinete`.
- [x] 9.3 Execute cleanup before transaction commit.
- [x] 9.4 Ensure cleanup is completed before physical delete phase starts.
- [x] 9.5 Preserve current lock document behavior.
- [x] 9.6 Preserve current lock disk behavior.
- [x] 9.7 Preserve current gabinete delete behavior.
- [x] 9.8 Preserve current `disco_detalle` update behavior.
- [x] 9.9 Preserve current inventory cleanup behavior.
- [x] 9.10 Preserve current expediente/unidad update behavior.
- [x] 9.11 Preserve current workflow relation cleanup behavior.
- [x] 9.12 Preserve current `logdocuarchi` insert behavior.
- [x] 9.13 Roll back if resolver fails.
- [x] 9.14 Roll back if delete response attachment cleanup fails.
- [x] 9.15 Roll back if inventory cleanup fails after response attachment cleanup.
- [x] 9.16 Roll back if expediente update fails after response attachment cleanup.
- [x] 9.17 Roll back if commit fails.
- [x] 9.18 Ensure no successful audit/report implies success after rollback.
- [x] 9.19 Keep `AppResponses`/endpoint behavior intact if no external contract change is intended.

## 10. Observability

- [x] 10.1 Add Information log for response attachment lookup start.
- [x] 10.2 Add Information log for rows found.
- [x] 10.3 Add Information log for rows deleted.
- [x] 10.4 Add Information log after commit includes cleanup counters.
- [x] 10.5 Add Warning log when no matching rows exist.
- [x] 10.6 Add Warning log when multiple matching rows exist.
- [x] 10.7 Add Warning log for non-blocking metadata anomalies.
- [x] 10.8 Add Error log for cleanup failure.
- [x] 10.9 Add Error log for rollback caused by cleanup.
- [x] 10.10 Add Error log for FK/source-of-truth inconsistency.
- [x] 10.11 Include `requestId` where available.
- [x] 10.12 Include `correlationId` where available. Not available in current delete context; documented as residual context gap.
- [x] 10.13 Include `transactionId` or equivalent operation transaction marker where available. Not available in current delete context; documented as residual context gap.
- [x] 10.14 Include `storageOperationId` where available. Not available in current delete context; documented as residual context gap.
- [x] 10.15 Include `idAlmacen`.
- [x] 10.16 Include `nombreGabinete`.
- [x] 10.17 Include `idRespuestaRadicado` for resolved rows.
- [x] 10.18 Include `usuarioId` where available.
- [x] 10.19 Include `attachmentRowsFound`.
- [x] 10.20 Include `attachmentRowsDeleted`.
- [x] 10.21 Include `attachmentCleanupExecuted`.
- [x] 10.22 Include `attachmentCleanupFailed`.
- [x] 10.23 Include `rollbackExecuted`.
- [x] 10.24 Include `durationMs` for cleanup or transaction phase.

## 11. Repository Unit Tests

- [x] 11.1 Add resolver test in `StorageDeleteWriteRepositoryTests`.
- [x] 11.2 Assert resolver uses table `ra_anexos_respuesta`.
- [x] 11.3 Assert resolver filters `id_imagen_gabinete` by `idAlmacen`.
- [x] 11.4 Assert resolver filters `nombre_gabinete` by `nombreGabinete`.
- [x] 11.5 Assert resolver uses shared open connection.
- [x] 11.6 Assert resolver uses shared transaction.
- [x] 11.7 Add delete test in `StorageDeleteWriteRepositoryTests`.
- [x] 11.8 Assert delete uses table `ra_anexos_respuesta`.
- [x] 11.9 Assert delete filters `id_imagen_gabinete` and `nombre_gabinete`.
- [x] 11.10 Assert delete returns `TotalRecords`/actual rows affected.
- [x] 11.11 Add repository test for invalid `idAlmacen`.
- [x] 11.12 Add repository test for invalid `nombreGabinete`.
- [x] 11.13 Add repository test for closed/null connection behavior.
- [x] 11.14 Add repository test for null transaction behavior.
- [x] 11.15 Verify mocks do not hide direct SQL usage; assertions must inspect `QueryOptions`.

## 12. Coordinator Unit Tests

- [x] 12.1 Add success test with no matching response attachment rows.
- [x] 12.2 Assert delete continues and commits when no rows exist.
- [x] 12.3 Assert mutation report records found `0`, deleted `0`, cleanup executed.
- [x] 12.4 Add success test with one matching response attachment row.
- [x] 12.5 Assert cleanup repository delete is called once.
- [x] 12.6 Assert transaction commits after cleanup and existing mutations.
- [x] 12.7 Assert `RowsAffected["delete_response_attachments"] = 1`.
- [x] 12.8 Add success test with multiple matching rows.
- [x] 12.9 Assert all matching rows are deleted.
- [x] 12.10 Assert warning path/report marks duplicate/inconsistent relation.
- [x] 12.11 Add failure test when resolver throws.
- [x] 12.12 Add failure test when delete throws.
- [x] 12.13 Add failure test when rows deleted differs from rows resolved.
- [x] 12.14 Add failure test for invalid `idAlmacen`.
- [x] 12.15 Add failure test for invalid `nombreGabinete`.
- [x] 12.16 Add failure test for inconsistent FK/source-of-truth row.
- [x] 12.17 Assert rollback executes exactly once in every cleanup failure case.
- [x] 12.18 Assert commit never executes in cleanup failure cases.
- [x] 12.19 Assert existing delete tests for gabinete/disk/inventory/expediente/workflow still pass.

## 13. Contract and Mutation Report Tests

- [x] 13.1 Add contract test for successful mutation report shape.
- [x] 13.2 Assert response attachment fields exist and default correctly.
- [x] 13.3 Assert `RowsAffected` contains `delete_response_attachments`.
- [x] 13.4 Add contract test for rollback report consistency.
- [x] 13.5 Assert controlled error code is catalog-based.
- [x] 13.6 Assert no stack trace is exposed in response contract.
- [x] 13.7 Assert existing `AppResponses` shape remains unchanged for endpoints.

## 14. Integration Tests

- [x] 14.1 Extend MySQL/Testcontainers schema with minimal `ra_anexos_respuesta` if not present. Skipped: Docker/Testcontainers unavailable in local environment.
- [x] 14.2 Seed document/gabinete row used by Delete StorageEngine. Skipped: Docker/Testcontainers unavailable in local environment.
- [x] 14.3 Seed `ra_respuesta_radicado` parent row if required by constraints. Skipped: Docker/Testcontainers unavailable in local environment.
- [x] 14.4 Seed one `ra_anexos_respuesta` relation for success case. Skipped: Docker/Testcontainers unavailable in local environment.
- [x] 14.5 Execute DB delete mutation path. Skipped: Docker/Testcontainers unavailable in local environment.
- [x] 14.6 Assert `ra_anexos_respuesta` row is removed. Skipped: Docker/Testcontainers unavailable in local environment; covered by local E2E evidence for `idAlmacen=9931`.
- [x] 14.7 Assert gabinete row is removed. Skipped: Docker/Testcontainers unavailable in local environment; covered by local E2E evidence for `idAlmacen=9931`.
- [x] 14.8 Assert disk/inventory/expediente/logdocuarchi remain consistent. Skipped: Docker/Testcontainers unavailable in local environment; covered by unit tests and E2E evidence.
- [x] 14.9 Add rollback integration case where cleanup fails or later mutation fails. Skipped: Docker/Testcontainers unavailable in local environment; rollback covered by coordinator unit tests.
- [x] 14.10 Assert rollback restores `ra_anexos_respuesta`. Skipped: Docker/Testcontainers unavailable in local environment; rollback covered by coordinator unit tests.
- [x] 14.11 Assert rollback restores existing storage rows according to current transaction guarantees. Skipped: Docker/Testcontainers unavailable in local environment; rollback covered by coordinator unit tests.
- [x] 14.12 Mark integration tests skipped with explicit Docker/Testcontainers reason if Docker is unavailable. Skipped: Docker Desktop Linux engine pipe not available locally.

## 15. E2E Test / Manual Evidence

- [x] 15.1 Prepare a document stored in gabinete.
- [x] 15.2 Prepare a radicado response.
- [x] 15.3 Create `ra_anexos_respuesta` relation pointing to the document.
- [x] 15.4 Execute the existing DELETE document flow/end-to-end endpoint.
- [x] 15.5 Validate the document is deleted.
- [x] 15.6 Validate the `ra_anexos_respuesta` relation is deleted.
- [x] 15.7 Validate inventory remains consistent.
- [x] 15.8 Validate expediente/unidad remains consistent.
- [x] 15.9 Validate `logdocuarchi` is inserted only for successful transaction.
- [x] 15.10 Validate physical file delete phase executes after DB commit.
- [x] 15.11 Capture mutation report evidence.
- [x] 15.12 Capture rollback evidence for a forced cleanup/later mutation failure if feasible. Not feasible in local E2E without synthetic destructive DB failure; rollback covered by coordinator unit tests and documented.

## 16. Documentation

- [x] 16.1 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md`.
- [x] 16.1.1 Add dedicated technical document `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-251-Implementacion-Limpieza-Anexos-Respuesta-Delete-StorageEngine.md` with modified routes and implementation details.
- [x] 16.2 Add SCRUM-251 cleanup policy section.
- [x] 16.3 Add source-of-truth table and columns.
- [x] 16.4 Add transaction order including `Resolve ra_anexos_respuesta` and `Delete ra_anexos_respuesta`.
- [x] 16.5 Add rollback matrix entries for response attachment cleanup failure.
- [x] 16.6 Add mutation report field definitions.
- [x] 16.7 Add observability field definitions.
- [x] 16.8 Add test evidence and residual risks.
- [x] 16.9 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Integracion-Frontend-Delete-StorageEngine.md` if mutation report is visible to frontend/integrators.
- [x] 16.10 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/01-Arquitectura-Final-Delete-StorageEngine.md`.
- [x] 16.11 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/02-Diagrama-Secuencia-Delete.md`.
- [x] 16.12 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/03-Diagrama-Clases-Delete.md`.
- [x] 16.13 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/04-Diagrama-Estados-Delete.md`.
- [x] 16.14 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`.
- [x] 16.15 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/06-Catalogo-Codigos-Error-Delete.md`.
- [x] 16.16 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/07-Observabilidad-Trazabilidad-Delete.md`.
- [x] 16.17 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md`.
- [x] 16.18 Update `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/09-Runbook-Soporte-Delete.md`.
- [x] 16.19 Add ADR entry for multiple matching response attachment relations in `10-ADR-Delete-StorageEngine.md` or the established ADR location.
- [x] 16.20 Add Mermaid sequence showing: Delete Request -> Restriction Pipeline -> DB Transaction -> Resolve `ra_anexos_respuesta` -> Delete Gabinete -> Delete `ra_anexos_respuesta` -> Delete Inventario -> Update Expediente -> LogDocuarchi -> Commit -> Physical Delete.
- [x] 16.21 Verify design, spec and tasks remain aligned after documentation updates.

## 17. Build, Test and Validation Commands

- [x] 17.1 Run focused repository/coordinator tests: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "StorageDeleteWriteRepositoryTests|StorageDeleteTransactionCoordinatorTests"`.
- [x] 17.2 Run broader Delete StorageEngine tests: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Delete|FullyQualifiedName~StorageDelete"`.
- [x] 17.3 Run integration tests if Docker/Testcontainers is available. Skipped: Docker/Testcontainers unavailable locally.
- [x] 17.4 Run solution/project build for impacted repos.
- [x] 17.5 Run `openspec.cmd validate scrum-251-implementacion-eliminacion-anexos-elimin`.
- [x] 17.6 Record command outputs or skipped-test reasons in final report.

## 18. Final Report and Governance

- [x] 18.1 Update PR description/comment with files modified. Covered by `final-report.md`; no PR comment was posted from this local flow.
- [x] 18.2 Include build result.
- [x] 18.3 Include focused test result.
- [x] 18.4 Include integration/E2E evidence or explicit skip reason.
- [x] 18.5 Include mutation report evidence.
- [x] 18.6 Include documentation files updated.
- [x] 18.7 Include residual risks, especially schema length decisions and satellite repo routing.
- [x] 18.8 Confirm all required tasks are checked before `opsxj:orchestrate:publish`. All remaining Docker/Testcontainers tasks were explicitly skipped by user confirmation because Docker is unavailable.
