# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-317`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-317`
- Summary: `ACTUALIZACION-API-LISTA-DOCUMENTOS-ANEXOS`
- Coordinator change: `openspec/changes/scrum-317-actualizacion-api-lista-documentos-anexo/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller canonico, controller legacy y DI modular | done | pending | pending | in_progress |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/415 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | DTOs canonicos de consulta/lista/item para anexos de respuesta | done | pending | pending | in_progress |
| MiApp.Services | yes | implementation_required | normalizacion, validacion de usuario/acceso y adaptador legacy | done | pending | pending | in_progress |
| MiApp.Repository | yes | implementation_required | consulta paginada a ra_anexos_respuesta con QueryOptions y count opcional | done | pending | pending | in_progress |
| MiApp.Models | no | no_code_change | no se requieren modelos nuevos ni cambios DDL | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-317` only in rows with `Impacta? = yes`.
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
