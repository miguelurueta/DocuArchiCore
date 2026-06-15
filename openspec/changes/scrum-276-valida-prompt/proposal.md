## Why

Los prompts arquitectonicos se estan usando como insumo previo a Jira. Cuando un prompt llega incompleto a Jira, el agente puede crear rutas incorrectas, omitir documentacion, registrar DI en `Program.cs`, crear repositorios sin `DapperCrudEngine + QueryOptions` o saltar pruebas obligatorias.

SCRUM-276 agrega un gate local antes de Jira para reducir deuda tecnica desde el origen del requerimiento.

## What Changes

- Crear comando local `opsxj:prompt-review`.
- Validar prompts `.md` y `.txt` contra `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- Generar salida legible en consola.
- Generar reporte JSON en `Tools/jira-open/.opsxj/reports/prompt-review-report.json`.
- Fallar con exit code `1` si hay `BLOCKER`.
- Fallar con exit code `2` si hay error operativo.
- No consultar Jira, no consultar GitHub, no ejecutar builds y no modificar el prompt evaluado.

## Capabilities

### New Capabilities
- jira-scrum-276: Validacion local de prompts arquitectonicos antes de Jira.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-276
- OpenSpec change path: openspec/changes/scrum-276-valida-prompt/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Documentation path: Docs/Architecture/Core/Opsxj/SCRUM-276-prompt-review-before-jira/
