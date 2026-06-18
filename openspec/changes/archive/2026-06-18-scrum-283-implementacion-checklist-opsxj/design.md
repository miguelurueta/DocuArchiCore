## Context

- Jira issue key: SCRUM-283
- Jira summary: IMPLEMENTACION-CHECKLIST-OPSXJ
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-283

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`
- `Docs/Architecture/MultiRepo/SCRUM-273-PR-Composition-Strategy.md`

## Problem Statement

OPSXJ ya tiene flujo orquestado:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XX -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XX -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-XX -NonInteractive
```

El problema no es falta de gates, sino falta de observabilidad consolidada. El agente o usuario debe reconstruir el estado leyendo varios artefactos y recordando el flujo. Eso aumenta el riesgo de saltar `PR Composition Strategy`, `tasks.md`, revision OpenSpec, merges o archive.

## Decision

Agregar `opsxj:orchestrate:status` como comando de solo lectura.

El comando:

- corre desde `DocuArchiCore`;
- acepta `SCRUM-XX` o change name;
- resuelve el cambio OpenSpec activo;
- lee artefactos requeridos;
- reutiliza helpers existentes para `tasks.md`, `sync.md` y `PR Composition Strategy`;
- consulta estado de PRs solo si hay referencia disponible;
- degrada a `UNKNOWN/WARN` si no puede consultar GitHub;
- entrega exactamente un `Next action`.

## Non Goals

- No cambiar `orchestrate:new`, `orchestrate:publish` ni `orchestrate:archive`.
- No ejecutar `dotnet build`.
- No ejecutar `api:run`.
- No endurecer publish con evidencia de validacion.
- No publicar PRs.
- No archivar.
- No transicionar Jira.
- No escribir OpenSpec ni logs operativos desde `status`.

## Output Contract

Texto por defecto:

```text
OPSXJ Orchestrated Status: SCRUM-XX
Change: scrum-xx-example
Status: BLOCKED
Next action: Completar PR Composition Strategy en design.md.

Checks:
[PASS] openspec_artifacts: Required OpenSpec artifacts exist.
[FAIL] pr_composition_strategy: Strategy remains pending.

Repos:
- DocuArchiCore: implementation_required, PR open
```

JSON:

```json
{
  "issueKey": "SCRUM-XX",
  "changeName": "scrum-xx-example",
  "status": "BLOCKED",
  "nextAction": "Completar PR Composition Strategy en design.md.",
  "checks": [
    {
      "id": "openspec_artifacts",
      "status": "PASS",
      "message": "Required OpenSpec artifacts exist.",
      "blocking": false
    }
  ],
  "repos": [
    {
      "repo": "DocuArchiCore",
      "impact": "yes",
      "impactType": "implementation_required",
      "pr": "https://github.com/example/repo/pull/1",
      "prState": "open"
    }
  ]
}
```

## Status Rules

| Estado | Regla |
|---|---|
| `NOT_STARTED` | No hay OpenSpec change activo para el ticket. |
| `BLOCKED` | Falta artefacto obligatorio, tareas pendientes, revision OpenSpec o estrategia PR valida. |
| `WARN` | Falta informacion externa no obligatoria o PR no verificable. |
| `PASS` | No hay bloqueantes conocidos para el siguiente paso. |
| `UNKNOWN` | Reservado para estados que no puedan calcularse con artefactos locales. |

## PR Composition Strategy

Strategy: single_repo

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
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | `opsxj:test-orchestrate-status` and related tooling tests pass |
