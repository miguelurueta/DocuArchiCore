# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-337`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-337`
- Summary: `IMPLEMENTACION-CONTRATO-TERCEROS`
- Coordinator change: `openspec/changes/scrum-337-implementacion-contrato-terceros/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller y DI de permisos terceros | done | pending | pending | implemented |
| DocuArchiCore | yes | implementation_required | tests, docs y OpenSpec | done | pending | pending | implemented |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato `TerceroPermisosDto` | done | pending | pending | implemented |
| MiApp.Services | yes | implementation_required | servicio de permisos, catalogo y claim helper | done | pending | pending | implemented |
| MiApp.Repository | no | no_code_change | permisos reutilizan fuente existente sin repository nuevo | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | no hay modelo nuevo; se reutiliza perfil RA existente | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-337` only in rows with `Impacta? = yes`.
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
