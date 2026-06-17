# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-282`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-282`
- Summary: `INTEGRACION-PROVIDER-RADICACION`
- Coordinator change: `openspec/changes/scrum-282-integracion-provider-radicacion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registro DI/configuracion de integracion RADICACION provider | done | https://github.com/miguelurueta/DocuArchi.Api/pull/143 | n/a | merged |
| DocuArchiCore | yes | implementation_required | orquestador OpenSpec, documentacion, evidencia E2E y cierre final multi-repo | done | https://github.com/miguelurueta/DocuArchiCore/pull/363; https://github.com/miguelurueta/DocuArchiCore/pull/364 | pending | coordinator_followup_merged_archive_pending |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | trazabilidad documentada en ProviderRadicacion; sin diff funcional para publish | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | implementacion service-scoped del provider RADICACION, resolucion legacy y adaptador previo a almacenamiento | done | https://github.com/miguelurueta/MiApp.Services/pull/186 | n/a | merged |
| MiApp.Repository | yes | implementation_required | repositorios read-only legacy RADICACION y metadata gabinete/indexable | done | https://github.com/miguelurueta/MiApp.Repository/pull/106 | n/a | merged |
| MiApp.Models | yes | implementation_required | modelos internos de resolucion documento origen/expediente RADICACION | done | https://github.com/miguelurueta/MiApp.Models/pull/76 | n/a | merged |

## Operating Rule

Run `opsxj:new SCRUM-282` only in rows with `Tipo impacto = implementation_required`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty branches or PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## SCRUM-282 Corrective Multi-Repo State

The implementation evidence proved that SCRUM-282 is not a `single_repo` change. The real impact includes `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` and the `DocuArchiCore` coordinator artifacts.

Correct strategy:

```text
multi_repo_compatible_sequence
```

Ordered merge plan:

1. `MiApp.Models` bridge/implementation PR #76: merged.
2. `MiApp.Repository` bridge PR #106: merged after compatibility bridge and green CI.
3. `MiApp.Services` consumer PR #186: merged after Repository reached main and green CI.
4. `DocuArchi.Api` consumer PR #143: merged after Services/Repository reached main and green CI.
5. `DocuArchiCore` final integration follow-up PR #364: merged after all satellite PRs reached main.

`DocuArchiCore` PR #363 was merged before the satellite sequence was closed. That PR is treated as premature coordinator evidence; a follow-up coordinator commit/PR is required before archive so `sync.md`, `design.md`, PR status and final reconstruct evidence match the real delivery.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope
