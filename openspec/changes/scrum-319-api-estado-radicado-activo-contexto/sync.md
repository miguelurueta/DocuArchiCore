# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-319`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-319`
- Summary: `API-ESTADO-RADICADO-ACTIVO-CONTEXTO`
- Coordinator change: `openspec/changes/scrum-319-api-estado-radicado-activo-contexto/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | nuevo controller GET /api/radicacion/pendientes/estado-activo y DI modular | pending | pending | pending | tracked |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/417 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato AppResponses<RadicacionPendienteEstadoActivoDto> | pending | pending | pending | tracked |
| MiApp.Services | yes | implementation_required | service de consulta, reglas de reentrada y errores sanitizados | pending | pending | pending | tracked |
| MiApp.Repository | yes | implementation_required | consulta parametrizada DapperCrudEngine + QueryOptions para estado=0 | pending | pending | pending | tracked |
| MiApp.Models | yes | implementation_required | proyeccion read-only RadicacionPendienteEstadoActivoRow | pending | pending | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-319` only in rows with `Impacta? = yes`.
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
