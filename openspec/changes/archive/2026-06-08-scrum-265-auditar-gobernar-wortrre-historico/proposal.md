## Why

El workspace DocuArchi conserva arquitectura multi-repo con repos hermanos. En el entorno local existen o pueden existir clones historicos, worktrees, carpetas `.scrum*`, `.clean*`, `.local*` y repos duplicados que contaminan diagnosticos, busquedas, bootstrap, doctor y onboarding.

SCRUM-265 introduce una gobernanza no destructiva de higiene del workspace. El objetivo es detectar, clasificar, reportar y recomendar acciones manuales sin borrar, mover, renombrar, resetear, limpiar ni sincronizar carpetas.

## What Changes

- Crear `openspec/context/workspace-layout-policy.json` como politica auxiliar de layout.
- Crear el comando standalone `opsxj:workspace:hygiene`.
- Agregar `Tools/jira-open/workspace-hygiene.ps1`.
- Agregar `Tools/jira-open/test-workspace-hygiene.ps1`.
- Agregar script npm `opsxj:test-workspace-hygiene`.
- Generar reporte auditable en `Tools/jira-open/.opsxj/reports/workspace-hygiene-report.json`.
- Integrar condicionalmente `workspace:doctor -- -CheckAmbiguousClones` si el doctor existe.
- Documentar la operacion en `Docs/Architecture/MultiRepo/SCRUM-265-Workspace-Hygiene.md`.
- Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`.

## Scope

Incluye:

- Deteccion offline de clones ambiguos.
- Deteccion de origins duplicados.
- Deteccion de repos no declarados en `repo-catalog.json`.
- Deteccion de ubicaciones invalidas frente a catalogo y policy.
- Deteccion de worktrees gestionados, no gestionados y huerfanos cuando Git permita inspeccionarlos.
- Output humano y JSON.
- Pruebas PowerShell con repos Git locales y fixtures temporales.

No incluye:

- Limpieza automatica.
- Borrado de carpetas.
- Movimiento o renombrado de carpetas.
- `git clean`, `git reset`, `git checkout`, `git switch`, `git worktree prune`.
- Sincronizacion de repos.
- Bootstrap completo.
- CI enforcement.
- Cambios en controllers, DTOs, services, repositories, models o `.csproj` productivos.
- PRs en repos satelite.

## Capabilities

### New Capabilities

- `jira-scrum-265`: Gobernanza no destructiva de higiene del workspace multi-repo.

### Modified Capabilities

- `multi-repo-context`: Se documenta la politica auxiliar de layout y la estrategia de clones/worktrees historicos.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-265
- OpenSpec change path: `openspec/changes/scrum-265-auditar-gobernar-wortrre-historico/`
- Source of truth de repos: `openspec/context/repo-catalog.json`
- Nueva policy auxiliar: `openspec/context/workspace-layout-policy.json`
- Tooling principal: `Tools/jira-open/`
- Documentacion tecnica: `Docs/Architecture/MultiRepo/`
- Repos satelite: validacion/trazabilidad solamente, sin diffs funcionales.
