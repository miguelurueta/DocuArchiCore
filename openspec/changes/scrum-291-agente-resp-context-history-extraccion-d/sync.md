# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-291`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-291`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-EXTRACCION-DOCUMENTAL`
- Coordinator change: `openspec/changes/scrum-291-agente-resp-context-history-extraccion-d/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | no se crea API publica en SCRUM-291 | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/384 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se agregan DTOs publicos ni contratos API | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | servicio interno de extraccion documental en ContextoHistorico | done | https://github.com/miguelurueta/MiApp.Services/pull/195 | pending | merged |
| MiApp.Repository | yes | implementation_required | actualizacion controlada del indice documental historico por stable_source_id | done | https://github.com/miguelurueta/MiApp.Repository/pull/113 | pending | merged |
| MiApp.Models | yes | implementation_required | modelos internos de opciones/resultados/estados de extraccion documental | done | https://github.com/miguelurueta/MiApp.Models/pull/86 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-291` only in rows with `Impacta? = yes`.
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
