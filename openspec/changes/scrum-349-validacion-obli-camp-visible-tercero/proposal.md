## Why

SCRUM-349 corrige una brecha en las operaciones modernas de terceros/remitentes: la validacion de campos obligatorios exigia campos marcados como obligatorios aun cuando la metadata indicaba que no eran visibles para la plantilla.

La regla funcional heredada valida obligatoriedad efectiva solo cuando el campo esta visible, es obligatorio y no corresponde a la llave primaria. El backend moderno debe conservar esa regla sin traer deuda tecnica de WebForms ni cambiar el contrato publico de la API.

## What Changes

- Ajustar `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs` para que `ValidateCamposGuardar` exija solo campos con `Visible_Campo == 1` y `Obligatorio_Campo == 1`, excluyendo primary key.
- Mantener sin cambios los DTOs, controller, repository, DI, Swagger/OpenAPI y `AppResponses<TerceroOperacionResponseDto>`.
- Agregar pruebas focales y E2E real de creacion/actualizacion para campos obligatorios no visibles y visibles.
- Documentar la decision tecnica, evidencia legacy, compatibilidad frontend y pruebas en `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-349-validacion-obligatorios-visibles-tercero/`.

## Capabilities

### Modified Capabilities
- `jira-scrum-349`: validacion de obligatorios efectivos en crear/actualizar terceros basada en visibilidad de metadata.

### New Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-349
- OpenSpec change path: `openspec/changes/scrum-349-validacion-obli-camp-visible-tercero/`
- Product repo impact: `MiApp.Services`
- Coordinator/test/docs impact: `DocuArchiCore`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Backend architecture review standard: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
