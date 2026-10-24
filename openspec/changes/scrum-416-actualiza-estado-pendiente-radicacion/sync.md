# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-416`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-416`
- Summary: `ACTUALIZA-ESTADO-PENDIENTE-RADICACION`
- Coordinator change: `openspec/changes/scrum-416-actualiza-estado-pendiente-radicacion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | existing POST HTTP403 ownership, nullable OpenAPI and correlated safe responses | done | https://github.com/miguelurueta/DocuArchi.Api/pull/250 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | tests, owned real E2E, consumer compatibility, own technical documentation and final integration | done | https://github.com/miguelurueta/DocuArchiCore/pull/732 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | outside SCRUM-416 implementation scope | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | outside SCRUM-416 implementation scope | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | nullable task response; unchanged optional request | done | https://github.com/miguelurueta/MiApp.DTOs/pull/200 | pending | merged |
| MiApp.Services | yes | implementation_required | module2/3 policy, server task authority, recovery and safe diagnosis | done | https://github.com/miguelurueta/MiApp.Services/pull/323 | pending | merged |
| MiApp.Repository | yes | implementation_required | canonical module projection, nullable conditional update and cause preservation; row remains in Repository | done | https://github.com/miguelurueta/MiApp.Repository/pull/212 | pending | merged |
| MiApp.Models | yes | traceability_only | reuse existing models; the changed internal row lives in Repository | n/a | n/a | n/a | tracked |

## Operating Rule

Run `opsxj:new SCRUM-416` only in rows with `Impacta? = yes`.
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
