## Why

Consulta Previa no dispone de un autocomplete de dominio seguro. El endpoint legacy de `PlantillaRadicado` recibe alias, tabla y columna desde el navegador, por lo que no es un contrato aceptable para este módulo. SCRUM-406 debe entregar sugerencias compatibles con el filtro posterior sin romper estructura, query ni el autocomplete general de Radicación.

## What Changes

- Agregar `POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete`.
- Publicar metadata aditiva `control/autocomplete` en la estructura de Consulta Previa.
- Resolver campos mediante un catálogo híbrido: metadata real de plantilla más política servidor-side versionada.
- Incluir campos fijos con proveedores explícitos y campos dinámicos `DIGITACION` autorizados.
- Consultar valores históricos de `rad_gestion` con `IDapperCrudEngine`, `QueryOptions`, parámetros y allowlist.
- Adaptar los flujos especializados de remitente y destinatario sin exponer contratos legacy.
- Mantener tenant y usuario exclusivamente en claims `defaulalias` y `usuarioid`.
- Actualizar pruebas, OpenAPI y el flujo técnico AS-BUILT con el código final.

## Capabilities

### New Capabilities

- `jira-scrum-406`: Autocomplete seguro y tipado para campos de Consulta Previa.

### Modified Capabilities

- Estructura de Consulta Previa: agrega metadata opcional de control autocomplete.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-406
- Repos funcionales: `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api`.
- Coordinación, pruebas y documentación: `DocuArchiCore`.
- Frontend futuro: `DocuArchiCore.react/src/modules/radicacion/consulta`, fuera del cambio backend actual.
- Contexto obligatorio: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.
