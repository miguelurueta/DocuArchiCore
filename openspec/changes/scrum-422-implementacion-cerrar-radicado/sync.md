# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-422`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-422`
- Summary: `IMPLEMENTACION-CERRAR-RADICADO`
- Coordinator change: `openspec/changes/scrum-422-implementacion-cerrar-radicado/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | POST canonico y DI modular | pending | pending | pending | implementation |
| DocuArchiCore | yes | implementation_required | Pruebas, E2E, documentacion y coordinacion | pending | pending | pending | implementation |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/199 | pending | in_review |
| MiApp.Services | yes | implementation_required | Caso de uso, diagnosticos y politica compartida | pending | pending | pending | implementation |
| MiApp.Repository | yes | implementation_required | Topologia y persistencia atomica | pending | pending | pending | implementation |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/132 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-422` only in rows with `Impacta? = yes`.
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