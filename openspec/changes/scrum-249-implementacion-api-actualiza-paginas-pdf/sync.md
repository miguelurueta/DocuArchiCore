# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-249`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-249`
- Summary: `IMPLEMENTACION-API-ACTUALIZA-PAGINAS-PDF`
- Coordinator change: `openspec/changes/scrum-249-implementacion-api-actualiza-paginas-pdf/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | nueva accion `paginas-anotadas`, DI y cobertura controller para reemplazo parcial PDF | pending | pending | pending | todo |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/312 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos request/response para paginas PDF anotadas | pending | pending | pending | todo |
| MiApp.Services | yes | implementation_required | refactor reemplazo seguro, servicio iText/iText7 y validaciones de paginas PDF | pending | pending | pending | todo |
| MiApp.Repository | yes | traceability_only | reutiliza repositorios existentes sin diff previsto | pending | n/a | pending | tracked |
| MiApp.Models | yes | implementation_required | agrega opcion `CleanupIntervalMinutes` para limpieza TTL de temporales | pending | pending | pending | todo |

## Operating Rule

Run `opsxj:new SCRUM-249` only in rows with `Impacta? = yes`.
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
