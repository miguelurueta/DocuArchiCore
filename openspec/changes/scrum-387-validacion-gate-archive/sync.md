# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-387`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-387`
- Summary: `VALIDACION-GATE-ARCHIVE`
- Coordinator change: `openspec/changes/scrum-387-validacion-gate-archive/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | El ajuste local de Swagger no se incorpora en este ticket; se conserva trazabilidad central sin diff funcional. | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | Gate, workflow, archive, pruebas y documentación del orquestador. | done | https://github.com/miguelurueta/DocuArchiCore/pull/533 | pending | in_progress |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | Trazabilidad centralizada sin cambio de contrato público. | pending | n/a | pending | tracked |
| MiApp.Services | yes | traceability_only | Trazabilidad centralizada sin caso de uso o lógica de negocio. | pending | n/a | pending | tracked |
| MiApp.Repository | yes | traceability_only | Trazabilidad centralizada sin persistencia ni consulta. | pending | n/a | pending | tracked |
| MiApp.Models | yes | traceability_only | Trazabilidad centralizada sin modelo o tabla. | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-387` only in rows with `Impacta? = yes`.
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

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
