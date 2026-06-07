## Why

El documento fuente `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md` define un cambio enterprise para profesionalizar overrides de eliminacion documental sin romper el comportamiento vigente del StorageEngine Delete.

El problema central es que algunas reglas de restriccion mezclaban dos responsabilidades distintas:

- detectar una condicion bloqueante de negocio;
- decidir si un permiso excepcional puede anular ese bloqueo.

Esa mezcla reduce auditabilidad, facilita regresiones y puede convertir permisos master en bypass global si no existe una matriz central de `Allow/Deny`.

SCRUM-239 debe quedar sincronizado con ese documento base: una autoridad central para overrides reales, default deny, `NeverOverride`, validacion runtime, observabilidad, compatibilidad HTTP/AppResponses/frontend y cobertura E2E Agent trazable.

## What Changes

- Crear `IDeleteOverridePolicy` como unica autoridad para overrides reales de delete.
- Crear `DeleteOverridePolicy`, `DeleteOverrideDecision`, `DeleteRestrictionCode` y `DeletePermissionCode`.
- Adoptar la policy solo en:
  - `DeleteRadicadoInventarioRule`
  - `DeleteSignedDocumentRule`
  - `DeleteSignedVersionsRule`
- Mantener fuera de override:
  - `DeleteOwnershipRule`
  - `DeleteDocuarchiGabinetePermissionRule`
  - `DeleteWorkflowStateRule`
- Registrar `IDeleteOverridePolicy -> DeleteOverridePolicy` en `DocuArchi.Api`.
- Preservar modulos canonicos `PRODUCCION`, `WORKFLOW`, `DOCUARCHI`.
- Mantener aliases legacy solo como compatibilidad: `GD_PRODUCCION`, `DA_CONSULTA_LIBRE`.
- Crear documentacion tecnica audit-ready en `Docs/GestorDocumental/EliminarDocumento/StorageEngine/`.
- Crear fixtures E2E Agent `scrum-215-delete-override-*.inputs.json` para la matriz observable completa del documento base.
- Reportar explicitamente E2E reales ejecutados, omitidos y motivo de omision por datos destructivos/no semilla.

## Current Implementation Status

Codigo core y PRs fueron implementados y mergeados:

- `MiApp.Services` PR `https://github.com/miguelurueta/MiApp.Services/pull/173`
- `DocuArchi.Api` PR `https://github.com/miguelurueta/DocuArchi.Api/pull/135`
- `DocuArchiCore` PR `https://github.com/miguelurueta/DocuArchiCore/pull/329`

La revision posterior contra el documento fuente detecto que los artefactos OpenSpec y la documentacion deben separar claramente:

- cumplimiento ya implementado;
- cumplimiento parcial;
- brechas E2E/documentales pendientes antes de archivar.

## Non-Goals

- No cambiar endpoint `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`.
- No cambiar `AppResponses`, `meta.status`, codigos de error ni mensajes publicos.
- No redisenar `DeleteErrorCatalog` ni `DeleteErrorResponseFactory`.
- No corregir `DELETE_WORKFLOW_BLOCKED` basado en `logdocuarchi`.
- No convertir ownership ni permisos DocuArchi por gabinete en override.
- No introducir SQL manual nuevo.
- No cambiar reglas de persistencia ni ejecucion fisica del StorageEngine.
- No ejecutar deletes exitosos E2E sobre datos no desechables.

## Capabilities

### New Capabilities

- `jira-scrum-239`: politica central de overrides de eliminacion documental.

### Modified Capabilities

- Restriction pipeline de eliminacion documental adopta `IDeleteOverridePolicy` en reglas anulables.
- E2E Agent recibe fixtures explicitamente trazables a SCRUM-215/SCRUM-239.
- Documentacion StorageEngine queda alineada al contrato enterprise del TIKET fuente.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-239
- OpenSpec change path: `openspec/changes/scrum-239-implementacion-politicas-de-eliminacion/`
- Documento tecnico fuente: `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Repos con codigo: `MiApp.Services`, `DocuArchi.Api`
- Repo coordinador/documentacion/pruebas: `DocuArchiCore`
