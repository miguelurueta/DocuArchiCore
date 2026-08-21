# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-387`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-387`
- Summary: `VALIDACION-GATE-ARCHIVE`
- Coordinator change: `openspec/changes/scrum-387-validacion-gate-archive/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | El ajuste local de Swagger no se incorpora en este ticket ni modifica su contrato. | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | Gate, workflow, archive, pruebas y documentación del orquestador. | done | https://github.com/miguelurueta/DocuArchiCore/pull/533 | pending | in_progress |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | Sin cambio de contrato público. | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | Sin caso de uso o lógica de negocio. | n/a | n/a | n/a | n_a |
| MiApp.Repository | no | no_code_change | Sin persistencia ni consulta. | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | Sin modelo o tabla. | n/a | n/a | n/a | n_a |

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
