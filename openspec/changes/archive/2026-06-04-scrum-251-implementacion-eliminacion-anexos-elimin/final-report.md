## SCRUM-251 Final Report

### Scope

Implemented transactional cleanup of `ra_anexos_respuesta` during Delete StorageEngineV2.

The cleanup uses the storage document identity as source of truth:

```text
id_imagen_gabinete = idAlmacen
nombre_gabinete = nombreGabinete
```

`nombre_archivo` remains metadata only; anomalies are logged as warnings and do not block cleanup.

### Files Modified

Root repo:

- `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/proposal.md`
- `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/design.md`
- `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/specs/jira-scrum-251/spec.md`
- `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/sync.md`
- `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/tasks.md`
- `openspec/changes/scrum-251-implementacion-eliminacion-anexos-elimin/final-report.md`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteWriteRepositoryTests.cs`
- `tests/TramiteDiasVencimiento.Tests/StorageDeleteTransactionCoordinatorTests.cs`
- `Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9926.inputs.json`
- `Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9931.inputs.json`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/**`

Satellite repos:

- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageAnexoRespuestaErrorCatalog.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteMutationReport.cs`

### Build And Tests

Focused unit tests:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageDeleteWriteRepositoryTests|StorageDeleteTransactionCoordinatorTests"
```

Result: passed, 25/25.

After adding invalid snapshot guard tests:

Result: passed, 27/27.

Additional coverage:

- Invalid `Snapshot.IdAlmacen` fails before opening a DB connection.
- Invalid `Snapshot.NombreGabinete` fails before opening a DB connection.

After adding repository technical failure logging tests:

Result: passed, 29/29.

Additional coverage:

- `ResolveAnexosRespuestaByDocumentoAsync` logs `LogLevel.Error` and exposes a generic exception message when the engine fails.
- `DeleteAnexosRespuestaByDocumentoAsync` logs `LogLevel.Error` and exposes a generic exception message when the engine fails.

Broader Delete/StorageDelete tests:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Delete|FullyQualifiedName~StorageDelete"
```

Result: passed, 145/145.

OpenSpec validation:

```powershell
openspec.cmd validate scrum-251-implementacion-eliminacion-anexos-elimin
```

Result: valid.

Whitespace check:

```powershell
git diff --check
```

Result: no whitespace errors. Git emitted LF/CRLF conversion warnings for modified files.

### E2E Evidence

Blocked attempt:

- Input: `idAlmacen=9926`, `nombreGabinete=Correspo`, `sourceModule=WORKFLOW`.
- Result: HTTP 403.
- Blocking rule: `DELETE_FORBIDDEN_OWNER`.
- Cleanup was not reached.
- Report: `Tools/e2e-agent/reports/api-e2e-auto-20260604T124557Z-eliminar-documento/api-e2e-auto-20260604T124557Z.summary.json`.

Successful SCRUM-251 run:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9931.inputs.json --allow-mutations --allow-destructive
```

Result: passed.

- Endpoint: `DELETE /api/gestor-documental/eliminar-documento/9931?nombreGabinete=Correspo&sourceModule=WORKFLOW`
- HTTP status: 200
- Report: `Tools/e2e-agent/reports/api-e2e-auto-20260604T124810Z-eliminar-documento/api-e2e-auto-20260604T124810Z.summary.json`
- Cleanup evidence from logs:
  - `idRespuestaRadicado=640`
  - `attachmentRowsFound=1`
  - `attachmentRowsDeleted=1`
  - `attachmentCleanupExecuted=True`
  - `attachmentCleanupFailed=False`
  - DB commit completed before physical phase
  - Physical phase completed with `DELETE_PHYSICAL_OK`

### Mutation Report Evidence

Implemented fields:

- `ResponseAttachmentRowsFound`
- `ResponseAttachmentRowsDeleted`
- `ResponseAttachmentCleanupExecuted`
- `ResponseAttachmentCleanupFailed`
- `RollbackExecuted`
- `RowsAffected["delete_response_attachments"]`

Covered by unit tests and E2E log evidence.

### Documentation Updated

- Detailed implementation doc.
- Frontend/integrator contract doc.
- Architecture final docs 01 through 10.
- Sequence, class, state, priority matrix, error catalog, observability, test criteria, runbook and ADR.

### Closure Decision

Docker/Testcontainers integration tasks were closed as skipped by user confirmation because Docker is not available in the local environment.

Alternative evidence retained:

- Repository and coordinator unit tests.
- Local E2E success for `idAlmacen=9931`, `nombreGabinete=Correspo`, `sourceModule=WORKFLOW`.
- Rollback behavior covered by coordinator unit tests.
- Technical implementation evidence in `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-251-Implementacion-Limpieza-Anexos-Respuesta-Delete-StorageEngine.md`.

### Residual Risks

- Docker/Testcontainers integration tests could not run because the local Docker Desktop Linux engine pipe was unavailable.
- Rollback E2E for forced cleanup/later mutation failure was marked not feasible locally because it would require synthetic destructive DB failure; rollback behavior is covered by coordinator unit tests.
- `correlationId`, `transactionId` and `storageOperationId` were not added because the current delete context does not expose those fields.
- Repository cleanup methods log technical exceptions locally and propagate generic exceptions to the coordinator, where they are mapped to controlled responses without exposing stack traces.
- `nombre_archivo` is treated as metadata. Invalid/null/over-length values produce warning logs and do not block cleanup because the lookup key is `id_imagen_gabinete + nombre_gabinete`.

### Publish Readiness

All OpenSpec tasks are now checked. Docker/Testcontainers coverage is closed as explicitly skipped due unavailable Docker.
