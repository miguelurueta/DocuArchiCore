## Why

El flujo OPSXJ orquestado tiene gates fuertes en `orchestrate:publish` y `orchestrate:archive`, pero no tiene un comando unico para ver el estado actual del ticket. Esto hace que humanos y agentes de IA pierdan contexto entre OpenSpec, `tasks.md`, `sync.md`, `PR Composition Strategy`, revision OpenSpec y PRs.

## What Changes

- Agregar el comando oficial:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XX
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-XX -Output json
```

- El comando diagnostica estado sin modificar archivos ni sistemas externos.
- La salida textual muestra estado global, checks, repos y un unico `Next action`.
- La salida JSON expone una estructura estable para agentes y CI.
- Se agrega prueba focal y documentacion operativa.

## Capabilities

### New Capabilities

- jira-scrum-283: Diagnostico de estado para cambios OPSXJ orquestados.

### Modified Capabilities

- Tooling OPSXJ multi-repo en `Tools/jira-open`.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-283
- OpenSpec change path: `openspec/changes/scrum-283-implementacion-checklist-opsxj/`
- Repo con implementacion: `DocuArchiCore`
- Repos satelite: `traceability_only`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Backend architecture review standard: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
