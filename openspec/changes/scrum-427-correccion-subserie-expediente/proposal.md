## Why

SCRUM-427 corrige una columna inexistente en el lookup compartido de creacion y edicion de expedientes. NOMBRE_SUB_SERIE debe ser Nombre_Subserie.

## What Changes

- Corregir exclusivamente la proyeccion Nombre_Subserie AS Name.
- Verificar con Dapper y MySQL real aislado, filtros y ausencia de subserie.
- Validar consumidores con pruebas existentes y registrar E2E autorizados por separado.

## Capabilities

### New Capabilities
- jira-scrum-427: resolucion compatible del nombre de subserie en expedientes.

### Modified Capabilities
- None.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-427
- Repository: una proyeccion SQL; Core: pruebas, docs y seguimiento.
- Services/API: consumidores sin cambio. DTO, Models, DI, frontend y esquema sin cambio.
- Referencias: openspec/context/multi-repo-context.md, openspec/context/OPSXJ_BACKEND_RULES.md, Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- Observabilidad de PROMPT-16 fuera del alcance.
