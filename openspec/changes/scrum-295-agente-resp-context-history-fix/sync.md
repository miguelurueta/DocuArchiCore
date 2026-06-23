# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-295`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-295`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-FIX`
- Coordinator change: `openspec/changes/scrum-295-agente-resp-context-history-fix/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | validated_no_code_change | build API PASS, sin diff funcional | n/a | n/a | n/a | validated |
| DocuArchiCore | yes | documentation_and_orchestration | orquestador OpenSpec y documentacion tecnica | done | https://github.com/miguelurueta/DocuArchiCore/pull/379 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | elimina DTO de compatibilidad y mantiene contrato final en Core | done | https://github.com/miguelurueta/MiApp.DTOs/pull/99 | pending | in_review |
| MiApp.Services | yes | implementation_required | elimina services/interfaces de compatibilidad y usa Core | done | https://github.com/miguelurueta/MiApp.Services/pull/190 | pending | in_review |
| MiApp.Repository | yes | implementation_required | elimina repositories/interfaces de compatibilidad y usa Core | done | https://github.com/miguelurueta/MiApp.Repository/pull/109 | pending | in_review |
| MiApp.Models | yes | implementation_required | elimina modelos de compatibilidad y mantiene modelos finales en Core | done | https://github.com/miguelurueta/MiApp.Models/pull/81 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-295` only in rows with `Impacta? = yes`.
Repos marked `implementation_required` or `validation_required` must have branch/commit/PR or explicit validation evidence.\nRepos without code changes stay in `sync.md` as `n/a`.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope


