## Context

- Jira issue key: SCRUM-236
- Jira summary: CORRECION-VALIDACION-EXPEDIENTE-ELIMINAR-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-236
- Backend rules: `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

The delete restriction pipeline currently detects expediente linkage using `idAlmacen` directly against `ra_cert_indice_expediente.registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL`.

That is incorrect because `idAlmacen` is the gabinete document id (`<gabinete>.ID`), not the production document id (`registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL`).

Observed QT case:

- `idAlmacen`: `15638`
- `nombreGabinete`: `contabil`
- `sourceModule`: `WORKFLOW`
- Expected: `409` with `DELETE_EXPEDIENTE_BLOCKED`
- Actual: `200`, document deleted
- Functional data: document belongs to expediente `575`, currently closed/inactive

## Goal

Correct expediente validation for document delete so closed or inactive expedientes block deletion using the proper source of truth:

```text
<gabinete>.ID / idAlmacen
  -> registro_producion_documental.ID_DOCUMENTO_DOCUARCHI_ALMACEN + NOMBRE_GABINETE
  -> registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL
  -> ra_cert_indice_expediente.registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL
  -> ra_cert_indice_expediente.expediente_archivo_ID_EXPEDIENTE
  -> expediente_archivo.ID_EXPEDIENTE
  -> expediente_archivo.ESTADO_EXPEDIENTE
```

If any linked expediente has `ESTADO_EXPEDIENTE != 1`, or `ESTADO_EXPEDIENTE` is `NULL`, deletion MUST be blocked with `DELETE_EXPEDIENTE_BLOCKED`.

## Non-Goals

- Do not change the HTTP endpoint.
- Do not change `AppResponses` shape.
- Do not change pipeline order.
- Do not implement the workflow/logdocuarchi correction in this change.
- Do not implement the technical error-message redesign in this change.
- Do not introduce raw SQL, manual SQL concatenation, `QueryAsync`, or `ExecuteAsync`.

## Current Components

Primary files to review and update:

- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteExpedienteStateRule.cs`
- `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteSnapshot.cs`
- `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/*`

## Proposed Design

### Repository

Replace or extend the current expediente lookup methods so they resolve expediente state from the production document id.

Recommended repository contract:

```csharp
Task<StorageDeleteExpedienteRestrictionState> ResolveExpedienteStateByDocumentAsync(
    long idAlmacen,
    string nombreGabinete,
    string defaultDbAlias);
```

The implementation MUST use `DapperCrudEngine` and `QueryOptions` only.

Logical steps:

1. Validate `idAlmacen > 0`.
2. Validate `nombreGabinete` is required, trimmed, and matches the SQL identifier policy already used by the repository.
3. Resolve `ID_REGISTRO_PRODUCION_DOCUMENTAL` from `registro_producion_documental` using:
   - `ID_DOCUMENTO_DOCUARCHI_ALMACEN = idAlmacen`
   - `NOMBRE_GABINETE = nombreGabinete`
4. If no production record exists, return state equivalent to "no expediente relation".
5. Resolve expediente links from `ra_cert_indice_expediente` using the resolved production record id.
6. For each linked expediente, resolve `ESTADO_EXPEDIENTE` from `expediente_archivo`.
7. Return blocked state if at least one linked expediente is inactive, closed, or has `ESTADO_EXPEDIENTE = NULL`.
8. Return warnings/inconsistency metadata when an index link points to a missing expediente.

### Data Provider And Snapshot

`ResolveSnapshotAsync` should no longer call expediente methods with raw `context.IdAlmacen` as if it were a production record id.

Instead, it should use the repository's source-of-truth resolver and populate snapshot fields from the resolved state.

Suggested snapshot state:

- `HasExpedienteLink`
- `IsExpedienteClosed`
- optional diagnostic fields if already compatible with model conventions:
  - `IdRegistroProduccionDocumental`
  - `IdExpediente`
  - `EstadoExpediente`

Do not add fields unless they help tests, logs, or future observability without disrupting existing consumers.

### Rule Behavior

`DeleteExpedienteStateRule` should remain the single rule that emits:

- Code: `DELETE_EXPEDIENTE_BLOCKED`
- HTTP mapping: `409`
- Status: `business`
- User message: `Documento asociado a expediente cerrado o inactivo. Eliminación bloqueada.`

The rule should block when:

- `context.Snapshot.HasExpedienteLink == true`
- and `context.Snapshot.IsExpedienteClosed == true`

The rule should allow when:

- no expediente link exists
- all linked expedientes exist and have `ESTADO_EXPEDIENTE == 1`

### Error And Inconsistency Semantics

- Missing production record: treat as no expediente relation and allow the expediente rule to pass.
- Missing expediente row after an index link: log warning; do not block solely for missing row.
- `ESTADO_EXPEDIENTE = NULL`: treat as inactive and block.
- Repository/data-provider exceptions: log error and return a controlled business/runtime failure according to existing pipeline behavior, without exposing stack traces.

### Observability

Use structured logging around expediente resolution. Minimum fields where available:

- `requestId`
- `idAlmacen`
- `nombreGabinete`
- `idRegistroProduccion`
- `idExpediente`
- `estadoExpediente`
- `ruleCode`
- `durationMs`

Use:

- `Information`: production record resolved, expediente active/inactive decision.
- `Warning`: missing expediente after index link, partial/inconsistent metadata.
- `Error`: repository/provider failure.

## Compatibility Requirements

Must not regress:

- `DELETE_NOT_FOUND`
- `DELETE_FORBIDDEN_OWNER`
- `DELETE_WORKFLOW_BLOCKED`
- `DELETE_RADICADO_INVENTORY_BLOCKED`
- `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
- `DELETE_SIGNED_DOCUMENT_BLOCKED`
- `DELETE_SIGNED_VERSIONS_BLOCKED`

Must not change:

- endpoint route
- request query parameters
- controller boundary
- response contract shape
- restriction pipeline ordering

## Test Strategy

Add or update focused tests under `DocuArchiCore/tests/TramiteDiasVencimiento.Tests`.

Required unit cases:

- production record -> expediente index -> expediente `ESTADO_EXPEDIENTE != 1` blocks with `DELETE_EXPEDIENTE_BLOCKED`.
- production record -> expediente index -> expediente `ESTADO_EXPEDIENTE = NULL` blocks with `DELETE_EXPEDIENTE_BLOCKED`.
- production record -> expediente index -> expediente `ESTADO_EXPEDIENTE = 1` allows.
- no production record allows as no expediente relation.
- production record without expediente index allows.
- expediente index points to missing expediente: warning/inconsistency path, no expediente block.

Required regression cases:

- existing GD_PRODUCCION radicado/inventory behavior remains unchanged.
- existing workflow blocking behavior remains unchanged.
- existing signed-document behavior remains unchanged.

Validation commands:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "DeleteExpedienteStateRuleTests|StorageDeleteLookupRepositoryProductionRadicadoTests|DeleteRadicadoInventarioRuleTests|DeleteSignedRulesTests|StorageDeleteRestrictionPipelineTests"
openspec.cmd validate scrum-236-correcion-validacion-expediente-eliminar
```

If broader changes are required, run the full relevant test project.

## Risks

- Historical data may have gabinete documents without production records. This must not block deletion by the expediente rule.
- Some documents may have multiple expediente links. The resolver must block if any linked expediente is inactive/closed/null.
- The previous false-negative behavior may have allowed deletions that should now be blocked; this is intended.
