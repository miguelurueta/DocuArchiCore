# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-352`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-352`
- Summary: `API-DETALLE-RADICADO-CONSULTA-PREVIA`
- Coordinator change: `openspec/changes/scrum-352-api-detalle-radicado-consulta-previa/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint GET detalle y DI modular | done | pending | pending | implemented_local |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/464 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos publicos detalle vertical y acciones | done | pending | pending | implemented_local |
| MiApp.Services | yes | implementation_required | servicio Detalle, fachada y catalogo de errores | done | pending | pending | implemented_local |
| MiApp.Repository | yes | implementation_required | query parametrizada de detalle con DapperCrudEngine + QueryOptions | done | pending | pending | implemented_local |
| MiApp.Models | yes | implementation_required | modelos internos de detalle query/result/campos | done | pending | pending | implemented_local |

## Operating Rule

Run `opsxj:new SCRUM-352` only in rows with `Impacta? = yes`.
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
