# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-238`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-238`
- Summary: `CORRECION-RELACION-WORKFLOW-ELIMINAR-DOCMENTO`
- Coordinator change: `openspec/changes/scrum-238-correcion-relacion-workflow-eliminar-doc/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registro DI de resolver workflow y repositorio | done | https://github.com/miguelurueta/DocuArchi.Api/pull/131 | done | archived |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/310 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se requieren DTOs nuevos ni cambios de contrato HTTP | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | resolver workflow, regla delete, snapshot y coordinador transaccional | done | https://github.com/miguelurueta/MiApp.Services/pull/167 | done | archived |
| MiApp.Repository | yes | implementation_required | repository workflow relation con DapperCrudEngine/QueryOptions y update transaccional | done | https://github.com/miguelurueta/MiApp.Repository/pull/96 | done | archived |
| MiApp.Models | yes | implementation_required | modelos de estado workflow delete y payload de reemplazo | done | https://github.com/miguelurueta/MiApp.Models/pull/63 | done | archived |

## Operating Rule

Run `opsxj:new SCRUM-238` only in rows with `Impacta? = yes`.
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
