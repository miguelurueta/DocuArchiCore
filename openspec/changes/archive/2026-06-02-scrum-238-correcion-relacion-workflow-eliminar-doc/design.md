## Context

- Jira issue key: SCRUM-238
- Jira summary: CORRECION-RELACION-WORKFLOW-ELIMINAR-DOCMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-238
- Endpoint in scope: `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`
- Existing reference change: SCRUM-236 fixed expediente source-of-truth for the same DeleteDocumento pipeline.

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-236-Fix-Expediente-Cerrado-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/`

## Problem Statement

The current DeleteDocumento workflow restriction blocks when `StorageDeleteSnapshot.IdTareaWorkflow > 0`.
That value currently comes from `logdocuarchi.ID_TAREA_WF`.

This is too broad. `logdocuarchi` is audit/history, not the functional workflow source of truth. Historical operations such as view, index edit, annotations, or PDF actions can leave `ID_TAREA_WF > 0` and produce false `DELETE_WORKFLOW_BLOCKED` responses even when the document is not the principal image for an active workflow task.

SCRUM-238 must replace that audit-based block with legacy-compatible workflow relation resolution from the route-specific table:

```text
dat_adic_tar{nombreRuta}
```

## Goals

- Stop blocking only because `logdocuarchi.ID_TAREA_WF > 0`.
- Resolve functional workflow relation from `dat_adic_tar{nombreRuta}`.
- Block only when the document is the principal workflow image and cannot be safely replaced.
- Allow deletion when the workflow relation exists but `ID_IMAGEN` is null, zero, or references another document.
- When deleting from `sourceModule=WORKFLOW`, allow deletion of the principal document only if a replacement document exists and update `dat_adic_tar{nombreRuta}.ID_IMAGEN` transactionally.
- Preserve endpoint route, response shape, existing error code `DELETE_WORKFLOW_BLOCKED`, and pipeline ordering.
- Keep all DB access through `DapperCrudEngine` and `QueryOptions`.

## Non-Goals

- Do not redesign the DeleteDocumento endpoint.
- Do not change AppResponses contract.
- Do not remove workflow audit logging.
- Do not use `logdocuarchi` as a workflow block decision.
- Do not introduce raw SQL, `QueryAsync`, `ExecuteAsync`, SQL interpolation, or unvalidated dynamic table names.
- Do not change unrelated rules such as expediente, radicado/inventory, signed documents, shared documents, or ownership.

## Source Of Truth

Incorrect source for blocking:

```text
logdocuarchi.ID_TAREA_WF
```

Correct functional source:

```text
idAlmacen + nombreGabinete
  -> logdocuarchi
     latest general log:
       owner / last operation context
     latest workflow log:
       where id_tran = idAlmacen
         and GABINETE = nombreGabinete
         and ID_TAREA_WF is not null
         and ID_TAREA_WF > 0
       ordered by DATE_TRANS/HORA_REGISTRO descending
  -> idTareaWorkflow + idRutaWorkflow/nombreRuta when workflow hint exists
  -> dat_adic_tar{nombreRuta}
     where INICIO_TAREAS_WORKFLOW_ID_TAREA = idTareaWorkflow
  -> RADICADO, ID_IMAGEN, ID_GABINETE
  -> <nombreGabinete>
     where ENLASE = RADICADO
        and ID <> idAlmacen
```

`logdocuarchi` may still provide audit hints such as task/ruta ids, but the delete flow must not use the last generic log blindly. It must prefer the latest relevant workflow log with `ID_TAREA_WF > 0`; `dat_adic_tar{nombreRuta}` remains the functional source that confirms whether that hinted task still points to the document being deleted.

## Proposed Architecture

Rule/service/repository separation:

```text
DeleteWorkflowStateRule
  -> interprets resolved state only

IWorkflowDeleteRelationResolver
  -> validates runtime context
  -> coordinates source-of-truth resolution
  -> returns WorkflowDeleteRelationState

IWorkflowDeleteRelationRepository
  -> reads dat_adic_tar{nombreRuta}
  -> finds replacement document in <nombreGabinete>
  -> updates dat_adic_tar{nombreRuta}.ID_IMAGEN inside transaction
```

## Proposed Components

Models:

- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/WorkflowDeleteRelationState.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/WorkflowDeleteReplacementUpdate.cs`
- `StorageDeleteRequest.UsuarioLogin` and `StorageDeleteRestrictionContext.UsuarioLogin/DeleteAuditRutDocu` carry the authenticated login and resolved physical audit route into the transaction.

Repository:

- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/Workflow/IWorkflowDeleteRelationRepository.cs`

Service/resolver:

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Workflow/IWorkflowDeleteRelationResolver.cs`

Existing components to update:

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteWorkflowStateRule.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs`
- `DocuArchi.Api/Program.cs`

## Audit Log Contract

The SCRUM-238 delete transaction must keep `logdocuarchi` operationally compatible with legacy delete evidence for every supported delete source module, not only `WORKFLOW`:

- `USER_OPER` stores the normalized login from claim `login`, for example `LUZ.AGUILERA`; it falls back to numeric `usuarioid` only when the login claim is unavailable.
- `GABINETE` stores the gabinete in uppercase, for example `CONTABIL`.
- `RUT_DOCU` stores the physical legacy document path resolved from `system1rut.ruta_gabi`, gabinete uppercase plus disk, zero-padded folder, and `DIG{id:D8}.PDF`.
- `desc_op` stores `Eliminar`.
- `TIPOLOGIA_DOCUMENTAL` stores TRD data with this priority: `registro_producion_documental.DESCRIPCION_TIPO_DOCUMENTO`, then `registro_producion_documental.ID_TIPO_DOCUMENTO`, then `<gabinete>.TIPODOCUMENTO`. It must not use `DBT`, because `DBT` is delete/document state and can contain values such as `-2`.
- Module/workflow trace fields (`MODULO_REGISTRO`, `ID_TAREA_WF`, `ID_RUTA_WF`, `USER_PROPIETARIO`) remain part of the same audit row when available.

## Runtime Validation

Validate before any dynamic-table query:

- `idAlmacen > 0`
- `nombreGabinete` required and matches `^[A-Za-z0-9_]+$`
- `sourceModule` required
- `idTareaWorkflow > 0` only when workflow audit hints exist
- `idRutaWorkflow > 0` when route lookup is required
- `nombreRuta` required and matches `^[A-Za-z0-9_]+$`
- `radicado` required before replacement lookup
- replacement document id must be positive and different from `idAlmacen`
- replacement document must not already be deleted

Invalid runtime input must return a controlled restriction failure with code `DELETE_RUNTIME_INVALID`, safe message, and structured logs.

## Decision Matrix

| Case | Result |
| --- | --- |
| No relevant `logdocuarchi.ID_TAREA_WF > 0` hint | Allow workflow rule |
| `logdocuarchi.ID_TAREA_WF > 0` but no row in `dat_adic_tar{nombreRuta}` | Allow workflow rule |
| `dat_adic_tar{nombreRuta}.ID_IMAGEN` is null | Allow workflow rule |
| `ID_IMAGEN = 0` | Allow workflow rule |
| `ID_IMAGEN != idAlmacen` | Allow workflow rule |
| `ID_IMAGEN == idAlmacen`, no replacement document | Block with `DELETE_WORKFLOW_BLOCKED` |
| `ID_IMAGEN == idAlmacen`, replacement exists, `sourceModule=WORKFLOW` | Allow and mark replacement update pending |
| `ID_IMAGEN == idAlmacen`, replacement exists, `sourceModule!=WORKFLOW` | Block with `DELETE_WORKFLOW_BLOCKED` |
| Any resolved `dat_adic_tar{nombreRuta}` relation, `sourceModule!=WORKFLOW`, no gabinete master delete | Block with `DELETE_WORKFLOW_BLOCKED` |
| Any resolved `dat_adic_tar{nombreRuta}` relation, `sourceModule!=WORKFLOW`, with gabinete master delete | Allow as exceptional override |
| Invalid dynamic table name | Block with `DELETE_RUNTIME_INVALID` |
| Replacement update fails during delete transaction | Rollback full delete transaction |

## Transaction Behavior

When `WorkflowRequiresReplacementUpdate = true`, `StorageDeleteTransactionCoordinator` must update:

```text
dat_adic_tar{nombreRuta}.ID_IMAGEN = WorkflowReplacementDocumentId
```

The update must run in the same DB transaction as the logical delete mutations.

- If document delete fails, workflow update rolls back.
- If workflow update fails, document delete rolls back.
- No partial commit is acceptable.

## Response Behavior

Keep:

- Code: `DELETE_WORKFLOW_BLOCKED`
- HTTP mapping: `409`
- AppResponses shape unchanged.

Principal workflow document without safe replacement message:

```text
No se puede eliminar el documento porque es el documento principal de una tarea workflow y no existe otro documento relacionado para reemplazarlo.
```

Principal workflow document from non-WORKFLOW module message:

```text
Documento principal workflow debe eliminarse desde módulo WORKFLOW.
```

Technical logs may include ids and route names; public response must not expose stack traces.

## Observability

Log Information:

- workflow relation resolved
- replacement found
- replacement update executed

Log Warning:

- replacement missing
- source module incompatible
- legacy/audit hint does not resolve to a functional workflow relation

Log Error:

- workflow resolution failed
- replacement update failed

Log fields:

- `requestId`
- `idAlmacen`
- `nombreGabinete`
- `sourceModule`
- `idTareaWorkflow`
- `idRutaWorkflow`
- `nombreRuta`
- `workflowRelationResolved`
- `workflowMainDocumentId`
- `replacementFound`
- `replacementDocumentId`
- `replacementUpdateExecuted`
- `durationMs`

## Testing Strategy

Focused unit tests:

- `DeleteWorkflowStateRuleTests`
- `WorkflowDeleteRelationResolverTests`
- `WorkflowDeleteRelationRepositoryTests`
- `StorageDeleteTransactionCoordinatorTests`
- `StorageDeleteRestrictionDataProviderPermissionTests`

Minimum cases:

- audit task id without real workflow relation allows
- relation with `ID_IMAGEN != idAlmacen` allows
- relation with null/zero `ID_IMAGEN` allows
- principal image without replacement blocks
- principal image with replacement and `sourceModule=WORKFLOW` allows
- principal image with replacement and non-WORKFLOW source blocks
- invalid `nombreRuta` blocks with `DELETE_RUNTIME_INVALID`
- invalid `nombreGabinete` blocks with `DELETE_RUNTIME_INVALID`
- replacement document already deleted blocks
- workflow update failure rolls back transaction

QT/E2E evidence:

- visualiza/index-edit historical `ID_TAREA_WF > 0` but non-principal document does not block
- principal workflow document without replacement returns `409 DELETE_WORKFLOW_BLOCKED`
- principal workflow document with replacement from `WORKFLOW` deletes and updates `dat_adic_tar{nombreRuta}.ID_IMAGEN`

## Documentation Strategy

SCRUM-238 must not leave the existing DeleteDocumento architecture documentation stale. In addition to the SCRUM-specific implementation note, update the current technical documentation under:

```text
Docs/GestorDocumental/EliminarDocumento/StorageEngine/
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/
```

Minimum files to review and update when implementation changes behavior:

- `SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md`
- `SCRUM-215-Observabilidad-Delete-StorageEngine.md`
- `SCRUM-215-Pruebas-Delete-StorageEngine.md`
- `Arquitectura-Final/01-Arquitectura-Final-Delete-StorageEngine.md`
- `Arquitectura-Final/02-Diagrama-Secuencia-Delete.md`
- `Arquitectura-Final/03-Diagrama-Clases-Delete.md`
- `Arquitectura-Final/04-Diagrama-Estados-Delete.md`
- `Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`
- `Arquitectura-Final/06-Catalogo-Codigos-Error-Delete.md`
- `Arquitectura-Final/07-Observabilidad-Trazabilidad-Delete.md`
- `Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md`
- `Arquitectura-Final/09-Runbook-Soporte-Delete.md`
- `Arquitectura-Final/10-ADR-Delete-StorageEngine.md`
- `Arquitectura-Final/11-Diagramas-Funciones-Representativas.md`
- `Arquitectura-Final/10-DeleteWorkflowStateRule-EvaluateAsync/README.md`
- `Arquitectura-Final/14-StorageDeleteTransactionCoordinator-ExecuteAsync/README.md`

The diagrams must reflect the new resolver/repository path, the removal of audit-log-only blocking, the replacement-update transaction, and the resulting states for allow/block/rollback.

## Risks

- Dynamic route table names require strict validation to avoid unsafe DB access.
- Existing data may have incomplete route/task metadata; such cases must produce controlled failures or allow only when no functional relation is resolvable.
- Replacement lookup by `ENLASE = RADICADO` may return multiple candidates; order must be deterministic.
- Transactional update may require extending write repository abstractions without breaking existing tests.
