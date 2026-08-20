## Why

`opsxj:orchestrate:new` crea hoy el PR coordinador y puede preparar copias de
trabajo satélite antes de fijar el grafo de dependencias. Esto permite que CI y
los desarrolladores trabajen sobre una integración no reproducible.

## What Changes

- Resolver las dependencias declaradas por el ticket de forma explícita e
  inmutable antes de cualquier commit, push, PR o transición de Jira.
- Persistir la resolución no secreta en `orchestration-state.json` y
  proyectarla a `sync.md`.
- Diferir por completo la materialización de repositorios satélite a
  `opsxj:workspace:reconstruct`.

## Capabilities

### New Capabilities
- jira-scrum-383: Resolución de dependencias inmutable para
  `opsxj:orchestrate:new`.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-383
- OpenSpec change path: openspec/changes/scrum-383-resolucion-inmutable/
- Affected implementation: Tools/jira-open/opsxj.ps1 and focused OPSXJ tests.
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
