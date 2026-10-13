# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-418`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-418`
- Summary: `TERMINAR-TAREA-COMPLETAR-GESTION`
- Coordinator change: `openspec/changes/scrum-418-terminar-tarea-completar-gestion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | <definir alcance> | pending | n/a | pending | todo |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | n/a | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | <definir alcance> | pending | n/a | pending | todo |
| MiApp.Services | yes | implementation_required | <definir alcance> | pending | n/a | pending | todo |
| MiApp.Repository | yes | implementation_required | <definir alcance> | pending | n/a | pending | todo |
| MiApp.Models | yes | implementation_required | <definir alcance> | pending | n/a | pending | todo |

## Operating Rule

Run `opsxj:new SCRUM-418` only in rows with `Impacta? = yes`.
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

## Implementation Base Snapshots

Los checkouts principales permanecen intactos. La implementación usa worktrees aislados registrados en `.opsxj/orchestrator/worktrees/scrum-418/`.

| Repo | Branch | Base | Worktree |
| --- | --- | --- | --- |
| DocuArchi.Api | `scrum-418-terminar-tarea-completar-gestion` | `544572d3cf2ffea7467fe6845e61b9eedf70af06` | `DocuArchiCore/.tmp/opsxj/scrum-418/api` |
| MiApp.DTOs | `scrum-418-terminar-tarea-completar-gestion` | `4ac9701255f65d2c13b3055454a7e55bd573dc89` | `DocuArchiCore/.tmp/opsxj/scrum-418/dtos` |
| MiApp.Models | `scrum-418-terminar-tarea-completar-gestion` | `f6965d06f43a2a2cec6e18767d52306846c203a2` | `DocuArchiCore/.tmp/opsxj/scrum-418/models` |
| MiApp.Repository | `scrum-418-terminar-tarea-completar-gestion` | `e7ec0613d8e3c2c81bc372f25f5fe115a1cc42bb` | `DocuArchiCore/.tmp/opsxj/scrum-418/repository` |
| MiApp.Services | `scrum-418-terminar-tarea-completar-gestion` | `4f8794f2d79a1186c78b143a4fc03c5a02d1afa4` | `DocuArchiCore/.tmp/opsxj/scrum-418/services` |
