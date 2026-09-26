# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-378`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-378`
- Summary: `EVENTOS-CONFIGURABLES`
- Coordinator change: `openspec/changes/scrum-378-eventos-configurables/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | wiring API y DI de Workflow/Terminar | done | https://github.com/miguelurueta/DocuArchi.Api/pull/230 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/632 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | servicios de catálogo, pipeline Before, outbox y dispatcher | done | https://github.com/miguelurueta/MiApp.Services/pull/293 | pending | in_review |
| MiApp.Repository | yes | implementation_required | persistencia de transición, catálogo y outbox | done | https://github.com/miguelurueta/MiApp.Repository/pull/188 | pending | in_review |
| MiApp.Models | yes | implementation_required | modelos tipados de eventos y outbox | done | https://github.com/miguelurueta/MiApp.Models/pull/124 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-378` only in rows with `Impacta? = yes`.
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
