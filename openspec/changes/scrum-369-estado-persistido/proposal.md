## Why

Se requiere acelerar la creacion de cambios OpenSpec basados en Jira para reducir trabajo manual y mantener consistencia.

## What Changes

- Crear artefactos base del cambio a partir del issue SCRUM-369.
- Usar summary y description de Jira como contexto inicial de propuesta.
- Dejar el cambio listo para refinamiento en design.md, tasks.md y specs/.

## Capabilities

### New Capabilities
- jira-scrum-369: Inicio de cambio OpenSpec originado en Jira issue SCRUM-369.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-369
- OpenSpec change path: openspec/changes/scrum-369-estado-persistido/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Refined Scope

- Persist `orchestration-state.json` as the versioned source of truth for the OPSXJ graph.
- Preserve `sync.md` as a compatible human projection.
- Apply an explicit PR Plan first, or the declared `dto-service-api-core` topology only when the plan has no dependencies.
- This is tooling-only work in `DocuArchiCore`; it does not modify business APIs, DTOs, models, DI, repositories or SQL.
