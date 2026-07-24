# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-347`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-347`
- Summary: `IMPLEMENTACION-TERCERO-UBICACION`
- Coordinator change: `openspec/changes/scrum-347-implementacion-tercero-ubicacion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoints GET de ubicacion y DI del modulo | pending | branch `scrum-347-implementacion-tercero-ubicacion` pushed; PR creation blocked by GitHub HTTP 500 on 2026-07-24 | pending | branch_pushed |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/455 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato `TerceroUbicacionMetadataDto` y opciones de seleccion | pending | branch `scrum-347-implementacion-tercero-ubicacion` pushed; PR creation blocked by GitHub HTTP 500 on 2026-07-24 | pending | branch_pushed |
| MiApp.Services | yes | implementation_required | servicio de ubicacion y enriquecimiento del formulario | pending | branch `scrum-347-implementacion-tercero-ubicacion` pushed; PR creation blocked by GitHub HTTP 500 on 2026-07-24 | pending | branch_pushed |
| MiApp.Repository | yes | implementation_required | repositorio QueryOptions para Habilita_Ubicacion y catalogos | pending | branch `scrum-347-implementacion-tercero-ubicacion` pushed; PR creation blocked by GitHub HTTP 500 on 2026-07-24 | pending | branch_pushed |
| MiApp.Models | no | no_code_change | no se requiere modelo nuevo; se usan DTOs/proyecciones de catalogo | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-347` only in rows with `Impacta? = yes`.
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
