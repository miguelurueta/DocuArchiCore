# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-394`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-394`
- Summary: `CONSULTA-EXPEDIENTE-SELECCION`
- Coordinator change: `openspec/changes/scrum-394-consulta-expediente-seleccion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | correccion administrativa: cuatro controllers y composicion DI previstos por el alcance original | done | https://github.com/miguelurueta/DocuArchi.Api/pull/213 | pending | merged |
| DocuArchiCore | yes | implementation_required | orquestador openspec central y evidencia incremental de compatibilidad frontend | done | https://github.com/miguelurueta/DocuArchiCore/pull/579 | pending | in_review |
| DocuArchiCore.react | yes | implementation_required | compatibilidad retrocompatible de AppInputTags para seleccion estricta de expedientes | done | https://github.com/miguelurueta/DocuArchiCore.react/pull/432 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion base fusionada y contrato UI incremental publicado | done | https://github.com/miguelurueta/MiApp.DTOs/pull/159 | pending | in_review |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/274 | pending | merged |
| MiApp.Repository | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Repository/pull/169 | pending | merged |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-394` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
