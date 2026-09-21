## Why

Se requiere acelerar la creacion de cambios OpenSpec basados en Jira para reducir trabajo manual y mantener consistencia.

## What Changes

- Crear artefactos base del cambio a partir del issue SCRUM-407.
- Usar summary y description de Jira como contexto inicial de propuesta.
- Dejar el cambio listo para refinamiento en design.md, tasks.md y specs/.
- Corregir el contrato público de Radicación para que use `SourceModule=RADICACION`,
  conservando internamente la política efectiva y endurecida de `PRODUCCION`.

## Capabilities

### New Capabilities
- jira-scrum-407: Inicio de cambio OpenSpec originado en Jira issue SCRUM-407.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-407
- OpenSpec change path: openspec/changes/scrum-407-fix-lista-documentos-workflow/
- Multi-repo context: `openspec/context/multi-repo-context.md`
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Compatibilidad: `RADICACION` pasa a ser una fuente pública válida, pero no una
  política de eliminación independiente; se traduce en backend a `PRODUCCION`.
