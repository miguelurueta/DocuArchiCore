## Why

`GET /api/gestor-documental/editor/document/resolve` debe entregar una pareja coherente de plantilla y versión para que el frontend pueda invocar `full-save` sin inventar valores. La implementación heredada de SCRUM-413 ya cubre el documento existente y valida `full-save`, pero en modo `initial` el inicializador no transporta el identificador seleccionado y `ServiceResolveEditorDocument` vuelve a inferirlo por código.

## What Changes

- Agregar `TemplateDefinitionId` al resultado interno de contenido inicial.
- Proyectar en `resolve initial` el ID y la versión obtenidos en una única selección, sin una segunda consulta por `TemplateCode`.
- Reforzar pruebas de pareja completa/nula, valores inválidos, ausencia de segunda resolución y validación previa a conexión en `full-save`.
- Actualizar la documentación vigente de SCRUM-413 y crear la trazabilidad técnica puntual de SCRUM-415.
- Preparar una auditoría SQL de sólo lectura; no corregir datos ni ejecutar escrituras masivas.

## Capabilities

### Modified Capabilities

- `jira-scrum-415`: coherencia de `templateDefinitionId` y `templateVersion` durante `resolve -> full-save`.

## Impact

- `MiApp.DTOs`: contrato interno `EditorInitialContentResponseDto`.
- `MiApp.Services`: `ServiceInitialContentEditor` y `ServiceResolveEditorDocument`.
- `DocuArchiCore`: pruebas, OpenSpec, E2E reproducible y documentación.
- Sin cambio funcional previsto en `DocuArchi.Api`, `MiApp.Repository` o `MiApp.Models`; se verifican como fronteras sin duplicar implementación.
- Contexto multi-repo: `openspec/context/multi-repo-context.md`.
- Reglas backend: `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-415
