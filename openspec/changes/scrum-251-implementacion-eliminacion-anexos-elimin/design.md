## Context

- Jira issue key: SCRUM-251
- Jira summary: IMPLEMENTACION-ELIMINACION-ANEXOS-ELIMINAR-DOCUMENTOS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-251
- Rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Multi-repo reference: `openspec/context/multi-repo-context.md`

## Problem

Delete StorageEngineV2 already removes the storage document and its main operational state, including dynamic gabinete, disk counters, inventory, expediente/unidad and `logdocuarchi`. Jira SCRUM-251 identifies one missing functional relation:

- Table: `ra_anexos_respuesta`
- Lookup key: `id_imagen_gabinete = idAlmacen` and `nombre_gabinete = nombreGabinete`
- Relevant columns: `id_anexo_respuesta`, `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`, `id_imagen_gabinete`, `nombre_gabinete`, `nombre_archivo`

If the relation survives the document delete, `ra_anexos_respuesta.id_imagen_gabinete` can point to a storage document that no longer exists.

## Scope

In scope:

- Resolve matching `ra_anexos_respuesta` rows during Delete StorageEngineV2 DB mutation phase.
- Delete all matching rows inside the same DB transaction.
- Preserve rollback guarantees for later failures in inventory, expediente, workflow, audit or commit.
- Extend mutation report, error catalog, observability, tests and technical documentation.

Out of scope unless discovered during implementation:

- New public API endpoints.
- New request DTOs.
- Frontend behavior changes beyond documenting any visible mutation report fields.
- Physical delete changes except confirming it still runs after successful DB commit.

## Source Of Truth

The cleanup is keyed by the storage document identity already used by Delete StorageEngine:

```text
Storage document
  idAlmacen + nombreGabinete
      |
      v
ra_anexos_respuesta
  id_imagen_gabinete + nombre_gabinete
      |
      v
ra_respuesta_radicado
```

The implementation must not infer cleanup from `nombre_archivo`; it is metadata for validation/reporting, not the lookup key.

## Design Decisions

1. `ra_anexos_respuesta` is a document-dependent relation. If the storage document is deleted, matching response attachment relations must be removed.
2. Cleanup is part of the DB mutation phase, not a post-commit action.
3. Zero matching rows is allowed and must not block document deletion.
4. Multiple matching rows are data debt. Delete all matching rows, emit warning/audit signal, and continue if the cleanup succeeds.
5. A cleanup failure, inconsistent resolved row, invalid cleanup input, or rows-affected mismatch rolls back the full transaction.
6. All DB access must use `DapperCrudEngine`, `QueryOptions`, and the shared `IDbConnection`/`IDbTransaction`.
7. User-facing errors must come from the centralized delete error contract. Technical detail stays in logs.

## Repository Contract

Add typed repository operations to the existing Delete StorageEngine write repository:

- `ResolveAnexosRespuestaByDocumentoAsync(nombreGabinete, idAlmacen, connection, transaction)`
- `DeleteAnexosRespuestaByDocumentoAsync(nombreGabinete, idAlmacen, connection, transaction)`

Add model:

- `StorageDeleteAnexoRespuestaRow`

Fields:

- `IdAnexoRespuesta`
- `IdRespuestaRadicado`
- `IdImagenGabinete`
- `NombreGabinete`
- `NombreArchivo`

The repository must reject invalid input before building `QueryOptions` and must not use manual SQL, interpolated SQL, concatenated SQL, direct `ExecuteAsync`, or direct `QueryAsync`.

## Transaction Flow

Target DB phase:

```text
Delete request
  -> restriction pipeline
  -> open DB transaction
  -> lock document
  -> lock disk
  -> resolve ra_anexos_respuesta
  -> delete gabinete document row
  -> update disco_detalle counters
  -> delete ra_anexos_respuesta
  -> delete/update inventory state
  -> update expediente/unidad state
  -> clean workflow relation if present
  -> insert logdocuarchi
  -> commit DB transaction
  -> physical delete phase
```

The exact placement relative to existing inventory/expediente/workflow calls may follow the current coordinator structure, but these invariants are mandatory:

- Resolve and delete response attachment rows before commit.
- Roll back if a later DB mutation fails.
- Do not start physical delete before commit.
- Do not report successful audit semantics after rollback.

## Runtime Validation

Before mutation:

- `context` exists.
- `snapshot` exists.
- `request`/context data is sufficient to resolve `nombreGabinete`.
- `snapshot`/locked document data is sufficient to resolve `idAlmacen`.
- `idAlmacen > 0`.
- `nombreGabinete` is non-empty and valid under existing storage table-name rules.
- `connection` is non-null and open.
- `transaction` is non-null.

After resolver:

- Each row has valid `id_anexo_respuesta`.
- Each row has valid `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`.
- Each row has `id_imagen_gabinete` equal to `idAlmacen`.
- Each row has `nombre_gabinete` equal to `nombreGabinete`.
- `nombre_archivo` null or length anomalies are handled according to confirmed schema policy. If they do not affect the lookup key, prefer warning unless the deployed schema makes them invalid.
- Deleted row count must match resolved row count when cleanup executes.

## Cleanup Matrix

| Case | Action | Transaction | Report |
|---|---|---|---|
| No matching rows | Continue delete | Commit if later steps pass | found 0, deleted 0 |
| One matching row | Delete row | Commit if later steps pass | found 1, deleted 1 |
| Multiple matching rows | Delete all matching rows and warn | Commit if later steps pass | found N, deleted N, duplicate warning |
| Resolver throws/fails | Stop | Rollback | cleanup failed |
| Delete throws/fails | Stop | Rollback | cleanup failed |
| Deleted count mismatch | Stop | Rollback | cleanup failed |
| Inconsistent row/FK | Stop | Rollback | inconsistent |
| Later inventory/expediente/log failure | Stop | Rollback, including attachment cleanup | rollback executed |
| Commit failure | Stop | Rollback attempt | rollback executed if possible |

## Error Contract

Minimum codes:

- `DELETE_RESPONSE_ATTACHMENT_NOT_FOUND`
- `DELETE_RESPONSE_ATTACHMENT_INCONSISTENT`
- `DELETE_RESPONSE_ATTACHMENT_DUPLICATED`
- `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED`

`NOT_FOUND` is informational/reportable for zero matching rows. It must not fail the delete by itself.

`DUPLICATED` is a warning/reportable condition when multiple matching rows are found and cleanup succeeds. It becomes a failure only if validation or cleanup cannot safely proceed.

## Mutation Report

Extend `StorageDeleteMutationReport` with:

- `ResponseAttachmentRowsFound`
- `ResponseAttachmentRowsDeleted`
- `ResponseAttachmentCleanupExecuted`
- `ResponseAttachmentCleanupFailed`
- `RollbackExecuted`
- `RowsAffected["delete_response_attachments"]`

The report must stay internally consistent across success, controlled failure and rollback paths, and must preserve existing fields for gabinete, disk, inventory, expediente, workflow, audit and physical handoff.

## Observability

Required log events:

- Lookup started.
- Rows found.
- Rows deleted.
- No rows found.
- Multiple rows found.
- Metadata anomaly.
- Inconsistent source-of-truth row.
- Cleanup failure.
- Rollback caused by cleanup or later DB failure.
- Commit completed with cleanup counters.

Required fields where available:

- `requestId`
- `correlationId`
- `transactionId`
- `storageOperationId`
- `idAlmacen`
- `nombreGabinete`
- `idRespuestaRadicado`
- `usuarioId`
- `attachmentRowsFound`
- `attachmentRowsDeleted`
- `attachmentCleanupExecuted`
- `attachmentCleanupFailed`
- `rollbackExecuted`
- `durationMs`

## Tests

Repository tests:

- Resolver uses `ra_anexos_respuesta`.
- Resolver filters by `id_imagen_gabinete` and `nombre_gabinete`.
- Delete uses the same filters and shared transaction.
- Invalid input is rejected.

Coordinator tests:

- Zero rows continues and commits.
- One row deletes and commits.
- Multiple rows delete all and warn/report duplicate.
- Resolver failure rolls back.
- Delete failure rolls back.
- Rows mismatch rolls back.
- Inconsistent row rolls back.
- Later mutation failure rolls back the already executed attachment cleanup.

Contract/report tests:

- Mutation report success shape.
- Mutation report rollback shape.
- Catalog-based errors.
- No stack traces in response.
- Existing `AppResponses` shape remains intact.

Integration/E2E:

- MySQL/Testcontainers coverage for insert, delete and rollback when available.
- E2E/manual evidence for document + response radicado + `ra_anexos_respuesta` relation.
- Explicit skip reason if Docker/Testcontainers is unavailable.

## Documentation Targets

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Integracion-Frontend-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/01-Arquitectura-Final-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/02-Diagrama-Secuencia-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/03-Diagrama-Clases-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/04-Diagrama-Estados-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/06-Catalogo-Codigos-Error-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/07-Observabilidad-Trazabilidad-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/09-Runbook-Soporte-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/10-ADR-Delete-StorageEngine.md`

## Open Questions

- Confirm whether satellite repos in `sync.md` must become `implementation_required`; current coordinator checkout mainly exposes tests/docs references to those projects.
- Confirm deployed max length for `ra_anexos_respuesta.nombre_gabinete` and `nombre_archivo`.
- Confirm whether `nombre_archivo null` is blocking or warning-only.
- Confirm final ordering relative to existing workflow relation cleanup if both relations exist.
