## Context

- Jira issue key: SCRUM-383
- Jira summary: RESOLUCION -INMUTABLE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-383

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT 11 - `orchestrate:new` con resolución inmutable y publicación diferida

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Modelo §5.3, RF-01 a RF-09 y RF-33 a RF-36 |
| Tipo | Flujo OPSXJ y estado de orquestación |
| Prioridad | 1 |
| Dependencia | Prompt 10 |
| Desbloquea | Prompts 12 a 15 |
| Ámbito | `Tools/jira-open/opsxj.ps1`, estado OpenSpec y pruebas focales |

## Prompt

````text
Actúa como implementador senior de PowerShell, GitHub API, OpenSpec y flujos multi-repo. Crea un cambio OpenSpec independiente para corregir quirúrgicamente `opsxj:orchestrate:new`.

Lee el modelo arquitectónico, los contratos/fixtures del Prompt 10, `Tools/jira-open/opsxj.ps1`, `test-opsxj-orchestration-state.ps1`, `test-opsxj-orchestrate-worktree-flow.ps1` y `test-opsxj-orchestrate-publish-flow.ps1` antes de modificar.

## Problema actual que se debe eliminar

El flujo actual delega tempranamente en `Invoke-New`, el cual publica el PR coordinador, y luego persiste estado/sync. Además puede preparar worktrees satélite durante `orchestrate:new`. Eso permite PRs y CI antes de tener una resolución de dependencias completa e inmutable.

## Objetivo

Conservar el comando público:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

pero obligarlo a seguir este orden:

```text
preflight de solo lectura
  -> creación local de artefactos OpenSpec sin publicación
  -> resolución explícita de dependencias
  -> persistencia atómica de dependencyResolution + sync.md
  -> validación OpenSpec
  -> único commit/push/PR coordinador, si el plan es válido
```

## Reglas obligatorias

1. Resolver desde el catálogo y la definición explícita del ticket, no por nombre de rama ni por texto ambiguo de PR.
2. Para cada dependencia registrar repo canónico, remote autorizado, SHA de 40 hex, selección (`merged_base` o `declared_pr`), PR, estado, revisión y `reasonCode`.
3. Una dependencia de PR abierta puede servir al desarrollo, pero nunca al manifiesto funcional final.
4. Si hay dos PR candidatos, SHA inaccesible, remote no permitido, permisos insuficientes o topología contradictoria: detenerse antes de commit, push, PR, Jira o mutación de satélites y entregar código/acción correctiva.
5. `orchestrate:new` no puede ejecutar `fetch`, `pull`, `checkout`, `detach`, clonación ni creación de worktree en repositorios satélite. Sólo planifica e informa el comando de reconstrucción dedicado.
6. El estado nuevo debe ser compatible con lectores 1.0 mediante migración en memoria. No reescribir un estado existente en un reintento idempotente.
7. La publicación se difiere internamente, pero la interfaz y salida compatible de `opsxj:orchestrate:new` se conservan.

## Contrato de salida

Persistir `dependencyResolution` bajo `orchestration-state.json` conforme al contrato del Prompt 10 y proyectar los datos no secretos a `sync.md`. Incluir `schemaVersion`, `resolvedAtUtc`, fuente, entradas y razón. Nunca persistir token, contraseña, URL firmada, ruta local personal ni payload crudo remoto.

## Pruebas obligatorias

- creación exitosa: una sola rama, commit, push y PR coordinador, después de persistir estado válido;
- reintento: no cambia estado/sync, no duplica PR y no repite publicación;
- ambigüedad de PR, remoto inválido, SHA ausente y permiso faltante: cero publicación;
- estado 1.0 y estado nuevo;
- repositorio coordinador dirty y satélite dirty: no se mutan;
- prueba que garantice que `orchestrate:new` no invoca materialización de satélites;
- `-NonInteractive` conserva validaciones y no solicita selección manual.

Usar fixtures locales y mocks explícitos de GitHub. No realizar llamadas reales durante pruebas.

## Entrega

Entregar diagrama antes/después, contrato de estado, archivos cambiados, pruebas ejecutadas y cualquier dependencia administrativa que no pueda resolverse en código.
````

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-383-resolucion-inmutable.

## Decisions

### D-01 — Publication is deferred internally

`Invoke-New` gains an internal deferred-publication path that creates and
validates OpenSpec artifacts only. `Invoke-OrchestrateNew` uses it, resolves
dependencies, writes state and sync, validates again, and only then uses the
existing coordinator commit/push/PR flow and Jira lifecycle.

### D-02 — Resolution is catalog-backed and explicit

The resolution reads canonical names and authorized remotes from
`openspec/context/repo-catalog.json`. The ticket can declare a `Dependency
Resolution` table. A `declared_pr` requires one PR number; otherwise the
resolver records the remote merged base SHA. It never searches by branch name
or selects the first remote PR result.

### D-03 — State 1.1 is backward readable

New state is `1.1`. Its `dependencyResolution` follows the Prompt 10 contract
and never contains secrets or local paths. A `1.0` state is normalized in
memory for existing readers; a retry never persists that migration or replaces
an established resolution.

### D-04 — Satellite materialization belongs to reconstruction

The existing worktree helpers remain available to `orchestrate:publish` and
the dedicated reconstructor. `orchestrate:new` only describes the follow-up
reconstruction command and never calls `Resolve-OrchestratedRepoExecutionContext`.

## Dependency Resolution Input

Tickets may include this optional Markdown table. Rows not declared use the
authorized base branch; duplicate rows for one repository are rejected.

| Repo | Selection | PR | SHA |
|---|---|---|---|
| MiApp.DTOs | declared_pr | 123 | optional expected 40-hex SHA |

Only `merged_base` and `declared_pr` are valid selections. An open declared PR
is a development dependency only and cannot be reused as a final manifest.

## State and sync projection

```text
orchestration-state.json (schema 1.1)
  dependencyResolution (schema 1.0)
    entries[]: canonical repo, purpose, selection, remote, SHA, PR, reason
sync.md
  Dependency Resolution: deterministic non-secret table
```

The coordinator PR URL is intentionally not rewritten into the just-persisted
plan after creation: doing so would require a second coordinator commit and
would violate the single-publication flow. Status may resolve its remote state
separately.

## PR Composition Strategy

Strategy: single_repo

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | focused OPSXJ tests PASS |

## Implementation evidence

Validated on 2026-08-20 with local fixtures and mocked GitHub/Jira calls:

- `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-opsxj-orchestration-state.ps1`
- `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-opsxj-orchestrate-worktree-flow.ps1`
- `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/test-opsxj-orchestrate-publish-flow.ps1`
- `npm.cmd --prefix Tools/jira-open test`
- `openspec.cmd validate scrum-383-resolucion-inmutable --strict`

No external publication was performed during validation. A real run still
requires an authorized `GITHUB_TOKEN` with read access to every catalog remote;
when that access is absent the command stops before state, PR, Jira, or
satellite mutation with an actionable `OPSXJ_DEPENDENCY_*` error.
