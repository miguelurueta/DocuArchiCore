# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-213`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-213`
- Summary: `ACTUALIZA-INCONSISTENCIA-API-SOLICITA-ESTRUCTURA-RESPUESTA`
- Coordinator change: `openspec/changes/scrum-213-actualiza-inconsistencia-api-solicita-es/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | sin cambios en este ticket (refinamiento openspec en coordinador) | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | orquestador openspec central + pruebas/documentacion del fix | done | https://github.com/miguelurueta/DocuArchiCore/pull/283 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | sin cambios en este ticket (refinamiento openspec en coordinador) | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | fallback workflow + reconsulta condicional en service de GestionRespuesta | done | https://github.com/miguelurueta/MiApp.Services/pull/150 | pending | in_review |
| MiApp.Repository | yes | implementation_required | sincronizacion tecnica ID_TAREA_WF por RADICADO en repository de GestionRespuesta | done | https://github.com/miguelurueta/MiApp.Repository/pull/83 | pending | in_review |
| MiApp.Models | no | no_code_change | sin cambios en este ticket (refinamiento openspec en coordinador) | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-213` only in rows with `Impacta? = yes`.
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
