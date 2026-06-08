# Repo Impact Plan - SCRUM-266

## Ticket

- Jira key: `SCRUM-266`
- Summary: `RECONSTRUIR-WORKSPACE-COMPLETO`
- Coordinator change: `openspec/changes/scrum-266-reconstruir-workspace-completo/`
- Prompt base: `Docs/Architecture/MultiRepo/Prompts/PROMPT-09-reconstruir-workspace-completo-desde-repos-git.md`

## Scope Decision

SCRUM-266 es un cambio de tooling/orquestacion del workspace. El impacto funcional esperado esta en `DocuArchiCore`, especificamente en `Tools/jira-open`, documentacion y OpenSpec.

No se esperan cambios de codigo en repos satelite. Los repos satelite quedan como `no_code_change` en la matriz para que `orchestrate:publish` no intente abrir PRs vacios ni publicar diffs locales ajenos. La trazabilidad del alcance satelite queda documentada en esta seccion y en la documentacion tecnica del SCRUM.

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | Orquestador `workspace:reconstruct`, docs, tests y OpenSpec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/341 | pending | in_review |
| DocuArchi.Api | no | no_code_change | Validado por `api:run`; sin diff funcional esperado | n/a | n/a | n/a | n_a |
| DocuArchiCore.Abstractions | no | no_code_change | Sin cambios previstos | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | Opcional; no se materializa por defecto | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | Repo requerido para workspace; sin diff funcional esperado | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | Repo requerido para workspace; sin diff funcional esperado | n/a | n/a | n/a | n_a |
| MiApp.Repository | no | no_code_change | Repo requerido para workspace; sin diff funcional esperado | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | Repo requerido para workspace; sin diff funcional esperado | n/a | n/a | n/a | n_a |

## Operating Rule

Run implementation only in `DocuArchiCore`.

Repos marked `no_code_change` are part of the workspace reconstruction contract as validation/materialization targets, but must not receive empty PRs or synthetic code changes. If implementation discovers a real incompatibility in a satellite repo, document the cause, update this matrix, and open a scoped change for that repo.

## Guardrails

- `repo-catalog.json` remains the source of truth.
- `DocuArchiCore.Web` remains optional and omitted by default.
- `git pull` is never default.
- Dirty repos are never overwritten.
- No business API/controller/service/repository work belongs to this SCRUM.
