# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-235`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-235`
- Summary: `IMPLEMENTACION-OPTIMIZACION-TRANSSACCIONAL-ALMACENAMIENTO`
- Coordinator change: `openspec/changes/scrum-235-implementacion-optimizacion-transsaccion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | posible registro DI en Program.cs si se agrega IdentityReservationCoordinator | pending | pending | pending | planned |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/308 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no debe cambiar request/response publico | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | reserva corta, adaptacion orchestrator/transaction/compensation/observabilidad | pending | pending | pending | planned |
| MiApp.Repository | yes | implementation_required | posible consolidacion de lock/update system1 y disco_detalle usando DapperCrudEngine/QueryOptions | pending | pending | pending | planned |
| MiApp.Models | no | no_code_change | reutilizar modelos actuales salvo evidencia posterior | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-235` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: only DI/Program.cs if new services are registered.
- `MiApp.Services`: yes, main implementation.
- `MiApp.Repository`: yes if repository contracts/queries need consolidation.
- `MiApp.DTOs`: no expected public contract change.
- `MiApp.Models`: no expected persistent model change.
- `DocuArchiCore`: OpenSpec, docs, tests/evidence.
