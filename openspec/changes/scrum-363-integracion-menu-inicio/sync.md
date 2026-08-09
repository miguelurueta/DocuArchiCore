# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-363`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-363`
- Summary: `INTEGRACION-MENU-INICIO`
- Coordinator change: `openspec/changes/scrum-363-integracion-menu-inicio/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | integración del endpoint y errores sanitizados | done | https://github.com/miguelurueta/DocuArchi.Api/pull/201 | pending | published |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/486 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato interno de resolución de menú | done | https://github.com/miguelurueta/MiApp.DTOs/pull/145 | pending | published |
| MiApp.Services | yes | implementation_required | resolución declarativa y filtro jerárquico | done | https://github.com/miguelurueta/MiApp.Services/pull/260 | pending | published |
| MiApp.Repository | yes | implementation_required | consultas batch adm_menu_permiso/adm_permiso | done | https://github.com/miguelurueta/MiApp.Repository/pull/156 | pending | published |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-363` only in rows with `Impacta? = yes`.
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
