# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-338`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-338`
- Summary: `FIX-RADICACION-SOLICITA-DATOS-ACTIVIDAD-INICIO-FLUJO`
- Coordinator change: `openspec/changes/scrum-338-fix-radicacion-solicita-datos-actividad/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | no se modificaron controllers, DI ni contratos HTTP | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | orquestador openspec central, documentacion y pruebas | done | https://github.com/miguelurueta/DocuArchiCore/pull/434 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | soporte DTO interno para nombre de destinatario resuelto por backend | pending | required | pending | pending_pr |
| MiApp.Services | yes | implementation_required | validacion de dimensiones y normalizacion defensiva de Remitente_Cor | pending | required | pending | pending_pr |
| MiApp.Repository | yes | implementation_required | fix RawSelect y builders de radicacion con datos resueltos por backend | pending | required | pending | pending_pr |
| MiApp.Models | no | no_code_change | no se modificaron modelos | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-338` only in rows with `Impacta? = yes`.
Repos marked `implementation_required` require commit/PR before final integration.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope
