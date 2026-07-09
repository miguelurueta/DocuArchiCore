# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-328`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-328`
- Summary: `ACULIZA-API-LISTA-ANEXOS`
- Coordinator change: `openspec/changes/scrum-328-aculiza-api-lista-anexos/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | contrato productivo ya existente; validado por pruebas desde coordinador | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/427 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | DTO ya contiene NombreArchivo; validado por pruebas desde coordinador | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | service preserva NombreArchivo; validado por pruebas desde coordinador | n/a | n/a | n/a | n_a |
| MiApp.Repository | no | no_code_change | repository ya proyecta nombre_archivo como NombreArchivo; validado por pruebas desde coordinador | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | no se requieren modelos ni cambios de esquema | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-328` only in rows with `Impacta? = yes`.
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
