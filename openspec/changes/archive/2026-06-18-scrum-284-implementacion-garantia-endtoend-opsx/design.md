## Context

- Jira issue key: SCRUM-284
- Jira summary: IMPLEMENTACION-GARANTIA-ENDTOEND-OPSX
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-284

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Docs/Architecture/MultiRepo/SCRUM-273-PR-Composition-Strategy.md
- Docs/Architecture/MultiRepo/SCRUM-283-Orchestrate-Status.md

## Problem Statement

`dotnet build` y `opsxj:api:run` existen como disciplina operativa y CI, pero no habia un gate local opcional en `opsxj:orchestrate:publish` que verificara evidencia compatible con `PR Composition Strategy.Validation Mode`.

La brecha permitia publicar sin evidencia local reciente de build/API cuando el ticket declaraba validaciones como `repo_build` o `full_reconstruct`.

## Decision

Agregar un modo estricto explicito:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XX -NonInteractive -RequireValidationEvidence
```

El modo default no cambia:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XX -NonInteractive
```

## Approach

- Reutilizar el parser existente de `PR Composition Strategy`.
- Agregar `-RequireValidationEvidence` a `orchestrate:publish`.
- Agregar `opsxj:validation:evidence` para registrar evidencia estructurada.
- Guardar evidencia en `Tools/jira-open/.opsxj/reports/validation-evidence.json`.
- Integrar lectura de evidencia en `opsxj:orchestrate:status` como observabilidad, sin bloqueo.
- Mantener build/API fuera de publish.
- Agregar pruebas focales sin red, Jira/GitHub real, build real ni API real.

## Evidence Model

```json
{
  "schemaVersion": 1,
  "generatedAtUtc": "2026-06-18T00:00:00Z",
  "issueKey": "SCRUM-XX",
  "changeName": "scrum-xx-example",
  "commitSha": "HEAD_SHA_AT_EVIDENCE_TIME",
  "checks": [
    {
      "type": "dotnet_build",
      "scope": "full_reconstruct",
      "status": "PASS",
      "source": "manual",
      "generatedAtUtc": "2026-06-18T00:00:00Z",
      "commitSha": "HEAD_SHA_AT_EVIDENCE_TIME"
    }
  ]
}
```

## Validation Mode Mapping

| Validation Mode | Required evidence |
|---|---|
| `docs_only` | none |
| `fast_check` | `workspace_guard` PASS with `changed_only` or stronger |
| `repo_build` | `dotnet_build` PASS with `repo_build` or `full_reconstruct` |
| `architecture_guard` | `workspace_guard` PASS with `changed_only` or stronger |
| `full_reconstruct` | `dotnet_build` PASS with `full_reconstruct` |

If `sync.md` clearly marks `DocuArchi.Api` as `implementation_required`, `full_reconstruct` also requires `api_run` PASS with `swagger_validate`.

## Commit Freshness

Evidence records the current `HEAD` as `commitSha`.

Build/API evidence is current when:

- evidence `commitSha` equals current `HEAD`; or
- evidence `commitSha` is an ancestor of current `HEAD` and the only later committed path is `Tools/jira-open/.opsxj/reports/validation-evidence.json`.

This allows the team to record and commit evidence without making it stale immediately.

## Non Goals

- Do not run `dotnet build` inside publish.
- Do not run `opsxj:api:run` inside publish.
- Do not change `orchestrate:new`.
- Do not change `orchestrate:archive`.
- Do not introduce external dependencies.
- Do not change Jira/GitHub behavior.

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
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | opsxj tests and OpenSpec validation |
