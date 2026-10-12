## 1. Baseline and boundaries

- [x] 1.1 Compare every owning repository with `origin/main`, confirm clean worktrees and record the exact baseline SHA before implementation.
- [x] 1.2 Reconfirm shared consumers of `ExpedienteDetalleDto` and `ResolveLookupAsync`; record JSON/OpenAPI creation and detail contracts that must not change.
- [x] 1.3 Run existing focal tests for expediente edit and execute `Tools/e2e-agent` inventory; record counts, skips and infrastructure limitations.

## 2. MiApp.DTOs edit-only contract

- [x] 2.1 Introduce or adapt an edit-specific expediente projection that preserves all existing edit-model JSON names and adds nullable `identificacionResponsable`.
- [x] 2.2 Keep the DTO used by `GET /api/gestion-expedientes/{idExpediente}` unchanged and document `rowVersion` as required and opaque.
- [x] 2.3 Add serialization tests proving the field is additive in edit-model and absent from the general detail contract.

## 3. MiApp.Repository stable transaction result

- [x] 3.1 Build `ExpedienteEditResult` from trusted values loaded before the write and remove the essential `GetForEditAsync` call after commit.
- [x] 3.2 Preserve the single conditional `UPDATE` by `ID_EXPEDIENTE + fecha_registro`, explicit zero-row conflict, one transaction and no success log on conflict.
- [x] 3.3 Add disposable MySQL integration coverage for two simultaneous updates, exactly one success/one conflict, one mutation/one log and rollback when log insertion fails.
- [x] 3.4 Document MySQL version, `fecha_registro` precision, schema/seed isolation and cleanup; never use tenant or shared QA data.

## 4. MiApp.Services edit-specific behavior

- [x] 4.1 Map persisted responsible name and identification into the edit-only projection without synthesizing browser data.
- [x] 4.2 Add `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` through the institutional catalog/factory and map nonexistent, inactive or ambiguous positive responsible to HTTP 422.
- [x] 4.3 Isolate responsible validation from shared creation lookup semantics and add creation regressions for null, valid and invalid responsible.
- [x] 4.4 Add structured, sanitized stage logging with `requestId`, available `usuarioId`, `stage`, `durationMs`, `errorCode`, `metaStatus` and `httpStatus` for all required outcomes.
- [x] 4.5 Add focal tests for responsible preservation/replacement/error, no post-commit read dependency, sanitized errors and protected state/autorregistro/organization/cycle rules.

## 5. DocuArchi.Api contract and composition

- [x] 5.1 Declare `AppResponses<ExpedienteEditModelDto>` with HTTP 422 for organization failure on GET edit-model.
- [x] 5.2 Document PUT `rowVersion` as obligatory and opaque, HTTP 409 for stale version and HTTP 422 for invalid responsible.
- [x] 5.3 Keep controllers delegated, authenticated and free of SQL/repository access; keep DI only in `GestionExpedientesServiceCollectionExtensions`.
- [x] 5.4 Add controller, catalog/factory, DI and generated-OpenAPI tests for success, 400, 403, 409, 422 and sanitized 500 responses.

## 6. End-to-end regression evidence

- [x] 6.1 Add or update the focal live scenario under `Tools/e2e-agent` only after recording inventory evidence.
- [x] 6.2 Verify edit-model historical responsible contract, successful PUT, stale-token conflict and protected state/autorregistro behavior against disposable or authorized data.
- [x] 6.3 Verify create-model, POST creation, general detail and contextual cycles remain unchanged; record any E2E blocker without claiming approval.

## 7. Canonical documentation

- [x] 7.1 Update the existing `Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/` documents and diagrams; do not duplicate files to renumber them.
- [x] 7.2 Correct optional-rowVersion wording and document contracts, functions, observability, post-commit result, MySQL evidence, TOCTOU risk and frontend compatibility.
- [x] 7.3 Produce the final `brecha -> causa -> corrección -> prueba` traceability and separate executed evidence from blocked or pending evidence.

## 8. Validation and publication gates

- [x] 8.1 Build and test each owning repository in dependency order, including serialization, service, repository MySQL, controller, DI and OpenAPI checks.
- [x] 8.2 Validate OpenSpec strictly and run the context-reference and backend architecture reviews against the final commit.
- [x] 8.3 Compare every diff with `origin/main`; confirm no changes to React, schema, creation, routes, permissions, cycles, `MiApp.Models` or `DocuArchiCore.Abstractions`.
- [ ] 8.4 Publish satellite PRs in the declared compatible sequence and run full reconstruction only on the final DocuArchiCore integration PR. <!-- opsxj:post-publish -->
