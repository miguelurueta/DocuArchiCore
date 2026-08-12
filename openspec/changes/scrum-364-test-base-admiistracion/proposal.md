## Why

Se requiere acelerar la creacion de cambios OpenSpec basados en Jira para reducir trabajo manual y mantener consistencia.

## What Changes

- Crear artefactos base del cambio a partir del issue SCRUM-364.
- Usar summary y description de Jira como contexto inicial de propuesta.
- Dejar el cambio listo para refinamiento en design.md, tasks.md y specs/.
- Permitir que el host E2E local de DocuArchi.Api ejecute HTTP sin depender de
  certificado de desarrollo o permisos de Windows Event Log, mediante switches
  de entorno desactivados por defecto.

## Capabilities

### New Capabilities
- jira-scrum-364: Inicio de cambio OpenSpec originado en Jira issue SCRUM-364.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-364
- OpenSpec change path: openspec/changes/scrum-364-test-base-admiistracion/
- Multi-repo context: openspec/context/multi-repo-context.md
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
