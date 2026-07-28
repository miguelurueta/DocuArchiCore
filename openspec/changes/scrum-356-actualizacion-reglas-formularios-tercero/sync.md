# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-356`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-356`
- Summary: `ACTUALIZACION-REGLAS-FORMULARIOS-TERCEROS`
- Coordinator change: `openspec/changes/scrum-356-actualizacion-reglas-formularios-tercero/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | controller revisado sin diff funcional | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | orquestador openspec central, pruebas E2E y documentacion | done | https://github.com/miguelurueta/DocuArchiCore/pull/462 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/134 | pending | in_review |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/248 | pending | in_review |
| MiApp.Repository | no | no_code_change | repository revisado; metadata necesaria ya existe | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | no se requiere modelo nuevo | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-356` only in rows with `Impacta? = yes`.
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