# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-296`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-296`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-PERMISOS-OPERATIVOS`
- Coordinator change: `openspec/changes/scrum-296-agente-resp-context-history-permisos-ope/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/152 | pending | in_review |
| DocuArchiCore | yes | implementation_required | OpenSpec, SQL, documentacion tecnica, E2E y pruebas focales | done | https://github.com/miguelurueta/DocuArchiCore/pull/387 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | contratos DTO existentes no cambian | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/197 | pending | in_review |
| MiApp.Repository | no | no_code_change | no requiere consultas nuevas ni repositorios nuevos | n/a | n/a | n/a | n_a |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/87 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-296` only in rows with `Impacta? = yes`.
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