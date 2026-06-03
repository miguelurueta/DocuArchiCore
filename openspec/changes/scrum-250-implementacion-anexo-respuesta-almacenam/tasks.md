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
- [ ] 7.8 Review and correct consumed temporary upload cleanup for the final storage flow: after a successful storage transaction and physical copy, remove the consumed `RutaTemporalId`/`ArchivoTemporalId` session with `DeleteCompletedAsync` without turning cleanup failure into a failed storage response.
- [ ] 7.9 Review chunk cleanup after `CompleteAsync`: keep the assembled final temporary file and metadata available for storage consumption, but remove completed `chunks` when safe, with warning logs if cleanup cannot be completed.

## 8. API and Dependency Injection

- [ ] 8.1 Keep existing storage endpoint route unless implementation discovers a new route is required.
- [ ] 8.2 Register new services below `// Services (L)` in `DocuArchi.Api/Program.cs`.
- [ ] 8.3 Register new repositories below `// Repositories (R)` in `DocuArchi.Api/Program.cs`.
- [ ] 8.4 Preserve `AppResponses` and controller try/catch behavior for existing storage endpoint.
- [ ] 8.5 Register AutoMapper mapping only if new mapping is required by the implementation.

## 9. Tests

- [ ] 9.1 Add DTO/contract tests for full DTO, partial DTO, null anexo and valid storage request.
- [ ] 9.2 Add `AnexoRespuestaValidatorTests`.
- [ ] 9.3 Add `RespuestaRadicadoAnexoWriteRepositoryTests` verifying `QueryOptions`, filters, transaction parameters and no direct SQL execution.
- [ ] 9.4 Add `StorageTransactionCoordinatorAnexoRespuestaTests` for valid insert, null anexo, parent not found, inactive/cancelled parent, duplicate, FK invalid, insert failure and rollback.
- [ ] 9.5 Add error catalog/factory tests for all required codes and HTTP/meta status mapping.
- [ ] 9.6 Add regression tests proving current StorageEngineV2 storage still works without `AnexoRespuesta`.
- [ ] 9.7 Add MySQL Testcontainers integration tests with `ra_respuesta_radicado` and `ra_anexos_respuesta` schema/seed, or skipped-with-reason evidence if Docker is unavailable.
- [ ] 9.8 Add E2E evidence using `Tools/e2e-agent` when local API, credentials and fixtures are available.
- [ ] 9.9 Cover E2E success: storage request creates cabinet/inventory/expediente as applicable and `ra_anexos_respuesta`.
- [ ] 9.10 Cover E2E duplicate/rollback if fixtures allow it.
- [ ] 9.11 Add E2E evidence for temporary upload cleanup: upload by chunks, complete, execute final storage, verify the consumed temporary route no longer exists and verify no completed `chunks` directory remains.
- [ ] 9.12 Add E2E negative/rollback evidence proving temporary cleanup does not remove files before the storage operation has safely consumed them.
- [ ] 9.13 Add E2E TTL/cleanup evidence, or blocked evidence, for stale temporary sessions through the configured cleanup hosted service.
- [ ] 9.14 Run focused tests and then `dotnet test` when feasible.

## 10. Documentation

- [ ] 10.1 Create `Docs/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/SCRUM-250-Arquitectura-AnexosRespuesta.md`.
- [ ] 10.2 Create `SCRUM-250-Implementacion-Detallada-AnexosRespuesta.md`.
- [ ] 10.3 Create `SCRUM-250-Integracion-Frontend-AnexosRespuesta.md`.
- [ ] 10.4 Create `SCRUM-250-Pruebas-AnexosRespuesta.md`.
- [ ] 10.5 Create `SCRUM-250-Observabilidad-AnexosRespuesta.md`.
- [ ] 10.6 Create `SCRUM-250-Metadata.md`.
- [ ] 10.7 Create `SCRUM-250-ADR-AnexosRespuesta.md`.
- [ ] 10.8 Add separate Mermaid sequence, classes and states diagram files.
- [ ] 10.9 Document source-of-truth table analysis, validation matrix, rollback matrix, error catalog, mutation report and E2E evidence.

## 11. Validation and Publish Readiness

- [ ] 11.1 Run `openspec.cmd validate scrum-250-implementacion-anexo-respuesta-almacenam`.
- [ ] 11.2 Run focused tests for changed repos.
- [ ] 11.3 Complete all implementation tasks or document explicit blocked items before `opsxj:orchestrate:publish`.
- [ ] 11.4 Run `opsxj:orchestrate:publish -- SCRUM-250 -NonInteractive` only after OpenSpec review and tasks completion policy is satisfied.
