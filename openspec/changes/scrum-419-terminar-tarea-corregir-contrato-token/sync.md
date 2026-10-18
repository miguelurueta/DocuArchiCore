# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-419`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-419`
- Summary: `TERMINAR-TAREA-CORREGIR-CONTRATO-TOKEN`
- Coordinator change: `openspec/changes/scrum-419-terminar-tarea-corregir-contrato-token/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | pruebas, E2E, documentacion y coordinacion del cambio | pending | n/a | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | cambio de contrato publico TokenVersion de string a Int64 | done | https://github.com/miguelurueta/MiApp.DTOs/pull/196 | pending | merged |
| MiApp.Services | yes | implementation_required | preview propaga StateId numerico y retira hash obsoleto | done | https://github.com/miguelurueta/MiApp.Services/pull/315 | pending | in_review |
| MiApp.Repository | yes | implementation_required | corrige la columna física autoritativa de USUARIORESPONSABLE demostrada por la E2E real | done | https://github.com/miguelurueta/MiApp.Repository/pull/204 | pending | merged |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-419` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

Orden compatible de integración: `MiApp.DTOs` y `MiApp.Repository` independientes -> `MiApp.Services` después de DTOs -> `DocuArchiCore` después de Services y Repository.
`DocuArchi.Api` y `MiApp.Models` permanecen de regresión/trazabilidad porque su contrato ya es `Int64` o deriva el esquema del DTO.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
