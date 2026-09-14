# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-398`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-398`
- Summary: `CALCULO-RETENCION-INSTRMENTOS`
- Coordinator change: `openspec/changes/scrum-398-calculo-retencion-instrmentos/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint, correlacion y composicion DI | done | https://github.com/miguelurueta/DocuArchi.Api/pull/219 | pending | merged |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/600 | pending | merged |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato publico de retencion | done | https://github.com/miguelurueta/MiApp.DTOs/pull/164 | pending | merged |
| MiApp.Services | yes | implementation_required | caso de uso reutilizable, reglas y errores | done | https://github.com/miguelurueta/MiApp.Services/pull/280 | pending | merged |
| MiApp.Repository | yes | implementation_required | lectura parametrizada de configuracion TRD/TVD | done | https://github.com/miguelurueta/MiApp.Repository/pull/175 | pending | merged |
| MiApp.Models | no | no_code_change | no requiere entidad persistente nueva | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-398` only in rows with `Impacta? = yes`.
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
