## Why

Se requiere acelerar la creacion de cambios OpenSpec basados en Jira para reducir trabajo manual y mantener consistencia.

## What Changes

- Crear artefactos base del cambio a partir del issue SCRUM-341.
- Usar summary y description de Jira como contexto inicial de propuesta.
- Dejar el cambio listo para refinamiento en design.md, tasks.md y specs/.
- Agregar comando `opsxj:docs-review` para validar documentacion tecnica enterprise contra el skill arquitectonico y la referencia de Almacenamiento.
- Integrar `docs-review` al flujo `opsxj:orchestrate:new` como revision advisory no bloqueante.

## Capabilities

### New Capabilities
- jira-scrum-341: Inicio de cambio OpenSpec originado en Jira issue SCRUM-341.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-341
- OpenSpec change path: openspec/changes/scrum-341-implementacion-api-validacion-campos-rad/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Tooling impact: Tools/jira-open/opsxj.ps1, Tools/jira-open/package.json, Tools/jira-open/README.md
