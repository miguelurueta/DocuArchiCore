# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-413`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-413`
- Summary: `ACTUALIZACION-CONTRATO-GUARDAR-EDITOR`
- Coordinator change: `openspec/changes/scrum-413-actualizacion-contrato-guardar-editor/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controllers resolve/full-save actualizados | done | https://github.com/miguelurueta/DocuArchi.Api/pull/235 | pending | merged |
| DocuArchiCore | yes | implementation_required | pruebas E2E reales, documentación y coordinación | done | https://github.com/miguelurueta/DocuArchiCore/pull/663 | pending | merged |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato resolve/full-save y JSON camelCase | done | https://github.com/miguelurueta/MiApp.DTOs/pull/183 | pending | merged |
| MiApp.Services | yes | implementation_required | ciclo resolve/full-save y errores seguros actualizados | done | https://github.com/miguelurueta/MiApp.Services/pull/303 | pending | merged |
| MiApp.Repository | yes | implementation_required | SQL alineado al esquema físico y rollback verificado | done | https://github.com/miguelurueta/MiApp.Repository/pull/195 | pending | merged |
| MiApp.Models | yes | implementation_required | mapeos físicos y contrato JSON del documento | done | https://github.com/miguelurueta/MiApp.Models/pull/128 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-413` only in rows with `Impacta? = yes`.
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
