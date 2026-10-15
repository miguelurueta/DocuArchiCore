# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-420`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-420`
- Summary: `TERMINAR-TAREA-CORRECION-LIMITE`
- Coordinator change: `openspec/changes/scrum-420-terminar-tarea-correcion-limite/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | contrato HTTP sin cambios | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | pruebas de regresion, documentacion y PR coordinador | done | https://github.com/miguelurueta/DocuArchiCore/pull/696 | pending | in_progress |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | contratos publicos sin cambios | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | resolvedor inspeccionado, semantica sin cambios | n/a | n/a | n/a | n_a |
| MiApp.Repository | yes | implementation_required | retirar dos limites de colecciones en TransitionConnectorRepository | done | https://github.com/miguelurueta/MiApp.Repository/pull/202 | pending | merged |
| MiApp.Models | no | no_code_change | modelos de conectores sin cambios | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-420` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Integration Order

- Primero `MiApp.Repository`: cambio funcional compatible y focal.
- Despues `DocuArchiCore`: pruebas que consumen el SHA de Repository, documentacion y cierre coordinado.
- No crear PR vacio en API, Services, DTOs, Models, Abstractions o Web.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| MiApp.Repository | implementacion funcional | merged_base | https://github.com/miguelurueta/MiApp.Repository.git | 90f2a6692110865c5d7bbd8291079864cc15b70a | #202 | merged | DocuArchiCore validara contra el SHA integrado antes de publish |
