# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-309`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-309`
- Summary: `ACTUALIZACION-IDRUTAWF-OPCIONAL-CONTEXTO`
- Coordinator change: `openspec/changes/scrum-309-actualizacion-idrutawf-opcional-contexto/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | no_code_change | controller existente conserva ruta y contrato; validado por build | n/a | n/a | n/a | validated |
| DocuArchiCore | yes | implementation_required | orquestador openspec central, pruebas, E2E y documentacion | done | https://github.com/miguelurueta/DocuArchiCore/pull/406 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | no_code_change | `IdRutaWf` ya es nullable; no requiere diff | n/a | n/a | n/a | validated |
| MiApp.Services | yes | implementation_required | resolver workflow, errores funcionales y propagacion AppResponses | done | pending | pending | implemented |
| MiApp.Repository | yes | implementation_required | lookup de ruta por tarea con DapperCrudEngine + QueryOptions | done | pending | pending | implemented |
| MiApp.Models | yes | no_code_change | no requiere modelo nuevo | n/a | n/a | n/a | validated |

## Operating Rule

Run `opsxj:new SCRUM-309` only in rows with `Impacta? = yes`.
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
