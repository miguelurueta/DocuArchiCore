## Why

SCRUM-260 dejo implementado `opsxj:workspace:guard` como guard base de gobernanza multi-repo, pero el flujo oficial de trabajo todavia no lo ejecuta como gate dentro de `opsxj`.

Sin esta integracion, un desarrollador puede seguir ejecutando:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- <ISSUE-KEY> -NonInteractive
```

sin que el CLI bloquee deuda arquitectonica nueva detectada por el guard.

SCRUM-261 implementa la fase `PROMPT 3A - CLI gates`: integrar el guard en el CLI, sin activar todavia enforcement obligatorio de CI ni Codespaces.

## What Changes

- Validar precondiciones de Prompt 1 y Prompt 2A antes de integrar gates:
  - `openspec/context/repo-catalog.json`
  - `openspec/context/workspace-guard-baseline.json`
  - `Tools/jira-open/workspace-guard.ps1`
  - script npm `opsxj:workspace:guard`
- Agregar helper interno en `Tools/jira-open/opsxj.ps1` para invocar `opsxj:workspace:guard` sin duplicar reglas arquitectonicas.
- Integrar guard advisory en `orchestrate:new`.
- Integrar guard strict con `-ChangedOnly` en `orchestrate:publish`.
- Integrar guard strict full en `orchestrate:archive`.
- Registrar resultado del guard en logs `opsxj`.
- Definir soporte base para modos de workspace `FULL`, `PARTIAL` y `CATALOG_ONLY`.
- Agregar pruebas focalizadas de CLI gates.
- Crear documentacion tecnica de implementacion en `Docs/Architecture/MultiRepo/SCRUM-261-Workspace-Guard-CLI-Gates.md`.
- Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.

## Out Of Scope

No se implementa en SCRUM-261:

- CI enforcement obligatorio.
- Codespaces enforcement obligatorio.
- secret scanner enterprise.
- `ChangedOnly` avanzado con `merge-base`.
- output JSON enterprise para CI.
- bootstrap o doctor de repos.
- reestructuracion multi-repo.
- migracion a mono-repo.
- duplicacion de reglas del guard dentro de `opsxj`.

Estos puntos quedan para Prompt 2B, 2C, 2D y Prompt 4.

## Capabilities

### New Capabilities

- `jira-scrum-261`: CLI gates para `opsxj:workspace:guard`.

### Modified Capabilities

- `opsxj-orchestrated-flow`: el flujo orquestado debe ejecutar workspace guard en `new`, `publish` y `archive`.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-261
- OpenSpec change path: `openspec/changes/scrum-261-implementacion-workspace-guard-cli/`
- Repo con cambios funcionales: `DocuArchiCore`
- Tooling impactado: `Tools/jira-open/opsxj.ps1`
- CI: sin cambios
- Codespaces: sin cambios
- Repos satelite: sin cambios funcionales

## Decision

El CLI no define reglas. El CLI solo invoca el guard.

```text
repo-catalog.json
        ↓
opsxj:workspace:guard
        ↓
opsxj:orchestrate:new / publish / archive
```

Esto mantiene una sola fuente de verdad para gobernanza multi-repo y evita que `orchestrate:publish` o `orchestrate:archive` introduzcan reglas paralelas.
