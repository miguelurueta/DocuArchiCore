## Why

El flujo de eliminacion documental tiene permisos especiales de override distribuidos dentro de reglas de restriccion. Esa dispersion hace dificil auditar por que una restriccion bloqueante puede ser anulada y aumenta el riesgo de que permisos master terminen saltandose reglas que deben ser inmutables.

SCRUM-239 debe centralizar solamente los overrides reales mediante `IDeleteOverridePolicy`, preservando el comportamiento vigente de autorizacion base, ownership, permisos por gabinete DocuArchi, workflow/logdocuarchi, endpoint HTTP y contrato `AppResponses`.

## What Changes

- Crear una politica central de override en `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/`.
- Introducir `IDeleteOverridePolicy`, `DeleteOverridePolicy`, `DeleteOverrideDecision`, `DeleteRestrictionCode` y `DeletePermissionCode`.
- Adoptar la policy solo en:
  - `DeleteRadicadoInventarioRule`
  - `DeleteSignedDocumentRule`
  - `DeleteSignedVersionsRule`
- Mantener fuera de override:
  - `DeleteOwnershipRule`
  - `DeleteDocuarchiGabinetePermissionRule`
  - `DeleteWorkflowStateRule`
- Registrar la policy por DI en `DocuArchi.Api`.
- Mantener modulos canonicos internos: `PRODUCCION`, `WORKFLOW`, `DOCUARCHI`.
- Mantener aliases legacy solo como compatibilidad: `GD_PRODUCCION`, `DA_CONSULTA_LIBRE`.
- Agregar pruebas unitarias, matrix tests, pruebas de reglas, fixtures E2E Agent y documentacion tecnica.

## Non-Goals

- No cambiar endpoint `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`.
- No cambiar `AppResponses`, `meta.status`, codigos de error ni mensajes publicos.
- No redisenar `DeleteErrorCatalog` ni `DeleteErrorResponseFactory`.
- No corregir `DELETE_WORKFLOW_BLOCKED` basado en logdocuarchi.
- No convertir ownership ni permisos DocuArchi por gabinete en override.
- No introducir SQL manual nuevo.
- No cambiar reglas de persistencia ni fisicas del StorageEngine.

## Capabilities

### New Capabilities

- `jira-scrum-239`: politica central de overrides de eliminacion documental.

### Modified Capabilities

- Restriction pipeline de eliminacion documental adopta `IDeleteOverridePolicy` en reglas anulables.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-239
- OpenSpec change path: `openspec/changes/scrum-239-implementacion-politicas-de-eliminacion/`
- Documento tecnico fuente: `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
