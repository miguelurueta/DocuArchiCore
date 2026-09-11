# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-395`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-395`
- Summary: `LISTA-INSTRUMENTOS-ARCHIVISTICOS`
- Coordinator change: `openspec/changes/scrum-395-lista-instrumentos-archivisticos/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller y DI del modulo | done | https://github.com/miguelurueta/DocuArchi.Api/pull/216 | pending | merged |
| DocuArchiCore | yes | implementation_required | integracion, pruebas, documentacion y full reconstruct | done | https://github.com/miguelurueta/DocuArchiCore/pull/589 | pending | open |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | DTOs publicos de instrumentos | done | https://github.com/miguelurueta/MiApp.DTOs/pull/161 | pending | merged |
| MiApp.Services | yes | implementation_required | query service y scope policy | done | https://github.com/miguelurueta/MiApp.Services/pull/277 | pending | merged |
| MiApp.Repository | yes | implementation_required | repository DapperCrudEngine/QueryOptions | done | https://github.com/miguelurueta/MiApp.Repository/pull/172 | pending | merged |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-395` only in rows with `Impacta? = yes`.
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
