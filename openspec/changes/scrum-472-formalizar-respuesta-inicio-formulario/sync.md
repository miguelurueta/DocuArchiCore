# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-472`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-472`
- Summary: `FORMALIZAR-RESPUESTA-INICIO-FORMULARIO`
- Coordinator change: `openspec/changes/scrum-472-formalizar-respuesta-inicio-formulario/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | alcance funcional original de SCRUM-472 implementado y verificado; clasificación inicial traceability_only corregida antes de primera publicación | done | https://github.com/miguelurueta/DocuArchi.Api/pull/251 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | alcance funcional original de SCRUM-472 implementado y verificado; clasificación inicial traceability_only corregida antes de primera publicación | pending | https://github.com/miguelurueta/DocuArchiCore/pull/737 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | alcance funcional original de SCRUM-472 implementado y verificado; clasificación inicial traceability_only corregida antes de primera publicación | done | https://github.com/miguelurueta/MiApp.DTOs/pull/201 | pending | merged |
| MiApp.Services | yes | implementation_required | alcance funcional original de SCRUM-472 implementado y verificado; clasificación inicial traceability_only corregida antes de primera publicación | done | https://github.com/miguelurueta/MiApp.Services/pull/324 | pending | merged |
| MiApp.Repository | yes | implementation_required | alcance funcional original de SCRUM-472 implementado y verificado; clasificación inicial traceability_only corregida antes de primera publicación | done | https://github.com/miguelurueta/MiApp.Repository/pull/213 | pending | merged |
| MiApp.Models | yes | implementation_required | alcance funcional original de SCRUM-472 implementado y verificado; clasificación inicial traceability_only corregida antes de primera publicación | done | https://github.com/miguelurueta/MiApp.Models/pull/134 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-472` only in rows with `Impacta? = yes`.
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
