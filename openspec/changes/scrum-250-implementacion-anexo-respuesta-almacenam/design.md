## Context

- Jira issue key: SCRUM-250
- Jira summary: IMPLEMENTACION-ANEXO-RESPUESTA-ALMACENAMIENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-250

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

StorageEngineV2 currently stores the document, cabinet row, inventory, expediente/index data and workflow log inside a transactional coordinator, but it does not persist the relationship between a stored document and a response-radicado record in `ra_anexos_respuesta`.

SCRUM-250 must add formal transactional support for response-radicado attachments. When a storage request carries optional response-attachment metadata, the system must insert exactly one row in `ra_anexos_respuesta` using the same database connection and transaction used by `StorageTransactionCoordinator`. If that insert or its validations fail, the entire storage operation must roll back so there are no orphan cabinet, inventory, expediente, index, workflow or audit artifacts.

## Source Of Truth

Real table supplied by Jira:

```sql
CREATE TABLE ra_anexos_respuesta (
  id_anexo_respuesta int(10) NOT NULL AUTO_INCREMENT,
  ra_respuesta_radicado_ID_RESPUESTA_RADICADO int(10) unsigned NOT NULL,
  id_imagen_gabinete int(10) NOT NULL,
  nombre_gabinete varchar(10) NOT NULL,
  nombre_archivo varchar(120) NOT NULL,
  PRIMARY KEY (id_anexo_respuesta),
  KEY ra_anexos_respuesta_FKIndex1 (ra_respuesta_radicado_ID_RESPUESTA_RADICADO),
  CONSTRAINT ra_anexos_respuesta_ibfk_1
    FOREIGN KEY (ra_respuesta_radicado_ID_RESPUESTA_RADICADO)
    REFERENCES ra_respuesta_radicado (ID_RESPUESTA_RADICADO)
    ON DELETE CASCADE
    ON UPDATE CASCADE
);
```

Mandatory implementation checks:

- PK: `id_anexo_respuesta`.
- FK: `ra_respuesta_radicado_ID_RESPUESTA_RADICADO` to `ra_respuesta_radicado.ID_RESPUESTA_RADICADO`.
- Index: `ra_anexos_respuesta_FKIndex1`.
- NOT NULL columns: response id, `id_imagen_gabinete`, `nombre_gabinete`, `nombre_archivo`.
- Length limits: `nombre_gabinete <= 10`, `nombre_archivo <= 120`.
- Cascades: deleting/updating the parent response cascades relationship rows.

If the runtime database schema differs from this source of truth, implementation must stop before mutation and document the mismatch.

## Current Architecture

Relevant existing routes and classes:

- API route: `DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs`.
- Storage request DTO: `MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoRequest.cs`.
- Storage orchestration: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/DocumentStorageOrchestrator.cs`.
- Transaction coordinator: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Transaction/StorageTransactionCoordinator.cs`.
- Transaction contract: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Transaction/IStorageTransactionCoordinator.cs`.
- Current response attachment read side: `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs`.
- Existing response model: `MiApp.Models/Models/GestionCorrespondencia/RaRespuestaRadicado.cs`.
- Dapper engine: `MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.cs`.

Current transaction order in `StorageTransactionCoordinator`:

1. Open DB connection.
2. Begin serializable transaction.
3. Resolve descriptors.
4. Insert dynamic cabinet row.
5. Insert inventory when enabled.
6. Execute expediente/unidad legacy when enabled.
7. Update cabinet metadata.
8. Ensure tipo-documento descriptor.
9. Insert electronic index when enabled.
10. Insert workflow log when applicable.
11. Commit.

SCRUM-250 must insert the response-attachment relationship after storage identity and final naming are known and before commit. It must participate in the same transaction and fail the full transaction on validation, duplicate, FK or insert errors.

## Proposed Contract

Add optional metadata to `AlmacenarDocumentoRequest`:

```csharp
public AnexoRespuestaStorageDto? AnexoRespuesta { get; init; }
```

Add DTO in `MiApp.DTOs/DTOs/GestorDocumental/AlmacenamientoDocumental/AnexoRespuestaStorageDto.cs`:

```csharp
public sealed class AnexoRespuestaStorageDto
{
    public long IdRespuestaRadicado { get; init; }
    public string? NombreArchivo { get; init; }
    public string? TipoAdjunto { get; init; }
    public string? Observacion { get; init; }
}
```

Persistence rules:

- Persist only `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`, `id_imagen_gabinete`, `nombre_gabinete`, `nombre_archivo`.
- `TipoAdjunto` and `Observacion` are functional metadata only. They must not be persisted because the table has no such columns.
- `NombreArchivo` represents the original filename selected/uploaded by the user in the frontend and MUST be sent by the frontend when `AnexoRespuesta` is present. The backend must not replace it with the physical storage filename (`DIG...`) or invent a fallback value.
- Because `ra_anexos_respuesta.nombre_archivo` is `varchar(120)` and device filenames may exceed that limit, the backend normalizes the frontend value by trimming whitespace and truncating it to 120 characters before persistence. Empty names, paths and invalid filename characters are still rejected.

## Repo Impact

### DocuArchi.Api

- Keep existing storage endpoint route.
- Register new interfaces below existing `// Services (L)` and `// Repositories (R)` sections in `Program.cs`.
- Do not create a new controller unless implementation discovers a separate validation endpoint is required.

### MiApp.DTOs

- Add `AnexoRespuestaStorageDto`.
- Extend `AlmacenarDocumentoRequest` with optional `AnexoRespuesta`.
- Preserve compatibility when `AnexoRespuesta` is null.

### MiApp.Models

- Add persistence model for `ra_anexos_respuesta`, for example `RaAnexoRespuesta`.
- Add operational models such as `StorageAnexoRespuestaMutationReport` and validation result rows if needed.
- Do not add columns that do not exist in the real table.

### MiApp.Repository

- Add `IRespuestaRadicadoAnexoWriteRepository` and `RespuestaRadicadoAnexoWriteRepository`.
- Use `IDapperCrudEngine` and `QueryOptions` only.
- Methods must accept `IDbConnection` and `IDbTransaction` for transaction participation.
- Required methods:
  - `ValidateRespuestaRadicadoAsync(...)`.
  - `ExistsAnexoRespuestaAsync(...)`.
  - `InsertAnexoRespuestaAsync(...)`.
  - optionally `ValidateSourceOfTruthAsync(...)` if schema validation is placed at repository boundary.

### MiApp.Services

- Add validator, error catalog/factory, mutation report builder and transaction integration.
- Modify `StorageTransactionCoordinator` to invoke the anexo-response write path before commit and after enough metadata is known.
- Ensure all new collaborators are interface-based and same-file-with-implementation when matching current local pattern.

### DocuArchiCore

- Keep OpenSpec, documentation and E2E evidence.

## Validation Rules

Request/runtime validation:

- `AnexoRespuesta` null is allowed and must preserve current storage behavior.
- If `AnexoRespuesta` is present:
  - `IdRespuestaRadicado > 0`.
  - `idAlmacen > 0` from reserved identity.
  - `NombreGabinete` required, trimmed, length <= 10.
  - `NombreArchivo` required from frontend when `AnexoRespuesta` is present, trimmed and truncated to 120 before persistence.
  - reject null/empty/whitespace values.
  - reject invalid control/path characters in `NombreArchivo`.
  - reject source-of-truth mismatch.

Business validation:

- Parent response exists in `ra_respuesta_radicado`.
- Parent response is active and allows anexos according to the real available fields/rules in the repository row.
- Parent response is not cancelled/anulled when those states are detectable in the real model.
- Duplicate relation is rejected for the same `IdRespuestaRadicado + id_imagen_gabinete + nombre_gabinete`.

Cabinet metadata validation for the base storage request:

- `APLICA_TRD=1` and `ASIGNA_UNIDAD=1` are support/configuration flags, not mandatory-input flags.
- `Trd` may be null. If present, only informed invalid IDs are rejected.
- `Expediente` may be null or contain null IDs.
- `IdExpediente` and `IdUnidadConservacion` may be sent together.
- When `IdExpediente > 0`, `IdClaseDocumento > 0` remains required for legacy consistency.
- When `IdUnidadConservacion > 0`, `IdClaseDocumento > 0` remains required for legacy consistency.
- `IdExpediente` maps to `ID_EXPEDIENTE` and `NombreExpediente` maps to physical cabinet column `EXPEDIENTE`.
- `IdUnidadConservacion` maps to `ID_UNIDAD_CONSERVACION` and `NombreUnidadConservacion` maps to `UNIDADCONSERVA`.
- `IdTipoUnidadDocumental` is optional frontend metadata and is preferred when present; otherwise the backend preserves legacy inference.

Duplicate behavior:

- Error code: `STORAGE_ANEXO_RESPUESTA_DUPLICATED`.
- HTTP: `409`.
- `meta.status = business`.

## Error Contract

Create:

- `StorageAnexoRespuestaErrorCatalog`.
- `StorageAnexoRespuestaErrorDescriptor`.
- `StorageAnexoRespuestaErrorFactory`.

Descriptor fields:

- `Code`
- `Type`
- `TechnicalMessage`
- `UserMessage`
- `HttpStatus`
- `MetaStatus`
- `SuggestedAction`

Required codes:

- `STORAGE_ANEXO_RESPUESTA_INVALID`
- `STORAGE_ANEXO_RESPUESTA_NOT_FOUND`
- `STORAGE_ANEXO_RESPUESTA_INACTIVE`
- `STORAGE_ANEXO_RESPUESTA_DUPLICATED`
- `STORAGE_ANEXO_RESPUESTA_INSERT_FAILED`
- `STORAGE_ANEXO_RESPUESTA_FK_INVALID`
- `STORAGE_ANEXO_RESPUESTA_TRANSACTION_FAILED`
- `STORAGE_ANEXO_RESPUESTA_UNEXPECTED`

No stack trace or SQL details may be returned to clients. Technical details belong in structured logs.

## Transaction Design

Target order:

1. Reserve identity.
2. Insert dynamic cabinet row.
3. Insert inventory/TRD when enabled.
4. Execute expediente/unidad legacy when enabled.
5. Update cabinet metadata.
6. Ensure tipo-documento descriptor.
7. Insert electronic index when enabled.
8. Insert workflow log when applicable.
9. Validate and insert `ra_anexos_respuesta` when `AnexoRespuesta` is provided.
10. Commit.

Rollback matrix:

| Scenario | Expected result |
|---|---|
| Anexo validation fails | Full rollback, no cabinet/inventory/expediente/index/workflow/audit orphan. |
| Duplicate anexo relation | Full rollback, business error. |
| FK invalid | Full rollback, FK/business error. |
| Insert anexo fails | Full rollback, insert error. |
| Inventory fails before anexo | Full rollback, no anexo. |
| Expediente/index fails before anexo | Full rollback, no anexo. |
| Commit fails | Rollback attempted and failure logged. |

## Mutation Report

Create `StorageAnexoRespuestaMutationReport` with at least:

- `RequestId`
- `IdRespuestaRadicado`
- `IdAlmacen`
- `NombreGabinete`
- `NombreArchivo`
- `RowsAffected`
- `AnexoRespuestaCreated`
- `RollbackExecuted`
- `DuplicateDetected`
- `MutationStep`
- `DurationMs`

This report must be available to logs/tests as the operational source of truth.

## Observability

Information logs:

- anexo metadata detected;
- validation OK;
- insert started;
- insert completed;
- commit completed with relation created flag.

Warning logs:

- response not found;
- response inactive/anulled/cancelled;
- duplicate relation.

Error logs:

- rollback;
- insert failure;
- FK invalid;
- transaction failure.

Minimum structured fields:

- `requestId`
- `correlationId` when available
- `transactionId` when available
- `storageOperationId` when available
- `idAlmacen`
- `nombreGabinete`
- `idRespuestaRadicado`
- `nombreArchivo`
- `usuarioId`
- `rowsAffected`
- `mutationStep`
- `rollbackExecuted`
- `anexoRelationCreated`
- `anexoRelationDuplicated`
- `durationMs`

## Delete ADR

Create an ADR under SCRUM-250 docs to define future delete behavior for documents related to `ra_anexos_respuesta`.

Required decision points:

- Should delete clean the relation explicitly, rely on FK cascade, or block deletion?
- Should historical relation evidence remain somewhere?
- How will delete avoid orphaned response relationship rows?

SCRUM-250 does not have to implement delete behavior unless implementation discovers an immediate consistency defect, but the ADR must record the decision/risk.

## Documentation

Create final technical docs under:

`Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/`

Required files:

- `SCRUM-250-Documento-Tecnico-Publicable-AnexosRespuesta.md`
- `SCRUM-250-Integracion-Frontend-AnexosRespuesta.md`
- Mermaid diagrams for sequence, classes and states.

Detailed implementation, tests, observability, ADR, metadata and diagram evidence may be retained as non-final support under `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/` using `SCRUM-250-*` file names.

## Testing Strategy

Unit tests:

- `AnexoRespuestaValidatorTests`
- `RespuestaRadicadoAnexoWriteRepositoryTests`
- `StorageTransactionCoordinatorAnexoRespuestaTests`
- Error catalog/factory tests
- Contract shape tests for storage request with and without `AnexoRespuesta`

Integration tests:

- Use MySQL Testcontainers/Docker when available.
- Include `schema.sql` and `seed.sql` for `ra_respuesta_radicado` and `ra_anexos_respuesta`.
- Validate insert, FK, duplicate and rollback behavior with real DB transaction.

E2E tests:

- Use `Tools/e2e-agent` when local API, credentials and fixtures are available.
- Validate real StorageEngineV2 request with `AnexoRespuesta`.
- Verify `ra_anexos_respuesta`, cabinet row, inventory, expediente/index when applicable and `logdocuarchi`.
- Validate duplicate returns 409/business and rollback leaves no orphan.

## Acceptance Criteria

- Existing storage without `AnexoRespuesta` remains compatible.
- Storage with valid `AnexoRespuesta` creates one row in `ra_anexos_respuesta` inside the same transaction.
- Duplicate relation is blocked with `STORAGE_ANEXO_RESPUESTA_DUPLICATED`.
- Runtime validation rejects invalid/partial payloads with controlled errors.
- FK/schema/source-of-truth mismatch cannot create partial storage.
- No manual SQL, direct `ExecuteAsync`, direct `QueryAsync`, direct `ExecuteScalarAsync`, interpolation or SQL concatenation in new write path.
- Tests and documentation are complete.
