## Context

- Jira issue key: SCRUM-222
- Jira summary: IMPLEMENTACION-VALIDAR-PERMISOS-ELIMINAR-GABINETE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-222

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Objective

Implement authorization validation for document deletion in DocuArchi free-consult mode, based on gabinete permissions with legacy policy:

1. Group permission (`permisos_grupos_gabinetes`) as primary source.
2. Fallback to user permission (`permisos_usuarios_gabinetes`) only when no group row exists.
3. If no row exists in group and user, enforce explicit deny.

## Non-Regression Constraints

- Do not break `GD_PRODUCCION` or `WORKFLOW` behavior.
- Do not change HTTP contract in `DeleteDocumentoController`.
- Do not change error mapping semantics in `EliminarDocumentoUseCase`.
- Do not modify `DeleteWorkflowStateRule` behavior in this ticket.
- Keep pipeline execution by ascending `Order`.

## Source Module Design

- Add new allowed source module constant: `DA_CONSULTA_LIBRE`.
- Module behavior:
  - `GD_PRODUCCION`: unchanged.
  - `WORKFLOW`: unchanged.
  - `DA_CONSULTA_LIBRE`: evaluate gabinete permission gate (group->user fallback, deny by default).

## Functional Flow (DA_CONSULTA_LIBRE)

1. If `SourceModule != DA_CONSULTA_LIBRE`, rule returns `Allow`.
2. Resolve `IdUsuarioDa` from claims; if missing or `<= 0`, block.
3. Resolve DocuArchi group from `relacion_usu_grup` by `USUARIOS_DA_Clave_Usuario`.
4. Query group permission by gabinete.
5. If group row exists, decision is definitive from group columns.
6. If no group row exists, query user permission by gabinete.
7. If user row exists, decide from user columns.
8. If no group row and no user row, block (explicit deny).

Decision columns:

- `MASTER_ELIMINAR_REGISTRO = 1` => allow
- `ELIMINAR_REGISTRO = 1` => allow
- otherwise => deny (`DELETE_FORBIDDEN_OWNER`)

## Rule Ordering and Anti-Ambiguity

Current pipeline orders:

- `DeleteDocumentExistsRule` = 10
- `DeleteAlreadyRemovedRule` = 20
- `DeleteOwnershipRule` = 30
- `DeleteWorkflowStateRule` = 40
- `DeleteRadicadoInventarioRule` = 45
- `DeleteExpedienteStateRule` = 50
- `DeleteSignedDocumentRule` = 55
- `DeleteSignedVersionsRule` = 56
- `DeleteSnapshotConsistencyRule` = 60

New rule proposal:

- `DeleteDocuarchiGabinetePermissionRule` with `Order = 35`.

Rationale:

- Keeps existing module-specific ownership rule precedence.
- Runs before workflow/radicado/expediente/signature checks for early authorization cut in DocuArchi free module.
- Applies only to `DA_CONSULTA_LIBRE`, avoiding overlap with `GD_PRODUCCION` and `WORKFLOW`.

## Data Access and Security

- Mandatory: `DapperCrudEngine + QueryOptions`.
- Forbidden: unsafe SQL concatenation/interpolation and direct raw query patterns.
- Validate `nombreGabinete` with `^[A-Za-z0-9_]+$` before dynamic identifier usage.
- Read only required columns:
  - `ELIMINAR_REGISTRO`
  - `MASTER_ELIMINAR_REGISTRO`

## Components and Reuse

MiApp.Services:

- Edit `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs`
- Edit `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
- Add `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocuarchiGabinetePermissionRule.cs`

MiApp.Repository:

- Edit `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
- Reuse `MiApp.Repository/Repositorio/Docuarchi/Grupo/RelacionUsuGrupR.cs` for group resolution.

DocuArchi.Api:

- Verify DI registration in `DocuArchi.Api/Program.cs`.

## Error Handling and Mapping

- `try/catch` required in new rule, provider methods, and repository methods.
- No stacktrace exposure in API response.
- Keep existing authorization code mapping (`DELETE_FORBIDDEN_OWNER` => 403).

## Observability

Minimum log fields:

- `requestId`, `sourceModule`, `nombreGabinete`, `idAlmacen`, `usuarioId`, `idUsuarioDa`, `idGrupoDocuarchi`, `permissionSource`, `canDeleteByPerm`, `durationMs`

Minimum events:

- validation started
- permission source resolved (`GROUP`, `USER`, `NONE`)
- final decision (`ALLOW` / `DENY`)
- controlled technical error

## Documentation Plan

Update:

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`

Create SCRUM-222 package:

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-222-Implementacion-Validacion-Permisos-Gabinete-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-222-Pruebas-Validacion-Permisos-Gabinete-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-222-Observabilidad-Validacion-Permisos-Gabinete-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-222-Metadata.md`
