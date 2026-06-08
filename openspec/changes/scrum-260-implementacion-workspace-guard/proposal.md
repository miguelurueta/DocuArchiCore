## Why

SCRUM-259 dejo creado `openspec/context/repo-catalog.json` como fuente de verdad pasiva del workspace backend multi-repo. El siguiente riesgo es que esa fuente de verdad no bloquee ni reporte regresiones: referencias no permitidas, includes cruzados, repos requeridos ausentes, acoplamiento a `DocuArchiCore.Web`, copias de tooling y deuda nueva pueden seguir creciendo sin una validacion local.

SCRUM-260 implementa la fase 2A: un guard base de workspace para `opsxj`, ejecutable localmente en modo `advisory` o `strict`, consumiendo el catalogo versionado y soportando baseline formal. No activa enforcement obligatorio de CI/Codespaces ni cambia los flujos runtime de `orchestrate:new`, `orchestrate:publish` o `orchestrate:archive`.

## What Changes

- Crear `Tools/jira-open/workspace-guard.ps1`.
- Agregar script npm `opsxj:workspace:guard`.
- Crear `openspec/context/workspace-guard-baseline.json`.
- Validar `repo-catalog.json` como precondicion obligatoria.
- Implementar modos `advisory` y `strict`.
- Implementar `-Output json` con salida limpia.
- Implementar `-ChangedOnly` basico local: `HEAD` contra working tree.
- Implementar reglas base 2A:
  - `no-disallowed-project-reference`
  - `no-cross-repo-compile-include`
  - `no-cross-repo-none-include`
  - `no-cross-repo-content-include`
  - `no-cross-repo-link`
  - `no-backend-reference-to-web`
  - `no-missing-sln-project`
  - `no-missing-required-repo`
  - `no-satellite-tools-jira-open-copy`
  - `no-obvious-secret-marker`
- Crear documentacion tecnica de reglas en `Docs/Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Rules.md`.
- Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md` con el guard base, baseline y limites de 2A.

## Out Of Scope

- No activar CI enforcement obligatorio.
- No activar Codespaces enforcement obligatorio.
- No implementar scanner enterprise completo de secretos.
- No implementar `ChangedOnly` avanzado contra merge-base/PR-base.
- No modificar `opsxj:orchestrate:new`.
- No modificar `opsxj:orchestrate:publish`.
- No modificar `opsxj:orchestrate:archive`.
- No reemplazar catalogos hardcoded internos de `opsxj`.
- No implementar bootstrap/doctor completo.
- No cambiar `.sln`, `.csproj`, controladores, servicios, repositorios ni codigo .NET de negocio.

## Capabilities

### New Capabilities

- `jira-scrum-260`: Workspace Guard base para gobernanza multi-repo local/advisory/strict.

### Modified Capabilities

- Tooling `Tools/jira-open/package.json` agrega un comando npm para ejecutar el guard.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-260
- OpenSpec change path: `openspec/changes/scrum-260-implementacion-workspace-guard/`
- Source prompt: `Docs/Architecture/MultiRepo/Prompts/PROMPT-02-implementar-opsxj-workspace-guard.md`
- Depends on: `openspec/context/repo-catalog.json`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`

