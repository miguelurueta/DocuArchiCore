# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-390`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-390`
- Summary: `IMPLEMENTACION-PREVIEW`
- Coordinator change: `openspec/changes/scrum-390-implementacion-preview/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | controller, DI, Program, tests, docs, E2E y orquestacion final | done | https://github.com/miguelurueta/DocuArchiCore/pull/651 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato HTTP del preview | done | https://github.com/miguelurueta/MiApp.DTOs/pull/180 | pending | merged |
| MiApp.Services | yes | implementation_required | autorizacion, caso de uso, mapeo, errores y observabilidad | done | https://github.com/miguelurueta/MiApp.Services/pull/301 | pending | merged |
| MiApp.Repository | yes | implementation_required | identidad, tarea activa, procedencia y conectores de solo lectura | done | https://github.com/miguelurueta/MiApp.Repository/pull/193 | pending | merged |
| MiApp.Models | yes | implementation_required | modelos internos y resultados tipados | done | https://github.com/miguelurueta/MiApp.Models/pull/127 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-390` only in rows with `Impacta? = yes`.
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
