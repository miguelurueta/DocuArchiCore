# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-340`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-340`
- Summary: `ACTUALIZACION-API-FECHA-LIMITE`
- Coordinator change: `openspec/changes/scrum-340-actualizacion-api-fecha-limite/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | actualiza endpoint existente para aceptar query opcional `fechaBase` | done | https://github.com/miguelurueta/DocuArchi.Api/pull/183 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/439 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | se conserva `FechaLimiteRespuestaDto` sin cambio de shape JSON | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | extiende firma del servicio, aplica `fechaBase` y sanitiza errores | done | https://github.com/miguelurueta/MiApp.Services/pull/235 | pending | in_review |
| MiApp.Repository | no | no_code_change | repositories existentes ya consultan vencimiento y feriados activos | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | no se agregan modelos de persistencia ni campos internos persistidos | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-340` only in rows with `Impacta? = yes`.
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
