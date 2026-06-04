## 1. OpenSpec Refinement

- [x] 1.1 Review Jira scope and current StorageEngineV2 architecture.
- [x] 1.2 Confirm source-of-truth table structure for `ra_anexos_respuesta` from Jira.
- [x] 1.3 Identify existing routes/classes impacted by storage, response-radicado and DapperCrudEngine patterns.
- [x] 1.4 Refine `design.md` with endpoint, DTO, model, repository, service, transaction, validation, rollback and testing decisions.
- [x] 1.5 Refine `specs/jira-scrum-250/spec.md` with testable requirements and scenarios.
- [x] 1.6 Refine `tasks.md` into implementation-ready work packages.
- [x] 1.7 Validate OpenSpec with `openspec.cmd validate scrum-250-implementacion-anexo-respuesta-almacenam`.

## 2. Repo Impact and Branch Coordination

- [x] 2.1 Update `sync.md` so repos with real code diffs are `implementation_required`.
- [x] 2.2 Run or prepare `opsxj:new SCRUM-250` only in satellite repos that receive implementation diffs.
- [x] 2.3 Keep repos with no code changes as `traceability_only` or `no_code_change`.

## 3. DTO Contracts

- [x] 3.1 Add `AnexoRespuestaStorageDto` in `MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental`.
- [x] 3.2 Add optional `AnexoRespuesta` to `AlmacenarDocumentoRequest`.
- [x] 3.3 Preserve compatibility when `AnexoRespuesta` is null.
- [x] 3.4 Ensure `TipoAdjunto` and `Observacion` are documented as non-persistent functional metadata.

## 4. Models

- [x] 4.1 Add model for `ra_anexos_respuesta` with exact table/column mapping.
- [x] 4.2 Add `StorageAnexoRespuestaMutationReport`.
- [x] 4.3 Add validation/result row models needed to validate `ra_respuesta_radicado`.
- [x] 4.4 Do not add non-existing columns for `TipoAdjunto` or `Observacion`.

## 5. Repository

- [x] 5.1 Add `IRespuestaRadicadoAnexoWriteRepository` and `RespuestaRadicadoAnexoWriteRepository`.
- [x] 5.2 Implement `ValidateRespuestaRadicadoAsync` using `IDapperCrudEngine` and `QueryOptions`.
- [x] 5.3 Implement `ExistsAnexoRespuestaAsync` using `IDapperCrudEngine` and `QueryOptions`.
- [x] 5.4 Implement `InsertAnexoRespuestaAsync` using `IDapperCrudEngine` and `QueryOptions`.
- [x] 5.5 Ensure every repository method accepts the active `IDbConnection` and `IDbTransaction`.
- [x] 5.6 Add optional source-of-truth/schema validation if supported by current DapperCrudEngine patterns.
- [x] 5.7 Prove no direct `ExecuteAsync`, `QueryAsync`, `ExecuteScalarAsync`, SQL interpolation or SQL concatenation exists in the new write path.

## 6. Service, Validation and Error Contract

- [x] 6.1 Add an anexo response validator for null/partial DTO, id response, id storage, cabinet, filename, lengths and invalid characters.
- [x] 6.2 Add `StorageAnexoRespuestaErrorDescriptor`.
- [x] 6.3 Add `StorageAnexoRespuestaErrorCatalog` with all required SCRUM-250 codes.
- [x] 6.4 Add `StorageAnexoRespuestaErrorFactory` that emits safe `AppResponses`/errors with HTTP/meta status data.
- [x] 6.5 Add mutation report builder or service helper for `StorageAnexoRespuestaMutationReport`.
- [x] 6.6 Add structured logs for detection, validation, insert start, insert completed, duplicate, FK invalid, rollback and unexpected errors.

## 7. StorageTransactionCoordinator Integration

- [x] 7.1 Inject the anexo write repository/validator/error collaborators into `StorageTransactionCoordinator`.
- [x] 7.2 Resolve `nombreArchivo` only from `AnexoRespuesta.NombreArchivo` sent by frontend; trim and truncate to 120 before persistence; do not use physical storage naming as fallback.
- [x] 7.3 Insert anexo relation after storage identity/final metadata are known and before commit.
- [x] 7.4 Ensure anexo insert participates in the same connection and transaction.
- [x] 7.5 Roll back full storage on anexo validation, duplicate, FK or insert failure.
- [x] 7.6 Preserve current behavior for storage without `AnexoRespuesta`.
- [x] 7.7 Surface mutation report data in transaction result/logs when relation is created or rolled back.
- [x] 7.8 Review and correct consumed temporary upload cleanup for the final storage flow: after a successful storage transaction and physical copy, remove the consumed `RutaTemporalId`/`ArchivoTemporalId` session with `DeleteCompletedAsync` without turning cleanup failure into a failed storage response.
- [x] 7.9 Review chunk cleanup after `CompleteAsync`: keep the assembled final temporary file and metadata available for storage consumption, but remove completed `chunks` when safe, with warning logs if cleanup cannot be completed.

## 8. API and Dependency Injection

- [x] 8.1 Keep existing storage endpoint route unless implementation discovers a new route is required.
- [x] 8.2 Register new services below `// Services (L)` in `DocuArchi.Api/Program.cs`.
- [x] 8.3 Register new repositories below `// Repositories (R)` in `DocuArchi.Api/Program.cs`.
- [x] 8.4 Preserve `AppResponses` and controller try/catch behavior for existing storage endpoint.
- [x] 8.5 Register AutoMapper mapping only if new mapping is required by the implementation.

## 9. Tests

- [x] 9.1 Add DTO/contract tests for full DTO, partial DTO, null anexo and valid storage request.
- [x] 9.2 Add `AnexoRespuestaValidatorTests`.
- [x] 9.3 Add `RespuestaRadicadoAnexoWriteRepositoryTests` verifying `QueryOptions`, filters, transaction parameters and no direct SQL execution.
- [x] 9.4 Add `StorageTransactionCoordinatorAnexoRespuestaTests` for valid insert, null anexo, parent not found, inactive/cancelled parent, duplicate, FK invalid, insert failure and rollback.
- [x] 9.5 Add error catalog/factory tests for all required codes and HTTP/meta status mapping.
- [x] 9.6 Add regression tests proving current StorageEngineV2 storage still works without `AnexoRespuesta`.
- [x] 9.7 Add MySQL Testcontainers integration tests with `ra_respuesta_radicado` and `ra_anexos_respuesta` schema/seed, or skipped-with-reason evidence if Docker is unavailable.
- [x] 9.8 Add E2E evidence using `Tools/e2e-agent` when local API, credentials and fixtures are available.
- [x] 9.9 Cover E2E success: storage request creates cabinet/inventory/expediente as applicable and `ra_anexos_respuesta`.
- [x] 9.10 Cover E2E duplicate/rollback if fixtures allow it.
- [x] 9.11 Add E2E evidence for temporary upload cleanup: upload by chunks, complete, execute final storage, verify the consumed temporary route no longer exists and verify no completed `chunks` directory remains.
- [x] 9.12 Add E2E negative/rollback evidence proving temporary cleanup does not remove files before the storage operation has safely consumed them.
- [x] 9.13 Add E2E TTL/cleanup evidence, or blocked evidence, for stale temporary sessions through the configured cleanup hosted service.
- [x] 9.14 Run focused tests and then `dotnet test` when feasible.

## 10. Documentation

- [x] 10.1 Create final SCRUM-250 architecture docs under `Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/`.
- [x] 10.2 Retain detailed implementation evidence as non-final support documentation.
- [x] 10.3 Create `SCRUM-250-Integracion-Frontend-AnexosRespuesta.md`.
- [x] 10.4 Retain test evidence as non-final support documentation.
- [x] 10.5 Retain observability evidence as non-final support documentation.
- [x] 10.6 Retain metadata evidence as non-final support documentation.
- [x] 10.7 Retain ADR evidence as non-final support documentation.
- [x] 10.8 Add separate Mermaid sequence, classes and states diagram files.
- [x] 10.9 Document source-of-truth table analysis, validation matrix, rollback matrix, error catalog, mutation report and E2E evidence.

## 11. Validation and Publish Readiness

- [x] 11.1 Run `openspec.cmd validate scrum-250-implementacion-anexo-respuesta-almacenam`.
- [x] 11.2 Run focused tests for changed repos.
- [x] 11.3 Complete all implementation tasks or document explicit blocked items before `opsxj:orchestrate:publish`.
- [x] 11.4 Run `opsxj:orchestrate:publish -- SCRUM-250 -NonInteractive` only after OpenSpec review and tasks completion policy is satisfied.

## 12. Optional TRD/Expediente/Unidad Refinement

- [x] 12.1 Treat `APLICA_TRD` as cabinet support flag, not mandatory frontend TRD values.
- [x] 12.2 Treat `ASIGNA_UNIDAD` as cabinet support flag, not mandatory expediente/unidad values.
- [x] 12.3 Allow `IdExpediente` and `IdUnidadConservacion` simultaneously in validation and legacy processing.
- [x] 12.4 Map `NombreExpediente` to cabinet column `EXPEDIENTE` and preserve `NombreUnidadConservacion` to `UNIDADCONSERVA`.
- [x] 12.5 Expose optional `IdTipoUnidadDocumental` in `ExpedienteStorageDto` and prefer it when sent.
- [x] 12.6 Add focused unit tests for null TRD, null/empty expediente, expediente+unidad validation and legacy update.
- [x] 12.7 Update OpenSpec/design/spec and frontend technical documentation with the corrected contract.
- [x] 12.8 Consolidate publishable technical documentation in a single self-contained SCRUM-250 document under `Arquitectura-Final`.
