# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-241`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-241`
- Summary: `DAPPER-REPOSITORIO-EMAIL-SERVICE`
- Coordinator change: `openspec/changes/scrum-241-dapper-repositorio-email-service/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/144 | pending | in_review |
| DocuArchiCore | yes | implementation_required | OpenSpec, documentacion tecnica, pruebas focales y PR coordinador final | done | https://github.com/miguelurueta/DocuArchiCore/pull/375 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/96 | pending | in_review |
| MiApp.Services | yes | implementation_required | IServicioCorreo/ServicioCorreo: registro atomico y recuperacion del original | pending | pendiente de verificar publicacion de ampliacion | pending | implemented_locally |
| MiApp.Repository | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Repository/pull/107 | pending | in_review |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/79 | pending | in_review |

## Operating Rule

Revision local 2026-09-07: la matriz incorpora Services como implementacion real. Las referencias PR y estados in_review anteriores se conservan como historial; no se consultaron estados remotos en este cierre. La revision/publicacion de la ampliacion debe incluir Services antes de API y de la integracion final. La dependencia funcional base es SCRUMCORE-EMAIL-240; no se identifico otro ticket asignado a la atomicidad, incluida expresamente en SCRUM-241.

Run `opsxj:new SCRUM-241` only in rows with `Impacta? = yes`.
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
