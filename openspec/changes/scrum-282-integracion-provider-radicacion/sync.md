# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-282`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-282`
- Summary: `INTEGRACION-PROVIDER-RADICACION`
- Coordinator change: `openspec/changes/scrum-282-integracion-provider-radicacion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | trazabilidad documentada en ProviderRadicacion; sin diff funcional para publish | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/363 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | trazabilidad documentada en ProviderRadicacion; sin diff funcional para publish | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | trazabilidad documentada en ProviderRadicacion; sin diff funcional para publish | n/a | n/a | n/a | n_a |
| MiApp.Repository | no | no_code_change | trazabilidad documentada en ProviderRadicacion; sin diff funcional para publish | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | trazabilidad documentada en ProviderRadicacion; sin diff funcional para publish | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-282` only in rows with `Tipo impacto = implementation_required`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty branches or PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope
