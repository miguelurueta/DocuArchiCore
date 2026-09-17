# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-400`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-400`
- Summary: `API-PINTAR-FORMULARIO-EXPEDIENT`
- Coordinator change: `openspec/changes/scrum-400-api-pintar-formulario-expedient/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Controllers, DI y exposición Swagger implementados | done | https://github.com/miguelurueta/DocuArchi.Api/pull/223 | pending | merged |
| DocuArchiCore | yes | implementation_required | orquestador OpenSpec, pruebas, documentación y compuerta integral | done | https://github.com/miguelurueta/DocuArchiCore/pull/620 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/167 | pending | merged |
| MiApp.Services | yes | implementation_required | Servicios de composición, seguridad y catálogos | done | https://github.com/miguelurueta/MiApp.Services/pull/284 | pending | merged |
| MiApp.Repository | yes | implementation_required | Repositorios de lectura mediante DapperCrudEngine | done | https://github.com/miguelurueta/MiApp.Repository/pull/180 | pending | merged |
| MiApp.Models | no | no_code_change | No se crea ni modifica entidad persistente | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-400` only in rows with `Impacta? = yes`.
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
