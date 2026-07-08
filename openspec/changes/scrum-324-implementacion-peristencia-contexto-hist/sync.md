# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-324`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-324`
- Summary: `IMPLEMENTACION-PERISTENCIA-CONTEXTO-HISTORICO`
- Coordinator change: `openspec/changes/scrum-324-implementacion-peristencia-contexto-hist/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registro DI modular de persistencia contexto historico | done | pending | pending | in_progress |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/422 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | servicio interno de persistencia, quality guard y mapper de estados | done | pending | pending | in_progress |
| MiApp.Repository | yes | implementation_required | consulta idempotente por fragment_hash en repository existente | done | pending | pending | in_progress |
| MiApp.Models | yes | implementation_required | constante historica low_quality | done | pending | pending | in_progress |

## Operating Rule

Run `opsxj:new SCRUM-324` only in rows with `Impacta? = yes`.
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
