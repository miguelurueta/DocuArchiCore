# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-392`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-392`
- Summary: `LISTA-CONTEXTO-GLOBAL-RADICADO`
- Coordinator change: `openspec/changes/scrum-392-lista-contexto-global-radicado/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint, DI, autorización, errores y Swagger | pending | pending | pending | todo |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | n/a | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato aditivo de contexto documental | pending | pending | pending | todo |
| MiApp.Services | yes | implementation_required | resolutores, autorización y reglas de contexto | pending | pending | pending | todo |
| MiApp.Repository | yes | implementation_required | lecturas parametrizadas con `DapperCrudEngine` y `QueryOptions` | pending | pending | pending | todo |
| MiApp.Models | yes | implementation_required | modelos internos y catálogos del contexto | pending | pending | pending | todo |

## Operating Rule

Run `opsxj:new SCRUM-392` only in rows with `Impacta? = yes`.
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
