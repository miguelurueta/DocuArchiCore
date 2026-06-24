# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-293`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-293`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-API-INDEX`
- Coordinator change: `openspec/changes/scrum-293-agente-resp-context-history-api-index/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller administrativo y DI modular | done | pending | pending | in_progress |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/386 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | DTOs HTTP administrativos de indexacion | done | pending | pending | in_progress |
| MiApp.Services | yes | implementation_required | fachada administrativa de orquestacion | done | pending | pending | in_progress |
| MiApp.Repository | yes | implementation_required | consultas operativas acotadas | done | pending | pending | in_progress |
| MiApp.Models | yes | no_code_change | modelos operativos existentes reutilizados sin diff | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-293` only in rows with `Impacta? = yes`.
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
