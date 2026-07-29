# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-353`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-353`
- Summary: `API-COPIAR-DATOS-CONSULTA-PREVIA`
- Coordinator change: `openspec/changes/scrum-353-api-copiar-datos-consulta-previa/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint `POST /api/radicacion/consulta-previa/copiar-datos` y DI modular | pending | pending | pending | tracked |
| DocuArchiCore | yes | implementation_required | orquestador OpenSpec, pruebas E2E y documentacion tecnica | done | https://github.com/miguelurueta/DocuArchiCore/pull/465 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos request/response de copiar datos | pending | pending | pending | tracked |
| MiApp.Services | yes | implementation_required | servicio de accion, fachada y errores funcionales | pending | pending | pending | tracked |
| MiApp.Repository | yes | traceability_only | reutiliza BE-01/BE-03 con DapperCrudEngine + QueryOptions; sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Models | yes | implementation_required | modelos internos de comando/resultado | pending | pending | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-353` only in rows with `Impacta? = yes`.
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
